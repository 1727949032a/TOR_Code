using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Ink;

namespace TOR_Core.CampaignMechanics.CustomEvents
{
	// Token: 0x020001FD RID: 509
	public class SimpleCareerQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001126 RID: 4390 RVA: 0x0009E360 File Offset: 0x0009C560
		public override void RegisterEvents()
		{
			bool flag = !this._hasShownCareerStory;
			if (flag)
			{
				CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			}
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0009E3AD File Offset: 0x0009C5AD
		private void OnSessionStart(CampaignGameStarter starter)
		{
			this.InitializeCareerStories();
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0009E3B7 File Offset: 0x0009C5B7
		private void InitializeCareerStories()
		{
			this._careerStories.Clear();
			this._careerStories.Add("OrcBoss", "OrcBossQuest1");
			this._careerStories.Add("OrcShaman", "OrcShamanPrayerPrompt");
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0009E3F4 File Offset: 0x0009C5F4
		private void HourlyTick()
		{
			bool hasShownCareerStory = this._hasShownCareerStory;
			if (!hasShownCareerStory)
			{
				string text = ((Hero.MainHero.GetCareer() != null) ? Hero.MainHero.GetCareer().StringId : "");
				bool flag = !this._careerStories.ContainsKey(text);
				if (!flag)
				{
					bool flag2 = !this.StandardMovingCheck();
					if (!flag2)
					{
						bool flag3 = this.TryLaunchCareerStory();
						if (flag3)
						{
							this._hasShownCareerStory = true;
						}
					}
				}
			}
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0009E46C File Offset: 0x0009C66C
		private bool StandardMovingCheck()
		{
			return MobileParty.MainParty.IsMoving && MobileParty.MainParty.Army == null && !Hero.MainHero.IsPrisoner && MobileParty.MainParty.CurrentSettlement == null && MobileParty.MainParty.BesiegedSettlement == null;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x0009E4C0 File Offset: 0x0009C6C0
		private bool TryLaunchCareerStory()
		{
			bool flag = Hero.MainHero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CareerObject career = Hero.MainHero.GetCareer();
				bool flag3 = career == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					string text;
					bool flag4 = this._careerStories.TryGetValue(career.StringId, out text);
					if (flag4)
					{
						InkStoryManager.OpenStory(text, null);
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0009E522 File Offset: 0x0009C722
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_hasShownCareerStory", ref this._hasShownCareerStory);
		}

		// Token: 0x04000A19 RID: 2585
		private readonly Dictionary<string, string> _careerStories = new Dictionary<string, string>();

		// Token: 0x04000A1A RID: 2586
		private bool _hasShownCareerStory = false;
	}
}
