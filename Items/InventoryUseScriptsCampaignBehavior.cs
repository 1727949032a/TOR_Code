using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TOR_Core.Items.InventoryUseScripts;
using TOR_Core.Utilities;

namespace TOR_Core.Items
{
	// Token: 0x020000B3 RID: 179
	public class InventoryUseScriptsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x000298F0 File Offset: 0x00027AF0
		public static InventoryUseScriptsCampaignBehavior Instance
		{
			get
			{
				return Campaign.Current.GetCampaignBehavior<InventoryUseScriptsCampaignBehavior>();
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000298FC File Offset: 0x00027AFC
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTick));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTick));
			TORCampaignEvents.Instance.OnUseInventoryScriptActivated += this.InventoryUseScriptActivated;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00029954 File Offset: 0x00027B54
		private void InventoryUseScriptActivated(object sender, OnUseInventoryScriptActivatedEventArgs onUseInventoryScriptActivatedEventArgs)
		{
			MobileParty party = onUseInventoryScriptActivatedEventArgs.Party;
			ItemObject item = onUseInventoryScriptActivatedEventArgs.Item;
			IEnumerable<ScriptUseData> usages = this._usages;
			Func<ScriptUseData, bool> <>9__0;
			Func<ScriptUseData, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (ScriptUseData entry) => entry.heroId == party.LeaderHero.StringId && item.StringId == entry.itemId);
			}
			using (IEnumerator<ScriptUseData> enumerator = usages.Where(func).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					ScriptUseData scriptUseData = enumerator.Current;
					scriptUseData.timeLastUsed = CampaignTime.Now;
					scriptUseData.usages++;
					return;
				}
			}
			ScriptUseData scriptUseData2 = new ScriptUseData
			{
				heroId = party.LeaderHero.StringId,
				timeLastUsed = CampaignTime.Now,
				itemId = item.StringId,
				usages = 1
			};
			this._usages.Add(scriptUseData2);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00029A50 File Offset: 0x00027C50
		private void OnDailyTick(MobileParty party)
		{
			List<BaseInventoryUseScript> list;
			bool flag = this._activeScripts.TryGetValue(party.StringId, out list);
			if (flag)
			{
				foreach (BaseInventoryUseScript baseInventoryUseScript in list)
				{
					baseInventoryUseScript.OnDailyTick(party);
				}
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00029AC0 File Offset: 0x00027CC0
		private void OnHourlyTick(MobileParty party)
		{
			List<BaseInventoryUseScript> list;
			bool flag = this._activeScripts.TryGetValue(party.StringId, out list);
			if (flag)
			{
				foreach (BaseInventoryUseScript baseInventoryUseScript in list)
				{
					baseInventoryUseScript.OnHourlyTick(party);
				}
			}
			List<BaseInventoryUseScript> list2;
			bool flag2 = this._scriptsToRemove.TryGetValue(party.StringId, out list2);
			if (flag2)
			{
				foreach (BaseInventoryUseScript baseInventoryUseScript2 in list2)
				{
					this._activeScripts[party.StringId].Remove(baseInventoryUseScript2);
				}
				this._scriptsToRemove[party.StringId].Clear();
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00029BB8 File Offset: 0x00027DB8
		public bool TryAddScriptToParty(MobileParty party, BaseInventoryUseScript script)
		{
			bool flag = !this._activeScripts.ContainsKey(party.StringId);
			if (flag)
			{
				this._activeScripts[party.StringId] = new List<BaseInventoryUseScript>();
			}
			bool flag2 = this._activeScripts[party.StringId].Contains(script);
			bool flag3;
			if (flag2)
			{
				TORCommon.Say(string.Format("Script {0} already exists in party {1}. Not adding again.", script, party.StringId));
				flag3 = false;
			}
			else
			{
				this._activeScripts[party.StringId].Add(script);
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00029C4C File Offset: 0x00027E4C
		public void RemoveScriptFromParty(MobileParty party, BaseInventoryUseScript script)
		{
			bool flag = !this._scriptsToRemove.ContainsKey(party.StringId);
			if (flag)
			{
				this._scriptsToRemove[party.StringId] = new List<BaseInventoryUseScript>();
			}
			this._scriptsToRemove[party.StringId].Add(script);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00029CA3 File Offset: 0x00027EA3
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, List<BaseInventoryUseScript>>>("_activeScripts", ref this._activeScripts);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00029CB8 File Offset: 0x00027EB8
		~InventoryUseScriptsCampaignBehavior()
		{
			TORCampaignEvents.Instance.OnUseInventoryScriptActivated -= this.InventoryUseScriptActivated;
		}

		// Token: 0x04000223 RID: 547
		private Dictionary<string, List<BaseInventoryUseScript>> _activeScripts = new Dictionary<string, List<BaseInventoryUseScript>>();

		// Token: 0x04000224 RID: 548
		private Dictionary<string, List<BaseInventoryUseScript>> _scriptsToRemove = new Dictionary<string, List<BaseInventoryUseScript>>();

		// Token: 0x04000225 RID: 549
		internal List<ScriptUseData> _usages = new List<ScriptUseData>();
	}
}
