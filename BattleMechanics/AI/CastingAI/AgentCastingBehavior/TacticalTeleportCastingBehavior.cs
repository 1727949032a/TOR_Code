using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002CA RID: 714
	public class TacticalTeleportCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x06001766 RID: 5990 RVA: 0x000CC9DE File Offset: 0x000CABDE
		public TacticalTeleportCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.15f;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000CC9F8 File Offset: 0x000CABF8
		public override List<BehaviorOption> CalculateUtility()
		{
			List<BehaviorOption> list = new List<BehaviorOption>();
			Ability ability = this.Agent.GetAbility(this.AbilityIndex);
			TextObject textObject;
			bool flag = ability.IsOnCooldown() || !ability.CanCast(this.Agent, out textObject);
			List<BehaviorOption> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				MBList<Agent> nearbyAllyAgents = Mission.Current.GetNearbyAllyAgents(this.Agent.Position.AsVec2, 8f, this.Agent.Team, new MBList<Agent>());
				nearbyAllyAgents.Remove(this.Agent);
				List<Agent> list3 = nearbyAllyAgents.Where((Agent a) => a != null && a.IsActive() && !a.HasMount && !a.IsRangedCached).ToList<Agent>();
				bool flag2 = list3.Count < 3;
				if (flag2)
				{
					list2 = list;
				}
				else
				{
					float num = this.CalculateAllyGroupPower(list3);
					BasicCharacterObject character = this.Agent.Character;
					float num2 = num + ((character != null) ? character.GetPower() : 20f);
					List<Formation> list4 = (from f in this.Agent.Team.GetEnemyTeams().SelectMany((Team team) => team.GetFormations())
						where f.CountOfUnitsWithoutDetachedOnes > 0
						select f).Where(delegate(Formation f)
					{
						bool isCavalryFormation = f.QuerySystem.IsCavalryFormation;
						bool flag5 = !isCavalryFormation;
						return flag5 || f.QuerySystem.MovementSpeedMaximum < 0.3f;
					}).ToList<Formation>();
					float num3 = (this.Agent.IsHero ? 0.7f : 0.5f);
					foreach (Formation formation in list4)
					{
						float formationPower = formation.QuerySystem.FormationPower;
						float num4 = num2 / MathF.Max(formationPower, 1f);
						bool flag3 = num4 < num3;
						if (!flag3)
						{
							Target target = this.CreateTeleportTarget(formation, list3, num4);
							bool flag4 = target != null;
							if (flag4)
							{
								list.Add(new BehaviorOption
								{
									Target = target,
									Behavior = this,
									UtilityValue = target.UtilityValue
								});
							}
						}
					}
					list2 = list;
				}
			}
			return list2;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000CCC50 File Offset: 0x000CAE50
		private float CalculateAllyGroupPower(List<Agent> allies)
		{
			float num = 0f;
			foreach (Agent agent in allies)
			{
				bool flag = ((agent != null) ? agent.Character : null) != null;
				if (flag)
				{
					num += agent.Character.GetPower();
				}
			}
			return num;
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000CCCCC File Offset: 0x000CAECC
		private Target CreateTeleportTarget(Formation enemyFormation, List<Agent> meleeAllies, float powerRatio)
		{
			Vec3 vec = enemyFormation.GetAveragePositionOfUnits(true, false).ToVec3(0f);
			Vec2 estimatedDirection = enemyFormation.QuerySystem.EstimatedDirection;
			float num = this.Agent.Position.Distance(vec);
			bool flag = num > 80f;
			Target target;
			if (flag)
			{
				target = null;
			}
			else
			{
				Vec2 vec2 = new Vec2(-estimatedDirection.y, estimatedDirection.x);
				float num2 = enemyFormation.Width / 2f;
				Vec3? vec3 = null;
				float num3 = 0f;
				Vec2[] array = new Vec2[]
				{
					new Vec2(-estimatedDirection.x * 5f + vec2.x * (num2 + 3f), -estimatedDirection.y * 5f + vec2.y * (num2 + 3f)),
					new Vec2(-estimatedDirection.x * 5f - vec2.x * (num2 + 3f), -estimatedDirection.y * 5f - vec2.y * (num2 + 3f)),
					new Vec2(-estimatedDirection.x * 8f, -estimatedDirection.y * 8f)
				};
				foreach (Vec2 vec4 in array)
				{
					Vec2 vec5 = vec.AsVec2 + vec4;
					float num4 = 0f;
					Mission.Current.Scene.GetHeightAtPoint(vec5, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num4);
					Vec3 vec6 = new Vec3(vec5.x, vec5.y, num4, -1f);
					bool flag2 = this.IsValidTeleportPosition(vec6, vec);
					if (flag2)
					{
						float num5 = this.ScoreFlankingPosition(vec6, vec, estimatedDirection);
						bool flag3 = num5 > num3;
						if (flag3)
						{
							num3 = num5;
							vec3 = new Vec3?(vec6);
						}
					}
				}
				bool flag4 = vec3 == null;
				if (flag4)
				{
					target = null;
				}
				else
				{
					float num6 = this.CalculateTeleportUtility(vec3.Value, enemyFormation, meleeAllies.Count, powerRatio);
					target = new Target
					{
						Formation = enemyFormation,
						SelectedWorldPosition = vec3.Value,
						UtilityValue = num6
					};
				}
			}
			return target;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000CCF1C File Offset: 0x000CB11C
		private bool IsValidTeleportPosition(Vec3 position, Vec3 formationCenter)
		{
			bool flag = this.Agent.Position.Distance(position) > 80f;
			return !flag;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000CCF54 File Offset: 0x000CB154
		private float ScoreFlankingPosition(Vec3 position, Vec3 formationCenter, Vec2 formationDirection)
		{
			float num = 1f;
			Vec2 vec = (position.AsVec2 - formationCenter.AsVec2).Normalized();
			float num2 = Vec2.DotProduct(vec, -formationDirection);
			return num * MathF.Max(0.5f, num2);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x000CCFA8 File Offset: 0x000CB1A8
		private float CalculateTeleportUtility(Vec3 targetPosition, Formation enemyFormation, int meleeAllyCount, float powerRatio)
		{
			float num = 0f;
			float num2 = MathF.Clamp((powerRatio - 0.5f) / 1.5f * 0.2f + 0.2f, 0.2f, 0.4f);
			num += num2;
			float num3 = MathF.Min((float)meleeAllyCount / 10f, 0.25f);
			num += num3;
			float num4 = enemyFormation.QuerySystem.RangedUnitRatio * 0.4f;
			num += num4;
			float num5 = 0f;
			bool flag = enemyFormation.QuerySystem.UnderRangedAttackRatio > 0.3f;
			if (flag)
			{
				num5 += 0.15f;
			}
			bool flag2 = enemyFormation.QuerySystem.MovementSpeedMaximum > 0.5f;
			if (flag2)
			{
				num5 += 0.1f;
			}
			bool flag3 = enemyFormation.QuerySystem.MakingRangedAttackRatio < 0.5f && enemyFormation.QuerySystem.InfantryUnitRatio > 0.5f;
			if (flag3)
			{
				num5 += 0.1f;
			}
			num += num5;
			float num6 = this.Agent.Position.Distance(targetPosition);
			float num7 = MathF.Clamp(num6 / 60f, 0.05f, 0.15f);
			num += num7;
			return MathF.Min(num, 1f);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x000CD0EC File Offset: 0x000CB2EC
		protected override Target UpdateTarget(Target target)
		{
			bool flag = target.Formation != null;
			if (flag)
			{
				MBList<Agent> nearbyAllyAgents = Mission.Current.GetNearbyAllyAgents(this.Agent.Position.AsVec2, 8f, this.Agent.Team, new MBList<Agent>());
				nearbyAllyAgents.Remove(this.Agent);
				List<Agent> list = nearbyAllyAgents.Where((Agent a) => a != null && a.IsActive() && !a.HasMount && !a.IsRangedCached).ToList<Agent>();
				bool flag2 = list.Count >= 3;
				if (flag2)
				{
					float num = this.CalculateAllyGroupPower(list);
					BasicCharacterObject character = this.Agent.Character;
					float num2 = num + ((character != null) ? character.GetPower() : 20f);
					float formationPower = target.Formation.QuerySystem.FormationPower;
					float num3 = num2 / MathF.Max(formationPower, 1f);
					float num4 = (this.Agent.IsHero ? 0.7f : 0.5f);
					bool flag3 = num3 >= num4;
					if (flag3)
					{
						Target target2 = this.CreateTeleportTarget(target.Formation, list, num3);
						bool flag4 = target2 != null;
						if (flag4)
						{
							target.SelectedWorldPosition = target2.SelectedWorldPosition;
							target.UtilityValue = target2.UtilityValue;
						}
					}
				}
			}
			return target;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x000CD248 File Offset: 0x000CB448
		protected override bool HaveLineOfSightToTarget(Target target)
		{
			bool flag = target.Formation == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Vec3 vec = target.Formation.GetAveragePositionOfUnits(true, false).ToVec3(0f);
				vec.z += 1.5f;
				Vec3 vec2 = this.Agent.Position + new Vec3(0f, 0f, this.Agent.GetEyeGlobalHeight(), -1f);
				float num;
				using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
				{
					Vec3 vec3;
					WeakGameEntity weakGameEntity;
					Mission.Current.Scene.RayCastForClosestEntityOrTerrain(vec2, vec, out num, out vec3, out weakGameEntity, 0.3f, BodyFlags.CommonFocusRayCastExcludeFlags);
				}
				float num2 = vec2.Distance(vec);
				flag2 = float.IsNaN(num) || MathF.Abs(num - num2) < 5f;
			}
			return flag2;
		}

		// Token: 0x04000C95 RID: 3221
		private const float TELEPORT_RADIUS = 8f;

		// Token: 0x04000C96 RID: 3222
		private const int MIN_MELEE_ALLIES = 3;

		// Token: 0x04000C97 RID: 3223
		private const float MIN_POWER_RATIO = 0.5f;

		// Token: 0x04000C98 RID: 3224
		private const float MIN_POWER_RATIO_LORD = 0.7f;

		// Token: 0x04000C99 RID: 3225
		private const float MAX_TELEPORT_DISTANCE = 80f;

		// Token: 0x04000C9A RID: 3226
		private const float FLANK_OFFSET_DISTANCE = 5f;

		// Token: 0x04000C9B RID: 3227
		private const float MIN_DISTANCE_FROM_FORMATION = 3f;
	}
}
