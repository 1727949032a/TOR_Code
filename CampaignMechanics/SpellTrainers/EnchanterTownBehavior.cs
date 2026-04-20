using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.SpellTrainers
{
	// Token: 0x02000218 RID: 536
	public class EnchanterTownBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000A1954 File Offset: 0x0009FB54
		public bool SpokeToEnchanter
		{
			get
			{
				return this._spokeToEnchanter;
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000A195C File Offset: 0x0009FB5C
		private static bool SharesVcEnchanterBranch(string requestedCulture, string actualCulture)
		{
			bool flag = requestedCulture == actualCulture;
			return flag || (requestedCulture == "khuzait" && actualCulture == "mousillon") || (requestedCulture == "mousillon" && actualCulture == "khuzait");
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x000A19B8 File Offset: 0x0009FBB8
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x000A1A26 File Offset: 0x0009FC26
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
			this.AddDialogs(obj);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x000A1A31 File Offset: 0x0009FC31
		private void OnBeforeMissionStart()
		{
			this.SpawnEnchanterIfNeeded();
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000A1A3B File Offset: 0x0009FC3B
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.SpawnEnchanterIfNeeded();
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x000A1A48 File Offset: 0x0009FC48
		private void SpawnEnchanterIfNeeded()
		{
			bool flag = Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && !this.IsTrainerInCollege(Settlement.CurrentSettlement);
			if (flag)
			{
				this.SpawnEnchanter(Settlement.CurrentSettlement, true);
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000A1A8C File Offset: 0x0009FC8C
		private void SpawnEnchanter(Settlement settlement, bool forceSpawn = false)
		{
			Hero enchanterForTown = this.GetEnchanterForTown(settlement);
			bool flag = settlement.IsTorLithanel();
			if (!flag)
			{
				Location locationWithId = settlement.LocationComplex.GetLocationWithId("house_1");
				bool flag2 = enchanterForTown != null && locationWithId != null;
				if (flag2)
				{
					if (forceSpawn)
					{
						LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(enchanterForTown.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(FaceGen.GetBaseMonsterFromRace(enchanterForTown.CharacterObject.Race)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, LocationCharacter.CharacterRelations.Neutral, null, true, false, null, false, false, true, null, false);
						locationWithId.AddCharacter(locationCharacter);
					}
					else
					{
						LocationCharacter locationCharacterOfHero = settlement.LocationComplex.GetLocationCharacterOfHero(enchanterForTown);
						Location locationOfCharacter = settlement.LocationComplex.GetLocationOfCharacter(enchanterForTown);
						bool flag3 = locationOfCharacter != locationWithId;
						if (flag3)
						{
							settlement.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
						}
					}
				}
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x000A1B84 File Offset: 0x0009FD84
		private bool IsTrainerInCollege(Settlement settlement)
		{
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("house_1");
			Hero enchanterForTown = this.GetEnchanterForTown(settlement);
			bool flag = enchanterForTown != null;
			return flag && locationWithId.GetLocationCharacter(enchanterForTown) != null;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x000A1BC8 File Offset: 0x0009FDC8
		private Hero GetEnchanterForTown(Settlement settlement)
		{
			Hero hero = null;
			string heroId = "";
			bool flag = this._settlementToEnchanterMap.TryGetValue(settlement.StringId, out heroId);
			if (flag)
			{
				hero = Hero.FindFirst((Hero x) => x.StringId == heroId);
			}
			return hero;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x000A1C1B File Offset: 0x0009FE1B
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
			this.GenericEnchantmentDialogs(campaignGameStarter);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000A1C28 File Offset: 0x0009FE28
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			foreach (Settlement settlement in Settlement.All)
			{
				bool isTown = settlement.IsTown;
				if (isTown)
				{
					this.CreateEnchanter(settlement);
				}
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000A1C88 File Offset: 0x0009FE88
		private void CreateEnchanter(Settlement settlement)
		{
			string stringId = settlement.Culture.StringId;
			ValueTuple<string, List<string>> enchanterTemplateId;
			this._cultureToTemplateMap.TryGetValue(stringId, out enchanterTemplateId);
			bool flag = enchanterTemplateId.Item1 == null;
			if (!flag)
			{
				bool flag2 = this._multiUseCultures.Contains(stringId);
				if (flag2)
				{
					Hero hero = Hero.FindFirst((Hero x) => x.StringId == enchanterTemplateId.Item1);
					bool flag3 = hero != null;
					if (flag3)
					{
						this._settlementToEnchanterMap.Add(settlement.StringId, hero.StringId);
					}
				}
				else
				{
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(enchanterTemplateId.Item1);
					bool flag4 = @object != null;
					if (flag4)
					{
						Hero hero2 = HeroCreator.CreateSpecialHero(@object, settlement, null, null, 50);
						hero2.SupporterOf = settlement.OwnerClan;
						hero2.Culture = settlement.Culture;
						TextObject name = @object.GetName();
						name.SetTextVariable("FIRSTNAME", hero2.FirstName);
						hero2.SetName(name, hero2.FirstName);
						hero2.CharacterObject.HiddenInEncyclopedia = true;
						HeroHelper.SpawnHeroForTheFirstTime(hero2, settlement);
						this._settlementToEnchanterMap.Add(settlement.StringId, hero2.StringId);
					}
				}
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x000A1DD0 File Offset: 0x0009FFD0
		public bool IsEnchanter(Hero hero)
		{
			Settlement currentSettlement = Hero.MainHero.CurrentSettlement;
			bool flag = currentSettlement == null || !currentSettlement.IsTown;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this._settlementToEnchanterMap.ContainsValue(hero.StringId);
				bool flag4 = flag3;
				if (flag4)
				{
					flag2 = true;
				}
				else
				{
					bool flag5 = !this._multiUseCultures.Contains(currentSettlement.Culture.StringId);
					if (flag5)
					{
						flag2 = false;
					}
					else
					{
						this.AddCharacterToEnchanterMapIrregular(currentSettlement, hero);
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x000A1E50 File Offset: 0x000A0050
		private void AddCharacterToEnchanterMapIrregular(Settlement settlement, Hero hero)
		{
			ValueTuple<string, List<string>> valueTuple = this._cultureToTemplateMap[settlement.Culture.StringId];
			CharacterObject template = hero.Template;
			bool flag = ((template != null) ? template.StringId : null) == valueTuple.Item1;
			if (flag)
			{
				this._settlementToEnchanterMap.Add(settlement.StringId, hero.StringId);
			}
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000A1EB0 File Offset: 0x000A00B0
		private bool SettlementMatchesEnchanterCulture(string culture)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			string text;
			if (currentSettlement == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture2 = currentSettlement.Culture;
				text = ((culture2 != null) ? culture2.StringId : null);
			}
			string text2 = text;
			bool flag = text2 == null;
			return !flag && EnchanterTownBehavior.SharesVcEnchanterBranch(culture, text2);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x000A1EF4 File Offset: 0x000A00F4
		private bool HasMatchingEnchanterCompanion(Func<Hero, bool> predicate)
		{
			bool flag = Hero.MainHero.PartyBelongedTo == null;
			return !flag && Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x != Hero.MainHero && predicate(x));
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000A1F4C File Offset: 0x000A014C
		private bool HasEnchanterAccess(string culture)
		{
			bool flag = !this.SettlementMatchesEnchanterCulture(culture);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				string culture2 = culture;
				string text = culture2;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 3015521580U)
				{
					if (num <= 1759932477U)
					{
						if (num != 744444005U)
						{
							if (num != 1759932477U)
							{
								goto IL_03CA;
							}
							if (!(text == "battania"))
							{
								goto IL_03CA;
							}
							bool flag3 = Hero.MainHero.HasCareer(TORCareers.Spellsinger);
							if (flag3)
							{
								return true;
							}
							bool flag4 = Hero.MainHero.Culture.StringId == "battania" && Hero.MainHero.IsSpellCaster() && Hero.MainHero.GetKnownLoreCount() > 0;
							if (flag4)
							{
								return true;
							}
							return this.HasMatchingEnchanterCompanion((Hero x) => x.Culture.StringId == "battania" && x.IsSpellCaster());
						}
						else
						{
							if (!(text == "empire"))
							{
								goto IL_03CA;
							}
							bool flag5 = Hero.MainHero.Culture.StringId == "empire";
							if (flag5)
							{
								return true;
							}
							return this.HasMatchingEnchanterCompanion((Hero x) => x.Culture.StringId == "empire" && x.IsSpellCaster());
						}
					}
					else if (num != 2848701557U)
					{
						if (num != 3015521580U)
						{
							goto IL_03CA;
						}
						if (!(text == "aserai"))
						{
							goto IL_03CA;
						}
						bool flag6 = Hero.MainHero.Culture.StringId == "aserai";
						if (flag6)
						{
							return true;
						}
						return this.HasMatchingEnchanterCompanion((Hero x) => x.Culture.StringId == "aserai" && x.IsSpellCaster());
					}
					else if (!(text == "khuzait"))
					{
						goto IL_03CA;
					}
				}
				else if (num <= 3311783860U)
				{
					if (num != 3158024214U)
					{
						if (num != 3311783860U)
						{
							goto IL_03CA;
						}
						if (!(text == "sturgia"))
						{
							goto IL_03CA;
						}
						bool flag7 = Hero.MainHero.Culture.StringId == "sturgia";
						if (flag7)
						{
							return true;
						}
						return this.HasMatchingEnchanterCompanion((Hero x) => x.HasAttribute("Runesmith"));
					}
					else
					{
						if (!(text == "eonir"))
						{
							goto IL_03CA;
						}
						bool flag8 = Hero.MainHero.Culture.StringId == "eonir";
						if (flag8)
						{
							return true;
						}
						return this.HasMatchingEnchanterCompanion((Hero x) => x.Culture.StringId == "eonir" && x.IsSpellCaster());
					}
				}
				else if (num != 3619923809U)
				{
					if (num != 4214512470U)
					{
						goto IL_03CA;
					}
					if (!(text == "vlandia"))
					{
						goto IL_03CA;
					}
					bool flag9 = Hero.MainHero.Culture.StringId == "vlandia";
					if (flag9)
					{
						return true;
					}
					return this.HasMatchingEnchanterCompanion((Hero x) => x.Culture.StringId == "vlandia" && x.IsSpellCaster());
				}
				else if (!(text == "mousillon"))
				{
					goto IL_03CA;
				}
				bool flag10 = EnchanterTownBehavior.SharesVcEnchanterBranch(culture, Hero.MainHero.Culture.StringId);
				return flag10 || this.HasMatchingEnchanterCompanion((Hero x) => EnchanterTownBehavior.SharesVcEnchanterBranch(culture, x.Culture.StringId) && x.IsSpellCaster());
				IL_03CA:
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000A2328 File Offset: 0x000A0528
		private bool IsDirectEnchanterBlocked(string culture)
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null) == null || oneToOneConversationCharacter.HeroObject.IsSpellTrainer();
			return !flag && (oneToOneConversationCharacter.HeroObject.IsEnchanter() && oneToOneConversationCharacter.Culture.StringId == culture) && !this.HasEnchanterAccess(culture);
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000A2394 File Offset: 0x000A0594
		private void GenericEnchantmentDialogs(CampaignGameStarter campaignGameStarter)
		{
			EnchanterTownBehavior.<>c__DisplayClass26_0 CS$<>8__locals1 = new EnchanterTownBehavior.<>c__DisplayClass26_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.cultures = this._cultureToTemplateMap.Keys.ToList<string>();
			for (int j = 0; j < CS$<>8__locals1.cultures.Count; j++)
			{
				int i = j;
				ValueTuple<string, List<string>> template = this._cultureToTemplateMap[CS$<>8__locals1.cultures[i]];
				string text = "close_window";
				bool flag = this._multiUseCultures.Contains(CS$<>8__locals1.cultures[i]);
				if (flag)
				{
					string text2 = "choices";
					text = "start";
					bool flag2 = CS$<>8__locals1.cultures[i] == "vlandia";
					if (flag2)
					{
						text2 = "choices_prophetesse";
						text = "hub_prophetesse";
					}
					bool flag3 = CS$<>8__locals1.cultures[i] == "battania";
					if (flag3)
					{
						text2 = "choices_spellsinger";
						text = "hub_spellsinger";
					}
					bool flag4 = CS$<>8__locals1.cultures[i] == "eonir";
					if (flag4)
					{
						text2 = "spellsinger_envoy_main_hub";
					}
					bool flag5 = CS$<>8__locals1.cultures[i] == "sturgia";
					if (flag5)
					{
						text2 = "tor_dw_guildmaster_runesmith_hub";
					}
					bool flag6 = CS$<>8__locals1.cultures[i] == "aserai";
					if (flag6)
					{
						text2 = "choices_greenskin";
						text = "hub_greenskin";
					}
					bool flag7 = CS$<>8__locals1.cultures[i] == "khuzait" || CS$<>8__locals1.cultures[i] == "mousillon";
					if (flag7)
					{
						text2 = "vampire_choices";
						text = "hub_vampire";
					}
					campaignGameStarter.AddPlayerLine("enchanter_start_p" + CS$<>8__locals1.cultures[i], text2, "enchanter_start" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_start_p", CS$<>8__locals1.cultures[i], "I wish to learn about enchantment.", true), () => CS$<>8__locals1.<GenericEnchantmentDialogs>g__EnchanterCondition|28(CS$<>8__locals1.cultures[i]) && CS$<>8__locals1.<GenericEnchantmentDialogs>g__cultureCheck|3(CS$<>8__locals1.cultures[i]), null, 210, null, null);
					campaignGameStarter.AddDialogLine("enchanter_start_enchanter" + CS$<>8__locals1.cultures[i], "enchanter_start" + CS$<>8__locals1.cultures[i], "enchanter_hub_intro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_start_enchanter", CS$<>8__locals1.cultures[i], "Welcome, fellow practitioner of the arts.", true), () => CS$<>8__locals1.<GenericEnchantmentDialogs>g__enchanterCareer|4() && CS$<>8__locals1.<GenericEnchantmentDialogs>g__cultureCheck|3(CS$<>8__locals1.cultures[i]), null, 200, null);
					campaignGameStarter.AddDialogLine("enchanter_start" + CS$<>8__locals1.cultures[i], "enchanter_start" + CS$<>8__locals1.cultures[i], "enchanter_hub_intro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_dialog_start", CS$<>8__locals1.cultures[i], "Greetings, visitor. How may I assist you?", true), () => CS$<>8__locals1.<GenericEnchantmentDialogs>g__EnchanterCondition|28(CS$<>8__locals1.cultures[i]) && CS$<>8__locals1.<GenericEnchantmentDialogs>g__cultureCheck|3(CS$<>8__locals1.cultures[i]), null, 200, null);
				}
				else
				{
					campaignGameStarter.AddDialogLine("enchanter_start_quit" + CS$<>8__locals1.cultures[i], "start", "close_window", TORTextHelper.GetText("tor_enchanter_dialog_start_quit", CS$<>8__locals1.cultures[i], "You are not of my culture. Begone.", true), () => CS$<>8__locals1.<>4__this.IsDirectEnchanterBlocked(CS$<>8__locals1.cultures[i]), null, 200, null);
					campaignGameStarter.AddDialogLine("enchanter_start_2" + CS$<>8__locals1.cultures[i], "start", "enchanter_hub_intro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_dialog_start_2", CS$<>8__locals1.cultures[i], "Ah, a fellow practitioner! You are most welcome here.", true), () => CS$<>8__locals1.<GenericEnchantmentDialogs>g__EnchanterCondition|28(CS$<>8__locals1.cultures[i]) && CS$<>8__locals1.<GenericEnchantmentDialogs>g__cultureCheck|3(CS$<>8__locals1.cultures[i]) && CS$<>8__locals1.<GenericEnchantmentDialogs>g__enchanterCareer|4(), null, 200, null);
					campaignGameStarter.AddDialogLine("enchanter_start_1" + CS$<>8__locals1.cultures[i], "start", "enchanter_hub_intro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_dialog_start_1", CS$<>8__locals1.cultures[i], "Welcome. You have proven yourself worthy of my attention.", true), () => CS$<>8__locals1.<GenericEnchantmentDialogs>g__EnchanterCondition|28(CS$<>8__locals1.cultures[i]) && CS$<>8__locals1.<GenericEnchantmentDialogs>g__cultureCheck|3(CS$<>8__locals1.cultures[i]), null, 200, null);
				}
				campaignGameStarter.AddDialogLine("enchanter_hub_intro" + CS$<>8__locals1.cultures[i], "enchanter_hub_intro" + CS$<>8__locals1.cultures[i], "enchantment_hub" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_hub_intro", CS$<>8__locals1.cultures[i], "So, what brings you here?", true), null, null, 200, null);
				campaignGameStarter.AddDialogLine("enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], "enchantment_hub" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_hub_reintro", CS$<>8__locals1.cultures[i], "Is there anything else?", true), null, null, 200, null);
				string text3 = "enchanter_hub_info_p" + CS$<>8__locals1.cultures[i];
				string text4 = "enchantment_hub" + CS$<>8__locals1.cultures[i];
				string text5 = "enchanter_info_hub_intro" + CS$<>8__locals1.cultures[i];
				string text6 = TORTextHelper.GetText("tor_enchanter_hub_info_p", CS$<>8__locals1.cultures[i], "Can you teach me about enchantment?", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate;
				if ((onConditionDelegate = CS$<>8__locals1.<>9__6) == null)
				{
					onConditionDelegate = (CS$<>8__locals1.<>9__6 = () => !CS$<>8__locals1.<>4__this._learnedEnchantment);
				}
				campaignGameStarter.AddPlayerLine(text3, text4, text5, text6, onConditionDelegate, null, 200, null, null);
				string text7 = "enchanter_hub_blueprints_p" + CS$<>8__locals1.cultures[i];
				string text8 = "enchantment_hub" + CS$<>8__locals1.cultures[i];
				string text9 = "enchanter_blueprints" + CS$<>8__locals1.cultures[i];
				string text10 = TORTextHelper.GetText("tor_enchanter_hub_blueprints_p", CS$<>8__locals1.cultures[i], "I would like to learn new enchantments.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate2;
				if ((onConditionDelegate2 = CS$<>8__locals1.<>9__7) == null)
				{
					onConditionDelegate2 = (CS$<>8__locals1.<>9__7 = () => CS$<>8__locals1.<>4__this._spokeToEnchanter);
				}
				campaignGameStarter.AddPlayerLine(text7, text8, text9, text10, onConditionDelegate2, null, 200, null, null);
				string text11 = "enchanter_hub_donate_items_p" + CS$<>8__locals1.cultures[i];
				string text12 = "enchantment_hub" + CS$<>8__locals1.cultures[i];
				string text13 = "enchanter_donate_items_1" + CS$<>8__locals1.cultures[i];
				string text14 = TORTextHelper.GetText("tor_enchanter_hub_donate_items_p", CS$<>8__locals1.cultures[i], "I have magical items I no longer need.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate3;
				if ((onConditionDelegate3 = CS$<>8__locals1.<>9__8) == null)
				{
					onConditionDelegate3 = (CS$<>8__locals1.<>9__8 = () => CS$<>8__locals1.<>4__this._spokeToEnchanter);
				}
				campaignGameStarter.AddPlayerLine(text11, text12, text13, text14, onConditionDelegate3, null, 200, null, null);
				string text15 = "enchanter_hub_open_enchanter_p" + CS$<>8__locals1.cultures[i];
				string text16 = "enchantment_hub" + CS$<>8__locals1.cultures[i];
				string text17 = "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i];
				string text18 = TORTextHelper.GetText("tor_enchanter_hub_open_enchanter_p", CS$<>8__locals1.cultures[i], "May I use your enchanting facilities?", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate4;
				if ((onConditionDelegate4 = CS$<>8__locals1.<>9__9) == null)
				{
					onConditionDelegate4 = (CS$<>8__locals1.<>9__9 = () => CS$<>8__locals1.<>4__this._spokeToEnchanter);
				}
				campaignGameStarter.AddPlayerLine(text15, text16, text17, text18, onConditionDelegate4, delegate
				{
					EnchantingScreen.Open();
				}, 200, null, null);
				campaignGameStarter.AddPlayerLine("enchanter_hub_return_p" + CS$<>8__locals1.cultures[i], "enchantment_hub" + CS$<>8__locals1.cultures[i], text, TORTextHelper.GetText("tor_enchanter_hub_return_p", CS$<>8__locals1.cultures[i], "I must go. Farewell.", true), null, null, 200, null, null);
				campaignGameStarter.AddDialogLine("enchanter_blueprints" + CS$<>8__locals1.cultures[i], "enchanter_blueprints" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_blueprints", CS$<>8__locals1.cultures[i], "Let me show you what I have available.", true), () => base.<GenericEnchantmentDialogs>g__HasAnyViableEnchanterCharacter|13(), delegate
				{
					EnchanterTownBehavior.<GenericEnchantmentDialogs>g__OpenEnchantmentShop|26_29(template.Item2, CS$<>8__locals1.cultures[i]);
				}, 200, null);
				campaignGameStarter.AddDialogLine("enchanter_blueprints_decline" + CS$<>8__locals1.cultures[i], "enchanter_blueprints" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_blueprints_decline", CS$<>8__locals1.cultures[i], "I'm afraid you have no one capable of learning these arts.", true), null, null, 200, null);
				campaignGameStarter.AddDialogLine("enchanter_donate_items_1" + CS$<>8__locals1.cultures[i], "enchanter_donate_items_1" + CS$<>8__locals1.cultures[i], "enchanter_gift_items_hub" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_donate_items_1", CS$<>8__locals1.cultures[i], "I am interested in magical items from your travels. What do you have?", true), new ConversationSentence.OnConditionDelegate(EnchanterTownBehavior.<GenericEnchantmentDialogs>g__ConditionForDonation|26_26), null, 200, null);
				campaignGameStarter.AddDialogLine("enchanter_donate_items_1_negative" + CS$<>8__locals1.cultures[i], "enchanter_donate_items_1" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_donate_items_1_negative", CS$<>8__locals1.cultures[i], "You have nothing of interest to me at this time.", true), null, null, 200, null);
				campaignGameStarter.AddPlayerLine("enchanter_donate_items_hub_p" + CS$<>8__locals1.cultures[i], "enchanter_gift_items_hub" + CS$<>8__locals1.cultures[i], "enchanter_donate_items_2" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_donate_items_hub_p", CS$<>8__locals1.cultures[i], "Let me provide you these items…", true), null, delegate
				{
					EnchanterTownBehavior.<GenericEnchantmentDialogs>g__DonationMode|26_27(true);
				}, 200, null, null);
				campaignGameStarter.AddPlayerLine("enchanter_gift_items_hub_return_p" + CS$<>8__locals1.cultures[i], "enchanter_gift_items_hub" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_gift_items_hub_return_p", CS$<>8__locals1.cultures[i], "I need to think about this.", true), null, null, 200, null, null);
				campaignGameStarter.AddDialogLine("enchanter_donate_items_2" + CS$<>8__locals1.cultures[i], "enchanter_donate_items_2" + CS$<>8__locals1.cultures[i], "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i], TORTextHelper.GetText("tor_enchanter_donate_items_2", CS$<>8__locals1.cultures[i], "Which items do you wish to donate?", true), null, null, 200, null);
				string text19 = "enchanter_info_hub_intro_enchanter_first_visit" + CS$<>8__locals1.cultures[i];
				string text20 = "enchanter_info_hub_intro" + CS$<>8__locals1.cultures[i];
				string text21 = "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i];
				string text22 = TORTextHelper.GetText("tor_enchanter_info_hub_intro_enchanter_first_visit", CS$<>8__locals1.cultures[i], "Of course! Take this, it will help you get started.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate5 = new ConversationSentence.OnConditionDelegate(CS$<>8__locals1.<GenericEnchantmentDialogs>g__fullfillsFreeBeeCondition|5);
				ConversationSentence.OnConsequenceDelegate onConsequenceDelegate;
				if ((onConsequenceDelegate = CS$<>8__locals1.<>9__15) == null)
				{
					onConsequenceDelegate = (CS$<>8__locals1.<>9__15 = delegate
					{
						CS$<>8__locals1.<>4__this._learnedEnchantment = true;
						base.<GenericEnchantmentDialogs>g__spokeFirstTime|21();
						EnchanterTownBehavior.<GenericEnchantmentDialogs>g__AddBeginnerBlueprintsForEnchantment|26_25();
					});
				}
				campaignGameStarter.AddDialogLine(text19, text20, text21, text22, onConditionDelegate5, onConsequenceDelegate, 200, null);
				string text23 = "enchanter_info_hub_intro_first_visit" + CS$<>8__locals1.cultures[i];
				string text24 = "enchanter_info_hub_intro" + CS$<>8__locals1.cultures[i];
				string text25 = "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i];
				string text26 = TORTextHelper.GetText("tor_enchanter_info_hub_intro_first_visit", CS$<>8__locals1.cultures[i], "Of course! Here, study this manual.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate6;
				if ((onConditionDelegate6 = CS$<>8__locals1.<>9__16) == null)
				{
					onConditionDelegate6 = (CS$<>8__locals1.<>9__16 = () => !CS$<>8__locals1.<>4__this._spokeToEnchanter);
				}
				ConversationSentence.OnConsequenceDelegate onConsequenceDelegate2;
				if ((onConsequenceDelegate2 = CS$<>8__locals1.<>9__17) == null)
				{
					onConsequenceDelegate2 = (CS$<>8__locals1.<>9__17 = delegate
					{
						base.<GenericEnchantmentDialogs>g__spokeFirstTime|21();
					});
				}
				campaignGameStarter.AddDialogLine(text23, text24, text25, text26, onConditionDelegate6, onConsequenceDelegate2, 200, null);
				string text27 = "enchanter_info_hub_intro_visit" + CS$<>8__locals1.cultures[i];
				string text28 = "enchanter_info_hub_intro" + CS$<>8__locals1.cultures[i];
				string text29 = "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i];
				string text30 = TORTextHelper.GetText("tor_enchanter_info_hub_intro_first_visit", CS$<>8__locals1.cultures[i], "Of course! Here, study this manual.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate7 = () => !EnchanterTownBehavior.<GenericEnchantmentDialogs>g__HasManual|26_23();
				ConversationSentence.OnConsequenceDelegate onConsequenceDelegate3;
				if ((onConsequenceDelegate3 = CS$<>8__locals1.<>9__19) == null)
				{
					onConsequenceDelegate3 = (CS$<>8__locals1.<>9__19 = delegate
					{
						base.<GenericEnchantmentDialogs>g__spokeFirstTime|21();
					});
				}
				campaignGameStarter.AddDialogLine(text27, text28, text29, text30, onConditionDelegate7, onConsequenceDelegate3, 200, null);
				string text31 = "enchanter_info_hub_intro_read_book" + CS$<>8__locals1.cultures[i];
				string text32 = "enchanter_info_hub_intro" + CS$<>8__locals1.cultures[i];
				string text33 = "enchanter_hub_reintro" + CS$<>8__locals1.cultures[i];
				string text34 = TORTextHelper.GetText("tor_enchanter_info_hub_intro_read_book", CS$<>8__locals1.cultures[i], "Just read the manual I gave you.", true);
				ConversationSentence.OnConditionDelegate onConditionDelegate8 = null;
				ConversationSentence.OnConsequenceDelegate onConsequenceDelegate4;
				if ((onConsequenceDelegate4 = CS$<>8__locals1.<>9__20) == null)
				{
					onConsequenceDelegate4 = (CS$<>8__locals1.<>9__20 = delegate
					{
						base.<GenericEnchantmentDialogs>g__spokeFirstTime|21();
					});
				}
				campaignGameStarter.AddDialogLine(text31, text32, text33, text34, onConditionDelegate8, onConsequenceDelegate4, 200, null);
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000A3595 File Offset: 0x000A1795
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_spokeToEnchanter", ref this._spokeToEnchanter);
			dataStore.SyncData<bool>("_learnedEnchantment", ref this._learnedEnchantment);
			dataStore.SyncData<Dictionary<string, string>>("_settlementToEnchanterMap", ref this._settlementToEnchanterMap);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000A3818 File Offset: 0x000A1A18
		[CompilerGenerated]
		internal static void <GenericEnchantmentDialogs>g__AddManual|26_22()
		{
			string text = EnchanterTownBehavior.<GenericEnchantmentDialogs>g__GetManual|26_24();
			bool flag = text == "";
			if (!flag)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
				Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(@object, 1);
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000A3868 File Offset: 0x000A1A68
		[CompilerGenerated]
		internal static bool <GenericEnchantmentDialogs>g__HasManual|26_23()
		{
			string itemId = "";
			itemId = EnchanterTownBehavior.<GenericEnchantmentDialogs>g__GetManual|26_24();
			bool flag = itemId == "";
			return !flag && Hero.MainHero.PartyBelongedTo.ItemRoster.Any((ItemRosterElement x) => x.EquipmentElement.Item.StringId == itemId);
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x000A38D0 File Offset: 0x000A1AD0
		[CompilerGenerated]
		internal static string <GenericEnchantmentDialogs>g__GetManual|26_24()
		{
			string stringId = Hero.MainHero.Culture.StringId;
			string text = stringId;
			string text2;
			if (!(text == "empire"))
			{
				if (!(text == "sturgia"))
				{
					TORCommon.Log("ENCHANTMENT: could not find manual item for" + Hero.MainHero.Culture.StringId, LogLevel.Warn);
					text2 = "";
				}
				else
				{
					text2 = "tor_book_learn_runecraft";
				}
			}
			else
			{
				text2 = "tor_book_learn_enchanting";
			}
			return text2;
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x000A394C File Offset: 0x000A1B4C
		[CompilerGenerated]
		internal static void <GenericEnchantmentDialogs>g__AddBeginnerBlueprintsForEnchantment|26_25()
		{
			CareerObject career = Hero.MainHero.GetCareer();
			bool flag = Hero.MainHero.IsSpellCaster() && career == TORCareers.ImperialMagister;
			if (flag)
			{
				bool flag2 = Hero.MainHero.HasKnownLore("LoreOfDeath");
				if (flag2)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_shyish_whisper", true);
				}
				bool flag3 = Hero.MainHero.HasKnownLore("LoreOfMetal");
				if (flag3)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_chamon_whisper", true);
				}
				bool flag4 = Hero.MainHero.HasKnownLore("LoreOfLight");
				if (flag4)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_hysh_whisper", true);
				}
				bool flag5 = Hero.MainHero.HasKnownLore("LoreOfHeavens");
				if (flag5)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_azyr_whisper", true);
				}
				bool flag6 = Hero.MainHero.HasKnownLore("LoreOfBeasts");
				if (flag6)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_ghur_whisper", true);
				}
				bool flag7 = Hero.MainHero.HasKnownLore("LoreOfLife");
				if (flag7)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_ghyran_whisper", true);
				}
				bool flag8 = Hero.MainHero.HasKnownLore("LoreOfFire");
				if (flag8)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_aqshy_whisper", true);
				}
			}
			bool flag9 = Hero.MainHero.IsSpellCaster() && Hero.MainHero.HasCareer(TORCareers.GrailDamsel);
			if (flag9)
			{
				bool flag10 = Hero.MainHero.HasKnownLore("LoreOfLife");
				if (flag10)
				{
					Hero.MainHero.AddEnchantmentBlueprint("emp_enchant_ghyran_whisper", true);
				}
			}
			bool flag11 = Hero.MainHero.HasCareer(TORCareers.Runelord);
			if (flag11)
			{
				Hero.MainHero.AddEnchantmentBlueprint("dw_rune_stone", true);
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x000A3AFC File Offset: 0x000A1CFC
		[CompilerGenerated]
		internal static bool <GenericEnchantmentDialogs>g__ConditionForDonation|26_26()
		{
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.Party.ItemRoster;
			foreach (ItemRosterElement itemRosterElement in itemRoster)
			{
				ItemObject item = itemRosterElement.EquipmentElement.Item;
				bool isCraftedByPlayer = item.IsCraftedByPlayer;
				if (!isCraftedByPlayer)
				{
					bool flag = item.HasAnyTrait();
					if (flag)
					{
						bool flag2 = item.IsArmor() || item.IsWeapon() || item.IsShield();
						if (flag2)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000A3BB0 File Offset: 0x000A1DB0
		[CompilerGenerated]
		internal static void <GenericEnchantmentDialogs>g__DonationMode|26_27(bool customResourceExchange)
		{
			EnchanterTownBehavior.<>c__DisplayClass26_3 CS$<>8__locals1 = new EnchanterTownBehavior.<>c__DisplayClass26_3();
			CS$<>8__locals1.customResourceExchange = customResourceExchange;
			MBList<ItemRosterElement> mblist = Hero.MainHero.PartyBelongedTo.Party.ItemRoster.ToMBList<ItemRosterElement>();
			bool customResourceExchange2 = CS$<>8__locals1.customResourceExchange;
			if (customResourceExchange2)
			{
				mblist = mblist.FindAll((ItemRosterElement x) => !x.EquipmentElement.Item.IsCraftedByPlayer).ToMBList<ItemRosterElement>();
			}
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (ItemRosterElement itemRosterElement in mblist)
			{
				EquipmentElement equipmentElement = itemRosterElement.EquipmentElement;
				ItemObject item = equipmentElement.Item;
				bool flag = item.HasAnyTrait() && (item.IsWeapon() || item.IsArmor() || item.IsShield());
				if (flag)
				{
					list.Add(new InquiryElement(equipmentElement, item.Name.ToString(), new ItemImageIdentifier(item, "")));
				}
			}
			GameTexts.SetVariable("CUSTOMRESOURCE_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			TextObject textObject = GameTexts.FindText("tor_enchant_prompt_disintegrate", "title");
			TextObject textObject2 = GameTexts.FindText("tor_enchant_prompt_disintegrate", "text");
			bool customResourceExchange3 = CS$<>8__locals1.customResourceExchange;
			if (customResourceExchange3)
			{
				textObject = GameTexts.FindText("tor_enchant_prompt_donate_items", "title");
				textObject2 = GameTexts.FindText("tor_enchant_prompt_donate_items", "text");
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject.ToString(), textObject2.ToString(), list, true, 1, 15, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(CS$<>8__locals1.<GenericEnchantmentDialogs>g__Disenchant|35), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x000A3D94 File Offset: 0x000A1F94
		[CompilerGenerated]
		internal static void <GenericEnchantmentDialogs>g__OpenEnchantmentShop|26_29(List<string> prefixList, string culture)
		{
			EnchantmentHelper.OpenEnchantmentRecipeShop(prefixList, culture, false);
		}

		// Token: 0x04000A39 RID: 2617
		private bool _learnedEnchantment;

		// Token: 0x04000A3A RID: 2618
		private bool _spokeToEnchanter;

		// Token: 0x04000A3B RID: 2619
		private Dictionary<string, string> _settlementToEnchanterMap = new Dictionary<string, string>();

		// Token: 0x04000A3C RID: 2620
		[TupleElementNames(new string[] { "enchanterTemplate", "enchantmentSuffixes" })]
		private readonly Dictionary<string, ValueTuple<string, List<string>>> _cultureToTemplateMap = new Dictionary<string, ValueTuple<string, List<string>>>
		{
			{
				"empire",
				new ValueTuple<string, List<string>>("tor_enchanter_empire_0", new List<string> { "emp_enchant" })
			},
			{
				"khuzait",
				new ValueTuple<string, List<string>>("tor_spelltrainer_vc_0", new List<string> { "vc_enchant" })
			},
			{
				"vlandia",
				new ValueTuple<string, List<string>>("tor_spelltrainer_bretonnia_0", new List<string> { "emp_enchant", "bret_blessing" })
			},
			{
				"mousillon",
				new ValueTuple<string, List<string>>("tor_spelltrainer_vc_0", new List<string> { "vc_enchant" })
			},
			{
				"battania",
				new ValueTuple<string, List<string>>("tor_spelltrainer_woodelves_0", new List<string> { "we_enchant", "asrai_enchant" })
			},
			{
				"eonir",
				new ValueTuple<string, List<string>>("tor_eonir_spellsinger_envoy_0", new List<string> { "we_enchant", "eo_enchant" })
			},
			{
				"sturgia",
				new ValueTuple<string, List<string>>("tor_dawi_runelord_trainer_0", new List<string> { "dw_rune" })
			},
			{
				"aserai",
				new ValueTuple<string, List<string>>("tor_spelltrainer_greenskins_0", new List<string> { "gs_enchant" })
			}
		};

		// Token: 0x04000A3D RID: 2621
		private List<string> _multiUseCultures = new List<string> { "aserai", "vlandia", "khuzait", "mousillon", "battania", "eonir", "sturgia" };

		// Token: 0x04000A3E RID: 2622
		private List<string> _careerEligableForFreebee = new List<string>(7) { "GrailDamsel", "ImperialMagister", "Spellsinger", "Greylord", "Necromancer", "Runelord", "OrcShaman" };
	}
}
