using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;

namespace TOR_Core.Extensions
{
	// Token: 0x0200016F RID: 367
	public static class AgentDrivenPropertiesExtensions
	{
		// Token: 0x060009ED RID: 2541 RVA: 0x00065A20 File Offset: 0x00063C20
		public static void SetDynamicReloadProperties(this AgentDrivenProperties agentDrivenProperties, StatusEffectComponent statusEffectComponent, float multiplier)
		{
			agentDrivenProperties.ReloadSpeed = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.ReloadSpeed) * multiplier;
			agentDrivenProperties.BipedalRangedReloadSpeedMultiplier = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.BipedalRangedReloadSpeedMultiplier) * multiplier;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00065A45 File Offset: 0x00063C45
		public static void SetDynamicCombatProperties(this AgentDrivenProperties agentDrivenProperties, StatusEffectComponent statusEffectComponent, float multiplier)
		{
			agentDrivenProperties.SwingSpeedMultiplier = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.ThrustOrRangedReadySpeedMultiplier) * multiplier;
			agentDrivenProperties.SwingSpeedMultiplier = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.SwingSpeedMultiplier) * multiplier;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00065A6A File Offset: 0x00063C6A
		public static void SetDynamicHumanoidMovementProperties(this AgentDrivenProperties agentDrivenProperties, StatusEffectComponent statusEffectComponent, float multiplier)
		{
			agentDrivenProperties.MaxSpeedMultiplier = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.MaxSpeedMultiplier) * multiplier;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00065A7E File Offset: 0x00063C7E
		public static void SetDynamicMountMovementProperties(this AgentDrivenProperties agentDrivenProperties, StatusEffectComponent statusEffectComponent, float multiplier)
		{
			agentDrivenProperties.MountSpeed = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.MountSpeed) * multiplier;
			agentDrivenProperties.MountDashAccelerationMultiplier = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.MountDashAccelerationMultiplier) * multiplier;
			agentDrivenProperties.MountManeuver = statusEffectComponent.GetBaseValueForDrivenProperty(DrivenProperty.MountManeuver) * multiplier;
		}
	}
}
