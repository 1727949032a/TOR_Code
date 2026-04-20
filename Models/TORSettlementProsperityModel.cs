using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Localization;

namespace TOR_Core.Models
{
	// Token: 0x0200007F RID: 127
	public sealed class TORSettlementProsperityModel : DefaultSettlementProsperityModel
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0001C208 File Offset: 0x0001A408
		public override ExplainedNumber CalculateHearthChange(Village village, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(0f, includeDescriptions, null);
			string stringId = village.Settlement.OwnerClan.Culture.StringId;
			TORSettlementProsperityModel.HearthScalingSettings hearthScalingSettings;
			bool flag = !TORSettlementProsperityModel.ScalingByCultureId.TryGetValue(stringId, out hearthScalingSettings);
			ExplainedNumber explainedNumber2;
			if (flag)
			{
				explainedNumber2 = base.CalculateHearthChange(village, includeDescriptions);
			}
			else
			{
				float num = 300f * hearthScalingSettings.TierMultiplier;
				float num2 = 600f * hearthScalingSettings.TierMultiplier;
				bool flag2 = village.VillageState == Village.VillageStates.Normal;
				if (flag2)
				{
					float num3 = ((village.Hearth < num) ? 4f : ((village.Hearth < num2) ? 1.2f : 0.2f));
					explainedNumber = new ExplainedNumber(num3, includeDescriptions, null);
				}
				bool flag3 = village.VillageState == Village.VillageStates.Looted;
				if (flag3)
				{
					explainedNumber.Add(-1f, TORSettlementProsperityModel.RaidedText, null);
				}
				bool flag4 = village.Bound != null && village.VillageState == Village.VillageStates.Normal;
				if (flag4)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Medicine.BushDoctor, village.Bound.Town, ref explainedNumber);
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Athletics.Energetic, village.Bound.Town, ref explainedNumber);
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.AidCorps, village.Bound.Town, ref explainedNumber);
					bool isFortification = village.Bound.IsFortification;
					if (isFortification)
					{
						village.Bound.Town.AddEffectOfBuildings(BuildingEffectEnum.VillageHeartsPerDay, ref explainedNumber);
					}
				}
				Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.VillageHearth, village.Settlement, ref explainedNumber);
				bool flag5 = hearthScalingSettings.ValueMultiplier != 1f;
				if (flag5)
				{
					explainedNumber.AddFactor(hearthScalingSettings.ValueMultiplier - 1f, TORSettlementProsperityModel.CultureScalingText);
				}
				Clan ownerClan = village.Settlement.OwnerClan;
				bool flag6 = ((ownerClan != null) ? ownerClan.Kingdom : null) != null && village.Settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.GrazingRights);
				if (flag6)
				{
					explainedNumber.Add(-0.25f, DefaultPolicies.GrazingRights.Name, null);
				}
				explainedNumber2 = explainedNumber;
			}
			return explainedNumber2;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001C430 File Offset: 0x0001A630
		// Note: this type is marked as 'beforefieldinit'.
		static TORSettlementProsperityModel()
		{
			Dictionary<string, TORSettlementProsperityModel.HearthScalingSettings> dictionary = new Dictionary<string, TORSettlementProsperityModel.HearthScalingSettings>();
			dictionary["empire"] = new TORSettlementProsperityModel.HearthScalingSettings(2f, 2f);
			dictionary["vlandia"] = new TORSettlementProsperityModel.HearthScalingSettings(2f, 2f);
			dictionary["sturgia"] = new TORSettlementProsperityModel.HearthScalingSettings(3f, 3f);
			dictionary["battania"] = new TORSettlementProsperityModel.HearthScalingSettings(3f, 3f);
			dictionary["eonir"] = new TORSettlementProsperityModel.HearthScalingSettings(3f, 3f);
			TORSettlementProsperityModel.ScalingByCultureId = dictionary;
		}

		// Token: 0x04000195 RID: 405
		private const float VANILLA_TIER_1_HEARTH = 300f;

		// Token: 0x04000196 RID: 406
		private const float VANILLA_TIER_2_HEARTH = 600f;

		// Token: 0x04000197 RID: 407
		private const float VANILLA_BASE_CHANGE_BELOW_TIER_1 = 4f;

		// Token: 0x04000198 RID: 408
		private const float VANILLA_BASE_CHANGE_BELOW_TIER_2 = 1.2f;

		// Token: 0x04000199 RID: 409
		private const float VANILLA_BASE_CHANGE_AT_OR_ABOVE_TIER_2 = 0.2f;

		// Token: 0x0400019A RID: 410
		private const float VANILLA_LOOTED_PENALTY = -1f;

		// Token: 0x0400019B RID: 411
		private const float VANILLA_GRAZING_RIGHTS_PENALTY = -0.25f;

		// Token: 0x0400019C RID: 412
		private static readonly TextObject RaidedText = new TextObject("{=RVas572P}Raided", null);

		// Token: 0x0400019D RID: 413
		private static readonly TextObject CultureScalingText = new TextObject("{=!}Culture Hearth Scaling", null);

		// Token: 0x0400019E RID: 414
		private static readonly Dictionary<string, TORSettlementProsperityModel.HearthScalingSettings> ScalingByCultureId;

		// Token: 0x02000378 RID: 888
		private readonly struct HearthScalingSettings
		{
			// Token: 0x06001BE4 RID: 7140 RVA: 0x000E0F91 File Offset: 0x000DF191
			public HearthScalingSettings(float tierMultiplier, float valueMultiplier)
			{
				this.TierMultiplier = tierMultiplier;
				this.ValueMultiplier = valueMultiplier;
			}

			// Token: 0x04000F7F RID: 3967
			public readonly float TierMultiplier;

			// Token: 0x04000F80 RID: 3968
			public readonly float ValueMultiplier;
		}
	}
}
