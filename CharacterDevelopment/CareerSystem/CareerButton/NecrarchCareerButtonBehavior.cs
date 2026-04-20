using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000166 RID: 358
	public class NecrarchCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x000612A5 File Offset: 0x0005F4A5
		public override string CareerButtonIcon
		{
			get
			{
				return "winds_icon_45";
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x000612AC File Offset: 0x0005F4AC
		public NecrarchCareerButtonBehavior(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000612CC File Offset: 0x0005F4CC
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			Hero.MainHero.AddCustomResource("WindsOfMagic", (float)this.gainForClick);
			Hero.MainHero.AddCustomResource("DarkEnergy", (float)(-(float)this._costForClick));
			bool flag = characterObject.IsHero && characterObject.HeroObject.IsSpellCaster();
			if (flag)
			{
				Hero.MainHero.AddCustomResource("WindsOfMagic", (float)this.gainForClick);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0006133C File Offset: 0x0005F53C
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
				bool flag3 = !characterObject.IsHero;
				flag2 = !flag3 && characterObject.HeroObject.PartyBelongedTo == MobileParty.MainParty && characterObject.HeroObject.IsSpellCaster();
			}
			return flag2;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00061394 File Offset: 0x0005F594
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = new TextObject("", null);
			bool flag = !characterObject.IsHero;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Hero.MainHero.GetCustomResourceValue("WindsOfMagic") >= Hero.MainHero.GetExtendedInfo().MaxWindsOfMagic;
				if (flag3)
				{
					displayText = TORTextHelper.GetTextObject("tor_necrarch_winds_full_text", "Your Winds are already full", false);
					flag2 = false;
				}
				else
				{
					bool flag4 = Hero.MainHero.GetCustomResourceValue("DarkEnergy") < (float)this._costForClick;
					if (flag4)
					{
						TextObject textObject = TORTextHelper.GetTextObject("tor_necrarch_requires_text", "Requires {COST}{DARK_ENERGY_ICON}for exchange", false);
						textObject.SetTextVariable("COST", this._costForClick);
						textObject.SetTextVariable("DARK_ENERGY_ICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false));
						displayText = textObject;
						flag2 = false;
					}
					else
					{
						TextObject textObject2 = TORTextHelper.GetTextObject("tor_necrarch_exchange_text", "Exchange {COST}{DARK_ENERGY_ICON} for {GAIN}{WINDS_ICON}", false);
						textObject2.SetTextVariable("COST", this._costForClick);
						textObject2.SetTextVariable("DARK_ENERGY_ICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false));
						textObject2.SetTextVariable("GAIN", this.gainForClick);
						textObject2.SetTextVariable("WINDS_ICON", CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false));
						displayText = textObject2;
						flag2 = characterObject.HeroObject.PartyBelongedTo == MobileParty.MainParty;
					}
				}
			}
			return flag2;
		}

		// Token: 0x040007C8 RID: 1992
		private readonly int _costForClick = 200;

		// Token: 0x040007C9 RID: 1993
		private int gainForClick = 50;
	}
}
