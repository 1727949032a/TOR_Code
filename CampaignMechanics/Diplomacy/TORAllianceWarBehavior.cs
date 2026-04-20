using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B0 RID: 432
	public class TORAllianceWarBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CC6 RID: 3270 RVA: 0x00078324 File Offset: 0x00076524
		public override void RegisterEvents()
		{
			CampaignEvents.WarDeclared.AddNonSerializedListener(this, new Action<IFaction, IFaction, DeclareWarAction.DeclareWarDetail>(this.OnWarDeclared));
			CampaignEvents.MakePeace.AddNonSerializedListener(this, new Action<IFaction, IFaction, MakePeaceAction.MakePeaceDetail>(this.OnPeaceMade));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0007837A File Offset: 0x0007657A
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, Dictionary<string, string>>>("_allianceWars", ref this._allianceWars);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00078390 File Offset: 0x00076590
		public bool IsAllianceWar(Kingdom kingdom, Kingdom enemy)
		{
			bool flag = kingdom == null || enemy == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Dictionary<string, string> dictionary;
				bool flag3 = this._allianceWars.TryGetValue(kingdom.StringId, out dictionary);
				flag2 = flag3 && dictionary.ContainsKey(enemy.StringId);
			}
			return flag2;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000783DC File Offset: 0x000765DC
		public Kingdom GetAllianceWarAlly(Kingdom kingdom, Kingdom enemy)
		{
			bool flag = kingdom == null || enemy == null;
			Kingdom kingdom2;
			if (flag)
			{
				kingdom2 = null;
			}
			else
			{
				Dictionary<string, string> dictionary;
				bool flag2 = this._allianceWars.TryGetValue(kingdom.StringId, out dictionary);
				if (flag2)
				{
					string allyId;
					bool flag3 = dictionary.TryGetValue(enemy.StringId, out allyId);
					if (flag3)
					{
						return Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == allyId);
					}
				}
				kingdom2 = null;
			}
			return kingdom2;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00078458 File Offset: 0x00076658
		public int GetOffensiveWarCount(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int num2 = 0;
				foreach (Kingdom kingdom2 in Kingdom.All)
				{
					bool flag2 = kingdom2 == kingdom || !kingdom.IsAtWarWith(kingdom2);
					if (!flag2)
					{
						CultureObject culture = kingdom2.Culture;
						bool flag3 = ((culture != null) ? culture.StringId : null) == "chaos_culture";
						if (!flag3)
						{
							Dictionary<string, string> dictionary;
							bool flag4 = this._allianceWars.TryGetValue(kingdom.StringId, out dictionary) && dictionary.ContainsKey(kingdom2.StringId);
							if (!flag4)
							{
								num2++;
							}
						}
					}
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00078538 File Offset: 0x00076738
		private void OnWarDeclared(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail detail)
		{
			bool flag = !faction1.IsKingdomFaction || !faction2.IsKingdomFaction;
			if (!flag)
			{
				Kingdom kingdom = (Kingdom)faction1;
				Kingdom kingdom2 = (Kingdom)faction2;
				List<Kingdom> list = kingdom2.AlliedKingdoms.ToList<Kingdom>();
				foreach (Kingdom kingdom3 in list)
				{
					bool flag2 = kingdom3 == kingdom;
					if (!flag2)
					{
						bool flag3 = kingdom3.IsAtWarWith(kingdom);
						if (!flag3)
						{
							HonorAllianceDecision honorAllianceDecision = new HonorAllianceDecision(kingdom3.RulingClan, kingdom2, kingdom);
							Kingdom kingdom4 = kingdom3;
							Clan playerClan = Clan.PlayerClan;
							bool flag4 = kingdom4 == ((playerClan != null) ? playerClan.Kingdom : null) && !Clan.PlayerClan.IsUnderMercenaryService;
							if (flag4)
							{
								kingdom3.AddDecision(honorAllianceDecision, true);
							}
							else
							{
								this.ResolveAIDecision(kingdom3, honorAllianceDecision);
							}
						}
					}
				}
				List<Kingdom> list2 = kingdom.AlliedKingdoms.ToList<Kingdom>();
				foreach (Kingdom kingdom5 in list2)
				{
					bool flag5 = kingdom5 == kingdom2;
					if (!flag5)
					{
						bool flag6 = kingdom5.IsAtWarWith(kingdom2);
						if (!flag6)
						{
							Kingdom kingdom6 = kingdom5;
							Clan playerClan2 = Clan.PlayerClan;
							bool flag7 = kingdom6 != ((playerClan2 != null) ? playerClan2.Kingdom : null);
							if (flag7)
							{
								bool flag8 = this.ShouldAllyJoinOffensiveWar(kingdom5, kingdom, kingdom2);
								bool flag9 = flag8;
								if (flag9)
								{
									this.MarkAsAllianceWar(kingdom5, kingdom2, kingdom);
									DeclareWarAction.ApplyByKingdomDecision(kingdom5, kingdom2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000786E8 File Offset: 0x000768E8
		private void ResolveAIDecision(Kingdom kingdom, HonorAllianceDecision decision)
		{
			bool flag = !decision.IsAllowed();
			if (!flag)
			{
				float num = 0f;
				float num2 = 0f;
				int num3 = 0;
				foreach (Clan clan in kingdom.Clans)
				{
					bool isUnderMercenaryService = clan.IsUnderMercenaryService;
					if (!isUnderMercenaryService)
					{
						float num4 = decision.CalculateJoinWarSupportPublic(clan);
						float num5 = 1f + (float)clan.Tier * 0.2f;
						bool flag2 = clan == kingdom.RulingClan;
						if (flag2)
						{
							num5 *= 2f;
						}
						bool flag3 = num4 > 0f;
						if (flag3)
						{
							num += num4 * num5;
						}
						else
						{
							num2 += -num4 * num5;
						}
						num3++;
					}
				}
				bool flag4 = num >= num2;
				bool flag5 = flag4;
				if (flag5)
				{
					this.MarkAsAllianceWar(kingdom, decision.Attacker, decision.AttackedAlly);
					DeclareWarAction.ApplyByKingdomDecision(kingdom, decision.Attacker);
				}
				else
				{
					IAllianceCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IAllianceCampaignBehavior>();
					if (campaignBehavior != null)
					{
						campaignBehavior.EndAlliance(kingdom, decision.AttackedAlly);
					}
				}
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00078828 File Offset: 0x00076A28
		private bool ShouldAllyJoinOffensiveWar(Kingdom ally, Kingdom attackingAlly, Kingdom target)
		{
			Clan playerClan = Clan.PlayerClan;
			bool flag = ally == ((playerClan != null) ? playerClan.Kingdom : null);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = ally.Culture.StringId == "chaos_culture";
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					Hero leader = ally.Leader;
					ReligionObject religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
					Hero leader2 = target.Leader;
					ReligionObject religionObject2 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
					bool flag4 = religionObject != null && religionObject2 != null;
					if (flag4)
					{
						List<ReligionObject> hostileReligions = religionObject.HostileReligions;
						bool flag5 = hostileReligions != null && hostileReligions.Contains(religionObject2);
						if (flag5)
						{
							return true;
						}
					}
					flag2 = MBRandom.RandomFloat < 0.4f;
				}
			}
			return flag2;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000788DC File Offset: 0x00076ADC
		public void MarkAsAllianceWar(Kingdom kingdom, Kingdom enemy, Kingdom allyWeJoinedFor)
		{
			bool flag = kingdom == null || enemy == null || allyWeJoinedFor == null;
			if (!flag)
			{
				bool flag2 = !this._allianceWars.ContainsKey(kingdom.StringId);
				if (flag2)
				{
					this._allianceWars[kingdom.StringId] = new Dictionary<string, string>();
				}
				bool flag3 = !this._allianceWars[kingdom.StringId].ContainsKey(enemy.StringId);
				if (flag3)
				{
					this._allianceWars[kingdom.StringId][enemy.StringId] = allyWeJoinedFor.StringId;
				}
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00078978 File Offset: 0x00076B78
		private void OnPeaceMade(IFaction faction1, IFaction faction2, MakePeaceAction.MakePeaceDetail detail)
		{
			bool flag = !faction1.IsKingdomFaction || !faction2.IsKingdomFaction;
			if (!flag)
			{
				Kingdom kingdom = (Kingdom)faction1;
				Kingdom kingdom2 = (Kingdom)faction2;
				this.RemoveAllianceWarTracking(kingdom, kingdom2);
				this.RemoveAllianceWarTracking(kingdom2, kingdom);
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x000789C0 File Offset: 0x00076BC0
		private void RemoveAllianceWarTracking(Kingdom kingdom, Kingdom enemy)
		{
			Dictionary<string, string> dictionary;
			bool flag = this._allianceWars.TryGetValue(kingdom.StringId, out dictionary);
			if (flag)
			{
				dictionary.Remove(enemy.StringId);
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000789F4 File Offset: 0x00076BF4
		private void OnDailyTick()
		{
			this.CleanupAllianceWarTracking();
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00078A00 File Offset: 0x00076C00
		private void CleanupAllianceWarTracking()
		{
			List<ValueTuple<string, string>> list = new List<ValueTuple<string, string>>();
			List<ValueTuple<string, string, string>> list2 = new List<ValueTuple<string, string, string>>();
			using (Dictionary<string, Dictionary<string, string>>.Enumerator enumerator = this._allianceWars.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Dictionary<string, string>> kvp = enumerator.Current;
					Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == kvp.Key);
					bool flag = kingdom == null || kingdom.IsEliminated;
					if (!flag)
					{
						ValueTuple<List<ValueTuple<string, string>>, List<ValueTuple<string, string, string>>> valueTuple = this.EvaluateKingdomAllianceWars(kingdom, kvp.Value);
						List<ValueTuple<string, string>> item = valueTuple.Item1;
						List<ValueTuple<string, string, string>> item2 = valueTuple.Item2;
						list.AddRange(item);
						list2.AddRange(item2);
					}
				}
			}
			this.ApplyOrphanChanges(list);
			this.ApplyReparentChanges(list2);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00078ADC File Offset: 0x00076CDC
		[return: TupleElementNames(new string[] { "orphans", "reparents", "kingdomId", "enemyId", "kingdomId", "enemyId", "newAllyId" })]
		private ValueTuple<List<ValueTuple<string, string>>, List<ValueTuple<string, string, string>>> EvaluateKingdomAllianceWars(Kingdom kingdom, Dictionary<string, string> enemyToAllyMap)
		{
			List<ValueTuple<string, string>> list = new List<ValueTuple<string, string>>();
			List<ValueTuple<string, string, string>> list2 = new List<ValueTuple<string, string, string>>();
			using (Dictionary<string, string>.Enumerator enumerator = enemyToAllyMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> enemyAllyPair = enumerator.Current;
					Kingdom kingdom2 = Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == enemyAllyPair.Key);
					Kingdom kingdom3 = Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == enemyAllyPair.Value);
					bool flag = this.ShouldRemoveTracking(kingdom, kingdom2);
					if (flag)
					{
						list.Add(new ValueTuple<string, string>(kingdom.StringId, enemyAllyPair.Key));
					}
					else
					{
						bool flag2 = this.AllyStillQualifies(kingdom, kingdom2, kingdom3);
						if (!flag2)
						{
							Kingdom kingdom4 = this.FindAllyFightingEnemy(kingdom, kingdom2);
							bool flag3 = kingdom4 != null;
							if (flag3)
							{
								list2.Add(new ValueTuple<string, string, string>(kingdom.StringId, enemyAllyPair.Key, kingdom4.StringId));
							}
							else
							{
								list.Add(new ValueTuple<string, string>(kingdom.StringId, enemyAllyPair.Key));
							}
						}
					}
				}
			}
			return new ValueTuple<List<ValueTuple<string, string>>, List<ValueTuple<string, string, string>>>(list, list2);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00078C20 File Offset: 0x00076E20
		private bool ShouldRemoveTracking(Kingdom kingdom, Kingdom enemy)
		{
			bool flag = enemy == null || enemy.IsEliminated;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = !kingdom.IsAtWarWith(enemy);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00078C5C File Offset: 0x00076E5C
		private bool AllyStillQualifies(Kingdom kingdom, Kingdom enemy, Kingdom trackedAlly)
		{
			return trackedAlly != null && !trackedAlly.IsEliminated && kingdom.IsAllyWith(trackedAlly) && trackedAlly.IsAtWarWith(enemy);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00078C8C File Offset: 0x00076E8C
		private Kingdom FindAllyFightingEnemy(Kingdom kingdom, Kingdom enemy)
		{
			foreach (Kingdom kingdom2 in kingdom.AlliedKingdoms)
			{
				bool flag = kingdom2.IsAtWarWith(enemy);
				if (flag)
				{
					return kingdom2;
				}
			}
			return null;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00078CF4 File Offset: 0x00076EF4
		private void ApplyOrphanChanges([TupleElementNames(new string[] { "kingdomId", "enemyId" })] List<ValueTuple<string, string>> warsToOrphan)
		{
			foreach (ValueTuple<string, string> valueTuple in warsToOrphan)
			{
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				Dictionary<string, string> dictionary;
				bool flag = this._allianceWars.TryGetValue(item, out dictionary);
				if (flag)
				{
					dictionary.Remove(item2);
				}
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00078D68 File Offset: 0x00076F68
		private void ApplyReparentChanges([TupleElementNames(new string[] { "kingdomId", "enemyId", "newAllyId" })] List<ValueTuple<string, string, string>> warsToReparent)
		{
			foreach (ValueTuple<string, string, string> valueTuple in warsToReparent)
			{
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				string item3 = valueTuple.Item3;
				Dictionary<string, string> dictionary;
				bool flag = this._allianceWars.TryGetValue(item, out dictionary);
				if (flag)
				{
					dictionary[item2] = item3;
				}
			}
		}

		// Token: 0x040008B1 RID: 2225
		private Dictionary<string, Dictionary<string, string>> _allianceWars = new Dictionary<string, Dictionary<string, string>>();
	}
}
