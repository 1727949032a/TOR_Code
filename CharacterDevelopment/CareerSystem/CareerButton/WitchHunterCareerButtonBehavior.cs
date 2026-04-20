using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200016D RID: 365
	public class WitchHunterCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x000634A0 File Offset: 0x000616A0
		public WitchHunterCareerButtonBehavior(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x000634AA File Offset: 0x000616AA
		public override string CareerButtonIcon
		{
			get
			{
				return "CareerSystem\\ghal_maraz";
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000634B4 File Offset: 0x000616B4
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_wh_retinue");
			if (shiftClick)
			{
				int maximumExchangeTroops = CareerButtonHelper.GetMaximumExchangeTroops(characterObject, false, 5, 250, 3);
				for (int i = 0; i < maximumExchangeTroops; i++)
				{
					CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), 3);
					PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount -= 250;
					CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
				}
			}
			else
			{
				CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), 3);
				PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount -= 250;
				CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00063578 File Offset: 0x00061778
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = characterObject.IsHero;
				if (isHero)
				{
					flag2 = false;
				}
				else if (isPrisoner)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = !Hero.MainHero.HasCareerChoice("SilverHammerPassive4");
					if (flag3)
					{
						flag2 = false;
					}
					else
					{
						bool flag4 = characterObject.StringId.Contains("tor_wh_retinue");
						if (flag4)
						{
							flag2 = false;
						}
						else
						{
							bool flag5 = !characterObject.IsHero;
							flag2 = flag5;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00063600 File Offset: 0x00061800
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = TextObject.GetEmpty();
			int num = Hero.MainHero.PartyBelongedTo.MemberRoster.FindIndexOfTroop(characterObject);
			bool flag = num == -1;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				displayText = TORTextHelper.GetTextObject("tor_witch_hunter_upgrade_retinue_text", "Upgrades troop to a Witch Hunter Retinue", false);
				bool flag3 = characterObject.IsEliteTroop();
				if (flag3)
				{
					displayText = TORTextHelper.GetTextObject("tor_witch_hunter_no_knights_text", "Knights Cant be upgraded to Retinues", false);
					flag2 = false;
				}
				else
				{
					int elementNumber = Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementNumber(num);
					int elementWoundedNumber = Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementWoundedNumber(num);
					bool flag4 = elementNumber - elementWoundedNumber < 0;
					if (flag4)
					{
						displayText = TORTextHelper.GetTextObject("tor_witch_hunter_not_enough_troops_text", "Not enough healthy troops available", false);
						flag2 = false;
					}
					else
					{
						bool flag5 = characterObject.Culture.StringId == "vlandia" || characterObject.Race != 0;
						if (flag5)
						{
							displayText = TORTextHelper.GetTextObject("tor_witch_hunter_culture_requirement_text", "Needs to be part of the empire or southern realms", false);
							flag2 = false;
						}
						else
						{
							Dictionary<CustomResource, int> pendingResources = CustomResourceManager.GetPendingResources();
							bool flag6 = !pendingResources.IsEmpty<KeyValuePair<CustomResource, int>>() && (float)(pendingResources[Hero.MainHero.GetCultureSpecificCustomResource()] + 3) > Hero.MainHero.GetCultureSpecificCustomResourceValue();
							if (flag6)
							{
								TextObject textObject = TORTextHelper.GetTextObject("tor_witch_hunter_requires_text", "Requires atleast {EXCHANGE_COST} {DARK_ENERGY_ICON}", false);
								textObject.SetTextVariable("EXCHANGE_COST", 3);
								textObject.SetTextVariable("DARK_ENERGY_ICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false));
								displayText = textObject;
								flag2 = false;
							}
							else
							{
								flag2 = true;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x040007EA RID: 2026
		private const int ExchangeCost = 3;

		// Token: 0x040007EB RID: 2027
		private const int GoldCost = 250;

		// Token: 0x040007EC RID: 2028
		private const string RetinueId = "tor_wh_retinue";
	}
}
