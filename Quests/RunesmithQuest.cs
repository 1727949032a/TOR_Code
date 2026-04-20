using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.CampaignMechanics.Menagery;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Quests
{
	// Token: 0x02000057 RID: 87
	public class RunesmithQuest : QuestBase
	{
		// Token: 0x060001EA RID: 490 RVA: 0x00009D74 File Offset: 0x00007F74
		public RunesmithQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00009DA0 File Offset: 0x00007FA0
		private void InitializeQuest()
		{
			int count = Hero.MainHero.GetExtendedInfo().KnownEnchantmentBlueprints.Count;
			OathGoldBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<OathGoldBehavior>();
			bool flag = campaignBehavior != null;
			if (flag)
			{
				this._currentContracts = campaignBehavior.CraftingOrdersCompleted;
			}
			this._task1 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runesmith_quest_log_contracts", "Finish {REQUIRED} smithing contracts.", false).SetTextVariable("REQUIRED", 15), TORTextHelper.GetTextObject("tor_runesmith_quest_task_contracts", "Contracts", false), this._currentContracts, 15, null, false);
			this._task2 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runesmith_quest_log_runes", "Learn {REQUIRED} runes.", false).SetTextVariable("REQUIRED", 7), TORTextHelper.GetTextObject("tor_runesmith_quest_task_runes", "Runes", false), count, 7, null, false);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00009E63 File Offset: 0x00008063
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.OnCraftingOrderCompletedEvent.AddNonSerializedListener(this, new Action<Town, CraftingOrder, ItemObject, Hero>(this.CraftingOrderCompleted));
			TORCampaignEvents.Instance.EnchantmentLearned += this.RuneLearned;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00009E9C File Offset: 0x0000809C
		private void RuneLearned(object sender, EnchantmentLearnedEventArgs enchantmentLearnedEventArgs)
		{
			int currentProgress = this._task2.CurrentProgress;
			this._task2.UpdateCurrentProgress(currentProgress + 1);
			this.UpdateQuest();
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00009ECC File Offset: 0x000080CC
		public override string SpecialQuestType
		{
			get
			{
				return "RunesmithQuest";
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009ED4 File Offset: 0x000080D4
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished();
			if (flag)
			{
				base.AddLog(TORTextHelper.GetTextObject("tor_runesmith_quest_log_complete", "Talk to the rune smith", false), false);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009F08 File Offset: 0x00008108
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009F44 File Offset: 0x00008144
		private void CraftingOrderCompleted(Town town, CraftingOrder order, ItemObject resultItem, Hero hero)
		{
			int currentProgress = this._task1.CurrentProgress;
			this._task1.UpdateCurrentProgress(currentProgress + 1);
			this.UpdateQuest();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00009F74 File Offset: 0x00008174
		protected override void SetDialogs()
		{
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009F77 File Offset: 0x00008177
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009F7A File Offset: 0x0000817A
		protected override void HourlyTick()
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00009F7D File Offset: 0x0000817D
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_runesmith_quest_title", "Runesmith Quest", false);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00009F8F File Offset: 0x0000818F
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009F94 File Offset: 0x00008194
		~RunesmithQuest()
		{
			TORCampaignEvents.Instance.EnchantmentLearned -= this.RuneLearned;
		}

		// Token: 0x040000AB RID: 171
		[SaveableField(1)]
		private JournalLog _task1 = null;

		// Token: 0x040000AC RID: 172
		[SaveableField(2)]
		private JournalLog _task2 = null;

		// Token: 0x040000AD RID: 173
		[SaveableField(3)]
		private int _currentContracts = 0;

		// Token: 0x040000AE RID: 174
		public const int RUNESMITHQUEST1REQUIREDCRAFTINGORDERS = 15;

		// Token: 0x040000AF RID: 175
		public const int RUNESMITHQUEST1REQUIREDKNOWNRUNES = 7;
	}
}
