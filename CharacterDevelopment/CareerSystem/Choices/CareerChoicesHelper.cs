using System;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000143 RID: 323
	public static class CareerChoicesHelper
	{
		// Token: 0x0600089C RID: 2204 RVA: 0x00048C2C File Offset: 0x00046E2C
		public static bool ArmorWeightCheck(Agent agent, float targetWeight, bool undershoot = true)
		{
			bool flag = agent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !agent.IsHero;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = !agent.BelongsToMainParty();
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						TORAgentStatCalculateModel toragentStatCalculateModel = (TORAgentStatCalculateModel)MissionGameModels.Current.AgentStatCalculateModel;
						float? num = ((toragentStatCalculateModel != null) ? new float?(toragentStatCalculateModel.GetEffectiveArmorEncumbrance(agent, agent.SpawnEquipment)) : null);
						if (undershoot)
						{
							float? num2 = num;
							flag2 = (num2.GetValueOrDefault() <= targetWeight) & (num2 != null);
						}
						else
						{
							float? num2 = num;
							flag2 = (num2.GetValueOrDefault() >= targetWeight) & (num2 != null);
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00048CEC File Offset: 0x00046EEC
		public static bool HealthLostCheck(Agent agent, float healthLost)
		{
			bool flag = agent == null;
			return !flag && agent.HealthLimit - agent.Health >= healthLost;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00048D20 File Offset: 0x00046F20
		public static bool ContainsSpellType(AbilityComponent component, int spellCount, AbilityEffectType excludedEffectType)
		{
			for (int i = 0; i < spellCount; i++)
			{
				Ability ability = component.GetAbility(i);
				bool flag = ability.AbilityEffectType == excludedEffectType;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00048D68 File Offset: 0x00046F68
		public static bool ContainsSpellType(AbilityComponent component, int spellCount, AbilityTargetType excludedTargetType)
		{
			bool flag = component == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				for (int i = 0; i < spellCount; i++)
				{
					Ability ability = component.GetAbility(i);
					bool flag3 = ability.Template == null;
					if (!flag3)
					{
						bool flag4 = ability.Template.AbilityTargetType == excludedTargetType;
						if (flag4)
						{
							return true;
						}
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00048DD4 File Offset: 0x00046FD4
		public static bool ContainsSpellType(AbilityComponent component, AbilityTargetType[] excludedTargetTypes)
		{
			bool flag = component == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int count = component.KnownAbilitySystem.Count;
				for (int i = 0; i < count; i++)
				{
					Ability ability = component.GetAbility(i);
					bool flag3 = ability is CareerAbility;
					if (!flag3)
					{
						bool flag4 = ability.Template == null;
						if (!flag4)
						{
							bool flag5 = excludedTargetTypes.AnyQ((AbilityTargetType x) => x == ability.Template.AbilityTargetType);
							if (flag5)
							{
								return true;
							}
						}
					}
				}
				flag2 = false;
			}
			return flag2;
		}
	}
}
