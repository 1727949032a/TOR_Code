using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.DamageSystem
{
	// Token: 0x0200028F RID: 655
	public static class TORDamageHelper
	{
		// Token: 0x060015DD RID: 5597 RVA: 0x000C1CF4 File Offset: 0x000BFEF4
		public static void ApplyCareerPassives(Agent attacker, Agent victim, AttackTypeMask attackTypeMask, float[] additionalDamagePercentages, float[] resistancePercentages)
		{
			bool flag = !(Game.Current.GameType is Campaign);
			if (!flag)
			{
				bool flag2 = !CareerHelper.IsValidCareerMissionInteractionBetweenAgents(attacker, victim);
				if (!flag2)
				{
					bool flag3 = attacker.BelongsToMainParty();
					if (flag3)
					{
						float[] array = CareerHelper.AddCareerPassivesForDamageValues(attacker, victim, attackTypeMask, PropertyMask.Attack);
						for (int i = 0; i < array.Length; i++)
						{
							additionalDamagePercentages[i] += array[i];
						}
					}
					bool flag4 = victim.BelongsToMainParty();
					if (flag4)
					{
						float[] array2 = CareerHelper.AddCareerPassivesForDamageValues(attacker, victim, attackTypeMask, PropertyMask.Defense);
						for (int j = 0; j < array2.Length; j++)
						{
							resistancePercentages[j] += array2[j];
						}
					}
				}
			}
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x000C1DBC File Offset: 0x000BFFBC
		public static float CalculateDamageWithProportions(float baseDamage, float[] damageProportions, float[] damageAmplifications, float[] additionalDamagePercentages, float[] resistancePercentages, out float[] damageCategories)
		{
			damageCategories = new float[8];
			float num = 0f;
			for (int i = 0; i < damageCategories.Length - 1; i++)
			{
				damageProportions[i] += additionalDamagePercentages[i];
				damageCategories[i] = baseDamage * damageProportions[i];
				damageCategories[i] += damageCategories[7] / 7f;
				bool flag = damageCategories[i] > 0f;
				if (flag)
				{
					damageAmplifications[i] -= resistancePercentages[i];
					damageCategories[i] *= 1f + damageAmplifications[i];
					num += damageCategories[i];
				}
			}
			return num;
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000C1E6C File Offset: 0x000C006C
		public static float CalculateSingleTypeDamage(float baseDamage, DamageType damageType, float[] damageAmplifications, float[] additionalDamagePercentages, float[] resistancePercentages)
		{
			damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + additionalDamagePercentages[(int)damageType];
			damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] - resistancePercentages[(int)damageType];
			return baseDamage * (1f + damageAmplifications[(int)damageType]);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000C1EA8 File Offset: 0x000C00A8
		public static AttackTypeMask DetermineMask(Blow blow)
		{
			bool flag = TORSpellBlowHelper.IsSpellBlow(blow);
			AttackTypeMask attackTypeMask;
			if (flag)
			{
				attackTypeMask = AttackTypeMask.Spell;
			}
			else
			{
				bool isMissile = blow.IsMissile;
				if (isMissile)
				{
					attackTypeMask = AttackTypeMask.Ranged;
				}
				else
				{
					attackTypeMask = AttackTypeMask.Melee;
				}
			}
			return attackTypeMask;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000C1EDC File Offset: 0x000C00DC
		public static AttackTypeMask DetermineMask(KillingBlow blow)
		{
			bool flag = TORSpellBlowHelper.IsSpellBlow(blow);
			AttackTypeMask attackTypeMask;
			if (flag)
			{
				attackTypeMask = AttackTypeMask.Spell;
			}
			else
			{
				bool isMissile = blow.IsMissile;
				if (isMissile)
				{
					attackTypeMask = AttackTypeMask.Ranged;
				}
				else
				{
					attackTypeMask = AttackTypeMask.Melee;
				}
			}
			return attackTypeMask;
		}
	}
}
