using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.Assimilation
{
	// Token: 0x02000243 RID: 579
	public class RaceFixCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013EE RID: 5102 RVA: 0x000B4AEB File Offset: 0x000B2CEB
		public override void RegisterEvents()
		{
			CampaignEvents.OnBeforeSaveEvent.AddNonSerializedListener(this, new Action(this.OnSave));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x000B4B20 File Offset: 0x000B2D20
		private void OnSessionStart(CampaignGameStarter obj)
		{
			bool flag = this._heroRaceMap.Count > 0;
			if (flag)
			{
				foreach (Hero hero in Hero.AllAliveHeroes)
				{
					bool flag2 = this._heroRaceMap.ContainsKey(hero.StringId) && this._heroRaceMap[hero.StringId] != hero.CharacterObject.Race;
					if (flag2)
					{
						hero.CharacterObject.Race = this._heroRaceMap[hero.StringId];
					}
				}
			}
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x000B4BE4 File Offset: 0x000B2DE4
		private void OnSave()
		{
			this._heroRaceMap = new Dictionary<string, int>();
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				bool flag = !this._heroRaceMap.ContainsKey(hero.StringId);
				if (flag)
				{
					this._heroRaceMap.Add(hero.StringId, hero.CharacterObject.Race);
				}
			}
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x000B4C78 File Offset: 0x000B2E78
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, int>>("_heroRaceMap", ref this._heroRaceMap);
		}

		// Token: 0x04000AF4 RID: 2804
		private Dictionary<string, int> _heroRaceMap = new Dictionary<string, int>();
	}
}
