using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Quests
{
	// Token: 0x02000058 RID: 88
	public class EngineerQuest : QuestBase
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00009FD4 File Offset: 0x000081D4
		public EngineerQuestStates CurrentActiveLog
		{
			get
			{
				return this._currentActiveLog;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00009FDC File Offset: 0x000081DC
		public EngineerQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000A01C File Offset: 0x0000821C
		public MobileParty TargetParty
		{
			get
			{
				return this._targetParty;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000A024 File Offset: 0x00008224
		public string QuestEnemyLeaderName
		{
			get
			{
				return this.CultistPartyLeaderName.ToString();
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000A031 File Offset: 0x00008231
		public bool FailState
		{
			get
			{
				return this._failstate;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000A039 File Offset: 0x00008239
		public override string SpecialQuestType
		{
			get
			{
				return "EngineerQuest";
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000A040 File Offset: 0x00008240
		public override TextObject Title
		{
			get
			{
				return new TextObject("Runaway Parts", null);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000A04D File Offset: 0x0000824D
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000A050 File Offset: 0x00008250
		private void LoadAllLogs()
		{
			this._logs = new List<JournalLog>();
			JournalLog journalLog = new JournalLog(CampaignTime.Now, TORTextHelper.GetTextObject("tor_engineer_quest_log0", "The Master Engineer has tasked me with hunting down thieving runaways, I should find them and bring back what they stole.", false), TORTextHelper.GetTextObject("tor_engineer_quest_task0", "Track down runaway thieves", false), 0, 1, LogType.Discreate);
			JournalLog journalLog2 = new JournalLog(CampaignTime.Now, TORTextHelper.GetTextObject("tor_engineer_quest_log1", "I found the thieves, but they did not have the stolen components. I should return to the Master Engineer with the news.", false), TORTextHelper.GetTextObject("tor_engineer_quest_task1", "Return to the Master Engineer in Nuln", false), 0, 0, LogType.Discreate);
			JournalLog journalLog3 = new JournalLog(CampaignTime.Now, TORTextHelper.GetTextObject("tor_engineer_quest_log2", "It would appear a traitorous Engineer has the stolen parts, the Master Engineer has asked for my help in finding him.", false), TORTextHelper.GetTextObject("tor_engineer_quest_task2", "Track down Goswin and retrieve the stolen components.", false), 0, 1, LogType.Discreate);
			JournalLog journalLog4 = new JournalLog(CampaignTime.Now, TORTextHelper.GetTextObject("tor_engineer_quest_log3", "I have slain Goswin and retrieved the stolen components, I should return to the Master Engineer and let him know.", false), TORTextHelper.GetTextObject("tor_engineer_quest_task3", "Return to the Master Engineer in Nuln", false), 0, 1, LogType.Discreate);
			this._logs.Add(journalLog);
			this._logs.Add(journalLog2);
			this._logs.Add(journalLog3);
			this._logs.Add(journalLog4);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000A158 File Offset: 0x00008358
		public string GetRogueEngineerTemplateID()
		{
			return "tor_engineerquesthero";
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000A170 File Offset: 0x00008370
		private void InitializeQuest()
		{
			this.LoadAllLogs();
			this._task1 = base.AddDiscreteLog(this._logs[0].LogText, this._logs[0].TaskName, 0, 1, null, false);
			this.RogueEngineerLeaderName = new TextObject("{ROGUE_ENGINEER_NAME}", null).ToString();
			this.RogueEngineerDisplayName = GameTexts.FindText("str_quest_tor_engineer", "rogueEngineerParty").ToString();
			this.CultistPartyDisplayName = new TextObject("{tor_quest_engineer_cultist_party_str} Runaway Thieves", null).ToString();
			this.CultistPartyLeaderName = new TextObject("{tor_quest_engineer_cultist_party_leader_str} Runaway Thieves Leader", null).ToString();
			this._currentActiveLog = EngineerQuestStates.Cultisthunt;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000A21C File Offset: 0x0000841C
		public void ResetQuestInCurrentState()
		{
			bool flag = this._currentActiveLog == EngineerQuestStates.Cultisthunt;
			if (flag)
			{
				base.RemoveLog(this._task1);
				this.SpawnQuestParty("tor_bw_cultist_lord_0", "broken_wheel", "forest_bandits", this.CultistPartyLeaderName, this.CultistPartyDisplayName, null);
				this._task1 = base.AddDiscreteLog(this._logs[0].LogText, this._logs[0].TaskName, 0, 1, null, false);
			}
			bool flag2 = this._currentActiveLog == EngineerQuestStates.RogueEngineerhunt;
			if (flag2)
			{
				base.RemoveLog(this._task3);
				this.SpawnQuestParty("tor_engineerquesthero", "empire_deserters_boss_party", "mountain_bandits", this.RogueEngineerLeaderName, this.RogueEngineerDisplayName, null);
				this._task3 = base.AddDiscreteLog(this._logs[2].LogText, this._logs[2].TaskName, 0, 1, null, false);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000A30C File Offset: 0x0000850C
		public override int GetCurrentProgress()
		{
			return (int)this._currentActiveLog;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000A324 File Offset: 0x00008524
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.QuestBattleEnded));
			CampaignEvents.OnAgentJoinedConversationEvent.AddNonSerializedListener(this, new Action<IAgent>(this.SkipDialog));
			CampaignEvents.OnPartyRemovedEvent.AddNonSerializedListener(this, new Action<PartyBase>(this.KillLeaderFromQuestPartyAfterDialog));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.QuestBattleEndedWithFail));
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000A39C File Offset: 0x0000859C
		private void QuestBattleEnded(MapEvent mapEvent)
		{
			bool flag = !mapEvent.IsPlayerMapEvent || !mapEvent.IsFieldBattle;
			if (!flag)
			{
				bool flag2 = mapEvent.PartiesOnSide(mapEvent.PlayerSide.GetOppositeSide()).Any((MapEventParty party) => party.Party.MobileParty == this._targetParty);
				if (flag2)
				{
					this._skipImprisonment = true;
					this.UpdateProgressOnQuest(EngineerQuestStates.None, true);
				}
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A3FC File Offset: 0x000085FC
		private void QuestBattleEndedWithFail(MapEvent mapEvent)
		{
			bool flag = mapEvent.Winner == null;
			if (!flag)
			{
				bool flag2 = !mapEvent.IsPlayerMapEvent || mapEvent.InvolvedParties.All((PartyBase party) => party.MobileParty != this._targetParty);
				if (!flag2)
				{
					bool flag3 = mapEvent.Winner.MissionSide == mapEvent.PlayerSide;
					if (!flag3)
					{
						bool failstate = this._failstate;
						if (!failstate)
						{
							bool flag4 = this._currentActiveLog == EngineerQuestStates.Cultisthunt;
							if (flag4)
							{
								base.RemoveLog(this._task1);
								this._task1 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_engineer_quest_log1_fail", "I failed... I was beaten. I need to return to the Master Engineer with the news.", false), TORTextHelper.GetTextObject("tor_engineer_quest_return_task_text", "Return to the Master Engineer in Nuln", false), 0, 1, null, false);
							}
							bool flag5 = this._currentActiveLog == EngineerQuestStates.RogueEngineerhunt;
							if (flag5)
							{
								base.RemoveLog(this._task3);
								this._task3 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_engineer_quest_log3_fail", "I failed... I was beaten. I need to return to the Master Engineer with the news.", false), TORTextHelper.GetTextObject("tor_engineer_quest_return_task_text", "Return to the Master Engineer in Nuln", false), 0, 1, null, false);
							}
							this._failstate = true;
							DestroyPartyAction.Apply(PartyBase.MainParty, this._targetParty);
						}
					}
				}
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A528 File Offset: 0x00008728
		private void SkipDialog(IAgent agent)
		{
			bool flag = this._targetParty == null;
			if (!flag)
			{
				bool flag2 = !this._targetParty.IsActive;
				if (!flag2)
				{
					bool flag3 = !this._skipImprisonment;
					if (!flag3)
					{
						bool flag4 = Campaign.Current.CurrentConversationContext != ConversationContext.CapturedLord;
						if (!flag4)
						{
							Campaign.Current.ConversationManager.ClearCurrentOptions();
							Campaign.Current.ConversationManager.AddDialogLineMultiAgent("start", "start", "close_window", TORTextHelper.GetTextObject("tor_quest_engineer_cultists_skip", "Your victory here is meaningless...you will never find what we took...", false), () => this._skipImprisonment && this._currentActiveLog == EngineerQuestStates.HandInCultisthunt, new ConversationSentence.OnConsequenceDelegate(this.RemoveSkip), 0, 1, 200, null);
							Campaign.Current.ConversationManager.AddDialogLineMultiAgent("start", "start", "rogueengineer_playerafterbattle", TORTextHelper.GetTextObject("tor_quest_engineer_skip", "You have no idea what you are interfering with...", false), () => this._skipImprisonment && this._currentActiveLog == EngineerQuestStates.HandInRogueEngineerHunt, new ConversationSentence.OnConsequenceDelegate(this.RemoveSkip), 0, 1, 200, null);
						}
					}
				}
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A638 File Offset: 0x00008838
		private void RemoveSkip()
		{
			this._skipImprisonment = false;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A644 File Offset: 0x00008844
		private void KillLeaderFromQuestPartyAfterDialog(PartyBase obj)
		{
			bool flag = obj.MobileParty == this._targetParty;
			if (flag)
			{
				KillCharacterAction.ApplyByRemove(obj.Owner, false, true);
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A674 File Offset: 0x00008874
		protected override void OnStartQuest()
		{
			this.SpawnQuestParty("tor_bw_cultist_lord_0", "broken_wheel", "forest_bandits", this.CultistPartyLeaderName, this.CultistPartyDisplayName, null);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A69C File Offset: 0x0000889C
		public bool CultistQuestIsActive()
		{
			return this._currentActiveLog == EngineerQuestStates.Cultisthunt;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A6B8 File Offset: 0x000088B8
		public bool RogueEngineerQuestPartIsActive()
		{
			return this._currentActiveLog == EngineerQuestStates.RogueEngineerhunt;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A6D4 File Offset: 0x000088D4
		public void UpdateProgressOnQuest(EngineerQuestStates state = EngineerQuestStates.None, bool withProgress = true)
		{
			bool flag = state != EngineerQuestStates.None;
			if (flag)
			{
				this._currentActiveLog = state;
			}
			switch (this._currentActiveLog)
			{
			case EngineerQuestStates.Cultisthunt:
				this._task1.UpdateCurrentProgress(1);
				if (withProgress)
				{
					this._task2 = base.AddDiscreteLog(this._logs[1].LogText, this._logs[1].TaskName, 0, 1, null, false);
				}
				break;
			case EngineerQuestStates.HandInCultisthunt:
				this._task2.UpdateCurrentProgress(1);
				if (withProgress)
				{
					this.SpawnQuestParty("tor_engineerquesthero", "empire_deserters_boss_party", "mountain_bandits", this.RogueEngineerLeaderName, this.RogueEngineerDisplayName, null);
					this._task3 = base.AddDiscreteLog(this._logs[2].LogText, this._logs[2].TaskName, 0, 1, null, false);
				}
				break;
			case EngineerQuestStates.RogueEngineerhunt:
				this._task3.UpdateCurrentProgress(1);
				if (withProgress)
				{
					this._task4 = base.AddDiscreteLog(this._logs[3].LogText, this._logs[3].TaskName, 0, 1, null, false);
				}
				break;
			case EngineerQuestStates.HandInRogueEngineerHunt:
				this._task4.UpdateCurrentProgress(1);
				base.CompleteQuestWithSuccess();
				break;
			}
			if (withProgress)
			{
				this._currentActiveLog++;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A843 File Offset: 0x00008A43
		public void HandInQuest()
		{
			this._task2.UpdateCurrentProgress(1);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A85A File Offset: 0x00008A5A
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A85D File Offset: 0x00008A5D
		protected override void InitializeQuestOnGameLoad()
		{
			this.LoadAllLogs();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A868 File Offset: 0x00008A68
		private void Markers(MobileParty party)
		{
			bool flag = this._targetParty != party;
			if (!flag)
			{
				CampaignEvents.HourlyTickPartyEvent.ClearListeners(this);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A894 File Offset: 0x00008A94
		public static EngineerQuest GetCurrentActiveIfExists()
		{
			EngineerQuest engineerQuest = null;
			bool flag = Campaign.Current.QuestManager.Quests.Any((QuestBase x) => x is EngineerQuest && x.IsOngoing);
			if (flag)
			{
				engineerQuest = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase x) => x is EngineerQuest && x.IsOngoing) as EngineerQuest;
			}
			return engineerQuest;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000A91C File Offset: 0x00008B1C
		private void SpawnQuestParty(string partyLeaderTemplate, string partyTemplate, string factionId, string heroNameOverride = null, string partyNameOverride = null, Settlement spawnLocationOverride = null)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(partyLeaderTemplate);
			IFaction faction = Campaign.Current.Factions.FirstOrDefault((IFaction x) => x.StringId.ToString() == factionId);
			Clan clan = (Clan)faction;
			bool flag = spawnLocationOverride == null;
			Settlement settlement;
			if (flag)
			{
				bool isBanditFaction = clan.IsBanditFaction;
				if (isBanditFaction)
				{
					settlement = Hideout.All.FirstOrDefault((Hideout x) => x.MapFaction == faction).Settlement;
				}
				else
				{
					settlement = Hideout.All.MinBy((Hideout x) => DistanceHelper.FindClosestDistanceFromMobilePartyToSettlement(MobileParty.MainParty, x.Settlement, MobileParty.NavigationType.Default)).Settlement;
				}
			}
			else
			{
				settlement = Settlement.All.FirstOrDefault((Settlement x) => x.Name == spawnLocationOverride.Name);
			}
			TextObject textObject = new TextObject(partyNameOverride, null);
			TextObject textObject2 = new TextObject(heroNameOverride, null);
			Hero hero = HeroCreator.CreateSpecialHero(@object, settlement, clan, null, 45);
			hero.CharacterObject.HiddenInEncyclopedia = true;
			bool flag2 = heroNameOverride != null;
			if (flag2)
			{
				hero.SetName(textObject2, textObject2);
			}
			MobileParty mobileParty = QuestPartyComponent.CreateParty(settlement, hero, clan, partyTemplate);
			bool flag3 = partyNameOverride != null;
			if (flag3)
			{
				mobileParty.Party.SetCustomName(textObject);
			}
			mobileParty.Aggressiveness = 0f;
			mobileParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			base.AddTrackedObject(mobileParty);
			mobileParty.SetPartyUsedByQuest(true);
			this._targetParty = mobileParty;
			List<PartyBase> list = new List<PartyBase>();
			list.Add(this._targetParty.Party);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000AABD File Offset: 0x00008CBD
		protected override void HourlyTick()
		{
		}

		// Token: 0x040000B0 RID: 176
		[SaveableField(1)]
		private EngineerQuestStates _currentActiveLog = EngineerQuestStates.Cultisthunt;

		// Token: 0x040000B1 RID: 177
		[SaveableField(2)]
		private JournalLog _task1 = null;

		// Token: 0x040000B2 RID: 178
		[SaveableField(3)]
		private JournalLog _task2 = null;

		// Token: 0x040000B3 RID: 179
		[SaveableField(4)]
		private JournalLog _task3 = null;

		// Token: 0x040000B4 RID: 180
		[SaveableField(5)]
		private JournalLog _task4 = null;

		// Token: 0x040000B5 RID: 181
		[SaveableField(6)]
		private MobileParty _targetParty = null;

		// Token: 0x040000B6 RID: 182
		[SaveableField(7)]
		private bool _failstate;

		// Token: 0x040000B7 RID: 183
		private bool _skipImprisonment;

		// Token: 0x040000B8 RID: 184
		private string RogueEngineerLeaderName;

		// Token: 0x040000B9 RID: 185
		private const string QuestName = "Runaway Parts";

		// Token: 0x040000BA RID: 186
		private const string CultistFactionId = "forest_bandits";

		// Token: 0x040000BB RID: 187
		private string CultistPartyDisplayName;

		// Token: 0x040000BC RID: 188
		private string CultistPartyLeaderName;

		// Token: 0x040000BD RID: 189
		private const string CultistPartyTemplateId = "broken_wheel";

		// Token: 0x040000BE RID: 190
		private const string CultistLeaderTemplateId = "tor_bw_cultist_lord_0";

		// Token: 0x040000BF RID: 191
		private const string EngineerFactionId = "mountain_bandits";

		// Token: 0x040000C0 RID: 192
		private string RogueEngineerDisplayName;

		// Token: 0x040000C1 RID: 193
		private const string RogueEngineerPartyTemplateId = "empire_deserters_boss_party";

		// Token: 0x040000C2 RID: 194
		private const string RogueEngineerLeaderTemplateId = "tor_engineerquesthero";

		// Token: 0x040000C3 RID: 195
		private List<JournalLog> _logs;

		// Token: 0x0200034B RID: 843
		// (Invoke) Token: 0x06001AFF RID: 6911
		private delegate void InializeVisuals(MobileParty party);
	}
}
