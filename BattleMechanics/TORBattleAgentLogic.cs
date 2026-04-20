using System;
using System.Linq;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000255 RID: 597
	public class TORBattleAgentLogic : BattleAgentLogic
	{
		// Token: 0x0600147F RID: 5247 RVA: 0x000B8E34 File Offset: 0x000B7034
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			bool flag = !this._fixedHirelingSpawn;
			if (flag)
			{
				this.TryFixHirelingSpawn();
			}
			bool flag2 = base.Mission.Mode == MissionMode.Deployment || base.Mission.IsTeleportingAgents || base.Mission.IsSiegeBattle;
			if (flag2)
			{
				this._elapsedSinceLastTick = 0f;
			}
			else
			{
				this._elapsedSinceLastTick += dt;
				bool flag3 = this._elapsedSinceLastTick < 1.5f;
				if (!flag3)
				{
					this._elapsedSinceLastTick = 0f;
					Agent[] array = base.Mission.Agents.ToArray();
					foreach (Agent agent in array)
					{
						bool flag4 = !TORBattleAgentLogic.ShouldProcessAgent(agent);
						if (!flag4)
						{
							EquipmentIndex? equipmentIndex = TORBattleAgentLogic.FindBestLanceWeaponSlot(agent);
							bool flag5 = equipmentIndex == null;
							if (!flag5)
							{
								Agent targetAgent = agent.GetTargetAgent();
								bool flag6 = targetAgent != null && targetAgent.IsActive() && targetAgent.IsHuman && targetAgent.IsEnemyOf(agent);
								if (flag6)
								{
									float lengthSquared = (targetAgent.Position.AsVec2 - agent.Position.AsVec2).LengthSquared;
									float num = 36f;
									bool flag7 = targetAgent.MountAgent == null && lengthSquared <= num;
									if (flag7)
									{
										bool flag8 = TORBattleAgentLogic.IsLanceUsage(agent.WieldedWeapon.CurrentUsageItem);
										if (flag8)
										{
											EquipmentIndex? equipmentIndex2 = TORBattleAgentLogic.FindBestNonLanceMeleeWeaponSlot(agent);
											bool flag9 = equipmentIndex2 != null;
											if (flag9)
											{
												TORBattleAgentLogic.TryWieldSlotIfNotAlready(agent, equipmentIndex2.Value);
											}
										}
										goto IL_0247;
									}
								}
								bool flag10;
								bool flag11;
								bool flag12;
								this.EvaluateLocalThreats(agent, array, out flag10, out flag11, out flag12);
								bool flag13 = !flag10 && flag11;
								bool flag14 = flag13;
								if (flag14)
								{
									bool flag15 = !flag12;
									if (flag15)
									{
										TORBattleAgentLogic.TryWieldSlotIfNotAlready(agent, equipmentIndex.Value);
									}
								}
								else
								{
									bool flag16 = !TORBattleAgentLogic.IsLanceUsage(agent.WieldedWeapon.CurrentUsageItem);
									if (!flag16)
									{
										EquipmentIndex? equipmentIndex3 = TORBattleAgentLogic.FindBestNonLanceMeleeWeaponSlot(agent);
										bool flag17 = equipmentIndex3 == null;
										if (!flag17)
										{
											TORBattleAgentLogic.TryWieldSlotIfNotAlready(agent, equipmentIndex3.Value);
										}
									}
								}
							}
						}
						IL_0247:;
					}
				}
			}
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x000B909C File Offset: 0x000B729C
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				base.OnAgentBuild(agent, banner);
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x000B90C8 File Offset: 0x000B72C8
		public override void OnAgentTeamChanged(Team prevTeam, Team newTeam, Agent agent)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				base.OnAgentTeamChanged(prevTeam, newTeam, agent);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x000B90F4 File Offset: 0x000B72F4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = affectedAgent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, killingBlow);
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x000B9124 File Offset: 0x000B7324
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			bool flag = affectorAgent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				bool flag2;
				if (affectorAgent.IsMount)
				{
					Agent riderAgent = affectorAgent.RiderAgent;
					flag2 = ((riderAgent != null) ? riderAgent.Origin : null) is SummonedAgentOrigin;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (!flag3)
				{
					AttackCollisionData attackCollisionData = collisionData;
					bool flag4 = attackCollisionData.AffectorWeaponSlotOrMissileIndex == -999;
					bool flag5 = flag4;
					if (flag5)
					{
						TORSpellBlowHelper.IsProcessingSpellHit = true;
					}
					try
					{
						base.OnScoreHit(affectedAgent, affectorAgent, attackerWeapon, isBlocked, isSiegeEngineHit, ref blow, ref collisionData, damagedHp, hitDistance, shotDifficulty);
					}
					finally
					{
						bool flag6 = flag4;
						if (flag6)
						{
							TORSpellBlowHelper.IsProcessingSpellHit = false;
						}
					}
				}
			}
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x000B91D4 File Offset: 0x000B73D4
		private void TryFixHirelingSpawn()
		{
			TORBattleAgentLogic.<>c__DisplayClass15_0 CS$<>8__locals1 = new TORBattleAgentLogic.<>c__DisplayClass15_0();
			bool fixedHirelingSpawn = this._fixedHirelingSpawn;
			if (!fixedHirelingSpawn)
			{
				Campaign campaign = Campaign.Current;
				ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
				bool flag = serveAsAHirelingCampaignBehavior == null || !serveAsAHirelingCampaignBehavior.IsEnlisted();
				if (flag)
				{
					this._fixedHirelingSpawn = true;
				}
				else
				{
					bool flag2 = base.Mission.Mode == MissionMode.Deployment || base.Mission.IsTeleportingAgents;
					if (!flag2)
					{
						TORBattleAgentLogic.<>c__DisplayClass15_0 CS$<>8__locals2 = CS$<>8__locals1;
						Hero enlistingLord = serveAsAHirelingCampaignBehavior.EnlistingLord;
						PartyBase partyBase;
						if (enlistingLord == null)
						{
							partyBase = null;
						}
						else
						{
							MobileParty partyBelongedTo = enlistingLord.PartyBelongedTo;
							partyBase = ((partyBelongedTo != null) ? partyBelongedTo.Party : null);
						}
						CS$<>8__locals2.enlistedParty = partyBase;
						bool flag3 = CS$<>8__locals1.enlistedParty == null;
						if (!flag3)
						{
							CS$<>8__locals1.mainAgent = base.Mission.MainAgent;
							bool flag4 = CS$<>8__locals1.mainAgent == null || !CS$<>8__locals1.mainAgent.IsActive();
							if (!flag4)
							{
								bool isSiegeBattle = base.Mission.IsSiegeBattle;
								if (!isSiegeBattle)
								{
									Agent agent2 = base.Mission.Agents.FirstOrDefault(delegate(Agent agent)
									{
										bool flag7;
										if (agent != CS$<>8__locals1.mainAgent && agent.IsActive() && agent.IsHuman)
										{
											IAgentOriginBase origin = agent.Origin;
											flag7 = ((origin != null) ? origin.BattleCombatant : null) == CS$<>8__locals1.enlistedParty;
										}
										else
										{
											flag7 = false;
										}
										return flag7;
									});
									bool flag5 = agent2 == null;
									if (!flag5)
									{
										float num = 144f;
										float lengthSquared = (agent2.Position.AsVec2 - CS$<>8__locals1.mainAgent.Position.AsVec2).LengthSquared;
										bool flag6 = lengthSquared > num;
										if (flag6)
										{
											Vec3 randomPositionAroundPoint = base.Mission.GetRandomPositionAroundPoint(agent2.Position, 0.5f, 2f, true);
											CS$<>8__locals1.mainAgent.TeleportToPosition(randomPositionAroundPoint);
										}
										this._fixedHirelingSpawn = true;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000B9380 File Offset: 0x000B7580
		private static bool ShouldProcessAgent(Agent agent)
		{
			bool flag = !agent.IsActive() || !agent.IsHuman;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = agent == Agent.Main;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = agent.Origin is SummonedAgentOrigin;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool isUsingGameObject = agent.IsUsingGameObject;
						if (isUsingGameObject)
						{
							flag2 = false;
						}
						else
						{
							bool flag5 = agent.MovementLockedState > AgentMovementLockedState.None;
							if (flag5)
							{
								flag2 = false;
							}
							else
							{
								bool flag6 = agent.MountAgent != null;
								if (flag6)
								{
									flag2 = false;
								}
								else
								{
									BasicCharacterObject character = agent.Character;
									FormationClass formationClass = ((character != null) ? character.DefaultFormationClass : FormationClass.Infantry);
									flag2 = formationClass == FormationClass.Cavalry || formationClass == FormationClass.HorseArcher;
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x000B9434 File Offset: 0x000B7634
		private static bool IsLanceUsage(WeaponComponentData usageItem)
		{
			bool flag = usageItem == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !usageItem.IsMeleeWeapon || usageItem.IsRangedWeapon || usageItem.IsShield;
				flag2 = !flag3 && usageItem.WeaponLength > 200;
			}
			return flag2;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x000B9484 File Offset: 0x000B7684
		private void EvaluateLocalThreats(Agent agent, Agent[] missionAgentsSnapshot, out bool hasCloseFootEnemy, out bool hasIncomingMountedCharge, out bool isIncomingMountedChargeTooCloseToSwapToLance)
		{
			hasCloseFootEnemy = false;
			hasIncomingMountedCharge = false;
			isIncomingMountedChargeTooCloseToSwapToLance = false;
			Vec2 asVec = agent.Position.AsVec2;
			float num = 16f;
			float num2 = 900f;
			float num3 = 45.5625f;
			float num4 = 16f;
			float num5 = 0.7225f;
			foreach (Agent agent2 in missionAgentsSnapshot)
			{
				bool flag = !agent2.IsActive() || !agent2.IsHuman;
				if (!flag)
				{
					bool flag2 = agent2 == agent;
					if (!flag2)
					{
						bool flag3 = !agent2.IsEnemyOf(agent);
						if (!flag3)
						{
							Vec2 asVec2 = agent2.Position.AsVec2;
							Vec2 vec = asVec - asVec2;
							float lengthSquared = vec.LengthSquared;
							bool flag4 = agent2.MountAgent == null;
							if (flag4)
							{
								bool flag5 = lengthSquared <= num;
								if (flag5)
								{
									hasCloseFootEnemy = true;
									break;
								}
							}
							else
							{
								bool flag6 = lengthSquared > num2;
								if (!flag6)
								{
									Vec2 asVec3 = agent2.Velocity.AsVec2;
									float lengthSquared2 = asVec3.LengthSquared;
									bool flag7 = lengthSquared2 < num4;
									if (!flag7)
									{
										float num6 = Vec2.DotProduct(asVec3, vec);
										bool flag8 = num6 <= 0f;
										if (!flag8)
										{
											float num7 = num6 * num6;
											float num8 = num5 * lengthSquared2 * lengthSquared;
											bool flag9 = num7 >= num8;
											if (flag9)
											{
												hasIncomingMountedCharge = true;
												bool flag10 = lengthSquared < num3;
												if (flag10)
												{
													isIncomingMountedChargeTooCloseToSwapToLance = true;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x000B9624 File Offset: 0x000B7824
		private static void TryWieldSlotIfNotAlready(Agent agent, EquipmentIndex weaponSlot)
		{
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			bool flag = primaryWieldedItemIndex == weaponSlot;
			if (!flag)
			{
				bool flag2 = primaryWieldedItemIndex == EquipmentIndex.None && !agent.WieldedWeapon.IsEmpty;
				if (!flag2)
				{
					bool flag3 = !agent.GetAgentFlags().HasAnyFlag(AgentFlag.CanWieldWeapon);
					if (!flag3)
					{
						MissionWeapon missionWeapon = agent.Equipment[weaponSlot];
						bool flag4 = missionWeapon.IsEmpty || missionWeapon.CurrentUsageItem == null;
						if (!flag4)
						{
							agent.TryToWieldWeaponInSlot(weaponSlot, Agent.WeaponWieldActionType.WithAnimation, false);
						}
					}
				}
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000B96B8 File Offset: 0x000B78B8
		private static EquipmentIndex? FindBestLanceWeaponSlot(Agent agent)
		{
			EquipmentIndex? equipmentIndex = null;
			int num = -1;
			for (int i = 0; i < 4; i++)
			{
				EquipmentIndex equipmentIndex2 = (EquipmentIndex)i;
				MissionWeapon missionWeapon = agent.Equipment[equipmentIndex2];
				bool flag = missionWeapon.IsEmpty || missionWeapon.CurrentUsageItem == null;
				if (!flag)
				{
					WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
					bool flag2 = !TORBattleAgentLogic.IsLanceUsage(currentUsageItem);
					if (!flag2)
					{
						int weaponLength = currentUsageItem.WeaponLength;
						bool flag3 = weaponLength > num;
						if (flag3)
						{
							num = weaponLength;
							equipmentIndex = new EquipmentIndex?(equipmentIndex2);
						}
					}
				}
			}
			return equipmentIndex;
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000B9758 File Offset: 0x000B7958
		private static EquipmentIndex? FindBestNonLanceMeleeWeaponSlot(Agent agent)
		{
			EquipmentIndex? equipmentIndex = null;
			int num = int.MaxValue;
			for (int i = 0; i < 4; i++)
			{
				EquipmentIndex equipmentIndex2 = (EquipmentIndex)i;
				MissionWeapon missionWeapon = agent.Equipment[equipmentIndex2];
				bool flag = missionWeapon.IsEmpty || missionWeapon.CurrentUsageItem == null;
				if (!flag)
				{
					WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
					bool flag2 = !currentUsageItem.IsMeleeWeapon || currentUsageItem.IsRangedWeapon || currentUsageItem.IsShield;
					if (!flag2)
					{
						bool flag3 = TORBattleAgentLogic.IsLanceUsage(currentUsageItem);
						if (!flag3)
						{
							int weaponLength = currentUsageItem.WeaponLength;
							bool flag4 = weaponLength < num;
							if (flag4)
							{
								num = weaponLength;
								equipmentIndex = new EquipmentIndex?(equipmentIndex2);
							}
						}
					}
				}
			}
			return equipmentIndex;
		}

		// Token: 0x04000B1C RID: 2844
		private const float TICK_INTERVAL_SECONDS = 1.5f;

		// Token: 0x04000B1D RID: 2845
		private const int LANCE_LENGTH_THRESHOLD = 200;

		// Token: 0x04000B1E RID: 2846
		private const float CAVALRY_CHARGE_THREAT_DISTANCE = 30f;

		// Token: 0x04000B1F RID: 2847
		private const float CAVALRY_APPROACH_DOT_THRESHOLD = 0.85f;

		// Token: 0x04000B20 RID: 2848
		private const float MIN_CAVALRY_SPEED_TO_ALLOW_LANCE = 4f;

		// Token: 0x04000B21 RID: 2849
		private const float CLOSE_MELEE_DISTANCE_TO_FORCE_SIDEARM = 4f;

		// Token: 0x04000B22 RID: 2850
		private const float MIN_CAVALRY_DISTANCE_FOR_CHARGE_THREAT = 6.75f;

		// Token: 0x04000B23 RID: 2851
		private const float TARGET_AGENT_DISTANCE_TO_FORCE_SIDEARM = 6f;

		// Token: 0x04000B24 RID: 2852
		private float _elapsedSinceLastTick;

		// Token: 0x04000B25 RID: 2853
		private bool _fixedHirelingSpawn;
	}
}
