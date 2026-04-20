using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;

namespace TOR_Core.Models
{
	// Token: 0x02000086 RID: 134
	public class TORInventoryCapacityModel : DefaultInventoryCapacityModel
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001D9D4 File Offset: 0x0001BBD4
		public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalTroops = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
		{
			ExplainedNumber explainedNumber = base.CalculateInventoryCapacity(mobileParty, includeDescriptions, isCurrentlyAtSea, additionalTroops, additionalSpareMounts, additionalPackAnimals, includeFollowers);
			bool flag = mobileParty != null && mobileParty.HasPerk(TORPerks.GunPowder.AmmoWagons, false);
			if (flag)
			{
				explainedNumber.AddFactor(TORPerks.GunPowder.AmmoWagons.SecondaryBonus, TORPerks.GunPowder.AmmoWagons.Name);
			}
			bool flag2 = mobileParty == MobileParty.MainParty;
			if (flag2)
			{
				CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.InventoryCapacity, true, null);
			}
			bool flag3 = mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.StringId == "aserai";
			if (flag3)
			{
				explainedNumber.AddFactor(0.2f, null);
			}
			return explainedNumber;
		}
	}
}
