using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements.Buildings;

namespace TOR_Core.Models
{
	// Token: 0x0200006E RID: 110
	public class TORBuildingEffectModel : DefaultBuildingEffectModel
	{
		// Token: 0x06000307 RID: 775 RVA: 0x00014DF4 File Offset: 0x00012FF4
		public override ExplainedNumber GetBuildingEffect(Building building, BuildingEffectEnum effect)
		{
			ExplainedNumber buildingEffect = base.GetBuildingEffect(building, effect);
			bool flag = (building.BuildingType == DefaultBuildingTypes.SettlementFortifications || building.BuildingType == DefaultBuildingTypes.CastleFortifications) && effect == BuildingEffectEnum.FoodProduction;
			if (flag)
			{
				buildingEffect.Add(30f, null, null);
			}
			return buildingEffect;
		}
	}
}
