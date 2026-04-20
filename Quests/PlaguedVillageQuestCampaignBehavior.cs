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
using TOR_Core.Missions;
using TOR_Core.Utilities;

namespace TOR_Core.Quests
{
	// Token: 0x0200005B RID: 91
	public class PlaguedVillageQuestCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000221 RID: 545 RVA: 0x0000AD06 File Offset: 0x00008F06
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000AD24 File Offset: 0x00008F24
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
					PotentialIssueData potentialIssueData = new PotentialIssueData(new PotentialIssueData.StartIssueDelegate(this.OnIssueSelected), typeof(PlaguedVillageQuestCampaignBehavior.PlaguedVillageIssue), IssueBase.IssueFrequency.VeryCommon, null);
					issueManager.CreateNewIssue(in potentialIssueData, hero2);
				}
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		private void OnCheckForIssue(Hero hero)
		{
			bool flag = this.ConditionsHold(hero);
			if (flag)
			{
				Campaign.Current.IssueManager.AddPotentialIssueData(hero, new PotentialIssueData(new PotentialIssueData.StartIssueDelegate(this.OnIssueSelected), typeof(PlaguedVillageQuestCampaignBehavior.PlaguedVillageIssue), IssueBase.IssueFrequency.VeryCommon, null));
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000AE10 File Offset: 0x00009010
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
			return new PlaguedVillageQuestCampaignBehavior.PlaguedVillageIssue(issueOwner, settlement);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000AED0 File Offset: 0x000090D0
		private bool ConditionsHold(Hero issueGiver)
		{
			return issueGiver != null && issueGiver.IsBountyMaster();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000AEEE File Offset: 0x000090EE
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x02000352 RID: 850
		public class PlaguedVillageIssue : IssueBase
		{
			// Token: 0x06001B34 RID: 6964 RVA: 0x000DFD8A File Offset: 0x000DDF8A
			public PlaguedVillageIssue(Hero issueOwner, Settlement targetSettlement)
				: base(issueOwner, CampaignTime.DaysFromNow(30f))
			{
				this._targetSettlement = targetSettlement;
			}

			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x06001B35 RID: 6965 RVA: 0x000DFDA6 File Offset: 0x000DDFA6
			protected override int RewardGold
			{
				get
				{
					return 2500;
				}
			}

			// Token: 0x170003D6 RID: 982
			// (get) Token: 0x06001B36 RID: 6966 RVA: 0x000DFDAD File Offset: 0x000DDFAD
			public override TextObject IssueBriefByIssueGiver
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_plagued_village_issue_brief", "As a matter of fact, I have a lead on potential cultist activity. A village is struck by a terrible, unnatural plague. A grave matter that needs investigating.", false);
				}
			}

			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x06001B37 RID: 6967 RVA: 0x000DFDBF File Offset: 0x000DDFBF
			public override TextObject IssueAcceptByPlayer
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_plagued_village_issue_accept_player", "What needs to be done?", false);
				}
			}

			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x06001B38 RID: 6968 RVA: 0x000DFDD4 File Offset: 0x000DDFD4
			public override TextObject IssueQuestSolutionExplanationByIssueGiver
			{
				get
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_quest_plagued_village_issue_explanation", "I need you to travel to {TARGET_SETTLEMENT}. Investigate the situation and find root cause of the plague. On successful completion, the order will pay you {REWARD}{GOLD_ICON}.", false);
					textObject.SetTextVariable("TARGET_SETTLEMENT", this._targetSettlement.EncyclopediaLinkWithName);
					textObject.SetTextVariable("REWARD", this.RewardGold);
					textObject.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
					return textObject;
				}
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x06001B39 RID: 6969 RVA: 0x000DFE32 File Offset: 0x000DE032
			public override TextObject IssueQuestSolutionAcceptByPlayer
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_plagued_village_accept_player", "Consider it done.", false);
				}
			}

			// Token: 0x170003DA RID: 986
			// (get) Token: 0x06001B3A RID: 6970 RVA: 0x000DFE44 File Offset: 0x000DE044
			public override bool IsThereAlternativeSolution
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003DB RID: 987
			// (get) Token: 0x06001B3B RID: 6971 RVA: 0x000DFE47 File Offset: 0x000DE047
			public override bool IsThereLordSolution
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170003DC RID: 988
			// (get) Token: 0x06001B3C RID: 6972 RVA: 0x000DFE4A File Offset: 0x000DE04A
			public override TextObject Title
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_plagued_village_title", "The plague ridden village", false);
				}
			}

			// Token: 0x170003DD RID: 989
			// (get) Token: 0x06001B3D RID: 6973 RVA: 0x000DFE5C File Offset: 0x000DE05C
			public override TextObject Description
			{
				get
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_quest_plagued_village_description", "Travel to target settlement and find the cause of the unnatural epidemic that plagues the village.", false);
					textObject.SetTextVariable("TARGET_SETTLEMENT", this._targetSettlement.EncyclopediaLinkWithName);
					return textObject;
				}
			}

			// Token: 0x06001B3E RID: 6974 RVA: 0x000DFE97 File Offset: 0x000DE097
			public override IssueBase.IssueFrequency GetFrequency()
			{
				return IssueBase.IssueFrequency.VeryCommon;
			}

			// Token: 0x06001B3F RID: 6975 RVA: 0x000DFE9C File Offset: 0x000DE09C
			public override bool IssueStayAliveConditions()
			{
				Hero issueOwner = base.IssueOwner;
				Settlement settlement = ((issueOwner != null) ? issueOwner.CurrentSettlement : null);
				IFaction faction = ((settlement != null) ? settlement.MapFaction : null);
				return faction != null && !faction.IsAtWarWith(Clan.PlayerClan);
			}

			// Token: 0x06001B40 RID: 6976 RVA: 0x000DFEE4 File Offset: 0x000DE0E4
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

			// Token: 0x06001B41 RID: 6977 RVA: 0x000DFF8A File Offset: 0x000DE18A
			protected override void CompleteIssueWithTimedOutConsequences()
			{
			}

			// Token: 0x06001B42 RID: 6978 RVA: 0x000DFF90 File Offset: 0x000DE190
			protected override QuestBase GenerateIssueQuest(string questId)
			{
				return new PlaguedVillageQuestCampaignBehavior.PlaguedVillageQuest("plagued_village_quest_" + CampaignTime.Now.ElapsedSecondsUntilNow.ToString(), base.IssueOwner, CampaignTime.DaysFromNow(30f), this.RewardGold, this._targetSettlement);
			}

			// Token: 0x06001B43 RID: 6979 RVA: 0x000DFFE2 File Offset: 0x000DE1E2
			protected override void OnGameLoad()
			{
			}

			// Token: 0x06001B44 RID: 6980 RVA: 0x000DFFE5 File Offset: 0x000DE1E5
			protected override void HourlyTick()
			{
			}

			// Token: 0x04000F0F RID: 3855
			[SaveableField(0)]
			private Settlement _targetSettlement;
		}

		// Token: 0x02000353 RID: 851
		public class PlaguedVillageQuest : QuestBase
		{
			// Token: 0x06001B45 RID: 6981 RVA: 0x000DFFE8 File Offset: 0x000DE1E8
			private void TrackTarget()
			{
				bool flag = this._settlement != null;
				if (flag)
				{
					base.AddTrackedObject(this._settlement);
				}
			}

			// Token: 0x06001B46 RID: 6982 RVA: 0x000E0010 File Offset: 0x000DE210
			public PlaguedVillageQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
				: base(questId, questGiver, duration, rewardGold)
			{
				this._settlement = targetSettlement;
				this.SetDialogs();
				base.InitializeQuestOnCreation();
			}

			// Token: 0x170003DE RID: 990
			// (get) Token: 0x06001B47 RID: 6983 RVA: 0x000E0035 File Offset: 0x000DE235
			public override TextObject Title
			{
				get
				{
					return TORTextHelper.GetTextObject("tor_quest_plagued_village_quest_title", "The plague ridden village", false);
				}
			}

			// Token: 0x170003DF RID: 991
			// (get) Token: 0x06001B48 RID: 6984 RVA: 0x000E0047 File Offset: 0x000DE247
			public override bool IsRemainingTimeHidden
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001B49 RID: 6985 RVA: 0x000E004A File Offset: 0x000DE24A
			protected override void HourlyTick()
			{
			}

			// Token: 0x06001B4A RID: 6986 RVA: 0x000E004D File Offset: 0x000DE24D
			protected override void InitializeQuestOnGameLoad()
			{
				this.SetDialogs();
				this.TrackTarget();
			}

			// Token: 0x06001B4B RID: 6987 RVA: 0x000E0060 File Offset: 0x000DE260
			protected override void SetDialogs()
			{
				this.OfferDialogFlow = DialogFlow.CreateDialogFlow("issue_classic_quest_start", 100).NpcLine(TORTextHelper.GetTextObject("tor_quest_plagued_village_offer_dialog", "Excellent. Do not underestimate the ruinous powers, unwavering vigilance is required on your quest!", false), null, null, null, null).Condition(() => Hero.OneToOneConversationHero == base.QuestGiver)
					.Consequence(new ConversationSentence.OnConsequenceDelegate(this.OnQuestAccepted))
					.CloseDialog();
				this.DiscussDialogFlow = DialogFlow.CreateDialogFlow("quest_discuss", 100).NpcLine(TORTextHelper.GetTextObject("tor_quest_plagued_village_discuss_dialog", "It was good doing business with you.", false), null, null, null, null).Condition(() => Hero.OneToOneConversationHero == base.QuestGiver)
					.CloseDialog();
				Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 199).NpcLine("{=nurgle_cultist_start}Wait, wait, wait... There is no need for violence!", null, null, null, null).Condition(() => Mission.Current != null && Mission.Current.SceneName == "TOR_quest_nurgle_lair_001")
					.NpcLine("{=nurgle_cultist_continue}Papa Nurgle takes care of his own... his Gift is yours if you accept it. (+20 maximum hit points permanently)", null, null, null, null)
					.BeginPlayerOptions(null, false)
					.PlayerOption("{=nurgle_gift_accept}I accept the Gift.", null, null, null)
					.NpcLine("{=nurgle_gift_accepted}Welcome to the fold brother.", null, null, null, null)
					.Consequence(new ConversationSentence.OnConsequenceDelegate(this.HandleAccept))
					.CloseDialog()
					.PlayerOption("{=nurgle_gift_deny}Your vile schemes end here. The cries of this suffering village calls out for justice. Die!", null, null, null)
					.Consequence(new ConversationSentence.OnConsequenceDelegate(this.TurnHostile))
					.CloseDialog()
					.EndPlayerOptions(), null);
			}

			// Token: 0x06001B4C RID: 6988 RVA: 0x000E01C1 File Offset: 0x000DE3C1
			protected override void OnTimedOut()
			{
				base.AddLog(TORTextHelper.GetTextObject("tor_quest_plagued_village_out_of_time_log", "You failed to complete the investigation in time.", false), false);
			}

			// Token: 0x06001B4D RID: 6989 RVA: 0x000E01DC File Offset: 0x000DE3DC
			protected override void RegisterEvents()
			{
				CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
				CampaignEvents.MissionTickEvent.AddNonSerializedListener(this, new Action<float>(this.MissionTick));
			}

			// Token: 0x06001B4E RID: 6990 RVA: 0x000E0210 File Offset: 0x000DE410
			protected override void OnFinalize()
			{
				CampaignEvents.AfterSettlementEntered.ClearListeners(this);
				CampaignEvents.MissionTickEvent.ClearListeners(this);
				bool flag = this._settlement != null;
				if (flag)
				{
					base.RemoveTrackedObject(this._settlement);
				}
			}

			// Token: 0x06001B4F RID: 6991 RVA: 0x000E0250 File Offset: 0x000DE450
			private void MissionTick(float dt)
			{
				bool flag = Mission.Current.SceneName == "TOR_quest_nurgle_lair_001" && this._madeDeal;
				if (flag)
				{
					QuestFightMissionController missionBehavior = Mission.Current.GetMissionBehavior<QuestFightMissionController>();
					bool flag2 = missionBehavior != null;
					if (flag2)
					{
						missionBehavior.PlayerCanLeave = true;
						this._madeDeal = false;
					}
				}
			}

			// Token: 0x06001B50 RID: 6992 RVA: 0x000E02A8 File Offset: 0x000DE4A8
			private void HandleAccept()
			{
				this._madeDeal = true;
				foreach (Agent agent in Mission.Current.Agents)
				{
					bool flag = agent.IsAIControlled && agent.IsHuman && agent.IsActive();
					if (flag)
					{
						agent.ToggleInvulnerable();
					}
				}
				bool flag2 = Campaign.Current != null && Campaign.Current.GetCampaignBehavior<InkStoryCampaignBehavior>() != null;
				if (flag2)
				{
					InkStory currentStory = Campaign.Current.GetCampaignBehavior<InkStoryCampaignBehavior>().CurrentStory;
					bool flag3 = currentStory != null;
					if (flag3)
					{
						currentStory.SetVariable("MadeDealWithCultists", true);
					}
				}
				Hero.MainHero.AddAttribute("GiftOfNurgle");
			}

			// Token: 0x06001B51 RID: 6993 RVA: 0x000E0388 File Offset: 0x000DE588
			private void TurnHostile()
			{
				TORMissionHelper.MakeEnemyAgentsHostile();
			}

			// Token: 0x06001B52 RID: 6994 RVA: 0x000E0394 File Offset: 0x000DE594
			private void SettlementEntered(MobileParty party, Settlement settlement, Hero hero)
			{
				bool flag = party == MobileParty.MainParty && settlement == this._settlement && !this._storyPlayed;
				if (flag)
				{
					bool flag2 = settlement.IsUnderRaid || settlement.IsRaided;
					if (flag2)
					{
						InquiryData inquiryData = new InquiryData("Village Raided", "{=str_tor_quest_plagued_village_raided_info}The village is raided, no chance to find any cultists now. Come back when the village is repopulated.", true, false, "OK", null, delegate
						{
							InformationManager.HideInquiry();
						}, null, "", 0f, null, null, null);
						InformationManager.ShowInquiry(inquiryData, false, false);
					}
					else
					{
						InkStoryManager.OpenStory("NurgleCultists", new Action<InkStory>(this.AfterStory));
					}
				}
			}

			// Token: 0x06001B53 RID: 6995 RVA: 0x000E0448 File Offset: 0x000DE648
			private void AfterStory(InkStory story)
			{
				this._storyPlayed = true;
				bool.TryParse(story.GetVariable("DealtWithCultists"), out this._dealtWithCultists);
				bool dealtWithCultists = this._dealtWithCultists;
				if (dealtWithCultists)
				{
					base.AddLog(TORTextHelper.GetTextObject("tor_quest_plagued_village_log_updated_success", "You were successful in lifting the plague.", false), false);
					base.CompleteQuestWithSuccess();
				}
				else
				{
					base.CompleteQuestWithFail(TORTextHelper.GetTextObject("tor_quest_plagued_village_log_updated_fail", "You abandoned the mission.", false));
				}
			}

			// Token: 0x06001B54 RID: 6996 RVA: 0x000E04B8 File Offset: 0x000DE6B8
			private void OnQuestAccepted()
			{
				base.StartQuest();
				base.QuestDueTime = CampaignTime.Now + CampaignTime.Days(20f);
				this.TrackTarget();
				TextObject textObject = TORTextHelper.GetTextObject("tor_quest_plagued_village_started", "You were tasked to travel to {TARGET_SETTLEMENT} and investigate the epidemic that plagues it.", false);
				textObject.SetTextVariable("TARGET_SETTLEMENT", this._settlement.EncyclopediaLinkWithName);
				base.AddLog(textObject, false);
			}

			// Token: 0x06001B55 RID: 6997 RVA: 0x000E0520 File Offset: 0x000DE720
			protected override void OnCompleteWithSuccess()
			{
				GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, this.RewardGold, false);
			}

			// Token: 0x04000F10 RID: 3856
			[SaveableField(1)]
			private Settlement _settlement;

			// Token: 0x04000F11 RID: 3857
			[SaveableField(2)]
			private bool _storyPlayed;

			// Token: 0x04000F12 RID: 3858
			[SaveableField(3)]
			private bool _dealtWithCultists;

			// Token: 0x04000F13 RID: 3859
			private bool _madeDeal;
		}
	}
}
