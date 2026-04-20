using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Utilities;

namespace TOR_Core.Quests.Careers
{
	// Token: 0x02000061 RID: 97
	public class OrcShamanQuest1 : QuestBase
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000C620 File Offset: 0x0000A820
		public OrcShamanQuest1(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
			: base(questId, questGiver, duration, rewardGold)
		{
			this.InitializeQuest();
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000C69C File Offset: 0x0000A89C
		private void InitializeQuest()
		{
			this._taskPrayAtShrine = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_pray", "Pray at a Shrine of Gork or Mork", false), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_pray", "Shrine Prayer", false), 0, 1, null, false);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		private void RevealMainQuestTasks()
		{
			Hero mainHero = Hero.MainHero;
			this._currentSpellcraftLevel = ((mainHero != null) ? mainHero.GetSkillValue(TORSkills.Spellcraft) : 0);
			Hero mainHero2 = Hero.MainHero;
			this._currentFaithLevel = ((mainHero2 != null) ? mainHero2.GetSkillValue(TORSkills.Faith) : 0);
			this._currentEnchantsLearned = 0;
			this._currentTeefTransferred = 0;
			this._taskSpellcraft = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_spellcraft", "Reach {REQUIRED} levels in Spellcraft skill", false).SetTextVariable("REQUIRED", 150), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_spellcraft", "Spellcraft Skill", false), this._currentSpellcraftLevel, 150, null, false);
			this._taskFaith = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_faith", "Reach {REQUIRED} levels in Faith skill", false).SetTextVariable("REQUIRED", 100), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_faith", "Faith Skill", false), this._currentFaithLevel, 100, null, false);
			this._taskEnchantsLearned = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_enchants", "Learn {REQUIRED} Orc enchantments", false).SetTextVariable("REQUIRED", 5), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_enchants", "Enchantments Learned", false), this._currentEnchantsLearned, 5, null, false);
			this._taskTeefTransferred = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_teef", "Transfer {REQUIRED} worth of loot to teef", false).SetTextVariable("REQUIRED", 125000), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_teef", "Teef Transferred", false), this._currentTeefTransferred, 125000, null, false);
			this._taskShrinesLooted = base.AddDiscreteLog(TORTextHelper.GetTextObject("tor_orc_shaman_quest1_log_shrines", "Loot {REQUIRED} shrines", false).SetTextVariable("REQUIRED", 15), TORTextHelper.GetTextObject("tor_orc_shaman_quest1_task_shrines", "Shrines Looted", false), this._currentShrinesLooted, 15, null, false);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000C878 File Offset: 0x0000AA78
		protected override void RegisterEvents()
		{
			base.RegisterEvents();
			TORCampaignEvents.Instance.ShrinePrayer += this.OnShrinePrayer;
			CampaignEvents.HeroGainedSkill.AddNonSerializedListener(this, new Action<Hero, SkillObject, int, bool>(this.OnSkillIncreased));
			TORCampaignEvents.Instance.TeefTransferred += this.OnTeefTransferred;
			TORCampaignEvents.Instance.EnchantmentLearned += this.OnEnchantmentLearned;
			TORCampaignEvents.Instance.ShrineLooted += this.OnShrineLooted;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000C904 File Offset: 0x0000AB04
		private void OnShrinePrayer(object sender, ShrinePrayerEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = e.Religion.Culture.StringId != "aserai";
				if (!flag2)
				{
					bool hasPrayedAtShrine = this._hasPrayedAtShrine;
					if (!hasPrayedAtShrine)
					{
						this._hasPrayedAtShrine = true;
						this._taskPrayAtShrine.UpdateCurrentProgress(1);
						InkStoryManager.OpenStory("OrcShamanQuest1InitialVision", null);
						this.RevealMainQuestTasks();
						this.UpdateQuest();
					}
				}
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000C984 File Offset: 0x0000AB84
		private void OnSkillIncreased(Hero hero, SkillObject skill, int skillValueBefore, bool arg4)
		{
			bool flag = hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = !this._hasPrayedAtShrine;
				if (!flag2)
				{
					bool flag3 = skill == TORSkills.Spellcraft;
					if (flag3)
					{
						this._currentSpellcraftLevel = Hero.MainHero.GetSkillValue(TORSkills.Spellcraft);
						this._taskSpellcraft.UpdateCurrentProgress(this._currentSpellcraftLevel);
						this.UpdateQuest();
					}
					else
					{
						bool flag4 = skill == TORSkills.Faith;
						if (flag4)
						{
							this._currentFaithLevel = Hero.MainHero.GetSkillValue(TORSkills.Faith);
							this._taskFaith.UpdateCurrentProgress(this._currentFaithLevel);
							this.UpdateQuest();
						}
					}
				}
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CA30 File Offset: 0x0000AC30
		private void OnTeefTransferred(object sender, TeefTransferredEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = !this._hasPrayedAtShrine;
				if (!flag2)
				{
					this._currentTeefTransferred += e.Amount;
					this._taskTeefTransferred.UpdateCurrentProgress(this._currentTeefTransferred);
					this.UpdateQuest();
				}
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CA90 File Offset: 0x0000AC90
		private void OnEnchantmentLearned(object sender, EnchantmentLearnedEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = !this._hasPrayedAtShrine;
				if (!flag2)
				{
					this._currentEnchantsLearned++;
					this._taskEnchantsLearned.UpdateCurrentProgress(this._currentEnchantsLearned);
					this.UpdateQuest();
				}
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		private void OnShrineLooted(object sender, ShrineLootedEventArgs e)
		{
			bool flag = e.Hero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = !this._hasPrayedAtShrine;
				if (!flag2)
				{
					this._currentShrinesLooted++;
					this._taskShrinesLooted.UpdateCurrentProgress(this._currentShrinesLooted);
					this.UpdateQuest();
				}
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000CB46 File Offset: 0x0000AD46
		public override string SpecialQuestType
		{
			get
			{
				return "OrcShamanQuest1";
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000CB50 File Offset: 0x0000AD50
		private void UpdateQuest()
		{
			bool flag = this.AreAllTasksFinished() && !this._readyToComplete;
			if (flag)
			{
				this._readyToComplete = true;
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000CB80 File Offset: 0x0000AD80
		private bool AreAllTasksFinished()
		{
			return base.JournalEntries.All((JournalLog entry) => entry.HasBeenCompleted());
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000CBBC File Offset: 0x0000ADBC
		protected override void OnCompleteWithSuccess()
		{
			Hero.MainHero.AddAttribute("PlayerOrcShamanTier2");
			InkStoryManager.OpenStory("OrcShamanQuest2InitialVision", null);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000CBDB File Offset: 0x0000ADDB
		protected override void SetDialogs()
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000CBDE File Offset: 0x0000ADDE
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000CBE4 File Offset: 0x0000ADE4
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000CC10 File Offset: 0x0000AE10
		public override TextObject Title
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_orc_shaman_quest1_title", "Favoured uv Da Godz", false);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000CC22 File Offset: 0x0000AE22
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000CC28 File Offset: 0x0000AE28
		~OrcShamanQuest1()
		{
			TORCampaignEvents.Instance.ShrinePrayer -= this.OnShrinePrayer;
			TORCampaignEvents.Instance.TeefTransferred -= this.OnTeefTransferred;
			TORCampaignEvents.Instance.EnchantmentLearned -= this.OnEnchantmentLearned;
			TORCampaignEvents.Instance.ShrineLooted -= this.OnShrineLooted;
		}

		// Token: 0x04000101 RID: 257
		private const int RequiredSpellcraftSkillLevels = 150;

		// Token: 0x04000102 RID: 258
		private const int RequiredFaithSkillLevels = 100;

		// Token: 0x04000103 RID: 259
		private const int RequiredEnchantsLearned = 5;

		// Token: 0x04000104 RID: 260
		private const int RequiredTeefTransferred = 125000;

		// Token: 0x04000105 RID: 261
		private const int RequiredShrinesLooted = 15;

		// Token: 0x04000106 RID: 262
		[SaveableField(1)]
		private JournalLog _taskPrayAtShrine = null;

		// Token: 0x04000107 RID: 263
		[SaveableField(2)]
		private JournalLog _taskSpellcraft = null;

		// Token: 0x04000108 RID: 264
		[SaveableField(3)]
		private JournalLog _taskFaith = null;

		// Token: 0x04000109 RID: 265
		[SaveableField(4)]
		private JournalLog _taskEnchantsLearned = null;

		// Token: 0x0400010A RID: 266
		[SaveableField(5)]
		private JournalLog _taskTeefTransferred = null;

		// Token: 0x0400010B RID: 267
		[SaveableField(6)]
		private JournalLog _taskShrinesLooted = null;

		// Token: 0x0400010C RID: 268
		[SaveableField(7)]
		private bool _hasPrayedAtShrine = false;

		// Token: 0x0400010D RID: 269
		[SaveableField(8)]
		private int _currentSpellcraftLevel = 0;

		// Token: 0x0400010E RID: 270
		[SaveableField(9)]
		private int _currentFaithLevel = 0;

		// Token: 0x0400010F RID: 271
		[SaveableField(10)]
		private int _currentEnchantsLearned = 0;

		// Token: 0x04000110 RID: 272
		[SaveableField(11)]
		private int _currentTeefTransferred = 0;

		// Token: 0x04000111 RID: 273
		[SaveableField(12)]
		private int _currentShrinesLooted = 0;

		// Token: 0x04000112 RID: 274
		[SaveableField(13)]
		private bool _readyToComplete = false;
	}
}
