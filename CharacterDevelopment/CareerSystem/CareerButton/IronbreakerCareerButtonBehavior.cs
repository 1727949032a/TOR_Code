using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000163 RID: 355
	public class IronbreakerCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x000604BF File Offset: 0x0005E6BF
		public IronbreakerCareerButtonBehavior(CareerObject careerObject)
			: base(careerObject)
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000604CC File Offset: 0x0005E6CC
		private int GetExchangeCost()
		{
			int num = 15;
			bool flag = Hero.MainHero.HasCareerChoice("IronPricePassive4");
			if (flag)
			{
				num = (int)((float)num * 0.75f);
			}
			return num;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00060504 File Offset: 0x0005E704
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_ironbreaker");
			int exchangeCost = this.GetExchangeCost();
			if (shiftClick)
			{
				int maximumExchangeTroops = CareerButtonHelper.GetMaximumExchangeTroops(characterObject, false, 5, 1000, exchangeCost);
				for (int i = 0; i < maximumExchangeTroops; i++)
				{
					CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), exchangeCost);
					PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount -= 1000;
					CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
				}
			}
			else
			{
				PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount -= 1000;
				CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), exchangeCost);
				CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
			}
			PartyVMExtension.ViewModelInstance.RefreshValues();
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x000605DC File Offset: 0x0005E7DC
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag;
			if (isPrisoner)
			{
				flag = false;
			}
			else
			{
				bool isHero = characterObject.IsHero;
				if (isHero)
				{
					flag = false;
				}
				else
				{
					bool flag2 = characterObject.IsIronbreakerUnit();
					if (flag2)
					{
						flag = false;
					}
					else
					{
						bool flag3 = characterObject.Culture.StringId != "sturgia";
						flag = !flag3;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00060634 File Offset: 0x0005E834
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = TextObject.GetEmpty();
			int num = CustomResourceManager.GetPendingResources().Values.ToList<int>().Sum();
			int exchangeCost = this.GetExchangeCost();
			bool flag = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)(num + exchangeCost);
			bool flag2;
			if (flag)
			{
				displayText = TORTextHelper.GetTextObject("tor_ironbreaker_not_enough_resources_text", "Not enough resources", false);
				flag2 = false;
			}
			else
			{
				int elementNumber = Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementNumber(characterObject);
				bool flag3 = elementNumber <= 0;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = characterObject.Level < 16;
					if (flag4)
					{
						displayText = TORTextHelper.GetTextObject("tor_ironbreaker_level_too_low_text", " not high enough level", false);
						flag2 = false;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x040007B4 RID: 1972
		private const string IronbreakerId = "tor_dw_ironbreaker";

		// Token: 0x040007B5 RID: 1973
		private const int BaseExchangeCost = 15;

		// Token: 0x040007B6 RID: 1974
		private const int GoldCost = 1000;
	}
}
