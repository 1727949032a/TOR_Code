using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.CampaignMechanics.Menagery;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Quests
{
	// Token: 0x02000056 RID: 86
	public class RunelordQuest : QuestBase
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00009864 File Offset: 0x00007A64
		public RunelordQuest(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000098B8 File Offset: 0x00007AB8
		private void InitializeQuest()
		{
			int count = Hero.MainHero.GetExtendedInfo().KnownEnchantmentBlueprints.Count;
			OathGoldBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<OathGoldBehavior>();
			bool flag = campaignBehavior == null;
			if (!flag)
			{
				int num = 0;
				using (List<string>.Enumerator enumerator = Hero.MainHero.GetExtendedInfo().AcquiredAbilities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string abilityID = enumerator.Current;
						AbilityTemplate abilityTemplate = AbilityFactory.GetAllTemplates().FirstOrDefault((AbilityTemplate x) => x.StringID == abilityID);
						bool flag2 = abilityTemplate == null;
						if (!flag2)
						{
							bool flag3 = abilityTemplate.BelongsToLoreID == "RuneMagic";
							if (flag3)
							{
								num++;
							}
						}
					}
				}
				this._currentAbilities = num;
				int runeSmithReputation = campaignBehavior.RuneSmithReputation;
				this._currentContracts = campaignBehavior.CraftingOrdersCompleted - 15;
				this._task1 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runelord_quest_log_abilities", "Learn {REQUIRED} Rune abilities of the Anvil of Doom.", false).SetTextVariable("REQUIRED", 3), TORTextHelper.GetTextObject("tor_runelord_quest_task_abilities", "Rune Magic", false), this._currentAbilities, 3, null, false);
				this._task2 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runelord_quest_log_runes", "Learn {REQUIRED} runes.", false).SetTextVariable("REQUIRED", 22), TORTextHelper.GetTextObject("tor_runelord_quest_task_runes", "Runes", false), count, 22, null, false);
				this._task3 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runelord_quest_log_contracts", "Finish up {REQUIRED} smithing contracts.", false).SetTextVariable("REQUIRED", 20), TORTextHelper.GetTextObject("tor_runelord_quest_task_contracts", "Contracts", false), this._currentContracts, 20, null, false);
				this._task4 = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_runelord_quest_log_reputation", "Reach Respected with the Runesmith Guild.", false), TORTextHelper.GetTextObject("tor_runelord_quest_task_reputation", "Reputation", false), runeSmithReputation, 2000, null, false);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00009AA4 File Offset: 0x00007CA4
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.OnCraftingOrderCompletedEvent.AddNonSerializedListener(this, new Action<Town, CraftingOrder, ItemObject, Hero>(this.CraftingOrderCompleted));
			TORCampaignEvents.Instance.EnchantmentLearned += this.RuneLearned;
			TORCampaignEvents.Instance.AbilityLearned += this.AbilityLearned;
			TORCampaignEvents.Instance.OathLevelChanged += this.OathLevelChanged;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00009B18 File Offset: 0x00007D18
		private void OathLevelChanged(object sender, OathLevelChangedEventArgs e)
		{
			bool flag = e.Guild != "runesmith";
			if (!flag)
			{
				int newValue = e.NewValue;
				this._currentReputation = newValue;
				this._task4.UpdateCurrentProgress(this._currentReputation);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00009B5C File Offset: 0x00007D5C
		private void AbilityLearned(object sender, AbilitylearnedEventArgs e)
		{
			Hero hero = e.Hero;
			bool flag = hero != Hero.MainHero;
			if (!flag)
			{
				AbilityTemplate abilityTemplate = AbilityFactory.GetAllTemplates().FirstOrDefault((AbilityTemplate x) => x.StringID == e.AbilityId);
				bool flag2 = abilityTemplate == null;
				if (!flag2)
				{
					bool flag3 = abilityTemplate.BelongsToLoreID == "RuneMagic";
					if (flag3)
					{
						this._currentAbilities++;
					}
					this._task1.UpdateCurrentProgress(this._currentAbilities);
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00009BF0 File Offset: 0x00007DF0
		private void RuneLearned(object sender, EnchantmentLearnedEventArgs enchantmentLearnedEventArgs)
		{
			int currentProgress = this._task2.CurrentProgress;
			this._task2.UpdateCurrentProgress(currentProgress + 1);
			this.UpdateQuest();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00009C20 File Offset: 0x00007E20
		public override string SpecialQuestType
		{
			get
			{
				return "RunelordQuest";
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00009C28 File Offset: 0x00007E28
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished();
			if (flag)
			{
				bool flag2 = base.JournalEntries.Count < 5;
				if (flag2)
				{
					base.AddLog(TORTextHelper.GetTextObject("tor_runelord_quest_log_complete", "Talk to the rune smith", false), false);
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00009C70 File Offset: 0x00007E70
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00009CAC File Offset: 0x00007EAC
		private void CraftingOrderCompleted(Town town, CraftingOrder order, ItemObject resultItem, Hero hero)
		{
			int currentProgress = this._task3.CurrentProgress;
			this._task3.UpdateCurrentProgress(currentProgress + 1);
			this.UpdateQuest();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00009CDC File Offset: 0x00007EDC
		protected override void SetDialogs()
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00009CDF File Offset: 0x00007EDF
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00009CE2 File Offset: 0x00007EE2
		protected override void HourlyTick()
		{
			this.UpdateQuest();
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00009CEC File Offset: 0x00007EEC
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_runelord_quest_title", "Runelord Quest", false);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00009CFE File Offset: 0x00007EFE
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00009D04 File Offset: 0x00007F04
		~RunelordQuest()
		{
			TORCampaignEvents.Instance.EnchantmentLearned -= this.RuneLearned;
			TORCampaignEvents.Instance.AbilityLearned -= this.AbilityLearned;
			TORCampaignEvents.Instance.OathLevelChanged -= this.OathLevelChanged;
		}

		// Token: 0x040000A1 RID: 161
		[SaveableField(1)]
		private JournalLog _task1 = null;

		// Token: 0x040000A2 RID: 162
		[SaveableField(2)]
		private JournalLog _task2 = null;

		// Token: 0x040000A3 RID: 163
		[SaveableField(3)]
		private JournalLog _task3 = null;

		// Token: 0x040000A4 RID: 164
		[SaveableField(4)]
		private JournalLog _task4 = null;

		// Token: 0x040000A5 RID: 165
		[SaveableField(5)]
		private int _currentContracts = 0;

		// Token: 0x040000A6 RID: 166
		[SaveableField(6)]
		private int _currentAbilities = 0;

		// Token: 0x040000A7 RID: 167
		[SaveableField(7)]
		private int _currentReputation = 0;

		// Token: 0x040000A8 RID: 168
		public const int RUNELORDQUEST2REQUIREDCRAFTINGORDERS = 20;

		// Token: 0x040000A9 RID: 169
		public const int RUNELORDQUEST2REQUIREDKNOWNRUNES = 22;

		// Token: 0x040000AA RID: 170
		public const int RUNELORDQUEST2REQUIREDLEARNEDABILITIES = 3;
	}
}
