using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200016B RID: 363
	public class SlayerCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x06000997 RID: 2455 RVA: 0x00062B17 File Offset: 0x00060D17
		public SlayerCareerButtonBehavior(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x00062B21 File Offset: 0x00060D21
		public override string CareerButtonIcon
		{
			get
			{
				return "CareerSystem\\slayer_icon";
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00062B28 File Offset: 0x00060D28
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_slayer");
			int tier = characterObject.Tier;
			if (shiftClick)
			{
				int num = 5;
				for (int i = 0; i < num; i++)
				{
					this.ApplyRewards(tier);
					CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
				}
			}
			else
			{
				this.ApplyRewards(tier);
				CareerButtonHelper.ExchangeUnitForNewUnit(characterObject, @object, true, false);
			}
			PartyVMExtension.ViewModelInstance.RefreshValues();
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00062BA4 File Offset: 0x00060DA4
		private void ApplyRewards(int tier)
		{
			CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), 4 * tier);
			PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount += tier * 250;
			Hero.MainHero.AddSkillXp(TORSkills.Faith, (float)(50 * tier));
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_grimnir");
			bool flag = religionObject != null;
			if (flag)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject, (int)(0.5f * (float)tier), true);
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00062C48 File Offset: 0x00060E48
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			bool flag = !Hero.MainHero.HasCareerChoice("ShameOfTheAncestorsPassive4");
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else if (isPrisoner)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !characterObject.IsRegular;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = characterObject.Culture.StringId != "sturgia";
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = characterObject.StringId.Contains("slayer");
						flag2 = !flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00062CCC File Offset: 0x00060ECC
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner)
		{
			displayText = new TextObject("", null);
			bool flag = characterObject.IsEliteTroop();
			if (flag)
			{
				bool flag2 = characterObject.Tier < 6;
				if (flag2)
				{
					displayText = TORTextHelper.GetTextObject("tor_slayer_tier_too_low_text", "Tier too low. Unit can't be ashamed", false);
					return false;
				}
			}
			else
			{
				bool flag3 = characterObject.Tier < 4;
				if (flag3)
				{
					displayText = TORTextHelper.GetTextObject("tor_slayer_tier_too_low_text", "Tier too low. Unit can't be ashamed", false);
					return false;
				}
			}
			return true;
		}

		// Token: 0x040007DF RID: 2015
		private const string SlayerUnitId = "tor_dw_slayer";

		// Token: 0x040007E0 RID: 2016
		private const string GrimnirReligionId = "cult_of_grimnir";

		// Token: 0x040007E1 RID: 2017
		private const int OathgoldGainPerTier = 4;

		// Token: 0x040007E2 RID: 2018
		private const int GoldGainPerTier = 250;

		// Token: 0x040007E3 RID: 2019
		private const int FaithXpPerTier = 50;

		// Token: 0x040007E4 RID: 2020
		private const float DevotionPerTier = 0.5f;
	}
}
