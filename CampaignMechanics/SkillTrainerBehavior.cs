using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A3 RID: 419
	public class SkillTrainerBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C54 RID: 3156 RVA: 0x0007378C File Offset: 0x0007198C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.Setup));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.TeachCompanions));
			CampaignEvents.OnHeroTeleportationRequestedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, MobileParty, TeleportHeroAction.TeleportationDetail>(this.TeleportRequest));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.SettlementOwnerChanged));
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00073844 File Offset: 0x00071A44
		private void SettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = this._heroesInTraining.Any<KeyValuePair<string, HeroTrainingData>>();
			if (flag)
			{
				bool flag2 = detail != ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.ByRebellion && detail != ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege;
				if (!flag2)
				{
					using (Dictionary<string, HeroTrainingData>.Enumerator enumerator = this._heroesInTraining.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, HeroTrainingData> heroEntry = enumerator.Current;
							bool flag3 = heroEntry.Value.SettlementId == settlement.StringId;
							if (flag3)
							{
								Hero hero = Hero.MainHero.Clan.Heroes.FirstOrDefault((Hero x) => x.StringId == heroEntry.Key);
								this.LeaveTraining(hero);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0007391C File Offset: 0x00071B1C
		private void LeaveTraining(Hero hero)
		{
			bool flag = hero.CurrentSettlement == null || !hero.CurrentSettlement.IsUnderSiege;
			if (flag)
			{
				bool flag2 = hero.PartyBelongedTo == null;
				if (flag2)
				{
					TeleportHeroAction.ApplyDelayedTeleportToParty(hero, MobileParty.MainParty);
				}
			}
			this._heroesInTraining.Remove(hero.StringId);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00073978 File Offset: 0x00071B78
		private void Setup(CampaignGameStarter campaignGameStarter, int i)
		{
			bool flag = i == 99;
			if (flag)
			{
				foreach (Hero hero in Campaign.Current.AliveHeroes)
				{
					this.OnNewHeroCreated(hero, false);
				}
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x000739E4 File Offset: 0x00071BE4
		private void TeleportRequest(Hero arg1, Settlement arg2, MobileParty arg3, TeleportHeroAction.TeleportationDetail teleportDetails)
		{
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x000739E8 File Offset: 0x00071BE8
		private void TeachCompanions()
		{
			List<Hero> list = new List<Hero>();
			bool flag = this._heroesInTraining.Any<KeyValuePair<string, HeroTrainingData>>();
			if (flag)
			{
				using (Dictionary<string, HeroTrainingData>.Enumerator enumerator = this._heroesInTraining.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, HeroTrainingData> entry = enumerator.Current;
						Hero hero = Campaign.Current.AliveHeroes.FirstOrDefault((Hero x) => x.StringId == entry.Key);
						bool flag2 = hero == null;
						if (!flag2)
						{
							bool flag3 = hero.CurrentSettlement != null && hero.CurrentSettlement.IsUnderSiege;
							if (flag3)
							{
								list.Add(hero);
							}
							bool flag4 = hero.PartyBelongedTo != null;
							if (flag4)
							{
								list.Add(hero);
							}
							else
							{
								SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == entry.Value.skillId);
								bool flag5 = skillObject == null;
								if (flag5)
								{
									list.Add(hero);
								}
								else
								{
									entry.Value.duration += 1f;
									TORCompanionTrainingModel companionTrainingModel = Campaign.Current.Models.GetCompanionTrainingModel();
									int num = companionTrainingModel.DailySkillGainForTraining(hero, skillObject);
									bool flag6 = !companionTrainingModel.ReachedSkillCap(hero, skillObject, num);
									if (flag6)
									{
										hero.AddSkillXp(skillObject, (float)num);
									}
									else
									{
										hero.AddSkillXp(skillObject, (float)num);
										list.Add(hero);
									}
								}
							}
						}
					}
				}
			}
			foreach (Hero hero2 in list)
			{
				this.LeaveTraining(hero2);
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00073BE0 File Offset: 0x00071DE0
		private void OnBeforeMissionStart()
		{
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00073BE3 File Offset: 0x00071DE3
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00073BE8 File Offset: 0x00071DE8
		private void OnNewHeroCreated(Hero hero, bool b)
		{
			bool flag = hero.Template == null;
			if (!flag)
			{
				bool flag2 = this._skilltrainers.ContainsKey(hero.Template.StringId);
				if (flag2)
				{
					ValueTuple<string, string, string, string, List<string>> valueTuple = this._skilltrainers[hero.Template.StringId];
					string skillTrainerAttribute = this._skillTrainerAttribute;
					string item = valueTuple.Item2;
					HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
					bool flag3 = extendedInfo != null;
					if (flag3)
					{
						hero.AddAttribute(skillTrainerAttribute);
						hero.AddAttribute(item);
					}
				}
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00073C70 File Offset: 0x00071E70
		private void OnSessionLaunched(CampaignGameStarter campaignStarter)
		{
			List<SkillObject> list = new List<SkillObject>();
			list = Game.Current.DefaultSkills.GetDefaultSkills();
			list.AddRange(TORSkills.Instance.GetTorSkills());
			foreach (SkillObject skillObject in list)
			{
				string text = "gui_skills_icon_" + skillObject.StringId.ToLower() + "_small";
				MBTextManager.SetTextVariable("SKILL_ICON_" + skillObject.StringId.ToLower(), string.Format("<img src=\"{0}\" extend=\"8\">", text), false);
			}
			foreach (KeyValuePair<string, ValueTuple<string, string, string, string, List<string>>> keyValuePair in this._skilltrainers)
			{
				string item = keyValuePair.Value.Item3;
				string item2 = keyValuePair.Value.Item4;
				string item3 = keyValuePair.Value.Item1;
				string trainerId = keyValuePair.Key;
				string skillId = keyValuePair.Value.Item2;
				List<string> restrictions = keyValuePair.Value.Item5;
				campaignStarter.AddPlayerLine("tor_teach_skills_dialog_p" + item3 + skillId, item, "tor_skill_teacher_train_1" + item3 + skillId, TORTextHelper.GetText("tor_teach_skills_dialog_p", item3, "I would like to arrange training for one of my companions.", true), () => SkillTrainerBehavior.<OnSessionLaunched>g__TrainerCondition|15_0(trainerId, skillId), null, 210, null, null);
				campaignStarter.AddDialogLine("tor_skill_teacher_train_1" + item3 + skillId, "tor_skill_teacher_train_1" + item3 + skillId, "tor_skill_teacher_train_2" + item3 + skillId, TORTextHelper.GetText("tor_skill_teacher_train_1", item3, "Of course. I can train your companions in the necessary skills.", true), null, null, 200, null);
				campaignStarter.AddDialogLine("tor_skill_teacher_train_2" + item3 + skillId, "tor_skill_teacher_train_2" + item3 + skillId, "skilltrainer_train_hub" + item3 + skillId, TORTextHelper.GetText("tor_skill_teacher_train_2", item3, "The training will take some time, but your companion will learn much. What do you wish to do?", true), null, null, 200, null);
				campaignStarter.AddPlayerLine("tor_skill_train_hub_select_companion_p" + item3 + skillId, "skilltrainer_train_hub" + item3 + skillId, "priest_train_hub_select_companion" + item3 + skillId, TORTextHelper.GetText("tor_skill_train_hub_select_companion_p", item3, "I would like to send a companion for training.", true), null, null, 200, null, null);
				campaignStarter.AddDialogLine("tor_skill_train_hub_select_companion" + item3 + skillId, "priest_train_hub_select_companion" + item3 + skillId, "tor_skill_teacher_train_2" + item3, TORTextHelper.GetText("tor_skill_train_hub_select_companion", item3, "Very well. Choose which companion you wish to send for training.", true), () => this.<OnSessionLaunched>g__IsAnyCompanionEligableForTraining|15_1(skillId, restrictions), delegate
				{
					this.SelectCompanionForTraining(skillId, restrictions);
				}, 200, null);
				campaignStarter.AddDialogLine("tor_skill_train_hub_select_companion_decline" + item3 + skillId, "priest_train_hub_select_companion" + item3 + skillId, "tor_skill_teacher_train_2" + item3 + skillId, TORTextHelper.GetText("tor_skill_train_hub_select_companion_decline", item3, "I'm afraid none of your companions are eligible for training at this time.", true), () => !this.<OnSessionLaunched>g__IsAnyCompanionEligableForTraining|15_1(skillId, restrictions), null, 200, null);
				campaignStarter.AddPlayerLine("skilltrain_train_hub_quit_p" + item3 + skillId, "skilltrainer_train_hub" + item3 + skillId, item2, TORTextHelper.GetText("tor_priest_train_hub_quit_p", item3, "That is all for now.", true), null, null, 200, null, null);
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00074074 File Offset: 0x00072274
		private bool HeroMatchesTrainingRestrictions(Hero hero, List<string> restrictions)
		{
			bool flag = !restrictions.Any<string>();
			return flag || restrictions.Any((string restriction) => hero.HasKnownLore(restriction) || hero.HasAttribute(restriction));
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x000740B8 File Offset: 0x000722B8
		private void SelectCompanionForTraining(string skillId, List<string> restrictions)
		{
			SkillTrainerBehavior.<>c__DisplayClass17_0 CS$<>8__locals1 = new SkillTrainerBehavior.<>c__DisplayClass17_0();
			CS$<>8__locals1.skillId = skillId;
			CS$<>8__locals1.<>4__this = this;
			this._currentTrainer = Hero.OneToOneConversationHero;
			SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == CS$<>8__locals1.skillId);
			bool flag = skillObject == null;
			if (!flag)
			{
				this._currentSkill = skillObject;
				GameTexts.SetVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
				GameTexts.SetVariable("CUSTOMRESOURCE", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(true));
				TextObject textObject = TORTextHelper.GetTextObject("tor_skill_training_prompt", "title", "Companion Training: {SKILL_NAME}", true);
				textObject.SetTextVariable("SKILL_NAME", skillObject.Name);
				TextObject textObject2 = TORTextHelper.GetTextObject("tor_skill_training_prompt", "description", "Select a companion to train {SKILLNAME} with {INSTRUCTOR_NAME}.", true);
				textObject2.SetTextVariable("INSTRUCTOR_NAME", this._currentTrainer.Name);
				textObject2.SetTextVariable("SKILLNAME", skillObject.Name);
				List<InquiryElement> list = new List<InquiryElement>();
				List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
				TORCompanionTrainingModel companionTrainingModel = Campaign.Current.Models.GetCompanionTrainingModel();
				foreach (Hero hero in memberHeroes)
				{
					bool flag2 = hero == Hero.MainHero;
					if (!flag2)
					{
						bool flag3 = !this.HeroMatchesTrainingRestrictions(hero, restrictions);
						if (!flag3)
						{
							bool flag4 = !companionTrainingModel.HeroIsEligibleForTraining(hero, skillObject);
							if (!flag4)
							{
								bool flag5 = true;
								StringBuilder stringBuilder = new StringBuilder();
								string customResourceIconAsText = Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(true);
								ValueTuple<int, int> costForTraining = companionTrainingModel.GetCostForTraining(hero, skillObject);
								bool flag6 = Hero.MainHero.Gold < costForTraining.Item1;
								if (flag6)
								{
									flag5 = false;
									TextObject textObject3 = TORTextHelper.GetTextObject("tor_skill_training_hover", "NoGold", "Not enough gold.", true);
									stringBuilder.Append(textObject3);
								}
								bool flag7 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)costForTraining.Item2;
								if (flag7)
								{
									flag5 = false;
									TextObject textObject4 = TORTextHelper.GetTextObject("tor_skill_training_hover", "NoCustomResource", "Not enough custom resource.", true);
									stringBuilder.Append(textObject4);
								}
								GameTexts.SetVariable("SKILLTRAINING_REASON", stringBuilder.ToString());
								TextObject textObject5 = TORTextHelper.GetTextObject("tor_skill_training_hover", "Costs", "Cost: {GOLD_COST} {GOLD_ICON}, {CR_COST} {CUSTOMRESOURCE}", true);
								textObject5.SetTextVariable("GOLD_COST", costForTraining.Item1);
								textObject5.SetTextVariable("CR_COST", costForTraining.Item2);
								GameTexts.SetVariable("SKILL_TRAINING_COSTS", textObject5.ToString());
								TextObject textObject6 = TORTextHelper.GetTextObject("tor_skill_training_prompt", "skill_value", "Current Skill: {SKILL_VALUE}", true);
								textObject6.SetTextVariable("SKILL_VALUE", hero.GetSkillValue(skillObject));
								TextObject textObject7 = TORTextHelper.GetTextObject("tor_skill_training_hover", "Full", "{SKILL_TRAINING_COSTS}\n{SKILLTRAINING_REASON}", true);
								object obj = new Tuple<Hero, ValueTuple<int, int>>(hero, costForTraining);
								string text = hero.Name.ToString();
								string text2 = "\n";
								TextObject textObject8 = textObject6;
								InquiryElement inquiryElement = new InquiryElement(obj, text + text2 + ((textObject8 != null) ? textObject8.ToString() : null), new CharacterImageIdentifier(CampaignUIHelper.GetCharacterCode(hero.CharacterObject, false)), flag5, textObject7.ToString());
								list.Add(inquiryElement);
							}
						}
					}
				}
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject.ToString(), textObject2.ToString(), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(CS$<>8__locals1.<SelectCompanionForTraining>g__MoveHeroToTrainer|1), null, "", false);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00074468 File Offset: 0x00072668
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, HeroTrainingData>>("_heroesInTraining", ref this._heroesInTraining);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00074634 File Offset: 0x00072834
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__TrainerCondition|15_0(string trainerId, string skillId)
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = !oneToOneConversationCharacter.HeroObject.HasAttribute("SkillTrainer");
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = oneToOneConversationCharacter.HeroObject.Template.StringId != trainerId;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = !oneToOneConversationCharacter.HeroObject.HasAttribute(skillId);
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000746A4 File Offset: 0x000728A4
		[CompilerGenerated]
		private bool <OnSessionLaunched>g__IsAnyCompanionEligableForTraining|15_1(string skillId, List<string> restrictions)
		{
			SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId);
			bool flag = skillObject == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				TORCompanionTrainingModel companionTrainingModel = Campaign.Current.Models.GetCompanionTrainingModel();
				List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
				foreach (Hero hero2 in memberHeroes.Where((Hero hero) => hero != Hero.MainHero))
				{
					bool flag3 = !this.HeroMatchesTrainingRestrictions(hero2, restrictions);
					if (!flag3)
					{
						bool flag4 = companionTrainingModel.HeroIsEligibleForTraining(hero2, skillObject);
						if (flag4)
						{
							return true;
						}
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0400087D RID: 2173
		private readonly string _skillTrainerAttribute = "SkillTrainer";

		// Token: 0x0400087E RID: 2174
		private Dictionary<string, string> _icons;

		// Token: 0x0400087F RID: 2175
		[TupleElementNames(new string[] { "TrainerDialogId", "SkillId", "HubId", "HubReintroKey", "Restrictions" })]
		private readonly Dictionary<string, ValueTuple<string, string, string, string, List<string>>> _skilltrainers = new Dictionary<string, ValueTuple<string, string, string, string, List<string>>>
		{
			{
				"tor_priest_trainer_empire_ulric_0",
				new ValueTuple<string, string, string, string, List<string>>("UlricTrain", "Faith", "priest_hubcult_of_ulric", "priest_hub_reintrocult_of_ulric", new List<string>())
			},
			{
				"tor_priest_trainer_empire_sigmar_0",
				new ValueTuple<string, string, string, string, List<string>>("SigmarTrain", "Faith", "priest_hubcult_of_sigmar", "priest_hub_reintrocult_of_sigmar", new List<string>())
			},
			{
				"tor_priest_trainer_empire_shallya_0",
				new ValueTuple<string, string, string, string, List<string>>("ShallyaTrainRE", "Medicine", "priest_hubcult_of_shallya", "priest_hub_reintrocult_of_shallya", new List<string>())
			},
			{
				"tor_priest_trainer_empire_shallya_1",
				new ValueTuple<string, string, string, string, List<string>>("ShallyaTrainCO", "Medicine", "priest_hubcult_of_shallya", "priest_hub_reintrocult_of_shallya", new List<string>())
			},
			{
				"tor_nulnengineernpc_empire",
				new ValueTuple<string, string, string, string, List<string>>("EngineerEmpire", "Engineering", "hub", "hubaftermission", new List<string>())
			},
			{
				"tor_spelltrainer_empire_0",
				new ValueTuple<string, string, string, string, List<string>>("EmpireMagister", "Spellcraft", "choices", "start", new List<string>(1) { "SpellCaster" })
			},
			{
				"tor_dawi_runelord_trainer_0",
				new ValueTuple<string, string, string, string, List<string>>("DwarfRunelord", "Spellcraft", "tor_dw_guildmaster_runesmith_hub", "tor_dw_guildmaster_runesmith_start_reintro", new List<string>(1) { "Runesmith" })
			},
			{
				"tor_spelltrainer_vc_0",
				new ValueTuple<string, string, string, string, List<string>>("Necromancer", "Spellcraft", "choices", "start", new List<string>(1) { "SpellCaster" })
			}
		};

		// Token: 0x04000880 RID: 2176
		private Dictionary<string, HeroTrainingData> _heroesInTraining = new Dictionary<string, HeroTrainingData>();

		// Token: 0x04000881 RID: 2177
		private Hero _currentTrainer = null;

		// Token: 0x04000882 RID: 2178
		private SkillObject _currentSkill;
	}
}
