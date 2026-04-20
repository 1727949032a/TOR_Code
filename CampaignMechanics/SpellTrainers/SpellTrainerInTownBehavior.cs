using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Quests;

namespace TOR_Core.CampaignMechanics.SpellTrainers
{
	// Token: 0x02000219 RID: 537
	public class SpellTrainerInTownBehavior : CampaignBehaviorBase
	{
		// Token: 0x060011F4 RID: 4596 RVA: 0x000A3DA0 File Offset: 0x000A1FA0
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x000A3E0E File Offset: 0x000A200E
		private void OnBeforeMissionStart()
		{
			this.SpawnTrainerIfNeeded();
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x000A3E17 File Offset: 0x000A2017
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.SpawnTrainerIfNeeded();
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x000A3E20 File Offset: 0x000A2020
		private void SpawnTrainerIfNeeded()
		{
			bool flag = Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && !this.IsTrainerInCollege(Settlement.CurrentSettlement);
			if (flag)
			{
				this.SpawnTrainerInCollege(Settlement.CurrentSettlement, true);
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x000A3E68 File Offset: 0x000A2068
		private bool IsTrainerInCollege(Settlement settlement)
		{
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("house_1");
			Hero trainerForTown = this.GetTrainerForTown(settlement);
			bool flag = trainerForTown != null;
			return flag && locationWithId.GetLocationCharacter(trainerForTown) != null;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000A3EAC File Offset: 0x000A20AC
		public Hero GetTrainerForTown(Settlement settlement)
		{
			Hero hero = null;
			string heroId = "";
			bool flag = this._settlementToTrainerMap.TryGetValue(settlement.StringId, out heroId);
			if (flag)
			{
				hero = Hero.FindFirst((Hero x) => x.StringId == heroId);
			}
			return hero;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000A3F04 File Offset: 0x000A2104
		private void SpawnTrainerInCollege(Settlement settlement, bool forceSpawn)
		{
			Hero trainerForTown = this.GetTrainerForTown(settlement);
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("house_1");
			bool flag = trainerForTown != null && locationWithId != null;
			if (flag)
			{
				bool flag2 = trainerForTown.HasAttribute("SpellsingerEnvoy");
				if (!flag2)
				{
					if (forceSpawn)
					{
						LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(trainerForTown.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(FaceGen.GetBaseMonsterFromRace(trainerForTown.CharacterObject.Race)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, LocationCharacter.CharacterRelations.Neutral, null, true, false, null, false, false, true, null, false);
						locationWithId.AddCharacter(locationCharacter);
					}
					else
					{
						LocationCharacter locationCharacterOfHero = settlement.LocationComplex.GetLocationCharacterOfHero(trainerForTown);
						Location locationOfCharacter = settlement.LocationComplex.GetLocationOfCharacter(trainerForTown);
						bool flag3 = locationOfCharacter != locationWithId;
						if (flag3)
						{
							settlement.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
						}
					}
				}
			}
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000A4004 File Offset: 0x000A2204
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			foreach (Settlement settlement in Settlement.All)
			{
				bool isTown = settlement.IsTown;
				if (isTown)
				{
					this.CreateTrainer(settlement);
				}
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000A4068 File Offset: 0x000A2268
		private void CreateTrainer(Settlement settlement)
		{
			CharacterObject template = null;
			bool flag = settlement.Culture.StringId == "vlandia" && settlement.StringId == "town_BA1";
			if (flag)
			{
				template = MBObjectManager.Instance.GetObject<CharacterObject>(this._prophetessTrainerId);
			}
			bool flag2 = settlement.Culture.StringId == "khuzait" || settlement.Culture.StringId == "mousillon";
			if (flag2)
			{
				template = MBObjectManager.Instance.GetObject<CharacterObject>(this._vampireTrainerId);
			}
			bool flag3 = settlement.Culture.StringId == "empire";
			if (flag3)
			{
				template = MBObjectManager.Instance.GetObject<CharacterObject>(this._empireTrainerId);
			}
			bool flag4 = settlement.Culture.StringId == "battania";
			if (flag4)
			{
				template = MBObjectManager.Instance.GetObject<CharacterObject>(this._woodelfTrainerId);
			}
			bool flag5 = settlement.Culture.StringId == "aserai";
			if (flag5)
			{
				template = MBObjectManager.Instance.GetObject<CharacterObject>(this._greenskinTrainerId);
			}
			bool flag6 = template != null;
			if (flag6)
			{
				bool flag7 = settlement.HeroesWithoutParty.Any((Hero x) => x.Template == template);
				Hero hero;
				if (flag7)
				{
					hero = settlement.HeroesWithoutParty.First((Hero x) => x.Template == template);
				}
				else
				{
					hero = HeroCreator.CreateSpecialHero(template, settlement, null, null, 50);
				}
				hero.SupporterOf = settlement.OwnerClan;
				hero.Culture = settlement.Culture;
				TextObject name = template.GetName();
				name.SetTextVariable("FIRSTNAME", hero.FirstName);
				hero.SetName(name, hero.FirstName);
				HeroHelper.SpawnHeroForTheFirstTime(hero, settlement);
				this._settlementToTrainerMap.Add(settlement.StringId, hero.StringId);
				hero.CharacterObject.HiddenInEncyclopedia = true;
				bool flag8 = hero.Culture.StringId == "vlandia";
				if (flag8)
				{
					hero.SetName(template.Name, template.Name);
				}
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000A42BF File Offset: 0x000A24BF
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
			this.AddDialogs(obj);
			this.ForceLevelsForAllHeroes();
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000A42D4 File Offset: 0x000A24D4
		private void ForceLevelsForAllHeroes()
		{
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				bool flag = hero.IsSpellCaster() && hero != Hero.MainHero && hero.Occupation == Occupation.Lord;
				if (flag)
				{
					HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
					bool flag2 = extendedInfo == null || extendedInfo.SpellCastingLevel == SpellCastingLevel.Master;
					if (!flag2)
					{
						hero.SetSpellCastingLevel(SpellCastingLevel.Master);
					}
				}
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000A436C File Offset: 0x000A256C
		private void OpenScrollShop()
		{
			ItemRoster roster = new ItemRoster();
			MBObjectManager.Instance.GetObjectTypeList<ItemObject>().Where(delegate(ItemObject item)
			{
				bool flag;
				if (item.IsInventoryUsable())
				{
					flag = item.GetTraits().Any((ItemTrait trait) => trait.OnInventoryUseScript.InventoryScriptName.Contains("SkillBookScript"));
				}
				else
				{
					flag = false;
				}
				return flag;
			}).ToList<ItemObject>()
				.ForEach(delegate(ItemObject item)
				{
					roster.Add(new ItemRosterElement(item, MBRandom.RandomInt(1, 5), null));
				});
			InventoryScreenHelper.OpenScreenAsTrade(roster, Settlement.CurrentSettlement.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000A43E8 File Offset: 0x000A25E8
		public bool IsSpellTrainer(Hero hero)
		{
			return this._settlementToTrainerMap.ContainsValue(hero.StringId);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x000A440C File Offset: 0x000A260C
		private void ProphetesseDialogs(CampaignGameStarter obj)
		{
			obj.AddDialogLine("trainer_prophetesse_start", "start", "choices_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_start", "Welcome, child of Bretonnia. The Lady has guided you to my presence. Speak, and let your intentions unfold.", false), new ConversationSentence.OnConditionDelegate(this.<ProphetesseDialogs>g__isMorgianaLeFay|22_2), null, 200, null);
			obj.AddDialogLine("trainer_prophetesse_start", "hub_prophetesse", "choices_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_choices", "Is there more you seek? Speak your desires.", false), new ConversationSentence.OnConditionDelegate(this.<ProphetesseDialogs>g__isMorgianaLeFay|22_2), null, 200, null);
			obj.AddPlayerLine("trainer_prophetesse_learnspells", "choices_prophetesse", "openbook_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_open_book", "Revered Fay Enchantress, share with me some of your magic teachings.", false), () => MobileParty.MainParty.HasSpellCasterMember() && this.damselCondition(), null, 200, null, null);
			obj.AddPlayerLine("trainer_prophetesse_scrollShop", "choices_prophetesse", "hub_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_scrolls", "Gracious Enchantress, I ask you for the tomes and scrolls that hold the keys to the Lady's wisdom.", false), null, new ConversationSentence.OnConsequenceDelegate(this.OpenScrollShop), 200, null, null);
			obj.AddPlayerLine("trainer_prophetesse_scrollShop", "choices_prophetesse", "hub_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_damselsecond_lore", "My Fay Enchantress, I feel that {DAMSELNAME} has reached  a new level of magical potential, is there anything you can teach her?", false), () => MobileParty.MainParty.HasSpellCasterMember() && this.damselCondition() && this.damselSecondLoreCondition(), new ConversationSentence.OnConsequenceDelegate(this.damselSecondLoreConsequence), 200, null, null);
			obj.AddPlayerLine("trainer_prophetesse_playergoodbye", "choices_prophetesse", "saygoodbye", TORTextHelper.GetText("tor_spelltrainer_prophetesse_player_goodbye", "Until we meet again, my Fay Enchantress.", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_prophetesse_goodbye", "saygoodbye", "close_window", TORTextHelper.GetText("tor_spelltrainer_prophetesse_goodbye", "Go forth, and may the Lady's grace illuminate your path.", false), new ConversationSentence.OnConditionDelegate(this.<ProphetesseDialogs>g__isMorgianaLeFay|22_2), null, 200, null);
			obj.AddDialogLine("trainer_prophetesse_afterlearnspells", "openbook_prophetesse", "hub_prophetesse", TORTextHelper.GetText("tor_spelltrainer_prophetesse_close_book", "You have grasped this weave with prowess. Carry this knowledge, and may it serve you well, as a beacon of the Lady's blessings.", false), null, new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x000A45E8 File Offset: 0x000A27E8
		private void SpellsingerDialogs(CampaignGameStarter obj)
		{
			SpellTrainerInTownBehavior.<>c__DisplayClass23_0 CS$<>8__locals1 = new SpellTrainerInTownBehavior.<>c__DisplayClass23_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.SpellweaverLores = (from x in LoreObject.GetAll()
				where x.ID == "HighMagic" || x.ID == "DarkMagic"
				select x).ToList<LoreObject>();
			obj.AddDialogLine("trainer_spellsinger_start", "start", "choices_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_start", "I welcome you, child of Athel Loren.", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddDialogLine("trainer_spellsinger_start", "hub_spellsinger", "choices_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_reintro", "Is there more you seek? Speak your desires.", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic", "choices_spellsinger", "trainer_spellsinger_learnmagic_answer", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learnmagic", "Greetings wise Spellsinger. I am seeking the capabilities of performing magic.", false), () => Hero.MainHero.HasCareer(TORCareers.Warden) && !Hero.MainHero.IsSpellCaster(), null, 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic_second_lore", "choices_spellsinger", "trainer_spellsinger_learnmagic_answer_secondlore", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_second_lore", "I want to enhance my magic capabilities.", false), () => Hero.MainHero.HasCareer(TORCareers.Warden) && Hero.MainHero.HasUnlockedCareerChoiceTier(3) && Hero.MainHero.GetSkillValue(TORSkills.Spellcraft) > 200, null, 200, null, null);
			obj.AddDialogLine("trainer_spellsinger_learnmagic_answer_secondlore", "trainer_spellsinger_learnmagic_answer_secondlore", "trainer_spellsinger_learnmagic_secondlore__answer_player", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_second_lore_answer", "You truly choose the path of Ariel. But the forest demands another tribute. Pay it and I will teach you more", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic_answer_player_secondlore_agree", "trainer_spellsinger_learnmagic_secondlore__answer_player", "hub_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_agree", "Yes I am.", false), null, new ConversationSentence.OnConsequenceDelegate(SpellTrainerInTownBehavior.<SpellsingerDialogs>g__learnMagicWardenSecondLore|23_10), 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic_answer_player_secondlore_decline", "trainer_spellsinger_learnmagic_secondlore__answer_player", "hub_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_decline", "I have to think about this.", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_spellsinger_learnmagic_answer", "trainer_spellsinger_learnmagic_answer", "trainer_spellsinger_learnmagic_answer_player", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_answer", "Hm. You are not a spellsinger, yet I see your potential. If you are willing to show me how much you are bound to the forest. I am willing to teach you the first steps of the path of Ariel", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic_answer_player_agree", "trainer_spellsinger_learnmagic_answer_player", "hub_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_agree", "Yes I am.", false), null, new ConversationSentence.OnConsequenceDelegate(SpellTrainerInTownBehavior.<SpellsingerDialogs>g__learnMagicWarden|23_9), 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_learnmagic_answer_player_decline", "trainer_spellsinger_learnmagic_answer_player", "hub_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learn_magic_warden_decline", "I have to think about this.", false), null, null, 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_learnspells", "choices_spellsinger", "openbook_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_open_book", "I seek further knowledge of Athel Loren's Magic.", false), () => MobileParty.MainParty.HasSpellCasterMember() && CS$<>8__locals1.<>4__this.spellsingerCondition(), null, 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_spellweaver", "choices_spellsinger", "spellweaver_choice_dialog", TORTextHelper.GetText("tor_spelltrainer_spellweaver", "I want to become a spellweaver.", false), () => Hero.MainHero.HasCareer(TORCareers.Spellsinger) && CS$<>8__locals1.<>4__this.spellsingerCondition() && SpellTrainerInTownBehavior.<SpellsingerDialogs>g__SpellweaverCondition|23_13(), null, 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_spellweaver", "choices_spellsinger", "spellweaver_companion_choice_dialog", TORTextHelper.GetText("tor_spelltrainer_spellweaver_companion", "My companion is ready to become a spellweaver.", false), delegate
			{
				if (Hero.MainHero.HasCareer(TORCareers.Spellsinger) && MobileParty.MainParty.HasSpellCasterMember() && CS$<>8__locals1.<>4__this.spellsingerCondition() && (Hero.MainHero.HasKnownLore("HighMagic") || Hero.MainHero.HasKnownLore("DarkMagic")))
				{
					if (MobileParty.MainParty.GetMemberHeroes().AnyQ((Hero x) => x.IsSpellCaster() && x.CharacterObject.IsElf() && x != Hero.MainHero && !x.HasKnownLore("DarkMagic") && !x.HasKnownLore("HighMagic")))
					{
						return Hero.MainHero.HasUnlockedCareerChoiceTier(3);
					}
				}
				return false;
			}, null, 200, null, null);
			obj.AddPlayerLine("trainer_spellsinger_learnlore", "choices_spellsinger", "choices_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_learnlore", "Teach me one of Ariel's many pathways.", false), () => MobileParty.MainParty.HasSpellCasterMember() && CS$<>8__locals1.<>4__this.spellsingerCondition() && SpellTrainerInTownBehavior.<SpellsingerDialogs>g__SpellsingerAdditonalLoreCondition|23_11(), new ConversationSentence.OnConsequenceDelegate(CS$<>8__locals1.<SpellsingerDialogs>g__AdditionalLoresPrompt|12), 200, null, null);
			obj.AddDialogLine("trainer_spellsinger_weaver", "spellweaver_choice_dialog", "spellweaver_choice_player", TORTextHelper.GetText("tor_spelltrainer_spellsinger_weaver_choice", "A spellsinger can pick either the pathway of the Darkweaver or the one of the Highweaver. Choose wisely.", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("spellweaver_choice_player", "spellweaver_choice_player", "choices_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellweaver_choice", "Let me choose.", false), () => MobileParty.MainParty.HasSpellCasterMember() && CS$<>8__locals1.<>4__this.spellsingerCondition(), new ConversationSentence.OnConsequenceDelegate(CS$<>8__locals1.<SpellsingerDialogs>g__spellweaverPrompt|18), 200, null, null);
			obj.AddDialogLine("spellweaver_companion_choice_dialog", "spellweaver_companion_choice_dialog", "spellweaver_choice_lores_companion", TORTextHelper.GetText("tor_spelltrainer_spellsinger_companion_choice", "A Highweaver, or Darkweaver... a tough choice", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("spellweaver_choice_lores_companion", "spellweaver_choice_lores_companion", "choices_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_companion_choose", "Let me choose.", false), () => MobileParty.MainParty.HasSpellCasterMember() && CS$<>8__locals1.<>4__this.spellsingerCondition(), new ConversationSentence.OnConsequenceDelegate(CS$<>8__locals1.<SpellsingerDialogs>g__spellweaverCompanionPrompt|14), 200, null, null);
			obj.AddDialogLine("trainer_spellsinger_weaver", "spellweaver_choice_dialog", "close_window", TORTextHelper.GetText("tor_spelltrainer_spellsinger_goodbye", "May She guide you on all your paths through her garden.", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddPlayerLine("trainer_spellsinger_playergoodbye", "choices_spellsinger", "saygoodbye", TORTextHelper.GetText("tor_spelltrainer_spellsinger_player_goodbye", "Ariel be with you.", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_spellsinger_goodbye", "saygoodbye", "close_window", TORTextHelper.GetText("tor_spelltrainer_spellsinger_goodbye", "May She guide you on all your paths through her garden.", false), new ConversationSentence.OnConditionDelegate(this.isSpellsingerTrainer), null, 200, null);
			obj.AddDialogLine("trainer_spellsinger_afterlearnspells", "openbook_spellsinger", "hub_spellsinger", TORTextHelper.GetText("tor_spelltrainer_spellsinger_close_book", "A new facet of Ariel's infinite knowledge.", false), null, new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x000A4B5C File Offset: 0x000A2D5C
		private void VampireDialogs(CampaignGameStarter obj)
		{
			obj.AddDialogLine("trainer_vampire_start", "start", "vampire_choices", TORTextHelper.GetText("tor_spelltrainer_vampire_start", "Ah, a creature of the night graces my presence. What do you seek?", false), new ConversationSentence.OnConditionDelegate(this.<VampireDialogs>g__isVampireTrainer|24_9), null, 200, null);
			obj.AddDialogLine("trainer_vampire_hub", "hub_vampire", "vampire_choices", TORTextHelper.GetText("tor_spelltrainer_vampire_hub", "What else do you require?", false), new ConversationSentence.OnConditionDelegate(this.<VampireDialogs>g__isVampireTrainer|24_9), null, 200, null);
			obj.AddPlayerLine("trainer_vampire_learnspells", "vampire_choices", "openbook_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_open_book", "I wish to study the dark arts.", false), () => MobileParty.MainParty.HasSpellCasterMember() && SpellTrainerInTownBehavior.<VampireDialogs>g__vampireCondition|24_10(), null, 200, null, null);
			obj.AddPlayerLine("trainer_vampire_scrollShop", "vampire_choices", "hub_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_scrolls", "Show me your forbidden tomes.", false), null, new ConversationSentence.OnConsequenceDelegate(this.OpenScrollShop), 200, null, null);
			obj.AddDialogLine("trainer_vampire_afterlearnspells", "openbook_vampire", "hub_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_close_book", "The shadows reveal their secrets to you.", false), null, new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null);
			obj.AddPlayerLine("trainer_vampire_learn_lore", "vampire_choices", "vampire_dark_energy_request", TORTextHelper.GetText("tor_spelltrainer_magictest_vc_vampire_player_specialize_lore", "I can feel my dark power continuing to grow, teach me more lest I find myself a new 'tutor'. Hurry on to find your Grimoire, lest I grow thirsty in your absence...", false), new ConversationSentence.OnConditionDelegate(SpellTrainerInTownBehavior.<VampireDialogs>g__VampireCasterReachedNewRankCondition|24_4), null, 200, null, null);
			obj.AddDialogLine("trainer_vampire_tier_limit", "vampire_dark_energy_request", "hub_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_tier_limit", "You have learned all that your current mastery allows. Return when you have advanced further in your dark arts.", false), new ConversationSentence.OnConditionDelegate(SpellTrainerInTownBehavior.<VampireDialogs>g__HasReachedNecrarchTierLimit|24_1), null, 210, null);
			obj.AddDialogLine("trainer_vampire_dark_energy_request", "vampire_dark_energy_request", "vampire_dark_energy_response", TORTextHelper.GetText("tor_spelltrainer_vampire_dark_energy_request", "Even if you have the everliving-gift, the access to forbidden knowledge is restricted by my master. Provide us a gift and I am not speaking of gold, I need you to pay with the essence of Life. Then my masters can give you access... ({DARK_ENERGY_COST}{DARKENERGYICON})", false), new ConversationSentence.OnConditionDelegate(SpellTrainerInTownBehavior.<VampireDialogs>g__SetDarkEnergyCostVariable|24_2), null, 200, null);
			obj.AddPlayerLine("vampire_dark_energy_accept", "vampire_dark_energy_response", "vampire_lore_prompt", "{PAY_DARK_ENERGY_FOR_LORE}", new ConversationSentence.OnConditionDelegate(SpellTrainerInTownBehavior.<VampireDialogs>g__HasEnoughDarkEnergy|24_3), null, 200, null, null);
			obj.AddPlayerLine("vampire_dark_energy_decline", "vampire_dark_energy_response", "vampire_dark_energy_declined", TORTextHelper.GetText("tor_spelltrainer_vampire_decline_price", "I can't provide you this gift", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_vampire_lore_prompt", "vampire_lore_prompt", "vampire_lore_chosen", TORTextHelper.GetText("tor_dialog_ellipsis", "...", false), null, new ConversationSentence.OnConsequenceDelegate(this.<VampireDialogs>g__chooseVampireLoreConsequence|24_5), 200, null);
			obj.AddDialogLine("trainer_vampire_lore_chosen", "vampire_lore_chosen", "hub_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_lore_learned", "The dark knowledge is now yours. Use it wisely... or not.", false), null, null, 200, null);
			obj.AddDialogLine("trainer_vampire_dark_energy_declined", "vampire_dark_energy_declined", "hub_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_shame", "A shame. What else can I help you with?", false), null, null, 200, null);
			obj.AddPlayerLine("trainer_vampire_playergoodbye", "vampire_choices", "saygoodbye_vampire", TORTextHelper.GetText("tor_spelltrainer_vampire_player_goodbye", "I shall take my leave.", false), null, null, 100, null, null);
			obj.AddDialogLine("trainer_vampire_goodbye", "saygoodbye_vampire", "close_window", TORTextHelper.GetText("tor_spelltrainer_vampire_goodbye", "Until the next moonrise...", false), new ConversationSentence.OnConditionDelegate(this.<VampireDialogs>g__isVampireTrainer|24_9), null, 200, null);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x000A4EAC File Offset: 0x000A30AC
		private void GreenskinDialogs(CampaignGameStarter obj)
		{
			obj.AddDialogLine("trainer_greenskin_start", "start", "choices_greenskin", TORTextHelper.GetText("tor_spelltrainer_greenskin_start", "Whoo'z dere? Wot you want?", false), new ConversationSentence.OnConditionDelegate(this.<GreenskinDialogs>g__isGreenskinTrainer|25_1), null, 200, null);
			obj.AddDialogLine("trainer_greenskin_hub", "hub_greenskin", "choices_greenskin", TORTextHelper.GetText("tor_spelltrainer_greenskin_hub", "Wot else ya need? Speak up!", false), new ConversationSentence.OnConditionDelegate(this.<GreenskinDialogs>g__isGreenskinTrainer|25_1), null, 200, null);
			obj.AddPlayerLine("trainer_greenskin_learnspells", "choices_greenskin", "openbook_greenskin", TORTextHelper.GetText("tor_spelltrainer_greenskin_open_book", "I'z here fer sum ju-ju spooks.", false), () => MobileParty.MainParty.HasSpellCasterMember() && SpellTrainerInTownBehavior.<GreenskinDialogs>g__greenskinCondition|25_2(), null, 200, null, null);
			obj.AddDialogLine("trainer_greenskin_afterlearnspells", "openbook_greenskin", "hub_greenskin", TORTextHelper.GetText("tor_spelltrainer_greenskin_close_book", "Eat dis shroom an' dance wiv me.", false), null, new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null);
			obj.AddPlayerLine("trainer_greenskin_playergoodbye", "choices_greenskin", "saygoodbye_greenskin", TORTextHelper.GetText("tor_spelltrainer_greenskin_player_goodbye", "I'z outta 'ere.", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_greenskin_goodbye", "saygoodbye_greenskin", "close_window", TORTextHelper.GetText("tor_spelltrainer_greenskin_goodbye", "I'z can feel da Gods talkin'. Get outta 'ere!", false), new ConversationSentence.OnConditionDelegate(this.<GreenskinDialogs>g__isGreenskinTrainer|25_1), null, 200, null);
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x000A501C File Offset: 0x000A321C
		private void AddDialogs(CampaignGameStarter obj)
		{
			this.ProphetesseDialogs(obj);
			this.SpellsingerDialogs(obj);
			this.GreenskinDialogs(obj);
			this.VampireDialogs(obj);
			obj.AddDialogLine("trainer_start", "start", "choices", TORTextHelper.GetText("tor_spelltrainer_start", "Do I know you? What do you need, be quick I am a busy.", false), new ConversationSentence.OnConditionDelegate(this.spelltrainerstartcondition), null, 200, null);
			obj.AddDialogLine("trainer_start_rejected", "start", "close_window", TORTextHelper.GetText("tor_spelltrainer_start_rejected", "I have nothing to teach you. Begone.", false), new ConversationSentence.OnConditionDelegate(this.IsBlockedSpellTrainerConversation), null, 250, null);
			obj.AddPlayerLine("trainer_test", "choices", "magictest", "{TEST_QUESTION}", new ConversationSentence.OnConditionDelegate(this.magictestcondition), null, 200, null, null);
			obj.AddDialogLine("trainer_testoutcome", "magictest", "testoutcome", "{TEST_PROMPT}", new ConversationSentence.OnConditionDelegate(this.filltextfortestprompt), new ConversationSentence.OnConsequenceDelegate(this.determinetestoutcome), 200, null);
			obj.AddDialogLine("trainer_testresult", "testoutcome", "start", "{TEST_RESULT}", new ConversationSentence.OnConditionDelegate(this.testresultcondition), null, 200, null);
			obj.AddPlayerLine("trainer_learnspells", "choices", "openbook", TORTextHelper.GetText("tor_spelltrainer_open_book", "I have come seeking further knowledge.", false), delegate
			{
				bool flag;
				if (!MobileParty.MainParty.GetSpellCasterMemberHeroes().IsEmpty<Hero>())
				{
					flag = MobileParty.MainParty.GetSpellCasterMemberHeroes().Any((Hero x) => x.Culture.StringId != "sturgia");
				}
				else
				{
					flag = false;
				}
				return flag;
			}, null, 200, null, null);
			obj.AddPlayerLine("trainer_scrollShop", "choices", "start", TORTextHelper.GetText("tor_spelltrainer_scrolls", "Do you sell any scrolls?", false), null, new ConversationSentence.OnConsequenceDelegate(this.OpenScrollShop), 200, null, null);
			obj.AddDialogLine("trainer_afterlearnspells", "openbook", "start", TORTextHelper.GetText("tor_spelltrainer_close_book", "Hmm, come then. I will teach you what I can.", false), null, new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null);
			obj.AddPlayerLine("trainer_specialize", "choices", "specializelore", "{SPECALIZE_QUESTION}", new ConversationSentence.OnConditionDelegate(this.specializelorecondition), null, 200, null, null);
			obj.AddDialogLine("trainer_chooselore", "specializelore", "start", "{SPECIALIZE_PROMPT}.", new ConversationSentence.OnConditionDelegate(this.fillchooseloretext), new ConversationSentence.OnConsequenceDelegate(this.chooseloreconsequence), 200, null);
			obj.AddPlayerLine("trainer_playergoodbye", "choices", "saygoodbye", TORTextHelper.GetText("tor_spelltrainer_player_goodbye", "Farewell Magister.", false), null, null, 200, null, null);
			obj.AddDialogLine("trainer_goodbye", "saygoodbye", "close_window", TORTextHelper.GetText("tor_spelltrainer_goodbye", "Hmm, yes. Farewell.", false), null, null, 200, null);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000A52D8 File Offset: 0x000A34D8
		private bool isMorgianaLeFay()
		{
			bool flag = !this.spelltrainerstartcondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter.HeroObject != null && oneToOneConversationCharacter.HeroObject.Template.StringId == this._prophetessTrainerId;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000A5334 File Offset: 0x000A3534
		private bool isSpellsingerTrainer()
		{
			bool flag = !this.spelltrainerstartcondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter.HeroObject != null && oneToOneConversationCharacter.HeroObject.Template.StringId == this._woodelfTrainerId;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000A5390 File Offset: 0x000A3590
		private bool damselSecondLoreCondition()
		{
			Hero hero = (from x in Hero.MainHero.PartyBelongedTo.GetMemberHeroes()
				where x != Hero.MainHero && x.Culture.StringId == "vlandia" && x.IsSpellCaster()
				select x).FirstOrDefault<Hero>();
			bool flag = hero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Hero.MainHero.HasCareer(TORCareers.GrailDamsel) && !hero.HasKnownLore("LoreOfBeasts");
				if (flag3)
				{
					GameTexts.SetVariable("DAMSELNAME", hero.Name);
					flag2 = Hero.MainHero.HasAttribute("SecondLoreForDamselCompanions");
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x000A5434 File Offset: 0x000A3634
		private void damselSecondLoreConsequence()
		{
			TextObject text = new TextObject("{DAMSELNAME}", null);
			Hero hero = (from x in Hero.MainHero.PartyBelongedTo.GetMemberHeroes()
				where x.Name.ToString() == text.ToString() && x.IsSpellCaster()
				select x).FirstOrDefault<Hero>();
			bool flag = hero == null;
			if (!flag)
			{
				hero.AddKnownLore("LoreOfBeasts");
			}
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000A5498 File Offset: 0x000A3698
		private bool damselCondition()
		{
			bool flag;
			if (!Hero.MainHero.HasCareer(TORCareers.GrailDamsel))
			{
				if (Hero.MainHero.PartyBelongedTo != null)
				{
					flag = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.Culture.StringId == "vlandia" && x.IsSpellCaster());
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000A550C File Offset: 0x000A370C
		private bool spellsingerCondition()
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Spellsinger);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = Hero.MainHero.Culture.StringId == "battania" && Hero.MainHero.IsSpellCaster() && Hero.MainHero.GetKnownLoreCount() > 0;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4;
					if (Hero.MainHero.PartyBelongedTo != null)
					{
						flag4 = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.Culture.StringId == "battania" && x.IsSpellCaster());
					}
					else
					{
						flag4 = false;
					}
					bool flag5 = flag4;
					flag2 = flag5;
				}
			}
			return flag2;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000A55C8 File Offset: 0x000A37C8
		private bool IsVcTrainerCulture(string cultureId)
		{
			return cultureId == "khuzait" || cultureId == "mousillon";
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x000A55F8 File Offset: 0x000A37F8
		private bool HasMatchingSpellTrainerCompanion(Func<Hero, bool> predicate)
		{
			bool flag = Hero.MainHero.PartyBelongedTo == null;
			return !flag && Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x != Hero.MainHero && predicate(x));
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x000A5650 File Offset: 0x000A3850
		private bool HasEmpireTrainerAccess()
		{
			bool flag = Hero.MainHero.Culture.StringId == "empire";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				flag2 = this.HasMatchingSpellTrainerCompanion((Hero x) => x.Culture.StringId == "empire" && x.IsSpellCaster());
			}
			return flag2;
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x000A56AC File Offset: 0x000A38AC
		private bool HasVampireTrainerAccess()
		{
			bool flag = this.IsVcTrainerCulture(Hero.MainHero.Culture.StringId);
			return flag || this.HasMatchingSpellTrainerCompanion((Hero x) => this.IsVcTrainerCulture(x.Culture.StringId) && x.IsSpellCaster());
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000A56F0 File Offset: 0x000A38F0
		private bool HasBretonnianTrainerAccess()
		{
			bool flag = Hero.MainHero.Culture.StringId == "vlandia";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				flag2 = this.HasMatchingSpellTrainerCompanion((Hero x) => x.Culture.StringId == "vlandia" && x.IsSpellCaster());
			}
			return flag2;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000A574C File Offset: 0x000A394C
		private bool HasSpellsingerTrainerAccess()
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Spellsinger);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = Hero.MainHero.HasCareer(TORCareers.Warden);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = Hero.MainHero.Culture.StringId == "battania" && Hero.MainHero.IsSpellCaster() && Hero.MainHero.GetKnownLoreCount() > 0;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						flag2 = this.HasMatchingSpellTrainerCompanion((Hero x) => x.Culture.StringId == "battania" && x.IsSpellCaster());
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x000A57F8 File Offset: 0x000A39F8
		private bool HasGreenskinTrainerAccess()
		{
			bool flag = Hero.MainHero.Culture.StringId == "aserai";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				flag2 = this.HasMatchingSpellTrainerCompanion((Hero x) => x.Culture.StringId == "aserai" && x.IsSpellCaster());
			}
			return flag2;
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x000A5854 File Offset: 0x000A3A54
		private bool CanAccessSpellTrainer(Hero trainer)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			string text;
			if (currentSettlement == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = currentSettlement.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			string text2 = text;
			CharacterObject template = trainer.Template;
			string text3 = ((template != null) ? template.StringId : null);
			bool flag = text2 == null || text3 == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = text3 == this._empireTrainerId;
				if (flag3)
				{
					flag2 = text2 == "empire" && this.HasEmpireTrainerAccess();
				}
				else
				{
					bool flag4 = text3 == this._vampireTrainerId;
					if (flag4)
					{
						flag2 = this.IsVcTrainerCulture(text2) && this.HasVampireTrainerAccess();
					}
					else
					{
						bool flag5 = text3 == this._prophetessTrainerId;
						if (flag5)
						{
							flag2 = text2 == "vlandia" && this.HasBretonnianTrainerAccess();
						}
						else
						{
							bool flag6 = text3 == this._woodelfTrainerId;
							if (flag6)
							{
								flag2 = text2 == "battania" && this.HasSpellsingerTrainerAccess();
							}
							else
							{
								bool flag7 = text3 == this._greenskinTrainerId;
								flag2 = flag7 && text2 == "aserai" && this.HasGreenskinTrainerAccess();
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000A598C File Offset: 0x000A3B8C
		private bool IsBlockedSpellTrainerConversation()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			return ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null) != null && oneToOneConversationCharacter.HeroObject.IsSpellTrainer() && !this.CanAccessSpellTrainer(oneToOneConversationCharacter.HeroObject);
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x000A59D4 File Offset: 0x000A3BD4
		private bool spelltrainerstartcondition()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null) == null || !oneToOneConversationCharacter.HeroObject.IsSpellTrainer();
			return !flag && this.CanAccessSpellTrainer(oneToOneConversationCharacter.HeroObject);
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x000A5A20 File Offset: 0x000A3C20
		private bool magictestcondition()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			string stringId = oneToOneConversationCharacter.Culture.StringId;
			string stringId2 = oneToOneConversationCharacter.Culture.StringId;
			bool flag = stringId2 == "battania" || stringId2 == "vlandia";
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = !CareerHelper.IsMagicCapableCareer(Hero.MainHero.GetCareer());
				if (flag4)
				{
					flag3 = false;
				}
				else
				{
					bool flag5 = !Hero.MainHero.IsVampire() && !Hero.MainHero.IsSpellCaster() && !Hero.MainHero.HasAttribute("Priest") && this._testResult == "";
					bool flag6 = flag5;
					if (flag6)
					{
						string text = stringId;
						string text2 = text;
						string text3;
						if (!(text2 == "empire"))
						{
							if (!(text2 == "khuzait") && !(text2 == "mousillon"))
							{
								text3 = "You shouldn't see this.";
							}
							else
							{
								text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_vc", "I need the power to escape death, to rule over this world as something more. Can you teach me the ways of your power?", false);
							}
						}
						else
						{
							text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_empire", "I have come seeking knowledge, I wish to learn the arcane arts. Can you help me?", false);
						}
						MBTextManager.SetTextVariable("TEST_QUESTION", text3, false);
					}
					flag3 = flag5;
				}
			}
			return flag3;
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x000A5B64 File Offset: 0x000A3D64
		private bool filltextfortestprompt()
		{
			string stringId = Hero.OneToOneConversationHero.Culture.StringId;
			string text = stringId;
			string text2 = text;
			string text3;
			if (!(text2 == "empire"))
			{
				if (!(text2 == "khuzait") && !(text2 == "mousillon"))
				{
					text3 = "You shouldn't see this.";
				}
				else
				{
					text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_begin_vc", "I can sense the you might have some grasp on the Winds of magic. Let me subject you to an examination to see your potential...", false);
				}
			}
			else
			{
				text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_begin_empire", "Hmm. To understand the Winds of magic you must have the aethyric senses. Let me perform an experiment on you to determine your potential...", false);
			}
			MBTextManager.SetTextVariable("TEST_PROMPT", text3, false);
			return true;
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x000A5BF4 File Offset: 0x000A3DF4
		private void determinetestoutcome()
		{
			float num = MBRandom.RandomFloatRanged(0f, 1f);
			bool flag = num <= this._testSuccessChance;
			if (flag)
			{
				this._testResult = "success";
			}
			else
			{
				this._testResult = "failure";
			}
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000A5C3C File Offset: 0x000A3E3C
		private bool testresultcondition()
		{
			string text = "Error.";
			bool flag = this._testResult == "success";
			if (flag)
			{
				text = TORTextHelper.GetText("tor_spelltrainer_magictest_result_success", "Hmm...interesting. It would seem you do have an aptitude, perhaps even potential.", false);
				Hero.MainHero.AddAttribute("AbilityUser");
				Hero.MainHero.AddAttribute("SpellCaster");
				Hero.MainHero.AddKnownLore("MinorMagic");
				Hero.MainHero.SetSpellCastingLevel(SpellCastingLevel.Minor);
				SpecializeLoreQuest newSpecializeLoreQuest = TORQuestHelper.GetNewSpecializeLoreQuest(true);
				bool flag2 = newSpecializeLoreQuest != null;
				if (flag2)
				{
					newSpecializeLoreQuest.StartQuest();
				}
			}
			else
			{
				bool flag3 = this._testResult == "failure";
				if (flag3)
				{
					text = TORTextHelper.GetText("tor_spelltrainer_magictest_result_failure", "Pah, it is beyond you. Begone before you waste more of my time.", false);
				}
			}
			MBTextManager.SetTextVariable("TEST_RESULT", text, false);
			return true;
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x000A5D08 File Offset: 0x000A3F08
		private void openbookconsequence()
		{
			SpellBookState spellBookState = Game.Current.GameStateManager.CreateState<SpellBookState>();
			spellBookState.IsTrainerMode = true;
			spellBookState.TrainerCulture = CharacterObject.OneToOneConversationCharacter.Culture.StringId;
			Game.Current.GameStateManager.PushState(spellBookState, 0);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x000A5D58 File Offset: 0x000A3F58
		private bool specializelorecondition()
		{
			SpecializeLoreQuest currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<SpecializeLoreQuest>();
			string stringId = CharacterObject.OneToOneConversationCharacter.Culture.StringId;
			bool flag = Hero.MainHero.IsVampire() && stringId == "empire";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
				List<LoreObject> list = new List<LoreObject>();
				foreach (LoreObject loreObject in LoreObject.GetAll())
				{
					bool flag3 = loreObject.ID != "MinorMagic" && !loreObject.DisabledForCultures.Contains(stringId) && !extendedInfo.HasKnownLore(loreObject.ID) && (!loreObject.IsRestrictedToVampires || Hero.MainHero.IsVampire());
					if (flag3)
					{
						list.Add(loreObject);
					}
				}
				bool flag4 = false;
				bool flag5 = currentActiveIfExists != null && list.Count > 0;
				if (flag5)
				{
					flag4 = extendedInfo.KnownLores.Count == 1 && extendedInfo.KnownLores[0].ID == "MinorMagic" && currentActiveIfExists.Task1Complete;
					bool flag6 = !flag4 && Hero.MainHero.IsVampire() && currentActiveIfExists.Task1Complete;
					if (flag6)
					{
						flag4 = true;
					}
				}
				else
				{
					bool flag7 = Hero.MainHero.IsVampire() && list.Count > 0 && extendedInfo.SpellCastingLevel == SpellCastingLevel.Master;
					if (flag7)
					{
						flag4 = true;
					}
				}
				bool flag8 = flag4;
				if (flag8)
				{
					string stringId2 = Hero.OneToOneConversationHero.Culture.StringId;
					string text = stringId2;
					string text2 = text;
					string text3;
					if (!(text2 == "empire"))
					{
						if (!(text2 == "khuzait"))
						{
							text3 = "You shouldn't see this.";
						}
						else
						{
							text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_vc_player_specialize_lore", "My Lord, I beseech you to teach me your dark magic. I have learned all that I can on my own and would be a most loyal apprentice to you.", false);
							bool flag9 = Hero.MainHero.IsVampire();
							if (flag9)
							{
								text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_vc_vampire_player_specialize_lore", "I can feel my dark power continuing to grow, teach me more lest I find myself a new 'tutor'. Hurry on to find your Grimoire, lest I grow thirsty in your absence...", false);
							}
						}
					}
					else
					{
						text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_empire_player_specialize_lore", "I am ready to join the colleges and become a true wizard of the Empire.", false);
					}
					MBTextManager.SetTextVariable("SPECALIZE_QUESTION", text3, false);
				}
				flag2 = flag4;
			}
			return flag2;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x000A5FA8 File Offset: 0x000A41A8
		private bool fillchooseloretext()
		{
			string stringId = Hero.OneToOneConversationHero.Culture.StringId;
			string text = stringId;
			string text2 = text;
			string text3;
			if (!(text2 == "empire"))
			{
				if (!(text2 == "khuzait"))
				{
					text3 = "You shouldn't see this.";
				}
				else
				{
					text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_vc_specialize_lore", "You have potential Dark One, serve me and I will teach you all that I know in time. Come let me consult my grimoire.", false);
					bool flag = Hero.MainHero.IsVampire();
					if (flag)
					{
						text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_vc_vampire_specialize_lore", "Yes sire! Right away my good and merciful lord.", false);
					}
				}
			}
			else
			{
				text3 = TORTextHelper.GetText("tor_spelltrainer_magictest_empire_specialize_lore", "You have proven yourself and have a strong aptitude for the wind of magic, which college will you be joining? You can only dedicate yourself to one, choose wisely.", false);
			}
			MBTextManager.SetTextVariable("SPECIALIZE_PROMPT", text3, false);
			return true;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x000A6054 File Offset: 0x000A4254
		private void chooseloreconsequence()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<LoreObject> all = LoreObject.GetAll();
			TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
			foreach (LoreObject loreObject in all)
			{
				bool flag = loreObject.ID == "MinorMagic" || Hero.MainHero.GetExtendedInfo().HasKnownLore(loreObject.ID);
				if (!flag)
				{
					bool flag2 = !abilityModel.IsValidLoreForCharacter(Hero.MainHero, loreObject);
					if (!flag2)
					{
						list.Add(new InquiryElement(loreObject, loreObject.Name, null));
					}
				}
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_magic_lore_prompt_label", "Choose Lore", false), TORTextHelper.GetText("tor_magic_lore_prompt_description", "Choose a lore to specialize in.", false), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.OnChooseLore), new Action<List<InquiryElement>>(this.OnCancelLore), "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x000A6194 File Offset: 0x000A4394
		private void OnChooseLore(List<InquiryElement> obj)
		{
			LoreObject loreObject = obj[0].Identifier as LoreObject;
			HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
			bool flag = loreObject != null;
			if (flag)
			{
				Hero.MainHero.AddKnownLore(loreObject.ID);
				TextObject textObject = new TextObject(loreObject.Name, null);
				bool flag2 = extendedInfo.SpellCastingLevel < SpellCastingLevel.Entry;
				if (flag2)
				{
					Hero.MainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
				}
				string text = TORTextHelper.GetText("tor_magic_lore_prompt_notification", "Successfully learned lore: ", false);
				TextObject textObject2 = textObject;
				MBInformationManager.AddQuickInformation(new TextObject(text + ((textObject2 != null) ? textObject2.ToString() : null), null), 0, null, null, "");
				SpecializeLoreQuest currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<SpecializeLoreQuest>();
				if (currentActiveIfExists != null)
				{
					currentActiveIfExists.CompleteQuestWithSuccess();
				}
				bool flag3 = Hero.MainHero.IsVampire();
				if (flag3)
				{
					Hero.MainHero.AddCustomResource("DarkEnergy", -2000f);
				}
			}
			InformationManager.HideInquiry();
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x000A6279 File Offset: 0x000A4479
		private void OnCancelLore(List<InquiryElement> obj)
		{
			InformationManager.HideInquiry();
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x000A6282 File Offset: 0x000A4482
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, string>>("_trainerToSettlementMap", ref this._settlementToTrainerMap);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x000A633C File Offset: 0x000A453C
		[CompilerGenerated]
		private bool <ProphetesseDialogs>g__isMorgianaLeFay|22_2()
		{
			bool flag = !this.spelltrainerstartcondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter.HeroObject != null && oneToOneConversationCharacter.HeroObject.Template.StringId == this._prophetessTrainerId;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x000A6395 File Offset: 0x000A4595
		[CompilerGenerated]
		internal static void <SpellsingerDialogs>g__learnMagicWarden|23_9()
		{
			Hero.MainHero.AddKnownLore("LoreOfLife");
			Hero.MainHero.AddCultureSpecificCustomResource(-2500f);
			Hero.MainHero.AddAttribute("SpellCaster");
			Hero.MainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000A63D4 File Offset: 0x000A45D4
		[CompilerGenerated]
		internal static void <SpellsingerDialogs>g__learnMagicWardenSecondLore|23_10()
		{
			Hero.MainHero.AddKnownLore("LoreOfBeasts");
			Hero.MainHero.AddCultureSpecificCustomResource(-2500f);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x000A63F8 File Offset: 0x000A45F8
		[CompilerGenerated]
		internal static bool <SpellsingerDialogs>g__SpellsingerAdditonalLoreCondition|23_11()
		{
			bool flag = !Hero.MainHero.HasUnlockedCareerChoiceTier(3);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.HasKnownLore("HighMagic") && !Hero.MainHero.HasKnownLore("DarkMagic");
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					int knownLoreCount = Hero.MainHero.GetKnownLoreCount();
					bool flag4 = knownLoreCount >= 6;
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x000A6470 File Offset: 0x000A4670
		[CompilerGenerated]
		internal static bool <SpellsingerDialogs>g__SpellweaverCondition|23_13()
		{
			bool flag = Hero.MainHero.HasKnownLore("HighMagic") || Hero.MainHero.HasKnownLore("DarkMagic");
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Hero.MainHero.HasUnlockedCareerChoiceTier(2);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x000A64C4 File Offset: 0x000A46C4
		[CompilerGenerated]
		internal static void <SpellsingerDialogs>g__OnChooseCompanionLore|23_17(Hero hero, List<InquiryElement> obj)
		{
			LoreObject loreObject = (LoreObject)obj[0].Identifier;
			hero.AddKnownLore(loreObject.ID);
			InformationManager.HideInquiry();
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000A64F8 File Offset: 0x000A46F8
		[CompilerGenerated]
		internal static bool <VampireDialogs>g__HasReachedNecrarchTierLimit|24_1()
		{
			bool flag = !Hero.MainHero.HasCareer(TORCareers.Necrarch);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int count = Hero.MainHero.GetExtendedInfo().KnownLores.Count;
				int num = SpellTrainerInTownBehavior.<VampireDialogs>g__GetNecrarchMaxLores|24_8();
				flag2 = count >= num;
			}
			return flag2;
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x000A6548 File Offset: 0x000A4748
		[CompilerGenerated]
		internal static bool <VampireDialogs>g__SetDarkEnergyCostVariable|24_2()
		{
			MBTextManager.SetTextVariable("DARK_ENERGY_COST", 2000);
			MBTextManager.SetTextVariable("DARKENERGYICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false), false);
			return true;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x000A6588 File Offset: 0x000A4788
		[CompilerGenerated]
		internal static bool <VampireDialogs>g__HasEnoughDarkEnergy|24_3()
		{
			MBTextManager.SetTextVariable("DARK_ENERGY_COST", 2000);
			MBTextManager.SetTextVariable("DARKENERGYICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false), false);
			string text = TORTextHelper.GetText("tor_spelltrainer_vampire_agree_price", "Take my gift. Now give me what I demand! (Pay {DARK_ENERGY_COST}{DARKENERGYICON})", false);
			MBTextManager.SetTextVariable("PAY_DARK_ENERGY_FOR_LORE", text, false);
			return Hero.MainHero.GetCustomResourceValue("DarkEnergy") >= 2000f;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x000A6600 File Offset: 0x000A4800
		[CompilerGenerated]
		internal static bool <VampireDialogs>g__VampireCasterReachedNewRankCondition|24_4()
		{
			bool flag = !Hero.MainHero.HasCareer(TORCareers.Necrarch) && !Hero.MainHero.HasCareer(TORCareers.MinorVampire);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				MBTextManager.SetTextVariable("DARKENERGYICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false), false);
				int count = Hero.MainHero.GetExtendedInfo().KnownLores.Count;
				bool flag3 = Hero.MainHero.HasCareer(TORCareers.Necrarch);
				if (flag3)
				{
					flag2 = count < 8;
				}
				else
				{
					bool flag4 = Hero.MainHero.HasCareer(TORCareers.MinorVampire);
					if (flag4)
					{
						bool flag5 = Hero.MainHero.HasUnlockedCareerChoiceTier(2);
						if (flag5)
						{
							return count < 3;
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000A66C4 File Offset: 0x000A48C4
		[CompilerGenerated]
		private void <VampireDialogs>g__chooseVampireLoreConsequence|24_5()
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.MinorVampire);
			if (flag)
			{
				this.<VampireDialogs>g__showMinorVampireLoreChoice|24_6();
			}
			else
			{
				bool flag2 = Hero.MainHero.HasCareer(TORCareers.Necrarch);
				if (flag2)
				{
					this.<VampireDialogs>g__showNecrarchLoreChoice|24_7();
				}
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x000A670C File Offset: 0x000A490C
		[CompilerGenerated]
		private void <VampireDialogs>g__showMinorVampireLoreChoice|24_6()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<LoreObject> all = LoreObject.GetAll();
			foreach (LoreObject loreObject in all)
			{
				bool flag = loreObject.ID != "DarkMagic" && loreObject.ID != "LoreOfDeath";
				if (!flag)
				{
					bool flag2 = Hero.MainHero.GetExtendedInfo().HasKnownLore(loreObject.ID);
					if (!flag2)
					{
						list.Add(new InquiryElement(loreObject, loreObject.Name, null));
					}
				}
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_vampire_lore_choice_label", "Choose Your Dark Path", false), TORTextHelper.GetText("tor_vampire_lore_choice_description", "This choice is final. You may only master one of these dark arts.", false), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.OnChooseLore), new Action<List<InquiryElement>>(this.OnCancelLore), "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x000A683C File Offset: 0x000A4A3C
		[CompilerGenerated]
		private void <VampireDialogs>g__showNecrarchLoreChoice|24_7()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<LoreObject> all = LoreObject.GetAll();
			TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
			foreach (LoreObject loreObject in all)
			{
				bool flag = loreObject.ID == "MinorMagic" || Hero.MainHero.GetExtendedInfo().HasKnownLore(loreObject.ID);
				if (!flag)
				{
					bool flag2 = !abilityModel.IsValidLoreForCharacter(Hero.MainHero, loreObject);
					if (!flag2)
					{
						list.Add(new InquiryElement(loreObject, loreObject.Name, null));
					}
				}
			}
			int num = SpellTrainerInTownBehavior.<VampireDialogs>g__GetNecrarchMaxLores|24_8();
			int count = Hero.MainHero.GetExtendedInfo().KnownLores.Count;
			int num2 = num - count;
			MBTextManager.SetTextVariable("REMAINING_LORES", num2);
			string text = TORTextHelper.GetText("tor_necrarch_lore_choice_description", "You may learn {REMAINING_LORES} more lores at your current level of mastery.", false);
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_magic_lore_prompt_label", "Choose Lore", false), text, list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.OnChooseLore), new Action<List<InquiryElement>>(this.OnCancelLore), "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000A69B0 File Offset: 0x000A4BB0
		[CompilerGenerated]
		internal static int <VampireDialogs>g__GetNecrarchMaxLores|24_8()
		{
			bool flag = Hero.MainHero.HasUnlockedCareerChoiceTier(3);
			int num;
			if (flag)
			{
				num = 8;
			}
			else
			{
				bool flag2 = Hero.MainHero.HasUnlockedCareerChoiceTier(2);
				if (flag2)
				{
					num = 5;
				}
				else
				{
					num = 3;
				}
			}
			return num;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000A69EC File Offset: 0x000A4BEC
		[CompilerGenerated]
		private bool <VampireDialogs>g__isVampireTrainer|24_9()
		{
			bool flag = !this.spelltrainerstartcondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter.HeroObject != null && oneToOneConversationCharacter.HeroObject.Template.StringId == this._vampireTrainerId;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000A6A48 File Offset: 0x000A4C48
		[CompilerGenerated]
		internal static bool <VampireDialogs>g__vampireCondition|24_10()
		{
			bool flag = Hero.MainHero.IsVampire();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3;
				if (Hero.MainHero.PartyBelongedTo != null)
				{
					flag3 = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => (x.Culture.StringId == "khuzait" || x.Culture.StringId == "mousillon") && x.IsSpellCaster());
				}
				else
				{
					flag3 = false;
				}
				bool flag4 = flag3;
				flag2 = flag4;
			}
			return flag2;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000A6AB8 File Offset: 0x000A4CB8
		[CompilerGenerated]
		private bool <GreenskinDialogs>g__isGreenskinTrainer|25_1()
		{
			bool flag = !this.spelltrainerstartcondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter.HeroObject != null && oneToOneConversationCharacter.HeroObject.Template.StringId == this._greenskinTrainerId;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000A6B14 File Offset: 0x000A4D14
		[CompilerGenerated]
		internal static bool <GreenskinDialogs>g__greenskinCondition|25_2()
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.OrcShaman);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3;
				if (Hero.MainHero.PartyBelongedTo != null)
				{
					flag3 = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.Culture.StringId == "aserai" && x.IsSpellCaster());
				}
				else
				{
					flag3 = false;
				}
				bool flag4 = flag3;
				flag2 = flag4;
			}
			return flag2;
		}

		// Token: 0x04000A3F RID: 2623
		private readonly string _empireTrainerId = "tor_spelltrainer_empire_0";

		// Token: 0x04000A40 RID: 2624
		private readonly string _vampireTrainerId = "tor_spelltrainer_vc_0";

		// Token: 0x04000A41 RID: 2625
		private readonly string _prophetessTrainerId = "tor_spelltrainer_bretonnia_0";

		// Token: 0x04000A42 RID: 2626
		private readonly string _woodelfTrainerId = "tor_spelltrainer_woodelves_0";

		// Token: 0x04000A43 RID: 2627
		private readonly string _greenskinTrainerId = "tor_spelltrainer_greenskins_0";

		// Token: 0x04000A44 RID: 2628
		private string _testResult = "";

		// Token: 0x04000A45 RID: 2629
		private Dictionary<string, string> _settlementToTrainerMap = new Dictionary<string, string>();

		// Token: 0x04000A46 RID: 2630
		private readonly float _testSuccessChance = 1f;

		// Token: 0x04000A47 RID: 2631
		private const int DarkEnergyLoreCost = 2000;
	}
}
