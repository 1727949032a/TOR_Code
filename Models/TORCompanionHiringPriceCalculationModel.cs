using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000078 RID: 120
	public class TORCompanionHiringPriceCalculationModel : DefaultCompanionHiringPriceCalculationModel
	{
		// Token: 0x06000339 RID: 825 RVA: 0x00016C6C File Offset: 0x00014E6C
		public override int GetCompanionHiringPrice(Hero companion)
		{
			bool flag = companion.Template.IsTORTemplate() && companion.IsWanderer;
			int num;
			if (flag)
			{
				bool flag2 = companion.IsSpellCaster();
				if (flag2)
				{
					num = 20000;
				}
				else
				{
					bool flag3 = companion.BattleEquipment.GetHumanBodyArmorSum() > 40f;
					if (flag3)
					{
						num = 15000;
					}
					else
					{
						num = 10000;
					}
				}
			}
			else
			{
				num = base.GetCompanionHiringPrice(companion);
			}
			return num;
		}
	}
}
