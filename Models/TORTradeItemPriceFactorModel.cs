using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TOR_Core.Models
{
	// Token: 0x02000065 RID: 101
	public sealed class TORTradeItemPriceFactorModel : DefaultTradeItemPriceFactorModel
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public static void ApplyTradePenaltyReductionDescriptionOverride()
		{
			SkillEffect tradePenaltyReduction = DefaultSkillEffects.TradePenaltyReduction;
			TextObject textObject = new TextObject("{=str_tor_trade_skill_description}Trade penalty Reduction +0.2% per level for trade goods and animals.\nEquipment sell price starts at 50% and increases by +0.73% per Trade level.", null);
			tradePenaltyReduction.Initialize(tradePenaltyReduction.Name, textObject);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000DD48 File Offset: 0x0000BF48
		public override float GetTradePenalty(ItemObject item, MobileParty clientParty, PartyBase merchant, bool isSelling, float inStore, float supply, float demand)
		{
			float tradePenalty = base.GetTradePenalty(item, clientParty, merchant, isSelling, inStore, supply, demand);
			bool flag = clientParty == null || item == null;
			float num;
			if (flag)
			{
				num = tradePenalty;
			}
			else
			{
				bool flag2 = !TORTradeItemPriceFactorModel.IsEquipmentItem(item);
				if (flag2)
				{
					num = tradePenalty;
				}
				else
				{
					float tradePenaltyFactor = Campaign.Current.Models.PartyTradeModel.GetTradePenaltyFactor(clientParty);
					num = tradePenalty / tradePenaltyFactor;
				}
			}
			return num;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		public override int GetPrice(EquipmentElement itemRosterElement, MobileParty clientParty, PartyBase merchant, bool isSelling, float inStoreValue, float supply, float demand)
		{
			int price = base.GetPrice(itemRosterElement, clientParty, merchant, isSelling, inStoreValue, supply, demand);
			bool flag = !isSelling;
			int num;
			if (flag)
			{
				num = price;
			}
			else
			{
				ItemObject item = itemRosterElement.Item;
				bool flag2 = item == null || !TORTradeItemPriceFactorModel.IsEquipmentItem(item);
				if (flag2)
				{
					num = price;
				}
				else
				{
					int tradeSkillValue = TORTradeItemPriceFactorModel.GetTradeSkillValue(clientParty);
					float num2 = 0.5f * (1f + (float)tradeSkillValue * 0.0073f);
					int num3 = (int)Math.Round((double)((float)price * num2), MidpointRounding.AwayFromZero);
					bool flag3 = clientParty == MobileParty.MainParty && TORTradeItemPriceFactorModel.IsPlayerSmithedSaleNerfItem(item);
					if (flag3)
					{
						num3 = (int)Math.Round((double)((float)num3 * 0.25f), MidpointRounding.AwayFromZero);
					}
					num = Math.Max(num3, 1);
				}
			}
			return num;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000DE68 File Offset: 0x0000C068
		private static bool IsEquipmentItem(ItemObject item)
		{
			return !item.IsTradeGood && !item.IsAnimal && (item.HasWeaponComponent || item.HasArmorComponent || item.Type == ItemObject.ItemTypeEnum.HorseHarness);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000DEAC File Offset: 0x0000C0AC
		private static bool IsPlayerSmithedSaleNerfItem(ItemObject item)
		{
			return item.IsCraftedByPlayer && item.IsCraftedWeapon && item.StringId.StartsWith("crafted_item_", StringComparison.Ordinal);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DEE4 File Offset: 0x0000C0E4
		private static int GetTradeSkillValue(MobileParty clientParty)
		{
			bool flag = clientParty == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				CharacterObject effectivePartyLeaderForSkill = SkillHelper.GetEffectivePartyLeaderForSkill(clientParty.Party);
				num = ((effectivePartyLeaderForSkill != null) ? effectivePartyLeaderForSkill.GetSkillValue(DefaultSkills.Trade) : 0);
			}
			return num;
		}

		// Token: 0x0400012A RID: 298
		private const float EQUIPMENT_SELL_PRICE_BASE_MULTIPLIER = 0.5f;

		// Token: 0x0400012B RID: 299
		private const float EQUIPMENT_TRADE_SKILL_BONUS_PER_LEVEL = 0.0073f;

		// Token: 0x0400012C RID: 300
		private const float PLAYER_SMITHED_SALE_PRICE_MULTIPLIER = 0.25f;

		// Token: 0x0400012D RID: 301
		private const string TRADE_PENALTY_REDUCTION_DESCRIPTION = "{=str_tor_trade_skill_description}Trade penalty Reduction +0.2% per level for trade goods and animals.\nEquipment sell price starts at 50% and increases by +0.73% per Trade level.";
	}
}
