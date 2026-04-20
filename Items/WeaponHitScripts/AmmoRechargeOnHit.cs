using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D9 RID: 217
	public class AmmoRechargeOnHit : BaseWeaponHitScript
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0002E768 File Offset: 0x0002C968
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = blow.InflictedDamage <= 0;
			if (!flag)
			{
				WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
				bool isMeleeWeapon = currentUsageItem.IsMeleeWeapon;
				if (!isMeleeWeapon)
				{
					MissionEquipment equipment = attackingAgent.Equipment;
					for (int i = 0; i < 5; i++)
					{
						EquipmentIndex equipmentIndex = (EquipmentIndex)i;
						bool flag2 = equipment[equipmentIndex].CurrentUsageItem == missionWeapon.CurrentUsageItem;
						if (flag2)
						{
							short num = missionWeapon.Amount;
							num += 1;
							bool flag3 = num != missionWeapon.Amount;
							if (flag3)
							{
								equipment.SetAmountOfSlot(equipmentIndex, num, true);
							}
						}
					}
				}
			}
		}
	}
}
