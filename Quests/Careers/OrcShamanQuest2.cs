using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Quests.Careers
{
	// Token: 0x02000062 RID: 98
	public class OrcShamanQuest2 : QuestBase
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		public OrcShamanQuest2(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		private void InitializeQuest()
		{
			Hero mainHero = Hero.MainHero;
			this._currentSpellcraftLevel = ((mainHero != null) ? mainHero.GetSkillValue(TORSkills.Spellcraft) : 0);
			Hero mainHero2 = Hero.MainHero;
			this._currentFaithLevel = ((mainHero2 != null) ? mainHero2.GetSkillValue(TORSkills.Faith) : 0);
			this._currentEnchantsLearned = Hero.MainHero.GetExtendedInfo().KnownEnchantmentBlueprints.Count;
			this._currentTeefTransferred = 0;
			this._currentCitiesCaptured = 0;
			this._taskSpellcraft = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_spellcraft", "Reach {REQUIRED} levels in Spellcraft skill", false).SetTextVariable("REQUIRED", 225), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_spellcraft", "Spellcraft Skill", false), this._currentSpellcraftLevel, 225, null, false);
			this._taskFaith = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_faith", "Reach {REQUIRED} levels in Faith skill", false).SetTextVariable("REQUIRED", 150), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_faith", "Faith Skill", false), this._currentFaithLevel, 150, null, false);
			this._taskEnchantsLearned = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_enchants", "Learn {REQUIRED} Orc enchantments total", false).SetTextVariable("REQUIRED", 10), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_enchants", "Enchantments Learned", false), this._currentEnchantsLearned, 10, null, false);
			this._taskTeefTransferred = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_teef", "Transfer {REQUIRED} worth of loot to teef total", false).SetTextVariable("REQUIRED", 250000), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_teef", "Teef Transferred", false), this._currentTeefTransferred, 250000, null, false);
			this._taskCitiesCaptured = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_cities", "Capture {REQUIRED} cities or castles", false).SetTextVariable("REQUIRED", 5), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_cities", "Cities Captured", false), this._currentCitiesCaptured, 5, null, false);
			this._taskShrinesLooted = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest2_log_shrines", "Loot {REQUIRED} shrines total", false).SetTextVariable("REQUIRED", 30), TORTextHelper.GetTextObject("tor_orc_shaman_quest2_task_shrines", "Shrines Looted", false), this._currentShrinesLooted, 30, null, false);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000CF38 File Offset: 0x0000B138
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			CampaignEvents.HeroGainedSkill.AddNonSerializedListener(this, new Action<Hero, SkillObject, int, bool>(this.OnSkillIncreased));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			TORCampaignEvents.Instance.TeefTransferred += this.OnTeefTransferred;
			TORCampaignEvents.Instance.EnchantmentLearned += this.OnEnchantmentLearned;
			TORCampaignEvents.Instance.ShrineLooted += this.OnShrineLooted;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		private void OnSkillIncreased(Hero hero, SkillObject skill, int skillValueBefore, bool arg4)
		{
			bool flag = hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = skill == TORSkills.Spellcraft;
				if (flag2)
				{
					this._currentSpellcraftLevel = Hero.MainHero.GetSkillValue(TORSkills.Spellcraft);
					this._taskSpellcraft.UpdateCurrentProgress(this._currentSpellcraftLevel);
					this.UpdateQuest();
				}
				else
				{
					bool flag3 = skill == TORSkills.Faith;
					if (flag3)
					{
						this._currentFaithLevel = Hero.MainHero.GetSkillValue(TORSkills.Faith);
						this._taskFaith.UpdateCurrentProgress(this._currentFaithLevel);
						this.UpdateQuest();
					}
				}
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000D060 File Offset: 0x0000B260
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

		// Token: 0x06000287 RID: 647 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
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

		// Token: 0x06000288 RID: 648 RVA: 0x0000D108 File Offset: 0x0000B308
		private void OnEnchantmentLearned(object sender, EnchantmentLearnedEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentEnchantsLearned++;
				this._taskEnchantsLearned.UpdateCurrentProgress(this._currentEnchantsLearned);
				this.UpdateQuest();
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000D154 File Offset: 0x0000B354
		private void OnShrineLooted(object sender, ShrineLootedEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				this._currentShrinesLooted++;
				this._taskShrinesLooted.UpdateCurrentProgress(this._currentShrinesLooted);
				this.UpdateQuest();
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000D19F File Offset: 0x0000B39F
		public override string SpecialQuestType
		{
			get
			{
				return "OrcShamanQuest2";
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished() && !this._readyToComplete;
			if (flag)
			{
				this._readyToComplete = true;
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000D214 File Offset: 0x0000B414
		protected override void OnCompleteWithSuccess()
		{
			Hero.MainHero.AddAttribute("PlayerOrcShamanTier3");
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000D227 File Offset: 0x0000B427
		protected override void SetDialogs()
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000D22A File Offset: 0x0000B42A
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000D230 File Offset: 0x0000B430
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000D25C File Offset: 0x0000B45C
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_orc_shaman_quest2_title", "Great Shaman Lord", false);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000D26E File Offset: 0x0000B46E
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D274 File Offset: 0x0000B474
		~OrcShamanQuest2()
		{
			TORCampaignEvents.Instance.TeefTransferred -= this.OnTeefTransferred;
			TORCampaignEvents.Instance.EnchantmentLearned -= this.OnEnchantmentLearned;
			TORCampaignEvents.Instance.ShrineLooted -= this.OnShrineLooted;
		}

		// Token: 0x04000113 RID: 275
		private const int RequiredSpellcraftSkillLevels = 225;

		// Token: 0x04000114 RID: 276
		private const int RequiredFaithSkillLevels = 150;

		// Token: 0x04000115 RID: 277
		private const int RequiredEnchantsLearned = 10;

		// Token: 0x04000116 RID: 278
		private const int RequiredTeefTransferred = 250000;

		// Token: 0x04000117 RID: 279
		private const int RequiredCitiesCaptured = 5;

		// Token: 0x04000118 RID: 280
		private const int RequiredShrinesLooted = 30;

		// Token: 0x04000119 RID: 281
		[SaveableField(1)]
		private JournalLog _taskSpellcraft = null;

		// Token: 0x0400011A RID: 282
		[SaveableField(2)]
		private JournalLog _taskFaith = null;

		// Token: 0x0400011B RID: 283
		[SaveableField(3)]
		private JournalLog _taskEnchantsLearned = null;

		// Token: 0x0400011C RID: 284
		[SaveableField(4)]
		private JournalLog _taskTeefTransferred = null;

		// Token: 0x0400011D RID: 285
		[SaveableField(5)]
		private JournalLog _taskCitiesCaptured = null;

		// Token: 0x0400011E RID: 286
		[SaveableField(6)]
		private JournalLog _taskShrinesLooted = null;

		// Token: 0x0400011F RID: 287
		[SaveableField(7)]
		private int _currentSpellcraftLevel = 0;

		// Token: 0x04000120 RID: 288
		[SaveableField(8)]
		private int _currentFaithLevel = 0;

		// Token: 0x04000121 RID: 289
		[SaveableField(9)]
		private int _currentEnchantsLearned = 0;

		// Token: 0x04000122 RID: 290
		[SaveableField(10)]
		private int _currentTeefTransferred = 0;

		// Token: 0x04000123 RID: 291
		[SaveableField(11)]
		private int _currentCitiesCaptured = 0;

		// Token: 0x04000124 RID: 292
		[SaveableField(12)]
		private int _currentShrinesLooted = 0;

		// Token: 0x04000125 RID: 293
		[SaveableField(13)]
		private bool _readyToComplete = false;
	}
}
