using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002AD RID: 685
	public static class CommonAIDecisionFunctions
	{
		// Token: 0x060016AD RID: 5805 RVA: 0x000C9024 File Offset: 0x000C7224
		public static Func<Target, float> WindsOfMagicRemainingRatio(Agent behaviorAgent)
		{
			CommonAIDecisionFunctions.<>c__DisplayClass0_0 CS$<>8__locals1 = new CommonAIDecisionFunctions.<>c__DisplayClass0_0();
			CommonAIDecisionFunctions.<>c__DisplayClass0_0 CS$<>8__locals2 = CS$<>8__locals1;
			Hero hero = behaviorAgent.GetHero();
			CS$<>8__locals2.heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			return delegate(Target target)
			{
				bool flag = CS$<>8__locals1.heroExtendedInfo == null;
				float num;
				if (flag)
				{
					num = 1f;
				}
				else
				{
					num = CS$<>8__locals1.heroExtendedInfo.GetCustomResourceValue("WindsOfMagic") / CS$<>8__locals1.heroExtendedInfo.MaxWindsOfMagic;
				}
				return num;
			};
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000C9060 File Offset: 0x000C7260
		public static Func<Target, float> FormationUnderFire()
		{
			return (Target target) => target.Formation.QuerySystem.UnderRangedAttackRatio;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000C9094 File Offset: 0x000C7294
		public static Func<Target, float> FormationCasualties()
		{
			return (Target target) => target.Formation.QuerySystem.CasualtyRatio;
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000C90C8 File Offset: 0x000C72C8
		public static Func<Target, float> TargetDistanceToHostiles(Team team = null)
		{
			return delegate(Target target)
			{
				bool flag = team != null;
				float num2;
				if (flag)
				{
					float num = target.TacticalPosition.Position.AsVec2.Distance(team.QuerySystem.AverageEnemyPosition);
					num2 = num;
				}
				else
				{
					bool flag2 = target.Formation != null;
					if (flag2)
					{
						FormationQuerySystem cachedClosestEnemyFormation = target.Formation.CachedClosestEnemyFormation;
						bool flag3 = cachedClosestEnemyFormation == null || cachedClosestEnemyFormation.Formation == null;
						if (flag3)
						{
							num2 = float.MaxValue;
						}
						else
						{
							Vec3 positionPrioritizeCalculated = target.GetPositionPrioritizeCalculated();
							bool flag4 = positionPrioritizeCalculated == Vec3.Invalid;
							if (flag4)
							{
								num2 = float.MaxValue;
							}
							else
							{
								num2 = positionPrioritizeCalculated.AsVec2.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2);
							}
						}
					}
					else
					{
						num2 = 0f;
					}
				}
				return num2;
			};
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x000C90F4 File Offset: 0x000C72F4
		public static Func<Target, float> TargetDistanceToOwnArmy(Team team = null)
		{
			return delegate(Target target)
			{
				bool flag = team != null;
				float num2;
				if (flag)
				{
					float num = target.TacticalPosition.Position.AsVec2.Distance(team.QuerySystem.AveragePosition);
					num2 = num;
				}
				else
				{
					num2 = 0f;
				}
				return num2;
			};
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x000C9120 File Offset: 0x000C7320
		public static Func<Target, float> DistanceToTarget(Func<Vec3> provider)
		{
			return delegate(Target target)
			{
				Vec3 position = target.GetPosition();
				bool flag = position == Vec3.Invalid;
				float num;
				if (flag)
				{
					num = float.MaxValue;
				}
				else
				{
					num = provider().Distance(position);
				}
				return num;
			};
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x000C914C File Offset: 0x000C734C
		public static Func<Target, float> FormationPower()
		{
			return (Target target) => target.Formation.QuerySystem.FormationPower;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x000C9180 File Offset: 0x000C7380
		public static Func<Target, float> RangedUnitRatio()
		{
			return (Target target) => target.Formation.QuerySystem.RangedUnitRatio;
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x000C91B4 File Offset: 0x000C73B4
		public static Func<Target, float> InfantryUnitRatio()
		{
			return (Target target) => target.Formation.QuerySystem.InfantryUnitRatio;
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x000C91E8 File Offset: 0x000C73E8
		public static Func<Target, float> CavalryUnitRatio()
		{
			return (Target target) => target.Formation.QuerySystem.CavalryUnitRatio;
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x000C921C File Offset: 0x000C741C
		public static Func<Target, float> Dispersedness()
		{
			return (Target target) => (float)target.Formation.UnitSpacing;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x000C9250 File Offset: 0x000C7450
		public static Func<Target, float> TargetSpeed()
		{
			return (Target target) => target.Formation.CachedCurrentVelocity.Length;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000C9284 File Offset: 0x000C7484
		public static Func<Target, float> BalanceOfPower(Agent agent)
		{
			return (Target target) => agent.Team.QuerySystem.TeamPower / (CommonAIDecisionFunctions.CalculateEnemyTotalPower(agent.Team) + agent.Team.QuerySystem.TeamPower);
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x000C92B0 File Offset: 0x000C74B0
		public static Func<Target, float> LocalBalanceOfPower(Agent agent)
		{
			return (Target target) => Math.Max(1f, agent.Formation.QuerySystem.LocalPowerRatio);
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000C92DC File Offset: 0x000C74DC
		public static float CalculateEnemyTotalPower(Team chosenTeam)
		{
			float num = 0f;
			foreach (Team team in Mission.Current.GetEnemyTeamsOf(chosenTeam))
			{
				num += team.QuerySystem.TeamPower;
			}
			return num;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x000C934C File Offset: 0x000C754C
		public static float CalculateTeamTotalPower(Team chosenTeam)
		{
			return chosenTeam.QuerySystem.TeamPower;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x000C936C File Offset: 0x000C756C
		public static Func<Target, float> AssessPositionForArtillery()
		{
			return delegate(Target target)
			{
				float num = 0.2f;
				bool flag = target.TacticalPosition.TacticalPositionType == TacticalPosition.TacticalPositionTypeEnum.HighGround;
				if (flag)
				{
					num += 0.6f;
				}
				bool flag2 = target.TacticalPosition.TacticalPositionType == TacticalPosition.TacticalPositionTypeEnum.Cliff;
				if (flag2)
				{
					num += 0.6f;
				}
				bool flag3 = target.TacticalPosition.TacticalPositionType == TacticalPosition.TacticalPositionTypeEnum.ChokePoint;
				if (flag3)
				{
					num += 0.6f;
				}
				bool flag4 = target.TacticalPosition.TacticalRegionMembership == TacticalRegion.TacticalRegionTypeEnum.Opening;
				if (flag4)
				{
					num += 0.2f;
				}
				bool flag5 = target.TacticalPosition.TacticalRegionMembership == TacticalRegion.TacticalRegionTypeEnum.Forest;
				if (flag5)
				{
					num -= 0.1f;
				}
				bool flag6 = target.TacticalPosition.TacticalRegionMembership == TacticalRegion.TacticalRegionTypeEnum.DifficultTerrain;
				if (flag6)
				{
					num -= 0.05f;
				}
				return num;
			};
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x000C93A0 File Offset: 0x000C75A0
		public static Func<Target, float> PositionHeight()
		{
			return (Target target) => target.TacticalPosition.Position.GetGroundZ();
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x000C93D4 File Offset: 0x000C75D4
		public static Func<Target, float> UnitCount()
		{
			return delegate(Target target)
			{
				Formation formation = target.Formation;
				return (float)((formation != null) ? formation.CountOfUnits : 1);
			};
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x000C9408 File Offset: 0x000C7608
		public static Func<Target, float> TargetDistanceToPosition(TacticalPosition position)
		{
			return (Target target) => (position == null) ? 1f : target.TacticalPosition.Position.AsVec2.Distance(position.Position.AsVec2);
		}
	}
}
