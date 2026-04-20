using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches.AutoResolve
{
	// Token: 0x02000122 RID: 290
	public static class TORAutoResolveRetreatPatches
	{
		// Token: 0x0600074B RID: 1867 RVA: 0x00039E68 File Offset: 0x00038068
		private static float GetTerrainRetreatModifier(TerrainType terrainType)
		{
			if (!true)
			{
			}
			float num;
			switch (terrainType)
			{
			case TerrainType.Plain:
				num = -0.8f;
				goto IL_010C;
			case TerrainType.Desert:
				num = -0.8f;
				goto IL_010C;
			case TerrainType.Snow:
				num = 0.6f;
				goto IL_010C;
			case TerrainType.Forest:
				num = 0.8f;
				goto IL_010C;
			case TerrainType.Steppe:
				num = -0.6f;
				goto IL_010C;
			case TerrainType.Fording:
				num = 0.1f;
				goto IL_010C;
			case TerrainType.Mountain:
				num = 0.7f;
				goto IL_010C;
			case TerrainType.Lake:
				num = 0.1f;
				goto IL_010C;
			case TerrainType.Water:
				num = 0.1f;
				goto IL_010C;
			case TerrainType.River:
				num = 0.1f;
				goto IL_010C;
			case TerrainType.Canyon:
				num = -0.5f;
				goto IL_010C;
			case TerrainType.RuralArea:
				num = 0.8f;
				goto IL_010C;
			case TerrainType.Swamp:
				num = 0.3f;
				goto IL_010C;
			case TerrainType.Dune:
				num = -0.7f;
				goto IL_010C;
			case TerrainType.Bridge:
				num = 0.5f;
				goto IL_010C;
			case TerrainType.Cliff:
				num = -0.9f;
				goto IL_010C;
			case TerrainType.UnderBridge:
				num = 0.5f;
				goto IL_010C;
			}
			num = 0f;
			IL_010C:
			if (!true)
			{
			}
			return num;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00039F8C File Offset: 0x0003818C
		private static float GetRetreatFormationValue(FormationClass formationClass)
		{
			if (!true)
			{
			}
			float num;
			switch (formationClass)
			{
			case FormationClass.Infantry:
				num = 0.3f;
				break;
			case FormationClass.Ranged:
				num = 0.4f;
				break;
			case FormationClass.Cavalry:
				num = 0.7f;
				break;
			case FormationClass.HorseArcher:
				num = 0.8f;
				break;
			default:
				num = 0f;
				break;
			}
			if (!true)
			{
			}
			return num;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00039FE8 File Offset: 0x000381E8
		private static float GetCompositionModifier(MapEventSide side, float horseArcherValue, float cavalryValue, float archerValue, float infantryValue)
		{
			int num = 0;
			float num2 = 0f;
			foreach (MapEventParty mapEventParty in side.Parties)
			{
				MBList<TroopRosterElement> troopRoster = mapEventParty.Party.MemberRoster.GetTroopRoster();
				for (int i = 0; i < troopRoster.Count; i++)
				{
					TroopRosterElement troopRosterElement = troopRoster[i];
					int num3 = troopRosterElement.Number - troopRosterElement.WoundedNumber;
					bool flag = num3 <= 0;
					if (!flag)
					{
						num += num3;
						FormationClass formationClass = troopRosterElement.Character.GetFormationClass();
						float num4 = num2;
						if (!true)
						{
						}
						float num5;
						switch (formationClass)
						{
						case FormationClass.Infantry:
							num5 = (float)num3 * infantryValue;
							break;
						case FormationClass.Ranged:
							num5 = (float)num3 * archerValue;
							break;
						case FormationClass.Cavalry:
							num5 = (float)num3 * cavalryValue;
							break;
						case FormationClass.HorseArcher:
							num5 = (float)num3 * horseArcherValue;
							break;
						default:
							num5 = 0f;
							break;
						}
						if (!true)
						{
						}
						num2 = num4 + num5;
					}
				}
			}
			return (num > 0) ? (num2 / (float)num) : 0f;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0003A12C File Offset: 0x0003832C
		private static int GetSimulationTicksForSide(MapEvent mapEvent, BattleSideEnum side)
		{
			ValueTuple<int, int> simulationTicksForBattleRound = Campaign.Current.Models.CombatSimulationModel.GetSimulationTicksForBattleRound(mapEvent);
			int item = simulationTicksForBattleRound.Item1;
			int item2 = simulationTicksForBattleRound.Item2;
			return (side == BattleSideEnum.Attacker) ? item2 : item;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0003A168 File Offset: 0x00038368
		private static int GetRouteAttemptCountForSide(MapEventSide retreatingSide, int eligibleCandidateCount)
		{
			bool flag = eligibleCandidateCount <= 0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int simulationTicksForSide = TORAutoResolveRetreatPatches.GetSimulationTicksForSide(retreatingSide.MapEvent, retreatingSide.MissionSide);
				bool flag2 = simulationTicksForSide <= 0;
				if (flag2)
				{
					num = 0;
				}
				else
				{
					int num2 = (int)Math.Ceiling((double)((float)simulationTicksForSide * 0.2f));
					bool flag3 = num2 < 1;
					if (flag3)
					{
						num2 = 1;
					}
					float num3 = 20f - retreatingSide.GetSideMorale();
					int num4 = ((num3 > 0f) ? ((int)Math.Floor((double)(num3 / 2f))) : 0);
					float num5 = 1f + (float)num4 * 0.05f;
					int num6 = (int)Math.Ceiling((double)((float)num2 * num5));
					num6 = Math.Min(num6, 64);
					num = Math.Min(num6, eligibleCandidateCount);
				}
			}
			return num;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0003A22C File Offset: 0x0003842C
		private static void BuildWoundedRatioByTroop(PartyBase troopParty, Dictionary<CharacterObject, float> woundedRatiosByTroop)
		{
			woundedRatiosByTroop.Clear();
			MBList<TroopRosterElement> troopRoster = troopParty.MemberRoster.GetTroopRoster();
			for (int i = 0; i < troopRoster.Count; i++)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				bool flag = troopRosterElement.Number <= 0;
				if (!flag)
				{
					woundedRatiosByTroop[troopRosterElement.Character] = (float)troopRosterElement.WoundedNumber / (float)troopRosterElement.Number;
				}
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0003A2A0 File Offset: 0x000384A0
		private static void SelectWeightedCandidatesWithoutReplacement(List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> candidates, int selectionCount, List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> selectedCandidates)
		{
			selectedCandidates.Clear();
			int num = 0;
			while (num < selectionCount && candidates.Count > 0)
			{
				float num2 = 0f;
				for (int i = 0; i < candidates.Count; i++)
				{
					num2 += candidates[i].Weight;
				}
				bool flag = num2 <= 0f;
				if (flag)
				{
					break;
				}
				float num3 = MBRandom.RandomFloat * num2;
				for (int j = 0; j < candidates.Count; j++)
				{
					num3 -= candidates[j].Weight;
					bool flag2 = num3 > 0f;
					if (!flag2)
					{
						selectedCandidates.Add(candidates[j]);
						candidates.RemoveAt(j);
						break;
					}
				}
				num++;
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0003A37C File Offset: 0x0003857C
		private static bool IsRecentRetreatCooldownActive(MapEventSide retreatingSide)
		{
			PartyBase leaderParty = retreatingSide.LeaderParty;
			PartyBase leaderParty2 = retreatingSide.OtherSide.LeaderParty;
			bool flag = leaderParty == null || leaderParty2 == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !leaderParty.IsMobile || !leaderParty2.IsMobile;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					MobileParty mobileParty = leaderParty.MobileParty;
					bool flag4 = mobileParty == null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						TORAutoResolveRetreatPatches.RecentRetreatInfo recentRetreatInfo;
						bool flag5 = !TORAutoResolveRetreatPatches.RecentRetreatInfoByParty.TryGetValue(mobileParty, out recentRetreatInfo);
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							bool flag6 = CampaignTime.Now >= recentRetreatInfo.CooldownUntilTime;
							if (flag6)
							{
								TORAutoResolveRetreatPatches.RecentRetreatInfoByParty.Remove(mobileParty);
								flag2 = false;
							}
							else
							{
								MobileParty mobileParty2 = leaderParty2.MobileParty;
								flag2 = mobileParty2 == recentRetreatInfo.AttackerParty;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0003A448 File Offset: 0x00038648
		private static bool IsRetreatTriggerSatisfied(MapEvent mapEvent, MapEventSide retreatingSide)
		{
			bool flag = mapEvent.UpdateCount < 8;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !retreatingSide.LeaderParty.IsMobile;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = retreatingSide.GetSideMorale() > 20f;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = mapEvent.WonRounds.Count < 4;
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							for (int i = 0; i < 4; i++)
							{
								BattleSideEnum battleSideEnum = mapEvent.WonRounds[mapEvent.WonRounds.Count - 1 - i];
								bool flag6 = battleSideEnum == retreatingSide.MissionSide || battleSideEnum == BattleSideEnum.None;
								if (flag6)
								{
									return false;
								}
							}
							flag2 = true;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0003A508 File Offset: 0x00038708
		private static TORAutoResolveRetreatPatches.RetreatRoutingState GetOrCreateRetreatRoutingState(MapEvent mapEvent)
		{
			TORAutoResolveRetreatPatches.RetreatRoutingState retreatRoutingState;
			bool flag = !TORAutoResolveRetreatPatches.RetreatRoutingStateByMapEvent.TryGetValue(mapEvent, out retreatRoutingState);
			if (flag)
			{
				retreatRoutingState = new TORAutoResolveRetreatPatches.RetreatRoutingState();
				TORAutoResolveRetreatPatches.RetreatRoutingStateByMapEvent[mapEvent] = retreatRoutingState;
			}
			return retreatRoutingState;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0003A544 File Offset: 0x00038744
		private static bool IsRetreatModeActiveForSide(MapEventSide side, TORAutoResolveRetreatPatches.RetreatRoutingState state)
		{
			return (side.MissionSide == BattleSideEnum.Attacker) ? state.IsAttackerInRetreatMode : state.IsDefenderInRetreatMode;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0003A570 File Offset: 0x00038770
		private static void ActivateRetreatModeForSide(MapEventSide side, TORAutoResolveRetreatPatches.RetreatRoutingState state)
		{
			bool flag = side.MissionSide == BattleSideEnum.Attacker;
			if (flag)
			{
				state.IsAttackerInRetreatMode = true;
			}
			else
			{
				bool flag2 = side.MissionSide == BattleSideEnum.Defender;
				if (flag2)
				{
					state.IsDefenderInRetreatMode = true;
				}
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0003A5AC File Offset: 0x000387AC
		private static bool ShouldAttemptRoutingAfterThisRoundLoss(MapEvent mapEvent, MapEventSide side, TORAutoResolveRetreatPatches.RetreatRoutingState state)
		{
			int count = mapEvent.WonRounds.Count;
			bool flag = count <= 0;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				BattleSideEnum battleSideEnum = mapEvent.WonRounds[count - 1];
				bool flag3 = battleSideEnum == BattleSideEnum.None;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = battleSideEnum == side.MissionSide;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = side.MissionSide == BattleSideEnum.Attacker;
						if (flag5)
						{
							bool flag6 = state.LastProcessedWonRoundCountForAttacker == count;
							if (flag6)
							{
								flag2 = false;
							}
							else
							{
								state.LastProcessedWonRoundCountForAttacker = count;
								flag2 = true;
							}
						}
						else
						{
							bool flag7 = side.MissionSide == BattleSideEnum.Defender;
							if (flag7)
							{
								bool flag8 = state.LastProcessedWonRoundCountForDefender == count;
								if (flag8)
								{
									flag2 = false;
								}
								else
								{
									state.LastProcessedWonRoundCountForDefender = count;
									flag2 = true;
								}
							}
							else
							{
								flag2 = false;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0003A66C File Offset: 0x0003886C
		private static void RecordEscapedTroop(PartyBase troopParty, CharacterObject troop)
		{
			TORAutoResolveRetreatPatches.EscapedTroopsCache escapedTroopsCache;
			bool flag = !TORAutoResolveRetreatPatches.EscapedTroopsByParty.TryGetValue(troopParty, out escapedTroopsCache);
			if (flag)
			{
				escapedTroopsCache = new TORAutoResolveRetreatPatches.EscapedTroopsCache(troopParty);
				TORAutoResolveRetreatPatches.EscapedTroopsByParty[troopParty] = escapedTroopsCache;
			}
			int num;
			escapedTroopsCache.EscapedTroops.TryGetValue(troop, out num);
			escapedTroopsCache.EscapedTroops[troop] = num + 1;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0003A6C4 File Offset: 0x000388C4
		private static void NotifyTroopRouted(MapEventSide retreatingSide, PartyBase troopParty, CharacterObject troop)
		{
			MapEvent mapEvent = retreatingSide.MapEvent;
			IBattleObserver battleObserver;
			if (mapEvent == null)
			{
				battleObserver = null;
			}
			else
			{
				Func<MapEvent, IBattleObserver> battleObserverGetter = TORAutoResolveRetreatPatches.BattleObserverGetter;
				battleObserver = ((battleObserverGetter != null) ? battleObserverGetter(mapEvent) : null);
			}
			IBattleObserver battleObserver2 = battleObserver;
			bool flag = battleObserver2 == null;
			if (!flag)
			{
				battleObserver2.TroopNumberChanged(retreatingSide.MissionSide, troopParty, troop, -1, 0, 0, 1, 0, 0);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0003A714 File Offset: 0x00038914
		private unsafe static void RemoveTroopFromSimulationList(MapEventSide mapEventSide, UniqueTroopDescriptor troopDescriptor)
		{
			List<UniqueTroopDescriptor> list = *TORAutoResolveRetreatPatches.SimulationTroopList(mapEventSide);
			bool flag = *TORAutoResolveRetreatPatches.SelectedSimulationTroopDescriptor(mapEventSide) == troopDescriptor;
			if (flag)
			{
				int num = *TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide);
				int num2 = list.Count - 1;
				list[num] = list[num2];
				list.RemoveAt(num2);
				*TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide) = -1;
				*TORAutoResolveRetreatPatches.SelectedSimulationTroopDescriptor(mapEventSide) = UniqueTroopDescriptor.Invalid;
				*TORAutoResolveRetreatPatches.SelectedSimulationTroop(mapEventSide) = null;
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					bool flag2 = list[i] != troopDescriptor;
					if (!flag2)
					{
						int num3 = list.Count - 1;
						bool flag3 = i != num3;
						if (flag3)
						{
							list[i] = list[num3];
							int num4 = *TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide);
							bool flag4 = num4 == num3;
							if (flag4)
							{
								*TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide) = i;
							}
						}
						list.RemoveAt(num3);
						bool flag5 = *TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide) >= list.Count;
						if (flag5)
						{
							*TORAutoResolveRetreatPatches.SelectedSimulationTroopIndex(mapEventSide) = -1;
							*TORAutoResolveRetreatPatches.SelectedSimulationTroopDescriptor(mapEventSide) = UniqueTroopDescriptor.Invalid;
							*TORAutoResolveRetreatPatches.SelectedSimulationTroop(mapEventSide) = null;
						}
						break;
					}
				}
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0003A898 File Offset: 0x00038A98
		private unsafe static bool ApplyPartialRouting(MapEventSide retreatingSide, TORAutoResolveRetreatPatches.RetreatRoutingState routingState)
		{
			MapEvent mapEvent = retreatingSide.MapEvent;
			bool flag = mapEvent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				List<UniqueTroopDescriptor> list = *TORAutoResolveRetreatPatches.SimulationTroopList(retreatingSide);
				bool flag3 = list == null || list.Count <= 0;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					float terrainRetreatModifier = TORAutoResolveRetreatPatches.GetTerrainRetreatModifier(mapEvent.EventTerrainType);
					float compositionModifier = TORAutoResolveRetreatPatches.GetCompositionModifier(retreatingSide.OtherSide, -0.9f, -0.6f, -0.6f, -0.1f);
					Hero leaderHero = retreatingSide.LeaderParty.LeaderHero;
					int num = ((leaderHero != null) ? leaderHero.GetTraitLevel(DefaultTraits.Valor) : 0);
					float num2 = (float)(-(float)num) * 0.05f;
					int num3 = Campaign.Current.Models.CharacterStatsModel.MaxCharacterTier;
					bool flag4 = num3 < 1;
					if (flag4)
					{
						num3 = 1;
					}
					HashSet<UniqueTroopDescriptor> simulationTroopsSet = routingState.SimulationTroopsSet;
					simulationTroopsSet.Clear();
					for (int i = 0; i < list.Count; i++)
					{
						simulationTroopsSet.Add(list[i]);
					}
					List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> candidateBuffer = routingState.CandidateBuffer;
					candidateBuffer.Clear();
					List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> selectedCandidateBuffer = routingState.SelectedCandidateBuffer;
					selectedCandidateBuffer.Clear();
					Dictionary<CharacterObject, float> woundedRatiosByTroop = routingState.WoundedRatiosByTroop;
					for (int j = 0; j < retreatingSide.Parties.Count; j++)
					{
						MapEventParty mapEventParty = retreatingSide.Parties[j];
						PartyBase party = mapEventParty.Party;
						TORAutoResolveRetreatPatches.BuildWoundedRatioByTroop(party, woundedRatiosByTroop);
						foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in mapEventParty.Troops)
						{
							bool flag5 = flattenedTroopRosterElement.State > RosterTroopState.Active;
							if (!flag5)
							{
								bool flag6 = !simulationTroopsSet.Contains(flattenedTroopRosterElement.Descriptor);
								if (!flag6)
								{
									CharacterObject troop = flattenedTroopRosterElement.Troop;
									bool flag7 = troop == null || troop.IsHero;
									if (!flag7)
									{
										bool flag8 = troop.HasAttribute("Unbreakable");
										if (!flag8)
										{
											float retreatFormationValue = TORAutoResolveRetreatPatches.GetRetreatFormationValue(troop.GetFormationClass());
											float num4 = MBMath.ClampFloat(terrainRetreatModifier + compositionModifier + retreatFormationValue + num2, 0f, 1f);
											bool flag9 = num4 < 0.04f;
											if (!flag9)
											{
												float num5;
												woundedRatiosByTroop.TryGetValue(troop, out num5);
												float num6 = num4 * 0.7f + num5 * 0.3f;
												bool flag10 = num6 <= 0f;
												if (!flag10)
												{
													int num7 = troop.Tier;
													bool flag11 = num7 < 1;
													if (flag11)
													{
														num7 = 1;
													}
													bool flag12 = num7 > num3;
													if (flag12)
													{
														num7 = num3;
													}
													int num8 = num3 + 1 - num7;
													float num9 = (float)Math.Pow((double)num8, 1.350000023841858);
													float num10 = num6 * num9;
													bool flag13 = num10 <= 0f;
													if (!flag13)
													{
														candidateBuffer.Add(new TORAutoResolveRetreatPatches.RoutableTroopCandidate(flattenedTroopRosterElement.Descriptor, party, troop, num4, num10));
													}
												}
											}
										}
									}
								}
							}
						}
					}
					bool flag14 = candidateBuffer.Count <= 0;
					if (flag14)
					{
						flag2 = false;
					}
					else
					{
						int routeAttemptCountForSide = TORAutoResolveRetreatPatches.GetRouteAttemptCountForSide(retreatingSide, candidateBuffer.Count);
						bool flag15 = routeAttemptCountForSide <= 0;
						if (flag15)
						{
							flag2 = false;
						}
						else
						{
							TORAutoResolveRetreatPatches.SelectWeightedCandidatesWithoutReplacement(candidateBuffer, routeAttemptCountForSide, selectedCandidateBuffer);
							int num11 = 0;
							for (int k = 0; k < selectedCandidateBuffer.Count; k++)
							{
								TORAutoResolveRetreatPatches.RoutableTroopCandidate routableTroopCandidate = selectedCandidateBuffer[k];
								bool flag16 = MBRandom.RandomFloat >= routableTroopCandidate.Chance;
								if (!flag16)
								{
									retreatingSide.OnTroopRouted(routableTroopCandidate.TroopDescriptor, false);
									TORAutoResolveRetreatPatches.RemoveTroopFromSimulationList(retreatingSide, routableTroopCandidate.TroopDescriptor);
									bool flag17 = TORAutoResolveRetreatPatches.ShouldUsePostRetreatCustom(mapEvent, retreatingSide);
									if (flag17)
									{
										TORAutoResolveRetreatPatches.RecordEscapedTroop(routableTroopCandidate.TroopParty, routableTroopCandidate.Troop);
									}
									TORAutoResolveRetreatPatches.NotifyTroopRouted(retreatingSide, routableTroopCandidate.TroopParty, routableTroopCandidate.Troop);
									num11++;
								}
							}
							flag2 = num11 > 0;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0003ACBC File Offset: 0x00038EBC
		private static bool ShouldUseRetreatRouting(MapEvent mapEvent, MapEventSide mapEventSide)
		{
			bool flag = mapEvent == null || mapEventSide == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = mapEvent.EventType == MapEvent.BattleTypes.FieldBattle;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Settlement mapEventSettlement = mapEvent.MapEventSettlement;
					flag2 = ((mapEventSettlement != null) ? mapEventSettlement.SiegeEvent : null) != null;
				}
			}
			return flag2;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0003AD08 File Offset: 0x00038F08
		private static bool ShouldUsePostRetreatCustom(MapEvent mapEvent, MapEventSide mapEventSide)
		{
			bool flag = !TORAutoResolveRetreatPatches.ShouldUseRetreatRouting(mapEvent, mapEventSide);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Settlement mapEventSettlement = mapEvent.MapEventSettlement;
				SiegeEvent siegeEvent = ((mapEventSettlement != null) ? mapEventSettlement.SiegeEvent : null);
				bool flag3 = siegeEvent == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					BesiegerCamp besiegerCamp = siegeEvent.BesiegerCamp;
					PartyBase partyBase;
					if (besiegerCamp == null)
					{
						partyBase = null;
					}
					else
					{
						MobileParty leaderParty = besiegerCamp.LeaderParty;
						partyBase = ((leaderParty != null) ? leaderParty.Party : null);
					}
					PartyBase partyBase2 = partyBase;
					bool flag4 = partyBase2 == null;
					flag2 = !flag4 && mapEventSide.LeaderParty == partyBase2;
				}
			}
			return flag2;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0003AD84 File Offset: 0x00038F84
		private static void RegisterPendingFugitivePartySpawn(MapEvent mapEvent, Hero fugitiveHero, Dictionary<CharacterObject, int> escapedTroops)
		{
			bool flag = mapEvent == null || fugitiveHero == null || escapedTroops == null || escapedTroops.Count <= 0;
			if (!flag)
			{
				List<TORAutoResolveRetreatPatches.PendingFugitivePartySpawn> list;
				bool flag2 = !TORAutoResolveRetreatPatches.PendingFugitivePartySpawnsByMapEvent.TryGetValue(mapEvent, out list);
				if (flag2)
				{
					list = new List<TORAutoResolveRetreatPatches.PendingFugitivePartySpawn>();
					TORAutoResolveRetreatPatches.PendingFugitivePartySpawnsByMapEvent[mapEvent] = list;
				}
				list.Add(new TORAutoResolveRetreatPatches.PendingFugitivePartySpawn(fugitiveHero, escapedTroops));
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0003ADE8 File Offset: 0x00038FE8
		private static void SpawnPendingFugitivePartiesIfAny(MapEvent mapEvent)
		{
			bool flag = mapEvent == null;
			if (!flag)
			{
				List<TORAutoResolveRetreatPatches.PendingFugitivePartySpawn> list;
				bool flag2 = !TORAutoResolveRetreatPatches.PendingFugitivePartySpawnsByMapEvent.TryGetValue(mapEvent, out list) || list == null || list.Count <= 0;
				if (flag2)
				{
					TORAutoResolveRetreatPatches.PendingFugitivePartySpawnsByMapEvent.Remove(mapEvent);
				}
				else
				{
					for (int i = 0; i < list.Count; i++)
					{
						TORAutoResolveRetreatPatches.PendingFugitivePartySpawn pendingFugitivePartySpawn = list[i];
						Hero hero = pendingFugitivePartySpawn.Hero;
						bool flag3 = hero == null;
						if (!flag3)
						{
							Settlement settlement = hero.CurrentSettlement ?? SettlementHelper.GetBestSettlementToSpawnAround(hero);
							bool flag4 = settlement == null;
							if (!flag4)
							{
								MobileParty mobileParty = MobilePartyHelper.SpawnLordParty(hero, settlement);
								bool flag5 = mobileParty == null;
								if (!flag5)
								{
									bool flag6 = mobileParty.LeaderHero != hero;
									if (flag6)
									{
										hero.ChangeState(Hero.CharacterStates.Active);
										AddHeroToPartyAction.Apply(hero, mobileParty, false);
										mobileParty.ChangePartyLeader(hero);
									}
									foreach (KeyValuePair<CharacterObject, int> keyValuePair in pendingFugitivePartySpawn.EscapedTroops)
									{
										mobileParty.MemberRoster.AddToCounts(keyValuePair.Key, keyValuePair.Value, false, 0, 0, true, -1);
									}
									TORAutoResolveRetreatPatches.AdjustMobilePartyMoraleToTarget(mobileParty, 40f);
									TORAutoResolveRetreatPatches.SetDisorganizedForHours(mobileParty, 3f);
								}
							}
						}
					}
					TORAutoResolveRetreatPatches.PendingFugitivePartySpawnsByMapEvent.Remove(mapEvent);
				}
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0003AF7C File Offset: 0x0003917C
		private static void AdjustMobilePartyMoraleToTarget(MobileParty mobileParty, float targetMorale)
		{
			float num = targetMorale - mobileParty.Morale;
			mobileParty.RecentEventsMorale += num;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0003AFA2 File Offset: 0x000391A2
		private unsafe static void SetDisorganizedForHours(MobileParty mobileParty, float hours)
		{
			mobileParty.SetDisorganized(true);
			*TORAutoResolveRetreatPatches.DisorganizedUntilTime(mobileParty) = CampaignTime.HoursFromNow(hours);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0003AFC4 File Offset: 0x000391C4
		// Note: this type is marked as 'beforefieldinit'.
		static TORAutoResolveRetreatPatches()
		{
			PropertyInfo property = typeof(MapEvent).GetProperty("BattleObserver", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			TORAutoResolveRetreatPatches.BattleObserverGetterMethod = ((property != null) ? property.GetGetMethod(true) : null);
			TORAutoResolveRetreatPatches.BattleObserverGetter = ((TORAutoResolveRetreatPatches.BattleObserverGetterMethod != null) ? ((Func<MapEvent, IBattleObserver>)Delegate.CreateDelegate(typeof(Func<MapEvent, IBattleObserver>), null, TORAutoResolveRetreatPatches.BattleObserverGetterMethod, false)) : null);
		}

		// Token: 0x040002DF RID: 735
		private const float ROUND_LOSS_MORALE_CHANGE_DEFAULT = -3f;

		// Token: 0x040002E0 RID: 736
		private const float ROUND_LOSS_MORALE_CHANGE_BELOW_40 = -2f;

		// Token: 0x040002E1 RID: 737
		private const float ROUND_LOSS_MORALE_CHANGE_BELOW_30 = -1f;

		// Token: 0x040002E2 RID: 738
		private const float ROUND_LOSS_MORALE_THRESHOLD_40 = 40f;

		// Token: 0x040002E3 RID: 739
		private const float ROUND_LOSS_MORALE_THRESHOLD_30 = 30f;

		// Token: 0x040002E4 RID: 740
		private const float VANILLA_MORALE_CHANGE_WHEN_OPPONENT_IS_RETREATING = -3f;

		// Token: 0x040002E5 RID: 741
		private const float VANILLA_MORALE_CHANGE_WHEN_THIS_SIDE_IS_RETREATING = -1f;

		// Token: 0x040002E6 RID: 742
		private const int RUN_AWAY_DISABLED_MAX_SIDE_TROOPS = 120;

		// Token: 0x040002E7 RID: 743
		private const int RUN_AWAY_DISABLED_ENEMY_MULTIPLIER = 5;

		// Token: 0x040002E8 RID: 744
		private const float POST_RETREAT_TARGET_MORALE = 40f;

		// Token: 0x040002E9 RID: 745
		private const float POST_RETREAT_DISORGANIZED_HOURS = 3f;

		// Token: 0x040002EA RID: 746
		private const float RECENT_RETREAT_COOLDOWN_HOURS = 12f;

		// Token: 0x040002EB RID: 747
		private const float ROUTE_ATTEMPTS_BASE_FRACTION_OF_SIM_TICKS_AT_MORALE_20 = 0.2f;

		// Token: 0x040002EC RID: 748
		private const float ROUTE_ATTEMPTS_BONUS_MULTIPLIER_PER_2_MORALE_BELOW_20 = 0.05f;

		// Token: 0x040002ED RID: 749
		private const float ROUTE_ATTEMPTS_START_MORALE = 20f;

		// Token: 0x040002EE RID: 750
		private const float ROUTE_ATTEMPTS_MORALE_STEP = 2f;

		// Token: 0x040002EF RID: 751
		private const int MAX_ROUTE_ATTEMPTS_PER_SIDE_PER_CHECK = 64;

		// Token: 0x040002F0 RID: 752
		private const float ROUTE_SELECTION_TIER_POWER = 1.35f;

		// Token: 0x040002F1 RID: 753
		private const float MIN_ROUTE_CHANCE_TO_ROLL = 0.04f;

		// Token: 0x040002F2 RID: 754
		private const float ROUTE_SELECTION_WEIGHT_CHANCE = 0.7f;

		// Token: 0x040002F3 RID: 755
		private const float ROUTE_SELECTION_WEIGHT_WOUNDED_RATIO = 0.3f;

		// Token: 0x040002F4 RID: 756
		private const float RETREAT_VALUE_HORSE_ARCHER = 0.8f;

		// Token: 0x040002F5 RID: 757
		private const float RETREAT_VALUE_CAVALRY = 0.7f;

		// Token: 0x040002F6 RID: 758
		private const float RETREAT_VALUE_ARCHER = 0.4f;

		// Token: 0x040002F7 RID: 759
		private const float RETREAT_VALUE_INFANTRY = 0.3f;

		// Token: 0x040002F8 RID: 760
		private const float ENEMY_VALUE_HORSE_ARCHER = -0.9f;

		// Token: 0x040002F9 RID: 761
		private const float ENEMY_VALUE_CAVALRY = -0.6f;

		// Token: 0x040002FA RID: 762
		private const float ENEMY_VALUE_ARCHER = -0.6f;

		// Token: 0x040002FB RID: 763
		private const float ENEMY_VALUE_INFANTRY = -0.1f;

		// Token: 0x040002FC RID: 764
		private const float VALOR_RETREAT_REDUCTION_PER_LEVEL = 0.05f;

		// Token: 0x040002FD RID: 765
		private static readonly AccessTools.FieldRef<MobileParty, CampaignTime> DisorganizedUntilTime = AccessTools.FieldRefAccess<MobileParty, CampaignTime>("_disorganizedUntilTime");

		// Token: 0x040002FE RID: 766
		private static readonly AccessTools.FieldRef<MapEventSide, List<UniqueTroopDescriptor>> SimulationTroopList = AccessTools.FieldRefAccess<MapEventSide, List<UniqueTroopDescriptor>>("_simulationTroopList");

		// Token: 0x040002FF RID: 767
		private static readonly AccessTools.FieldRef<MapEventSide, int> SelectedSimulationTroopIndex = AccessTools.FieldRefAccess<MapEventSide, int>("_selectedSimulationTroopIndex");

		// Token: 0x04000300 RID: 768
		private static readonly AccessTools.FieldRef<MapEventSide, UniqueTroopDescriptor> SelectedSimulationTroopDescriptor = AccessTools.FieldRefAccess<MapEventSide, UniqueTroopDescriptor>("_selectedSimulationTroopDescriptor");

		// Token: 0x04000301 RID: 769
		private static readonly AccessTools.FieldRef<MapEventSide, CharacterObject> SelectedSimulationTroop = AccessTools.FieldRefAccess<MapEventSide, CharacterObject>("_selectedSimulationTroop");

		// Token: 0x04000302 RID: 770
		private static readonly Dictionary<PartyBase, TORAutoResolveRetreatPatches.EscapedTroopsCache> EscapedTroopsByParty = new Dictionary<PartyBase, TORAutoResolveRetreatPatches.EscapedTroopsCache>();

		// Token: 0x04000303 RID: 771
		private static readonly Dictionary<MobileParty, TORAutoResolveRetreatPatches.RecentRetreatInfo> RecentRetreatInfoByParty = new Dictionary<MobileParty, TORAutoResolveRetreatPatches.RecentRetreatInfo>();

		// Token: 0x04000304 RID: 772
		private static readonly Dictionary<MapEvent, TORAutoResolveRetreatPatches.PendingRetreatCooldown> PendingRetreatCooldownByMapEvent = new Dictionary<MapEvent, TORAutoResolveRetreatPatches.PendingRetreatCooldown>();

		// Token: 0x04000305 RID: 773
		private static readonly Dictionary<MapEvent, TORAutoResolveRetreatPatches.RetreatRoutingState> RetreatRoutingStateByMapEvent = new Dictionary<MapEvent, TORAutoResolveRetreatPatches.RetreatRoutingState>();

		// Token: 0x04000306 RID: 774
		private static readonly Dictionary<MapEvent, List<TORAutoResolveRetreatPatches.PendingFugitivePartySpawn>> PendingFugitivePartySpawnsByMapEvent = new Dictionary<MapEvent, List<TORAutoResolveRetreatPatches.PendingFugitivePartySpawn>>();

		// Token: 0x04000307 RID: 775
		private static readonly HashSet<MobileParty> PostRetreatPartiesNeedingFinalOverrides = new HashSet<MobileParty>();

		// Token: 0x04000308 RID: 776
		private static readonly MethodInfo BattleObserverGetterMethod;

		// Token: 0x04000309 RID: 777
		private static readonly Func<MapEvent, IBattleObserver> BattleObserverGetter;

		// Token: 0x020003E5 RID: 997
		private sealed class RetreatRoutingState
		{
			// Token: 0x04001094 RID: 4244
			public bool IsAttackerInRetreatMode;

			// Token: 0x04001095 RID: 4245
			public bool IsDefenderInRetreatMode;

			// Token: 0x04001096 RID: 4246
			public int LastProcessedWonRoundCountForAttacker;

			// Token: 0x04001097 RID: 4247
			public int LastProcessedWonRoundCountForDefender;

			// Token: 0x04001098 RID: 4248
			public readonly HashSet<UniqueTroopDescriptor> SimulationTroopsSet = new HashSet<UniqueTroopDescriptor>();

			// Token: 0x04001099 RID: 4249
			public readonly List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> CandidateBuffer = new List<TORAutoResolveRetreatPatches.RoutableTroopCandidate>(64);

			// Token: 0x0400109A RID: 4250
			public readonly List<TORAutoResolveRetreatPatches.RoutableTroopCandidate> SelectedCandidateBuffer = new List<TORAutoResolveRetreatPatches.RoutableTroopCandidate>(64);

			// Token: 0x0400109B RID: 4251
			public readonly Dictionary<CharacterObject, float> WoundedRatiosByTroop = new Dictionary<CharacterObject, float>(64);
		}

		// Token: 0x020003E6 RID: 998
		private readonly struct PendingRetreatCooldown
		{
			// Token: 0x06001D33 RID: 7475 RVA: 0x000E38C2 File Offset: 0x000E1AC2
			public PendingRetreatCooldown(List<MobileParty> retreatingParties, MobileParty attackerParty)
			{
				this.RetreatingParties = retreatingParties;
				this.AttackerParty = attackerParty;
			}

			// Token: 0x0400109C RID: 4252
			public readonly List<MobileParty> RetreatingParties;

			// Token: 0x0400109D RID: 4253
			public readonly MobileParty AttackerParty;
		}

		// Token: 0x020003E7 RID: 999
		private sealed class PendingFugitivePartySpawn
		{
			// Token: 0x06001D34 RID: 7476 RVA: 0x000E38D3 File Offset: 0x000E1AD3
			public PendingFugitivePartySpawn(Hero hero, Dictionary<CharacterObject, int> escapedTroops)
			{
				this.Hero = hero;
				this.EscapedTroops = new Dictionary<CharacterObject, int>(escapedTroops);
			}

			// Token: 0x0400109E RID: 4254
			public readonly Hero Hero;

			// Token: 0x0400109F RID: 4255
			public readonly Dictionary<CharacterObject, int> EscapedTroops;
		}

		// Token: 0x020003E8 RID: 1000
		private sealed class EscapedTroopsCache
		{
			// Token: 0x06001D35 RID: 7477 RVA: 0x000E38F0 File Offset: 0x000E1AF0
			public EscapedTroopsCache(PartyBase party)
			{
				this.IsLordParty = party.IsMobile && party.MobileParty.IsLordParty;
				this.OriginalLeaderHero = (this.IsLordParty ? party.LeaderHero : null);
				this.EscapedTroops = new Dictionary<CharacterObject, int>();
			}

			// Token: 0x040010A0 RID: 4256
			public readonly bool IsLordParty;

			// Token: 0x040010A1 RID: 4257
			public readonly Hero OriginalLeaderHero;

			// Token: 0x040010A2 RID: 4258
			public readonly Dictionary<CharacterObject, int> EscapedTroops;
		}

		// Token: 0x020003E9 RID: 1001
		private readonly struct RecentRetreatInfo
		{
			// Token: 0x06001D36 RID: 7478 RVA: 0x000E3943 File Offset: 0x000E1B43
			public RecentRetreatInfo(MobileParty attackerParty, CampaignTime cooldownUntilTime)
			{
				this.AttackerParty = attackerParty;
				this.CooldownUntilTime = cooldownUntilTime;
			}

			// Token: 0x040010A3 RID: 4259
			public readonly MobileParty AttackerParty;

			// Token: 0x040010A4 RID: 4260
			public readonly CampaignTime CooldownUntilTime;
		}

		// Token: 0x020003EA RID: 1002
		private readonly struct RoutableTroopCandidate
		{
			// Token: 0x06001D37 RID: 7479 RVA: 0x000E3954 File Offset: 0x000E1B54
			public RoutableTroopCandidate(UniqueTroopDescriptor troopDescriptor, PartyBase troopParty, CharacterObject troop, float chance, float weight)
			{
				this.TroopDescriptor = troopDescriptor;
				this.TroopParty = troopParty;
				this.Troop = troop;
				this.Chance = chance;
				this.Weight = weight;
			}

			// Token: 0x040010A5 RID: 4261
			public readonly UniqueTroopDescriptor TroopDescriptor;

			// Token: 0x040010A6 RID: 4262
			public readonly PartyBase TroopParty;

			// Token: 0x040010A7 RID: 4263
			public readonly CharacterObject Troop;

			// Token: 0x040010A8 RID: 4264
			public readonly float Chance;

			// Token: 0x040010A9 RID: 4265
			public readonly float Weight;
		}

		// Token: 0x020003EB RID: 1003
		[HarmonyPatch(typeof(MapEvent), "CheckSideRunAway")]
		private static class MapEvent_CheckSideRunAway_Patch
		{
			// Token: 0x06001D38 RID: 7480 RVA: 0x000E397C File Offset: 0x000E1B7C
			private static bool Prefix(MapEvent __instance, MapEventSide mapEventSide)
			{
				bool flag = __instance.RetreatingSide != BattleSideEnum.None;
				bool flag2;
				if (flag)
				{
					flag2 = true;
				}
				else
				{
					bool flag3 = !TORAutoResolveRetreatPatches.ShouldUseRetreatRouting(__instance, mapEventSide);
					if (flag3)
					{
						flag2 = true;
					}
					else
					{
						PartyBase leaderParty = mapEventSide.LeaderParty;
						PartyBase leaderParty2 = mapEventSide.OtherSide.LeaderParty;
						bool flag4 = leaderParty == null || leaderParty2 == null;
						if (flag4)
						{
							flag2 = true;
						}
						else
						{
							bool flag5 = !leaderParty.IsMobile || !leaderParty2.IsMobile;
							if (flag5)
							{
								flag2 = true;
							}
							else
							{
								bool flag6 = TORAutoResolveRetreatPatches.IsRecentRetreatCooldownActive(mapEventSide);
								if (flag6)
								{
									flag2 = false;
								}
								else
								{
									int troopCount = mapEventSide.TroopCount;
									int troopCount2 = mapEventSide.OtherSide.TroopCount;
									bool flag7 = troopCount > 0 && troopCount < 120 && troopCount2 >= troopCount * 5;
									if (flag7)
									{
										flag2 = false;
									}
									else
									{
										TORAutoResolveRetreatPatches.RetreatRoutingState orCreateRetreatRoutingState = TORAutoResolveRetreatPatches.GetOrCreateRetreatRoutingState(__instance);
										bool flag8 = !TORAutoResolveRetreatPatches.IsRetreatModeActiveForSide(mapEventSide, orCreateRetreatRoutingState);
										if (flag8)
										{
											bool flag9 = !TORAutoResolveRetreatPatches.IsRetreatTriggerSatisfied(__instance, mapEventSide);
											if (flag9)
											{
												return false;
											}
											TORAutoResolveRetreatPatches.ActivateRetreatModeForSide(mapEventSide, orCreateRetreatRoutingState);
										}
										bool flag10 = mapEventSide.GetSideMorale() > 20f;
										if (flag10)
										{
											flag2 = false;
										}
										else
										{
											bool flag11 = !TORAutoResolveRetreatPatches.ShouldAttemptRoutingAfterThisRoundLoss(__instance, mapEventSide, orCreateRetreatRoutingState);
											if (flag11)
											{
												flag2 = false;
											}
											else
											{
												bool flag12 = TORAutoResolveRetreatPatches.ApplyPartialRouting(mapEventSide, orCreateRetreatRoutingState);
												bool flag13 = !flag12;
												if (flag13)
												{
													flag2 = false;
												}
												else
												{
													List<MobileParty> list = new List<MobileParty>();
													for (int i = 0; i < mapEventSide.Parties.Count; i++)
													{
														PartyBase party = mapEventSide.Parties[i].Party;
														bool flag14 = party == null || !party.IsMobile;
														if (!flag14)
														{
															MobileParty mobileParty = party.MobileParty;
															bool flag15 = !list.Contains(mobileParty);
															if (flag15)
															{
																list.Add(mobileParty);
															}
														}
													}
													TORAutoResolveRetreatPatches.PendingRetreatCooldownByMapEvent[__instance] = new TORAutoResolveRetreatPatches.PendingRetreatCooldown(list, leaderParty2.MobileParty);
													flag2 = false;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				return flag2;
			}
		}

		// Token: 0x020003EC RID: 1004
		[HarmonyPatch(typeof(MapEvent), "FinishBattle")]
		private static class MapEvent_FinishBattle_Patch
		{
			// Token: 0x06001D39 RID: 7481 RVA: 0x000E3B80 File Offset: 0x000E1D80
			private static void Postfix(MapEvent __instance)
			{
				TORAutoResolveRetreatPatches.PendingRetreatCooldown pendingRetreatCooldown;
				bool flag = TORAutoResolveRetreatPatches.PendingRetreatCooldownByMapEvent.TryGetValue(__instance, out pendingRetreatCooldown);
				if (flag)
				{
					CampaignTime campaignTime = CampaignTime.HoursFromNow(12f);
					for (int i = 0; i < pendingRetreatCooldown.RetreatingParties.Count; i++)
					{
						MobileParty mobileParty = pendingRetreatCooldown.RetreatingParties[i];
						TORAutoResolveRetreatPatches.RecentRetreatInfoByParty[mobileParty] = new TORAutoResolveRetreatPatches.RecentRetreatInfo(pendingRetreatCooldown.AttackerParty, campaignTime);
					}
				}
				TORAutoResolveRetreatPatches.PendingRetreatCooldownByMapEvent.Remove(__instance);
				TORAutoResolveRetreatPatches.SpawnPendingFugitivePartiesIfAny(__instance);
				TORAutoResolveRetreatPatches.RetreatRoutingStateByMapEvent.Remove(__instance);
			}
		}

		// Token: 0x020003ED RID: 1005
		[HarmonyPatch(typeof(DefaultBattleRewardModel), "CalculateMoraleChangeOnRoundVictory")]
		private static class DefaultBattleRewardModel_CalculateMoraleChangeOnRoundVictory_Patch
		{
			// Token: 0x06001D3A RID: 7482 RVA: 0x000E3C10 File Offset: 0x000E1E10
			private static bool Prefix(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner, ref ExplainedNumber __result)
			{
				bool flag = !party.IsMobile || roundWinner == BattleSideEnum.None;
				bool flag2;
				if (flag)
				{
					__result = new ExplainedNumber(0f, false, null);
					flag2 = false;
				}
				else
				{
					MapEvent mapEvent = partySide.MapEvent;
					bool flag3 = !TORAutoResolveRetreatPatches.ShouldUseRetreatRouting(mapEvent, partySide);
					if (flag3)
					{
						flag2 = true;
					}
					else
					{
						bool flag4 = mapEvent.RetreatingSide != BattleSideEnum.None;
						if (flag4)
						{
							float num = 0f;
							bool flag5 = mapEvent.RetreatingSide == party.OpponentSide;
							if (flag5)
							{
								num = -3f;
							}
							else
							{
								bool flag6 = mapEvent.RetreatingSide == party.Side;
								if (flag6)
								{
									num = -1f;
								}
							}
							__result = new ExplainedNumber(num, false, null);
							flag2 = false;
						}
						else
						{
							bool flag7 = roundWinner == party.Side;
							if (flag7)
							{
								__result = new ExplainedNumber(0f, false, null);
								flag2 = false;
							}
							else
							{
								float morale = party.MobileParty.Morale;
								bool flag8 = morale < 30f;
								if (flag8)
								{
									__result = new ExplainedNumber(-1f, false, null);
									flag2 = false;
								}
								else
								{
									bool flag9 = morale < 40f;
									if (flag9)
									{
										__result = new ExplainedNumber(-2f, false, null);
										flag2 = false;
									}
									else
									{
										__result = new ExplainedNumber(-3f, false, null);
										flag2 = false;
									}
								}
							}
						}
					}
				}
				return flag2;
			}
		}

		// Token: 0x020003EE RID: 1006
		[HarmonyPatch(typeof(MapEvent), "LootDefeatedPartyMembers")]
		private static class MapEvent_LootDefeatedPartyMembers_Patch
		{
			// Token: 0x06001D3B RID: 7483 RVA: 0x000E3D68 File Offset: 0x000E1F68
			private static void Postfix(MapEvent __instance, MBReadOnlyList<MapEventParty> winnerParties, MBReadOnlyList<MapEventParty> defeatedParties)
			{
				bool flag = defeatedParties == null || defeatedParties.Count <= 0;
				if (!flag)
				{
					bool flag2;
					if (__instance.EventType != MapEvent.BattleTypes.FieldBattle)
					{
						Settlement mapEventSettlement = __instance.MapEventSettlement;
						flag2 = ((mapEventSettlement != null) ? mapEventSettlement.SiegeEvent : null) == null;
					}
					else
					{
						flag2 = false;
					}
					bool flag3 = flag2;
					if (!flag3)
					{
						for (int i = 0; i < defeatedParties.Count; i++)
						{
							MapEventParty mapEventParty = defeatedParties[i];
							PartyBase party = mapEventParty.Party;
							bool flag4 = party == null || !party.IsMobile;
							if (!flag4)
							{
								TORAutoResolveRetreatPatches.EscapedTroopsCache escapedTroopsCache;
								bool flag5 = !TORAutoResolveRetreatPatches.EscapedTroopsByParty.TryGetValue(party, out escapedTroopsCache);
								if (!flag5)
								{
									bool flag6 = !TORAutoResolveRetreatPatches.ShouldUsePostRetreatCustom(__instance, party.MapEventSide);
									if (flag6)
									{
										TORAutoResolveRetreatPatches.EscapedTroopsByParty.Remove(party);
									}
									else
									{
										bool flag7 = !escapedTroopsCache.IsLordParty;
										bool flag8 = escapedTroopsCache.IsLordParty && escapedTroopsCache.OriginalLeaderHero != null;
										if (flag8)
										{
											flag7 = escapedTroopsCache.OriginalLeaderHero.HeroState == Hero.CharacterStates.Fugitive;
										}
										bool flag9 = flag7;
										if (flag9)
										{
											bool flag10 = escapedTroopsCache.IsLordParty && escapedTroopsCache.OriginalLeaderHero != null && escapedTroopsCache.OriginalLeaderHero.HeroState == Hero.CharacterStates.Fugitive;
											if (flag10)
											{
												TORAutoResolveRetreatPatches.RegisterPendingFugitivePartySpawn(__instance, escapedTroopsCache.OriginalLeaderHero, escapedTroopsCache.EscapedTroops);
												TORAutoResolveRetreatPatches.EscapedTroopsByParty.Remove(party);
												goto IL_01CC;
											}
											foreach (KeyValuePair<CharacterObject, int> keyValuePair in escapedTroopsCache.EscapedTroops)
											{
												party.MemberRoster.AddToCounts(keyValuePair.Key, keyValuePair.Value, false, 0, 0, true, -1);
											}
											TORAutoResolveRetreatPatches.PostRetreatPartiesNeedingFinalOverrides.Add(party.MobileParty);
										}
										TORAutoResolveRetreatPatches.EscapedTroopsByParty.Remove(party);
									}
								}
							}
							IL_01CC:;
						}
					}
				}
			}
		}

		// Token: 0x020003EF RID: 1007
		[HarmonyPatch(typeof(CampaignEventDispatcher), "OnMapEventEnded")]
		private static class CampaignEventDispatcher_OnMapEventEnded_Patch
		{
			// Token: 0x06001D3C RID: 7484 RVA: 0x000E3F68 File Offset: 0x000E2168
			private static void Postfix(MapEvent mapEvent)
			{
				bool flag = TORAutoResolveRetreatPatches.PostRetreatPartiesNeedingFinalOverrides.Count <= 0;
				if (!flag)
				{
					foreach (MobileParty mobileParty in TORAutoResolveRetreatPatches.PostRetreatPartiesNeedingFinalOverrides)
					{
						TORAutoResolveRetreatPatches.AdjustMobilePartyMoraleToTarget(mobileParty, 40f);
						TORAutoResolveRetreatPatches.SetDisorganizedForHours(mobileParty, 3f);
					}
					TORAutoResolveRetreatPatches.PostRetreatPartiesNeedingFinalOverrides.Clear();
				}
			}
		}

		// Token: 0x020003F0 RID: 1008
		[HarmonyPatch(typeof(DefaultSettlementValueModel), "GeographicalAdvantageForFaction")]
		private static class DefaultSettlementValueModel_GeographicalAdvantageForFaction_Patch
		{
			// Token: 0x06001D3D RID: 7485 RVA: 0x000E3FF4 File Offset: 0x000E21F4
			private static bool Prefix(IFaction faction, ref float __result)
			{
				bool flag = faction == null;
				bool flag2;
				if (flag)
				{
					flag2 = true;
				}
				else
				{
					bool flag3 = faction.FactionMidSettlement != null;
					if (flag3)
					{
						flag2 = true;
					}
					else
					{
						Clan clan = faction as Clan;
						bool flag4 = clan != null;
						if (flag4)
						{
							clan.CalculateMidSettlement();
							bool flag5 = clan.FactionMidSettlement != null;
							if (flag5)
							{
								return true;
							}
						}
						__result = 0f;
						flag2 = false;
					}
				}
				return flag2;
			}
		}
	}
}
