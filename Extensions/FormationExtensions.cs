using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Extensions
{
	// Token: 0x02000177 RID: 375
	public static class FormationExtensions
	{
		// Token: 0x06000A60 RID: 2656 RVA: 0x00067D8C File Offset: 0x00065F8C
		public unsafe static bool IsFormationDispersed(this Formation formation, out WorldPosition reformPosition, float speedModifier = 0.5f)
		{
			reformPosition = formation.CachedMedianPosition;
			MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
			bool flag = movementOrder.MovementState == MovementOrder.MovementStateEnum.Charge;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Formation.FormationIntegrityDataGroup cachedFormationIntegrityData = formation.CachedFormationIntegrityData;
				bool flag3 = cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents * formation.CachedMovementSpeed * speedModifier > formation.QuerySystem.IdealAverageDisplacement;
				if (flag3)
				{
					Vec2 vec = (formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - formation.CachedAveragePosition).Normalized();
					Vec2 vec2 = formation.CachedAveragePosition + vec * 5f;
					reformPosition.SetVec2(vec2);
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00067E4C File Offset: 0x0006604C
		public static bool IsFormationBeingChargedByCavalry(this Formation formation, float distanceToCheck = 30f, float minSpeedToRegisterCharge = 2f)
		{
			bool flag = false;
			bool flag2 = formation.CachedClosestEnemyFormation != null && formation.CachedClosestEnemyFormation.IsCavalryFormation;
			if (flag2)
			{
				Vec2 vec = formation.CachedAveragePosition - formation.CachedClosestEnemyFormation.Formation.CachedAveragePosition;
				float num = vec.Normalize();
				Vec2 cachedCurrentVelocity = formation.CachedClosestEnemyFormation.Formation.CachedCurrentVelocity;
				float num2 = cachedCurrentVelocity.Normalize();
				bool flag3 = num < distanceToCheck && num2 > minSpeedToRegisterCharge && vec.DotProduct(cachedCurrentVelocity) > 0.5f;
				if (flag3)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00067EE4 File Offset: 0x000660E4
		public static bool IsMountedSkirmishFormation(this Formation formation, float desiredRatio = 0.6f)
		{
			bool flag = formation != null && formation.QuerySystem.IsCavalryFormation;
			if (flag)
			{
				float ratio = 0f;
				int mountedSkirmishersCount = 0;
				int countedUnits = 0;
				formation.ApplyActionOnEachUnitViaBackupList(delegate(Agent agent)
				{
					bool flag3 = false;
					bool flag4 = ratio <= desiredRatio && (float)countedUnits / (float)formation.CountOfUnits <= desiredRatio;
					if (flag4)
					{
						for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
						{
							bool flag5 = agent.Equipment != null && !agent.Equipment[equipmentIndex].IsEmpty;
							if (flag5)
							{
								bool flag6 = agent.MountAgent != null && agent.Equipment[equipmentIndex].Item.Type == ItemObject.ItemTypeEnum.Thrown && agent.Equipment[equipmentIndex].Amount > 0;
								if (flag6)
								{
									flag3 = true;
									break;
								}
							}
						}
					}
					bool flag7 = flag3;
					int num;
					if (flag7)
					{
						num = mountedSkirmishersCount;
						mountedSkirmishersCount = num + 1;
					}
					num = countedUnits;
					countedUnits = num + 1;
					ratio = (float)mountedSkirmishersCount / (float)formation.CountOfUnits;
				});
				bool flag2 = ratio > desiredRatio;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00067F90 File Offset: 0x00066190
		public static bool IsFightingInMelee(this Formation formation, float desiredRatio)
		{
			float currentTime = MBCommon.GetTotalMissionTime();
			float countedUnits = 0f;
			float ratio = 0f;
			float countOfUnitsFightingInMelee = 0f;
			formation.ApplyActionOnEachUnitViaBackupList(delegate(Agent agent)
			{
				bool flag = agent != null && ratio <= desiredRatio && countedUnits / (float)formation.CountOfUnits <= desiredRatio;
				if (flag)
				{
					float lastMeleeAttackTime = agent.LastMeleeAttackTime;
					float lastMeleeHitTime = agent.LastMeleeHitTime;
					bool flag2 = currentTime - lastMeleeAttackTime < 6f || currentTime - lastMeleeHitTime < 6f;
					float num;
					if (flag2)
					{
						num = countOfUnitsFightingInMelee;
						countOfUnitsFightingInMelee = num + 1f;
					}
					num = countedUnits;
					countedUnits = num + 1f;
				}
			});
			return countOfUnitsFightingInMelee / (float)formation.CountOfUnits >= desiredRatio;
		}
	}
}
