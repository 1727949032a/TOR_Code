using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000048 RID: 72
	public class TOREquipmentHelper
	{
		// Token: 0x06000193 RID: 403 RVA: 0x00006FDC File Offset: 0x000051DC
		public static void RemoveLanceFromEquipment(Agent agent, bool replaceWithSpear)
		{
			MissionEquipment equipment = agent.Equipment;
			for (int i = 0; i < 5; i++)
			{
				EquipmentIndex equipmentIndex = (EquipmentIndex)i;
				MissionWeapon missionWeapon = equipment[equipmentIndex];
				bool isEmpty = missionWeapon.IsEmpty;
				if (!isEmpty)
				{
					bool flag = missionWeapon.Item.StringId.Contains("lance");
					if (flag)
					{
						agent.RemoveEquippedWeapon((EquipmentIndex)i);
						if (replaceWithSpear)
						{
							ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_empire_weapon_spear_003");
							MissionWeapon missionWeapon2 = new MissionWeapon(@object, missionWeapon.ItemModifier, missionWeapon.Banner);
							agent.EquipWeaponWithNewEntity((EquipmentIndex)i, ref missionWeapon2);
						}
					}
				}
			}
		}
	}
}
