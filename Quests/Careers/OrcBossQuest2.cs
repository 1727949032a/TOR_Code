using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Quests.Careers
{
	// Token: 0x02000060 RID: 96
	public class OrcBossQuest2 : QuestBase
	{
		// Token: 0x0600025A RID: 602 RVA: 0x0000BD60 File Offset: 0x00009F60
		public OrcBossQuest2(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000BE08 File Offset: 0x0000A008
		private void InitializeQuest()
		{
			Hero mainHero = Hero.MainHero;
			this._currentOneHandedSkillLevel = ((mainHero != null) ? mainHero.GetSkillValue(DefaultSkills.OneHanded) : 0);
			Hero mainHero2 = Hero.MainHero;
			this._currentTwoHandedSkillLevel = ((mainHero2 != null) ? mainHero2.GetSkillValue(DefaultSkills.TwoHanded) : 0);
			Hero mainHero3 = Hero.MainHero;
			this._currentPolearmSkillLevel = ((mainHero3 != null) ? mainHero3.GetSkillValue(DefaultSkills.Polearm) : 0);
			this._currentBattlesWon = 0;
			this._currentTournamentWins = 0;
			this._currentBrawlsWon = 0;
			this._currentCitiesCaptured = 0;
			this._currentLordDuels = 0;
			this._currentTeefTransferred = 0;
			this._taskOneHandedSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_onehanded", "Reach {REQUIRED} levels in One-Handed skill", false).SetTextVariable("REQUIRED", 200), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_onehanded", "One-Handed Skill", false), this._currentOneHandedSkillLevel, 200, null, false);
			this._taskTwoHandedSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_twohanded", "Reach {REQUIRED} levels in Two-Handed skill", false).SetTextVariable("REQUIRED", 200), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_twohanded", "Two-Handed Skill", false), this._currentTwoHandedSkillLevel, 200, null, false);
			this._taskPolearmSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_polearm", "Reach {REQUIRED} levels in Polearm skill", false).SetTextVariable("REQUIRED", 200), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_polearm", "Polearm Skill", false), this._currentPolearmSkillLevel, 200, null, false);
			this._taskBattlesWon = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_battles", "Win {REQUIRED} battles", false).SetTextVariable("REQUIRED", 250), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_battles", "Battles Won", false), this._currentBattlesWon, 250, null, false);
			this._taskTournamentWins = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_tournament", "Win {REQUIRED} tournaments", false).SetTextVariable("REQUIRED", 35), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_tournament", "Tournaments", false), this._currentTournamentWins, 35, null, false);
			this._taskBrawlsWon = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_brawls", "Win {REQUIRED} brawls", false).SetTextVariable("REQUIRED", 75), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_brawls", "Brawls Won", false), this._currentBrawlsWon, 75, null, false);
			this._taskCitiesCaptured = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_cities", "Capture {REQUIRED} cities or castles", false).SetTextVariable("REQUIRED", 5), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_cities", "Cities Captured", false), this._currentCitiesCaptured, 5, null, false);
			this._taskLordDuels = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_duels", "Beat {REQUIRED} Lords in duels", false).SetTextVariable("REQUIRED", 12), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_duels", "Lord Duels Won", false), this._currentLordDuels, 12, null, false);
			this._taskTeefTransferred = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest2_log_teef", "Transfer {REQUIRED} worth of loot to teef", false).SetTextVariable("REQUIRED", 500000), TORTextHelper.GetTextObject("tor_orc_boss_quest2_task_teef", "Teef Transferred", false), this._currentTeefTransferred, 500000, null, false);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C104 File Offset: 0x0000A304
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.HeroGainedSkill.AddNonSerializedListener(this, new Action<Hero, SkillObject, int, bool>(this.OnSkillIncreased));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			TORCampaignEvents.Instance.BrawlWon += this.OnBrawlWon;
			TORCampaignEvents.Instance.TournamentWon += this.OnTournamentWon;
			TORCampaignEvents.Instance.TeefTransferred += this.OnTeefTransferred;
			TORCampaignEvents.Instance.LordDuelWon += this.OnLordDuelWon;
			TORCampaignEvents.Instance.PracticeFightWon += this.OnPracticeFightWon;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		private void OnSkillIncreased(Hero hero, SkillObject skill, int skillValueBefore, bool arg4)
		{
			bool flag = hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = skill == DefaultSkills.OneHanded;
				if (flag2)
				{
					this._currentOneHandedSkillLevel = Hero.MainHero.GetSkillValue(DefaultSkills.OneHanded);
					this._taskOneHandedSkill.UpdateCurrentProgress(this._currentOneHandedSkillLevel);
					this.UpdateQuest();
				}
				else
				{
					bool flag3 = skill == DefaultSkills.TwoHanded;
					if (flag3)
					{
						this._currentTwoHandedSkillLevel = Hero.MainHero.GetSkillValue(DefaultSkills.TwoHanded);
						this._taskTwoHandedSkill.UpdateCurrentProgress(this._currentTwoHandedSkillLevel);
						this.UpdateQuest();
					}
					else
					{
						bool flag4 = skill == DefaultSkills.Polearm;
						if (flag4)
						{
							this._currentPolearmSkillLevel = Hero.MainHero.GetSkillValue(DefaultSkills.Polearm);
							this._taskPolearmSkill.UpdateCurrentProgress(this._currentPolearmSkillLevel);
							this.UpdateQuest();
						}
					}
				}
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C2AE File Offset: 0x0000A4AE
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			this._currentBattlesWon++;
			this._taskBattlesWon.UpdateCurrentProgress(this._currentBattlesWon);
			this.UpdateQuest();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = capturerHero == Hero.MainHero && (settlement.IsTown || settlement.IsCastle);
			if (flag)
			{
				this._currentCitiesCaptured++;
				this._taskCitiesCaptured.UpdateCurrentProgress(this._currentCitiesCaptured);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C330 File Offset: 0x0000A530
		private void OnBrawlWon(object sender, BrawlWonEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentBrawlsWon++;
				this._taskBrawlsWon.UpdateCurrentProgress(this._currentBrawlsWon);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C37C File Offset: 0x0000A57C
		private void OnTournamentWon(object sender, TournamentWonEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentTournamentWins += 3;
				this._taskTournamentWins.UpdateCurrentProgress(this._currentTournamentWins);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
		private void OnTeefTransferred(object sender, TeefTransferredEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentTeefTransferred += e.Amount;
				this._taskTeefTransferred.UpdateCurrentProgress(this._currentTeefTransferred);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C418 File Offset: 0x0000A618
		private void OnLordDuelWon(object sender, LordDuelWonEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentLordDuels++;
				this._taskLordDuels.UpdateCurrentProgress(this._currentLordDuels);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C464 File Offset: 0x0000A664
		private void OnPracticeFightWon(object sender, PracticeFightWonEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentTournamentWins++;
				this._taskTournamentWins.UpdateCurrentProgress(this._currentTournamentWins);
				this.UpdateQuest();
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000C4AF File Offset: 0x0000A6AF
		public override string SpecialQuestType
		{
			get
			{
				return "OrcBossQuest2";
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished() && !this._readyToComplete;
			if (flag)
			{
				this._readyToComplete = true;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000C4E8 File Offset: 0x0000A6E8
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000C524 File Offset: 0x0000A724
		protected override void OnCompleteWithSuccess()
		{
			Hero.MainHero.AddAttribute("PlayerOrcBigBoss");
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000C537 File Offset: 0x0000A737
		protected override void SetDialogs()
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000C53A File Offset: 0x0000A73A
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000C540 File Offset: 0x0000A740
		protected override void HourlyTick()
		{
			bool readyToComplete = this._readyToComplete;
			if (readyToComplete)
			{
				base.CompleteQuestWithSuccess();
			}
			else
			{
				this.UpdateQuest();
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000C56C File Offset: 0x0000A76C
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_orc_boss_quest2_title", "Da Path of Da Big Boss", false);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000C57E File Offset: 0x0000A77E
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000C584 File Offset: 0x0000A784
		~OrcBossQuest2()
		{
			TORCampaignEvents.Instance.BrawlWon -= this.OnBrawlWon;
			TORCampaignEvents.Instance.TournamentWon -= this.OnTournamentWon;
			TORCampaignEvents.Instance.TeefTransferred -= this.OnTeefTransferred;
			TORCampaignEvents.Instance.LordDuelWon -= this.OnLordDuelWon;
			TORCampaignEvents.Instance.PracticeFightWon -= this.OnPracticeFightWon;
		}

		// Token: 0x040000E7 RID: 231
		private const int RequiredWeaponSkillLevels = 200;

		// Token: 0x040000E8 RID: 232
		private const int RequiredBattlesWon = 250;

		// Token: 0x040000E9 RID: 233
		private const int RequiredTournamentWins = 35;

		// Token: 0x040000EA RID: 234
		private const int RequiredBrawlsWon = 75;

		// Token: 0x040000EB RID: 235
		private const int RequiredCitiesCaptured = 5;

		// Token: 0x040000EC RID: 236
		private const int RequiredLordDuels = 12;

		// Token: 0x040000ED RID: 237
		private const int RequiredTeefTransferred = 500000;

		// Token: 0x040000EE RID: 238
		[SaveableField(1)]
		private JournalLog _taskOneHandedSkill = null;

		// Token: 0x040000EF RID: 239
		[SaveableField(2)]
		private JournalLog _taskTwoHandedSkill = null;

		// Token: 0x040000F0 RID: 240
		[SaveableField(3)]
		private JournalLog _taskPolearmSkill = null;

		// Token: 0x040000F1 RID: 241
		[SaveableField(4)]
		private JournalLog _taskBattlesWon = null;

		// Token: 0x040000F2 RID: 242
		[SaveableField(5)]
		private JournalLog _taskTournamentWins = null;

		// Token: 0x040000F3 RID: 243
		[SaveableField(6)]
		private JournalLog _taskBrawlsWon = null;

		// Token: 0x040000F4 RID: 244
		[SaveableField(7)]
		private JournalLog _taskCitiesCaptured = null;

		// Token: 0x040000F5 RID: 245
		[SaveableField(8)]
		private JournalLog _taskLordDuels = null;

		// Token: 0x040000F6 RID: 246
		[SaveableField(9)]
		private JournalLog _taskTeefTransferred = null;

		// Token: 0x040000F7 RID: 247
		[SaveableField(10)]
		private int _currentOneHandedSkillLevel = 0;

		// Token: 0x040000F8 RID: 248
		[SaveableField(11)]
		private int _currentTwoHandedSkillLevel = 0;

		// Token: 0x040000F9 RID: 249
		[SaveableField(12)]
		private int _currentPolearmSkillLevel = 0;

		// Token: 0x040000FA RID: 250
		[SaveableField(13)]
		private int _currentBattlesWon = 0;

		// Token: 0x040000FB RID: 251
		[SaveableField(14)]
		private int _currentTournamentWins = 0;

		// Token: 0x040000FC RID: 252
		[SaveableField(15)]
		private int _currentBrawlsWon = 0;

		// Token: 0x040000FD RID: 253
		[SaveableField(16)]
		private int _currentCitiesCaptured = 0;

		// Token: 0x040000FE RID: 254
		[SaveableField(17)]
		private int _currentLordDuels = 0;

		// Token: 0x040000FF RID: 255
		[SaveableField(18)]
		private int _currentTeefTransferred = 0;

		// Token: 0x04000100 RID: 256
		[SaveableField(19)]
		private bool _readyToComplete = false;
	}
}
