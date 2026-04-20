using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000159 RID: 345
	public class BlackGrailKnightCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x06000915 RID: 2325 RVA: 0x0005D7AC File Offset: 0x0005B9AC
		public BlackGrailKnightCareerButtonBehavior(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0005D7B6 File Offset: 0x0005B9B6
		public override string CareerButtonIcon
		{
			get
			{
				return "CareerSystem\\blackgrail";
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0005D7C0 File Offset: 0x0005B9C0
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_m_knight_of_misfortune");
			if (shiftClick)
			{
				int maximumExchangeTroops = CareerButtonHelper.GetMaximumExchangeTroops(characterObject, isPrisoner, 5, 0, 15);
				for (int i = 0; i < maximumExchangeTroops; i++)
				{
					CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), 15);
					CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, isPrisoner);
				}
			}
			else
			{
				CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), 15);
				CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, isPrisoner);
			}
			PartyVMExtension.ViewModelInstance.RefreshValues();
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0005D84C File Offset: 0x0005BA4C
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.HasCareerChoice("ScourgeOfBretonniaPassive4");
				if (flag3)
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
					else
					{
						bool flag4 = characterObject.Culture.StringId != "vlandia";
						if (flag4)
						{
							flag2 = false;
						}
						else
						{
							bool flag5 = !characterObject.IsKnightUnit();
							flag2 = !flag5;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0005D8D0 File Offset: 0x0005BAD0
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = new TextObject("", null);
			bool flag = !isPrisoner;
			int num;
			if (flag)
			{
				num = Hero.MainHero.PartyBelongedTo.MemberRoster.FindIndexOfTroop(characterObject);
			}
			else
			{
				num = Hero.MainHero.PartyBelongedTo.PrisonRoster.FindIndexOfTroop(characterObject);
			}
			bool flag2 = num == -1;
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				if (isPrisoner)
				{
					int elementNumber = Hero.MainHero.PartyBelongedTo.PrisonRoster.GetElementNumber(num);
					int elementWoundedNumber = Hero.MainHero.PartyBelongedTo.PrisonRoster.GetElementWoundedNumber(num);
					bool flag4 = elementNumber - elementWoundedNumber < 0;
					if (flag4)
					{
						displayText = TORTextHelper.GetTextObject("tor_black_grail_not_enough_prisoners_text", "Not enough healthy prisoners available", false);
						return false;
					}
				}
				else
				{
					int elementNumber2 = Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementNumber(num);
					int elementWoundedNumber2 = Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementWoundedNumber(num);
					bool flag5 = elementNumber2 - elementWoundedNumber2 < 0;
					if (flag5)
					{
						displayText = TORTextHelper.GetTextObject("tor_black_grail_not_enough_troops_text", "Not enough healthy troops available", false);
						return false;
					}
				}
				Dictionary<CustomResource, int> pendingResources = CustomResourceManager.GetPendingResources();
				bool flag6 = !pendingResources.IsEmpty<KeyValuePair<CustomResource, int>>() && (float)(pendingResources[Hero.MainHero.GetCultureSpecificCustomResource()] + 15) > Hero.MainHero.GetCultureSpecificCustomResourceValue();
				if (flag6)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_black_grail_requires_text", "Requires atleast {EXCHANGE_COST} {DARK_ENERGY_ICON}", false);
					textObject.SetTextVariable("EXCHANGE_COST", 15);
					textObject.SetTextVariable("DARK_ENERGY_ICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false));
					displayText = textObject;
					flag3 = false;
				}
				else
				{
					displayText = new TextObject("", null);
					bool flag7 = characterObject.StringId == "tor_br_grail_knight";
					if (flag7)
					{
						displayText = TORTextHelper.GetTextObject("tor_black_grail_no_grail_knights_text", "Grail knights can't be convinced", false);
						flag3 = false;
					}
					else
					{
						flag3 = true;
					}
				}
			}
			return flag3;
		}

		// Token: 0x04000798 RID: 1944
		private const string _knightId = "tor_m_knight_of_misfortune";

		// Token: 0x04000799 RID: 1945
		private const int ExchangeCost = 15;
	}
}
