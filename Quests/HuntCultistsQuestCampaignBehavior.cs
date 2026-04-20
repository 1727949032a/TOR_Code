using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Utilities;

namespace TOR_Core.Quests
{
	// Token: 0x0200005A RID: 90
	public class HuntCultistsQuestCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600021A RID: 538 RVA: 0x0000AB14 File Offset: 0x00008D14
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000AB30 File Offset: 0x00008D30
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			bool flag = party == MobileParty.MainParty;
			if (flag)
			{
				Hero hero2 = settlement.HeroesWithoutParty.FirstOrDefault((Hero x) => x.IsBountyMaster());
				int num = MBRandom.RandomInt(0, 100);
				bool flag2 = hero2 != null && hero2.Issue == null && num < 25;
				if (flag2)
				{
					IssueManager issueManager = Campaign.Current.IssueManager;
					PotentialIssueData potentialIssueData = new PotentialIssueData(new PotentialIssueData.StartIssueDelegate(this.OnIssueSelected), typeof(HuntCultistsQuestCampaignBehavior.HuntCultistsIssue), IssueBase.IssueFrequency.VeryCommon, null);
					issueManager.CreateNewIssue(in potentialIssueData, hero2);
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000ABD0 File Offset: 0x00008DD0
		private void OnCheckForIssue(Hero hero)
		{
			bool flag = this.ConditionsHold(hero);
			if (flag)
			{
				Campaign.Current.IssueManager.AddPotentialIssueData(hero, new PotentialIssueData(new PotentialIssueData.StartIssueDelegate(this.OnIssueSelected), typeof(HuntCultistsQuestCampaignBehavior.HuntCultistsIssue), IssueBase.IssueFrequency.VeryCommon, null));
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000AC1C File Offset: 0x00008E1C
		private IssueBase OnIssueSelected(in PotentialIssueData pid, Hero issueOwner)
		{
			PotentialIssueData potentialIssueData = pid;
			Settlement settlement = TORCommon.FindSettlementsAroundPosition(issueOwner.CurrentSettlement.Position.ToVec2(), 100f, (Settlement x) => x.IsVillage && x.Culture == issueOwner.Culture && !x.IsRaided && !x.IsUnderRaid).GetRandomElementInefficiently<Settlement>();
			bool flag = settlement == null;
			if (flag)
			{
				settlement = Settlement.FindAll((Settlement x) => x.IsVillage && x.Culture == issueOwner.Culture && !x.IsRaided && !x.IsUnderRaid).GetRandomElementInefficiently<Settlement>();
			}
			bool flag2 = settlement == null;
			if (flag2)
			{
				settlement = Settlement.FindAll((Settlement x) => x.IsVillage && !x.IsRaided && !x.IsUnderRaid).GetRandomElementInefficiently<Settlement>();
			}
			return new HuntCultistsQuestCampaignBehavior.HuntCultistsIssue(issueOwner, settlement);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000ACDC File Offset: 0x00008EDC
		private bool ConditionsHold(Hero issueGiver)
		{
			return issueGiver != null && issueGiver.IsBountyMaster();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000ACFA File Offset: 0x00008EFA
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0200034E RID: 846
		public class HuntCultistsIssue : IssueBase
		{
			// Token: 0x06001B0B RID: 6923 RVA: 0x000DF68F File Offset: 0x000DD88F
			public HuntCultistsIssue(Hero issueOwner, Settlement targetSettlement)
				: base(issueOwner, CampaignTime.DaysFromNow(30f))
			{
				this._targetSettlement = targetSettlement;
			}

			// Token: 0x170003CA RID: 970
			// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000DF6AB File Offset: 0x000DD8AB
			protected override int RewardGold
			{
				get
				{
					return 2500;
				}
			}

			// Token: 0x170003CB RID: 971
			// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000DF6B2 File Offset: 0x000DD8B2
			public override TextObject IssueBriefByIssueGiver
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_hunt_cultist_issue_brief", "As a matter of fact, I have a lead on a potential cultist. A grave accusation that needs investigating.", false);
				}
			}

			// Token: 0x170003CC RID: 972
			// (get) Token: 0x06001B0E RID: 6926 RVA: 0x000DF6C4 File Offset: 0x000DD8C4
			public override TextObject IssueAcceptByPlayer
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_hunt_cultist_issue_accept_player", "What needs to be done?", false);
				}
			}

			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000DF6D8 File Offset: 0x000DD8D8
			public override TextObject IssueQuestSolutionExplanationByIssueGiver
			{
				get
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_quest_hunt_cultist_issue_explanation", "I need you to travel to {TARGET_SETTLEMENT}. Investigate the local populace and root out any cultists. On successful completion, the order will pay you {REWARD}{GOLD_ICON}.", false);
					textObject.SetTextVariable("TARGET_SETTLEMENT", this._targetSettlement.EncyclopediaLinkWithName);
					textObject.SetTextVariable("REWARD", this.RewardGold);
					textObject.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
					return textObject;
				}
			}

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000DF736 File Offset: 0x000DD936
			public override TextObject IssueQuestSolutionAcceptByPlayer
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_hunt_cultist_accept_player", "Consider it done.", false);
				}
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000DF748 File Offset: 0x000DD948
			public override bool IsThereAlternativeSolution
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000DF74B File Offset: 0x000DD94B
			public override bool IsThereLordSolution
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06001B13 RID: 6931 RVA: 0x000DF74E File Offset: 0x000DD94E
			public override TextObject Title
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_hunt_cultist_issue_title", "A cultist in our midst", false);
				}
			}

			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x06001B14 RID: 6932 RVA: 0x000DF760 File Offset: 0x000DD960
			public override TextObject Description
			{
				get
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_quest_hunt_cultist_description", "Travel to {TARGET_SETTLEMENT} and root out any cultist who may be hiding there.", false);
					textObject.SetTextVariable("TARGET_SETTLEMENT", this._targetSettlement.EncyclopediaLinkWithName);
					return textObject;
				}
			}

			// Token: 0x06001B15 RID: 6933 RVA: 0x000DF79B File Offset: 0x000DD99B
			public override IssueBase.IssueFrequency GetFrequency()
			{
				return IssueBase.IssueFrequency.VeryCommon;
			}

			// Token: 0x06001B16 RID: 6934 RVA: 0x000DF7A0 File Offset: 0x000DD9A0
			public override bool IssueStayAliveConditions()
			{
				Hero issueOwner = base.IssueOwner;
				Settlement settlement = ((issueOwner != null) ? issueOwner.CurrentSettlement : null);
				IFaction faction = ((settlement != null) ? settlement.MapFaction : null);
				return faction != null && !faction.IsAtWarWith(Clan.PlayerClan);
			}

			// Token: 0x06001B17 RID: 6935 RVA: 0x000DF7E8 File Offset: 0x000DD9E8
			protected override bool CanPlayerTakeQuestConditions(Hero issueGiver, out IssueBase.PreconditionFlags flag, out Hero relationHero, out SkillObject skill)
			{
				flag = IssueBase.PreconditionFlags.None;
				relationHero = issueGiver;
				skill = null;
				IFaction faction = issueGiver.MapFaction;
				bool flag2 = faction == null;
				if (flag2)
				{
					Settlement currentSettlement = issueGiver.CurrentSettlement;
					faction = ((currentSettlement != null) ? currentSettlement.MapFaction : null);
				}
				bool flag3 = faction != null && faction.Leader.GetDominantReligion() != null && faction.Leader.GetDominantReligion().HostileReligions.Contains(Hero.MainHero.GetDominantReligion());
				if (flag3)
				{
					flag |= IssueBase.PreconditionFlags.Relation;
				}
				bool flag4 = faction != null && faction.IsAtWarWith(Hero.MainHero.MapFaction);
				if (flag4)
				{
					flag |= IssueBase.PreconditionFlags.AtWar;
				}
				return flag == IssueBase.PreconditionFlags.None;
			}

			// Token: 0x06001B18 RID: 6936 RVA: 0x000DF88E File Offset: 0x000DDA8E
			protected override void CompleteIssueWithTimedOutConsequences()
			{
			}

			// Token: 0x06001B19 RID: 6937 RVA: 0x000DF894 File Offset: 0x000DDA94
			protected override QuestBase GenerateIssueQuest(string questId)
			{
				return new HuntCultistsQuestCampaignBehavior.HuntCultistsQuest("hunt_cultists_quest_" + CampaignTime.Now.ElapsedSecondsUntilNow.ToString(), base.IssueOwner, CampaignTime.DaysFromNow(30f), this.RewardGold, this._targetSettlement);
			}

			// Token: 0x06001B1A RID: 6938 RVA: 0x000DF8E6 File Offset: 0x000DDAE6
			protected override void OnGameLoad()
			{
			}

			// Token: 0x06001B1B RID: 6939 RVA: 0x000DF8E9 File Offset: 0x000DDAE9
			protected override void HourlyTick()
			{
			}

			// Token: 0x04000F07 RID: 3847
			[SaveableField(0)]
			private Settlement _targetSettlement;
		}

		// Token: 0x0200034F RID: 847
		public class HuntCultistsQuest : QuestBase
		{
			// Token: 0x06001B1C RID: 6940 RVA: 0x000DF8EC File Offset: 0x000DDAEC
			private void TrackTarget()
			{
				bool flag = this._settlement != null;
				if (flag)
				{
					base.AddTrackedObject(this._settlement);
				}
			}

			// Token: 0x06001B1D RID: 6941 RVA: 0x000DF914 File Offset: 0x000DDB14
			public HuntCultistsQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
				: base(questId, questGiver, duration, rewardGold)
			{
				this._settlement = targetSettlement;
				this.SetDialogs();
				base.InitializeQuestOnCreation();
			}

			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000DF939 File Offset: 0x000DDB39
			public override TextObject Title
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_hunt_cultist_quest_title", "A cultist in our midst", false);
				}
			}

			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x06001B1F RID: 6943 RVA: 0x000DF94B File Offset: 0x000DDB4B
			public override bool IsRemainingTimeHidden
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001B20 RID: 6944 RVA: 0x000DF94E File Offset: 0x000DDB4E
			protected override void HourlyTick()
			{
			}

			// Token: 0x06001B21 RID: 6945 RVA: 0x000DF951 File Offset: 0x000DDB51
			protected override void InitializeQuestOnGameLoad()
			{
				this.SetDialogs();
				this.TrackTarget();
			}

			// Token: 0x06001B22 RID: 6946 RVA: 0x000DF964 File Offset: 0x000DDB64
			protected override void SetDialogs()
			{
				this.OfferDialogFlow = DialogFlow.CreateDialogFlow("issue_classic_quest_start", 100).NpcLine(TORTextHelper.GetTextObject("tor_quest_hunt_cultist_offer_dialog", "Excellent. Do not underestimate the ruinous powers, unwavering vigilance is required on your quest!", false), null, null, null, null).Condition(() => Hero.OneToOneConversationHero == base.QuestGiver)
					.Consequence(new ConversationSentence.OnConsequenceDelegate(this.OnQuestAccepted))
					.CloseDialog();
				this.DiscussDialogFlow = DialogFlow.CreateDialogFlow("quest_discuss", 100).NpcLine(TORTextHelper.GetTextObject("tor_quest_hunt_cultist_discuss_dialog", "It was good doing business with you.", false), null, null, null, null).Condition(() => Hero.OneToOneConversationHero == base.QuestGiver)
					.CloseDialog();
				Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 199).NpcLine(TORTextHelper.GetText("tor_khorne_cultist_mission_dialog", "This vessel is mine. Don't interfere with my plans!", false), null, null, null, null).Condition(() => Mission.Current != null && Mission.Current.SceneName == "TOR_cultist_lair_001" && Mission.Current.Mode != MissionMode.Battle)
					.PlayerLine(TORTextHelper.GetText("tor_quest_hunt_cultist_prepare_to_die", "Prepare to die!", false), null, null, null)
					.Consequence(new ConversationSentence.OnConsequenceDelegate(this.TurnHostile))
					.CloseDialog(), null);
			}

			// Token: 0x06001B23 RID: 6947 RVA: 0x000DFA90 File Offset: 0x000DDC90
			protected override void OnTimedOut()
			{
				base.AddLog(TORTextHelper.GetTextObject("tor_quest_hunt_cultist_out_of_time_log", "You failed to complete the investigation in time. Any potential cultists are surely in the wind now.", false), false);
			}

			// Token: 0x06001B24 RID: 6948 RVA: 0x000DFAAB File Offset: 0x000DDCAB
			protected override void RegisterEvents()
			{
				CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
			}

			// Token: 0x06001B25 RID: 6949 RVA: 0x000DFAC8 File Offset: 0x000DDCC8
			protected override void OnFinalize()
			{
				CampaignEvents.AfterSettlementEntered.ClearListeners(this);
				bool flag = this._settlement != null;
				if (flag)
				{
					base.RemoveTrackedObject(this._settlement);
				}
			}

			// Token: 0x06001B26 RID: 6950 RVA: 0x000DFAFC File Offset: 0x000DDCFC
			private void TurnHostile()
			{
				TORMissionHelper.MakeEnemyAgentsHostile();
			}

			// Token: 0x06001B27 RID: 6951 RVA: 0x000DFB08 File Offset: 0x000DDD08
			private void SettlementEntered(MobileParty party, Settlement settlement, Hero hero)
			{
				bool flag = party == MobileParty.MainParty && settlement == this._settlement && !this._storyPlayed;
				if (flag)
				{
					bool flag2 = settlement.IsUnderRaid || settlement.IsRaided;
					if (flag2)
					{
						string text = TORTextHelper.GetText("tor_quest_hunt_cultist_village_raided_title", "Village Raided", false);
						string text2 = TORTextHelper.GetText("tor_quest_hunt_cultist_village_raided_info", "The village has been raided. Any cultists have likely fled or gone into hiding. Return when the village has been repopulated.", false);
						InquiryData inquiryData = new InquiryData(text, text2, true, false, "OK", null, delegate
						{
							InformationManager.HideInquiry();
						}, null, "", 0f, null, null, null);
						InformationManager.ShowInquiry(inquiryData, false, false);
					}
					else
					{
						InkStoryManager.OpenStory("CultistInOurMidst", new Action<InkStory>(this.AfterStory));
					}
				}
			}

			// Token: 0x06001B28 RID: 6952 RVA: 0x000DFBD8 File Offset: 0x000DDDD8
			private void AfterStory(InkStory story)
			{
				this._storyPlayed = true;
				bool.TryParse(story.GetVariable("DealtWithCultists"), out this._dealtWithCultists);
				bool dealtWithCultists = this._dealtWithCultists;
				if (dealtWithCultists)
				{
					base.AddLog(TORTextHelper.GetTextObject("tor_quest_hunt_cultist_log_updated_success", "You were successful in uncovering the cultists.", false), false);
					base.CompleteQuestWithSuccess();
				}
				else
				{
					base.CompleteQuestWithFail(TORTextHelper.GetTextObject("tor_quest_hunt_cultist_log_updated_fail", "The cultists escaped.", false));
				}
			}

			// Token: 0x06001B29 RID: 6953 RVA: 0x000DFC48 File Offset: 0x000DDE48
			private void OnQuestAccepted()
			{
				base.StartQuest();
				base.QuestDueTime = CampaignTime.Now + CampaignTime.Days(20f);
				this.TrackTarget();
				TextObject textObject = TORTextHelper.GetTextObject("tor_quest_hunt_cultist_started", "You were tasked to travel to {TARGET_SETTLEMENT} and root out any cultist who may be hiding there.", false);
				textObject.SetTextVariable("TARGET_SETTLEMENT", this._settlement.EncyclopediaLinkWithName);
				base.AddLog(textObject, false);
			}

			// Token: 0x06001B2A RID: 6954 RVA: 0x000DFCB0 File Offset: 0x000DDEB0
			protected override void OnCompleteWithSuccess()
			{
				GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, this.RewardGold, false);
			}

			// Token: 0x04000F08 RID: 3848
			[SaveableField(1)]
			private Settlement _settlement;

			// Token: 0x04000F09 RID: 3849
			[SaveableField(2)]
			private bool _storyPlayed;

			// Token: 0x04000F0A RID: 3850
			[SaveableField(3)]
			private bool _dealtWithCultists;
		}
	}
}
