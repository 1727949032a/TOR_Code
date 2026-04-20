using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Quests
{
	// Token: 0x0200005D RID: 93
	public class SpecializeLoreQuest : QuestBase
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000B151 File Offset: 0x00009351
		public override TextObject Title
		{
			get
			{
				return this._title;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000B159 File Offset: 0x00009359
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000B15C File Offset: 0x0000935C
		public override string SpecialQuestType
		{
			get
			{
				return "SpecializeLoreQuest";
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000B163 File Offset: 0x00009363
		public bool Task1Complete
		{
			get
			{
				return this._task1.HasBeenCompleted();
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000B170 File Offset: 0x00009370
		public SpecializeLoreQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.SetLogs();
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000B1BC File Offset: 0x000093BC
		protected override void HourlyTick()
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000B1BF File Offset: 0x000093BF
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000B1C2 File Offset: 0x000093C2
		protected override void SetDialogs()
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000B1C5 File Offset: 0x000093C5
		private void SetLogs()
		{
			this._task1 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_specialize_lore_quest_task1", "Use magic 5 times.", false), TORTextHelper.GetTextObject("tor_specialize_lore_quest_task1_counter", "Number of casts", false), this._numberOfCasts, 5, null, false);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000B200 File Offset: 0x00009400
		public void IncrementCast()
		{
			this._numberOfCasts++;
			bool flag = !this._task1.HasBeenCompleted();
			if (flag)
			{
				this._task1.UpdateCurrentProgress(this._numberOfCasts);
			}
			this.CheckCondition();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000B248 File Offset: 0x00009448
		private void CheckCondition()
		{
			bool flag = this._task1.HasBeenCompleted() && this._task2 == null;
			if (flag)
			{
				this._task2 = base.AddLog(TORTextHelper.GetTextObject("tor_specialize_lore_quest_task1_finish", "Visit a spell trainer to specialize in a lore.", false), false);
			}
		}

		// Token: 0x040000CF RID: 207
		[SaveableField(1)]
		private int _numberOfCasts = 0;

		// Token: 0x040000D0 RID: 208
		[SaveableField(2)]
		private JournalLog _task1 = null;

		// Token: 0x040000D1 RID: 209
		[SaveableField(3)]
		private JournalLog _task2 = null;

		// Token: 0x040000D2 RID: 210
		[SaveableField(4)]
		private TextObject _title = TORTextHelper.GetTextObject("tor_quest_specialize_lore_title", "Practice Spellcasting", false);
	}
}
