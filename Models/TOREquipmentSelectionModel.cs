using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000084 RID: 132
	public class TOREquipmentSelectionModel : DefaultEquipmentSelectionModel
	{
		// Token: 0x060003C0 RID: 960 RVA: 0x0001D43C File Offset: 0x0001B63C
		public override MBList<MBEquipmentRoster> GetEquipmentRostersForCompanion(Hero hero, bool isCivilian)
		{
			MBEquipmentRoster mbequipmentRoster = new MBEquipmentRoster();
			mbequipmentRoster.Initialize();
			Equipment equipment = new Equipment(isCivilian ? Equipment.EquipmentType.Civilian : Equipment.EquipmentType.Battle);
			equipment.FillFrom(isCivilian ? hero.CivilianEquipment : hero.BattleEquipment, true);
			mbequipmentRoster.AddEquipment(equipment);
			return new MBList<MBEquipmentRoster> { mbequipmentRoster };
		}
	}
}
