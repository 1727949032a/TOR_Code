using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Utilities;

namespace TOR_Core.Quests.Careers
{
	// Token: 0x0200005F RID: 95
	public class OrcBossQuest1 : QuestBase
	{
		// Token: 0x06000247 RID: 583 RVA: 0x0000B63C File Offset: 0x0000983C
		public OrcBossQuest1(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000B6C8 File Offset: 0x000098C8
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
			this._currentTeefTransferred = 0;
			this._currentBrawlsWon = 0;
			this._taskOneHandedSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_onehanded", "Reach {REQUIRED} levels in One-Handed skill", false).SetTextVariable("REQUIRED", 125), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_onehanded", "One-Handed Skill", false), this._currentOneHandedSkillLevel, 125, null, false);
			this._taskTwoHandedSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_twohanded", "Reach {REQUIRED} levels in Two-Handed skill", false).SetTextVariable("REQUIRED", 125), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_twohanded", "Two-Handed Skill", false), this._currentTwoHandedSkillLevel, 125, null, false);
			this._taskPolearmSkill = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_polearm", "Reach {REQUIRED} levels in Polearm skill", false).SetTextVariable("REQUIRED", 125), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_polearm", "Polearm Skill", false), this._currentPolearmSkillLevel, 125, null, false);
			this._taskBattlesWon = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_battles", "Win {REQUIRED} battles", false).SetTextVariable("REQUIRED", 50), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_battles", "Battles Won", false), this._currentBattlesWon, 50, null, false);
			this._taskTournamentWins = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_tournament", "Win {REQUIRED} tournaments", false).SetTextVariable("REQUIRED", 15), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_tournament", "Tournaments", false), this._currentTournamentWins, 15, null, false);
			this._taskTeefTransferred = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_teef", "Transfer {REQUIRED} worth of loot to teef", false).SetTextVariable("REQUIRED", 150000), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_teef", "Teef Transferred", false), this._currentTeefTransferred, 150000, null, false);
			this._taskBrawlsWon = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_boss_quest1_log_brawls", "Win {REQUIRED} brawls", false).SetTextVariable("REQUIRED", 25), TORTextHelper.GetTextObject("tor_orc_boss_quest1_task_brawls", "Brawls Won", false), this._currentBrawlsWon, 25, null, false);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B91C File Offset: 0x00009B1C
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.HeroGainedSkill.AddNonSerializedListener(this, new Action<Hero, SkillObject, int, bool>(this.OnSkillIncreased));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			TORCampaignEvents.Instance.BrawlWon += this.OnBrawlWon;
			TORCampaignEvents.Instance.TournamentWon += this.OnTournamentWon;
			TORCampaignEvents.Instance.TeefTransferred += this.OnTeefTransferred;
			TORCampaignEvents.Instance.PracticeFightWon += this.OnPracticeFightWon;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000B9C0 File Offset: 0x00009BC0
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

		// Token: 0x0600024B RID: 587 RVA: 0x0000BA9A File Offset: 0x00009C9A
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			this._currentBattlesWon++;
			this._taskBattlesWon.UpdateCurrentProgress(this._currentBattlesWon);
			this.UpdateQuest();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000BAC4 File Offset: 0x00009CC4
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

		// Token: 0x0600024D RID: 589 RVA: 0x0000BB10 File Offset: 0x00009D10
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

		// Token: 0x0600024E RID: 590 RVA: 0x0000BB5C File Offset: 0x00009D5C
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

		// Token: 0x0600024F RID: 591 RVA: 0x0000BBAC File Offset: 0x00009DAC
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000BBF7 File Offset: 0x00009DF7
		public override string SpecialQuestType
		{
			get
			{
				return "OrcBossQuest1";
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000BC00 File Offset: 0x00009E00
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished() && !this._readyToComplete;
			if (flag)
			{
				this._readyToComplete = true;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000BC30 File Offset: 0x00009E30
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000BC6C File Offset: 0x00009E6C
		protected override void OnCompleteWithSuccess()
		{
			Hero.MainHero.AddAttribute("PlayerOrcBoss");
			InkStoryManager.OpenStory("OrcBossQuest2", null);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000BC8B File Offset: 0x00009E8B
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000BC8E File Offset: 0x00009E8E
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000BC94 File Offset: 0x00009E94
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_orc_boss_quest1_title", "Da Path of Da Boss", false);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000BCD2 File Offset: 0x00009ED2
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		~OrcBossQuest1()
		{
			TORCampaignEvents.Instance.BrawlWon -= this.OnBrawlWon;
			TORCampaignEvents.Instance.TournamentWon -= this.OnTournamentWon;
			TORCampaignEvents.Instance.TeefTransferred -= this.OnTeefTransferred;
			TORCampaignEvents.Instance.PracticeFightWon -= this.OnPracticeFightWon;
		}

		// Token: 0x040000D3 RID: 211
		private const int RequiredWeaponSkillLevels = 125;

		// Token: 0x040000D4 RID: 212
		private const int RequiredBattlesWon = 50;

		// Token: 0x040000D5 RID: 213
		private const int RequiredTournamentWins = 15;

		// Token: 0x040000D6 RID: 214
		private const int RequiredTeefTransferred = 150000;

		// Token: 0x040000D7 RID: 215
		private const int RequiredBrawlsWon = 25;

		// Token: 0x040000D8 RID: 216
		[SaveableField(1)]
		private JournalLog _taskOneHandedSkill = null;

		// Token: 0x040000D9 RID: 217
		[SaveableField(2)]
		private JournalLog _taskTwoHandedSkill = null;

		// Token: 0x040000DA RID: 218
		[SaveableField(3)]
		private JournalLog _taskPolearmSkill = null;

		// Token: 0x040000DB RID: 219
		[SaveableField(4)]
		private JournalLog _taskBattlesWon = null;

		// Token: 0x040000DC RID: 220
		[SaveableField(5)]
		private JournalLog _taskTournamentWins = null;

		// Token: 0x040000DD RID: 221
		[SaveableField(6)]
		private JournalLog _taskTeefTransferred = null;

		// Token: 0x040000DE RID: 222
		[SaveableField(7)]
		private JournalLog _taskBrawlsWon = null;

		// Token: 0x040000DF RID: 223
		[SaveableField(8)]
		private int _currentOneHandedSkillLevel = 0;

		// Token: 0x040000E0 RID: 224
		[SaveableField(9)]
		private int _currentTwoHandedSkillLevel = 0;

		// Token: 0x040000E1 RID: 225
		[SaveableField(10)]
		private int _currentPolearmSkillLevel = 0;

		// Token: 0x040000E2 RID: 226
		[SaveableField(11)]
		private int _currentBattlesWon = 0;

		// Token: 0x040000E3 RID: 227
		[SaveableField(12)]
		private int _currentTournamentWins = 0;

		// Token: 0x040000E4 RID: 228
		[SaveableField(13)]
		private int _currentTeefTransferred = 0;

		// Token: 0x040000E5 RID: 229
		[SaveableField(14)]
		private int _currentBrawlsWon = 0;

		// Token: 0x040000E6 RID: 230
		[SaveableField(15)]
		private bool _readyToComplete = false;
	}
}
