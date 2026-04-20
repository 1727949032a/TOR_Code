using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000225 RID: 549
	public class PriestBehavior : CampaignBehaviorBase
	{
		// Token: 0x060012AB RID: 4779 RVA: 0x000AA17C File Offset: 0x000A837C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000AA1EA File Offset: 0x000A83EA
		private void OnBeforeMissionStart()
		{
			this.SpawnPriestIfNeeded();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000AA1F4 File Offset: 0x000A83F4
		private void OnGameMenuOpened(MenuCallbackArgs menuCallbackArgs)
		{
			this.SpawnPriestIfNeeded();
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x000AA200 File Offset: 0x000A8400
		private void OnNewGameCreated(CampaignGameStarter campaignStarter)
		{
			foreach (Town town in Town.AllTowns)
			{
				foreach (KeyValuePair<string, ValueTuple<string, string, string>> keyValuePair in this._priestTemplateSpawns)
				{
					bool flag = keyValuePair.Value.Item1 == town.StringId;
					if (flag)
					{
						this.CreatePriests(town.Settlement, keyValuePair.Key, keyValuePair.Value.Item2);
					}
				}
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000AA2C8 File Offset: 0x000A84C8
		private void CreatePriests(Settlement settlement, string templateId, string religionId)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(templateId);
			bool flag = @object == null;
			if (!flag)
			{
				Hero hero = HeroCreator.CreateSpecialHero(@object, settlement, null, null, 50);
				hero.SupporterOf = settlement.OwnerClan;
				hero.SetName(@object.Name, @object.Name);
				hero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == religionId), 100, true);
				HeroHelper.SpawnHeroForTheFirstTime(hero, settlement);
				bool flag2 = ExtendedInfoManager.Instance != null;
				if (flag2)
				{
					hero.AddAttribute("PriestTrainer");
				}
				List<string> list;
				bool flag3 = this._settlementToPriestMap.TryGetValue(settlement.StringId, out list);
				if (flag3)
				{
					List<string> list2 = list.AddItem(hero.StringId).ToList<string>();
					this._settlementToPriestMap.AddOrReplace(settlement.StringId, list2);
				}
				else
				{
					this._settlementToPriestMap.Add(settlement.StringId, new List<string> { hero.StringId });
				}
				bool flag4 = hero.HasAttribute("PriestTrainer");
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000AA3E8 File Offset: 0x000A85E8
		private void SpawnPriestIfNeeded()
		{
			bool flag = Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && !this.IsPriestInTown(Settlement.CurrentSettlement);
			if (flag)
			{
				this.SpawnPriest(Settlement.CurrentSettlement, true);
			}
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000AA42C File Offset: 0x000A862C
		private void SpawnPriest(Settlement settlement, bool forceSpawn)
		{
			Hero priestForTown = this.GetPriestForTown(settlement);
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("house_1");
			bool flag = priestForTown != null && locationWithId != null;
			if (flag)
			{
				if (forceSpawn)
				{
					LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(priestForTown.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(FaceGen.GetBaseMonsterFromRace(priestForTown.CharacterObject.Race)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, LocationCharacter.CharacterRelations.Neutral, null, true, false, null, false, false, true, null, false);
					locationWithId.AddCharacter(locationCharacter);
				}
				else
				{
					LocationCharacter locationCharacterOfHero = settlement.LocationComplex.GetLocationCharacterOfHero(priestForTown);
					Location locationOfCharacter = settlement.LocationComplex.GetLocationOfCharacter(priestForTown);
					bool flag2 = locationOfCharacter != locationWithId;
					if (flag2)
					{
						settlement.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
					}
				}
			}
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000AA514 File Offset: 0x000A8714
		private bool IsPriestInTown(Settlement settlement)
		{
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("lordshall");
			Hero priestForTown = this.GetPriestForTown(settlement);
			bool flag = priestForTown != null;
			return flag && locationWithId.GetLocationCharacter(priestForTown) != null;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000AA558 File Offset: 0x000A8758
		private Hero GetPriestForTown(Settlement settlement)
		{
			Hero hero = null;
			List<string> list;
			bool flag = !this._settlementToPriestMap.TryGetValue(settlement.StringId, out list);
			Hero hero2;
			if (flag)
			{
				hero2 = null;
			}
			else
			{
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string id = enumerator.Current;
						hero = Hero.FindFirst((Hero x) => x.StringId == id);
						bool flag2 = hero != null;
						if (flag2)
						{
							break;
						}
					}
				}
				hero2 = hero;
			}
			return hero2;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000AA5F8 File Offset: 0x000A87F8
		private void OnSessionLaunched(CampaignGameStarter campaignStarter)
		{
			this.AddDialogs(campaignStarter);
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x000AA604 File Offset: 0x000A8804
		private void AddDialogs(CampaignGameStarter campaignStarter)
		{
			string[] array = new string[] { "cult_of_sigmar", "cult_of_ulric", "cult_of_shallya" };
			for (int i = 0; i < array.Length; i++)
			{
				string cult = array[i];
				ValueTuple<string, string, string> template = this._priestTemplateSpawns.FirstOrDefault(([TupleElementNames(new string[] { "town", "cultId", "enchantmentSuffix" })] KeyValuePair<string, ValueTuple<string, string, string>> x) => x.Value.Item2 == cult).Value;
				campaignStarter.AddDialogLine("priest_start_accept" + cult, "start", "priest_hub_intro" + cult, TORTextHelper.GetText("tor_priest_start_accept", cult, "Welcome, faithful one. How may I serve you today?", true), () => this.<AddDialogs>g__PriestCondition|13_4(cult) && PriestBehavior.<AddDialogs>g__PlayerMeetsRequirements|13_5(cult), null, 200, null);
				campaignStarter.AddDialogLine("priest_start_decline" + cult, "start", "close_window" + cult, TORTextHelper.GetText("tor_priest_start_decline", cult, "I am sorry, but I can only help those who follow our faith.", true), () => this.<AddDialogs>g__PriestCondition|13_4(cult) && !PriestBehavior.<AddDialogs>g__PlayerMeetsRequirements|13_5(cult) && !PriestBehavior.<AddDialogs>g__IsEnemyOfCult|13_6(cult), null, 200, null);
				campaignStarter.AddDialogLine("priest_start_decline_hard" + cult, "start", "close_window", TORTextHelper.GetText("tor_priest_start_decline_hard", cult, "You dare approach me, servant of darkness? Leave this holy place at once!", true), () => this.<AddDialogs>g__PriestCondition|13_4(cult) && !PriestBehavior.<AddDialogs>g__PlayerMeetsRequirements|13_5(cult) && PriestBehavior.<AddDialogs>g__IsEnemyOfCult|13_6(cult), null, 200, null);
				campaignStarter.AddDialogLine("priest_hub_intro" + cult, "priest_hub_intro" + cult, "priest_hub" + cult, TORTextHelper.GetText("tor_priest_hub_intro", cult, "The blessings of the gods be upon you. What brings you here?", true), null, null, 200, null);
				campaignStarter.AddDialogLine("priest_hub_reintro" + cult, "priest_hub_reintro" + cult, "priest_hub" + cult, TORTextHelper.GetText("tor_priest_hub_reintro", cult, "Is there anything else I can help you with?", true), null, null, 200, null);
				campaignStarter.AddPlayerLine("priest_hub_blessingshop_p" + cult, "priest_hub" + cult, "priest_blessingshop_1" + cult, TORTextHelper.GetText("tor_priest_hub_blessingshop_p", cult, "I seek to learn about holy blessings.", true), null, null, 200, null, null);
				campaignStarter.AddPlayerLine("priest_hub_party_blessing_p" + cult, "priest_hub" + cult, "priest_blessing_party_1" + cult, TORTextHelper.GetText("tor_priest_hub_party_blessing_p", cult, "Would you bless my party?", true), null, null, 200, null, null);
				campaignStarter.AddPlayerLine("priest_hub_quit_p" + cult, "priest_hub" + cult, "close_window", TORTextHelper.GetText("tor_priest_hub_quit_p", cult, "Farewell, priest.", true), null, null, 200, null, null);
				campaignStarter.AddDialogLine("priest_blessingshop_first" + cult, "priest_blessingshop_1" + cult, "priest_hub_reintro" + cult, TORTextHelper.GetText("tor_priest_blessingshop_1", cult, "Here, take this tome. It contains the knowledge you seek about our sacred blessings.", true), () => !this.<AddDialogs>g__LearnedBlessings|13_11(), new ConversationSentence.OnConsequenceDelegate(this.<AddDialogs>g__teachAboutBlessings|13_14), 200, null);
				campaignStarter.AddDialogLine("priest_blessingshop_1" + cult, "priest_blessingshop_1" + cult, "priest_hub_reintro" + cult, TORTextHelper.GetText("tor_priest_blessingshop_1", cult, "Here, take this tome. It contains the knowledge you seek about our sacred blessings.", true), new ConversationSentence.OnConditionDelegate(this.<AddDialogs>g__LearnedBlessings|13_11), delegate
				{
					PriestBehavior.<AddDialogs>g__OpenBlessingRecipesShop|13_12(template.Item3);
				}, 200, null);
				campaignStarter.AddDialogLine("priest_blessing_party_1" + cult, "priest_blessing_party_1" + cult, "priest_hub_reintro" + cult, TORTextHelper.GetText("tor_priest_blessing_party_1", cult, "May the divine light guide your steps. Your party is now blessed.", true), () => !Hero.MainHero.PartyBelongedTo.HasAnyActiveBlessing(), delegate
				{
					PriestBehavior.<AddDialogs>g__BlessParty|13_13(cult);
				}, 200, null);
				campaignStarter.AddDialogLine("priest_hub_party_blessing_decline" + cult, "priest_blessing_party_1" + cult, "priest_hub_reintro" + cult, TORTextHelper.GetText("tor_priest_hub_party_blessing_decline", cult, "I see your party already carries a blessing. There is nothing more I can do.", true), null, null, 200, null);
				campaignStarter.AddDialogLine("priest_hub_quit" + cult, "priest_hub_quit", "close_window", TORTextHelper.GetText("tor_priest_hub_quit", cult, "Go in peace. May the gods watch over you.", true), () => this.<AddDialogs>g__PriestCondition|13_4(cult) && PriestBehavior.<AddDialogs>g__PlayerMeetsRequirements|13_5(cult), null, 200, null);
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x000AAB1A File Offset: 0x000A8D1A
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, List<string>>>("_settlementToPriestMap", ref this._settlementToPriestMap);
			dataStore.SyncData<bool>("_learnedEnchantment", ref this._learnedBlessings);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000AABF0 File Offset: 0x000A8DF0
		[CompilerGenerated]
		private bool <AddDialogs>g__PriestCondition|13_4(string cult)
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = Settlement.CurrentSettlement == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				List<string> list;
				bool flag3 = !this._settlementToPriestMap.TryGetValue(Settlement.CurrentSettlement.StringId, out list);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = !list.Contains(oneToOneConversationCharacter.StringId);
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = !oneToOneConversationCharacter.HeroObject.HasAttribute("PriestTrainer");
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							bool flag6 = oneToOneConversationCharacter.HeroObject.GetDominantReligion().StringId == cult;
							flag2 = flag6;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000AAC94 File Offset: 0x000A8E94
		[CompilerGenerated]
		internal static bool <AddDialogs>g__PlayerMeetsRequirements|13_5(string cult)
		{
			bool flag = !Hero.MainHero.HasAnyReligion();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == cult);
				bool flag3 = Hero.MainHero.IsPriest() && religionObject != null && Hero.MainHero.GetDominantReligion().Pantheon == religionObject.Pantheon;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = Hero.MainHero.GetDominantReligion().StringId == cult;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
						foreach (Hero hero in memberHeroes)
						{
							bool flag5 = hero.IsPriest();
							if (flag5)
							{
								bool flag6 = hero.GetDominantReligion().StringId == cult;
								if (flag6)
								{
									return true;
								}
							}
						}
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000AADC0 File Offset: 0x000A8FC0
		[CompilerGenerated]
		internal static bool <AddDialogs>g__IsEnemyOfCult|13_6(string cult)
		{
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == cult);
			List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
			foreach (Hero hero in memberHeroes)
			{
				bool flag = !hero.HasAnyReligion();
				if (!flag)
				{
					bool flag2 = hero.GetDominantReligion().HostileReligions.Contains(religionObject);
					if (flag2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x000AAE84 File Offset: 0x000A9084
		[CompilerGenerated]
		private bool <AddDialogs>g__LearnedBlessings|13_11()
		{
			return this._learnedBlessings;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x000AAE9C File Offset: 0x000A909C
		[CompilerGenerated]
		internal static void <AddDialogs>g__OpenBlessingRecipesShop|13_12(string prefix)
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			EnchantmentHelper.OpenEnchantmentRecipeShop(new List<string>(1) { prefix }, oneToOneConversationCharacter.Culture.StringId, true);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x000AAED0 File Offset: 0x000A90D0
		[CompilerGenerated]
		internal static void <AddDialogs>g__BlessParty|13_13(string cultId)
		{
			Hero.MainHero.PartyBelongedTo.AddBlessingToParty(cultId);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000AAEE4 File Offset: 0x000A90E4
		[CompilerGenerated]
		private void <AddDialogs>g__teachAboutBlessings|13_14()
		{
			string text = "tor_book_learn_blessing";
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
			Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(@object, 1);
			this._learnedBlessings = true;
		}

		// Token: 0x04000A70 RID: 2672
		private bool _learnedBlessings;

		// Token: 0x04000A71 RID: 2673
		[TupleElementNames(new string[] { "town", "cultId", "enchantmentSuffix" })]
		private Dictionary<string, ValueTuple<string, string, string>> _priestTemplateSpawns = new Dictionary<string, ValueTuple<string, string, string>>
		{
			{
				"tor_priest_trainer_empire_ulric_0",
				new ValueTuple<string, string, string>("town_comp_ML1", "cult_of_ulric", "emp_blessing_ulric")
			},
			{
				"tor_priest_trainer_empire_sigmar_0",
				new ValueTuple<string, string, string>("town_comp_RL1", "cult_of_sigmar", "emp_blessing_sigmar")
			},
			{
				"tor_priest_trainer_empire_shallya_0",
				new ValueTuple<string, string, string>("town_comp_RL1", "cult_of_shallya", "emp_blessing_shallya")
			},
			{
				"tor_priest_trainer_empire_shallya_1",
				new ValueTuple<string, string, string>("town_comp_CO1", "cult_of_shallya", "emp_blessing_shallya")
			}
		};

		// Token: 0x04000A72 RID: 2674
		private Dictionary<string, List<string>> _settlementToPriestMap = new Dictionary<string, List<string>>();
	}
}
