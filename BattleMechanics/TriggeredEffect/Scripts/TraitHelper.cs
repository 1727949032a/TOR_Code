using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Items;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000278 RID: 632
	public static class TraitHelper
	{
		// Token: 0x06001525 RID: 5413 RVA: 0x000BC4A8 File Offset: 0x000BA6A8
		public static void ApplyEffectToRangedWeapons(ItemTraitAgentComponent traitComponent, ItemTrait trait, Agent agent, float duration)
		{
			bool flag = agent.Equipment.ContainsNonConsumableRangedWeaponWithAmmo();
			if (flag)
			{
				for (int i = 0; i < 3; i++)
				{
					bool flag2 = agent.Equipment[i].CurrentUsageItem.IsRangedWeapon && !agent.Equipment[i].CurrentUsageItem.IsAmmo;
					if (flag2)
					{
						traitComponent.AddTraitToWeapon(agent.Equipment[i], trait, duration);
					}
				}
			}
		}
	}
}
