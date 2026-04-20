using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015F RID: 351
	public class ImperialMagisterCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0005EAB3 File Offset: 0x0005CCB3
		public List<PowerStone> AvailablePowerStones { get; } = new List<PowerStone>();

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0005EABC File Offset: 0x0005CCBC
		public override string CareerButtonIcon
		{
			get
			{
				PowerStone powerstone = this.GetPowerstone(this._setCharacter);
				bool flag = powerstone == null;
				string text;
				if (flag)
				{
					text = "winds_icon_45";
				}
				else
				{
					text = this.GetStoneIcon(powerstone.LoreId, false);
				}
				return text;
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0005EAFC File Offset: 0x0005CCFC
		public List<PowerStone> GetAllPowerstones()
		{
			List<PowerStone> list = new List<PowerStone>();
			bool flag = Hero.MainHero.PartyBelongedTo == null;
			List<PowerStone> list2;
			if (flag)
			{
				list2 = new List<PowerStone>();
			}
			else
			{
				MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
				Dictionary<string, List<string>> troopAttributes = partyInfoFor.TroopAttributes;
				foreach (KeyValuePair<string, List<string>> keyValuePair in troopAttributes)
				{
					using (List<string>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string attribute = enumerator2.Current;
							PowerStone powerStone = this.AvailablePowerStones.FirstOrDefault((PowerStone x) => x.Id == attribute);
							bool flag2 = powerStone != null;
							if (flag2)
							{
								list.Add(powerStone);
							}
						}
					}
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0005EC18 File Offset: 0x0005CE18
		public PowerStone GetPowerstone(CharacterObject characterObject)
		{
			List<PowerStone> currentActiveItems = CareerButtonHelper.GetCurrentActiveItems<PowerStone>(characterObject, this.AvailablePowerStones, (PowerStone s) => s.Id);
			return (currentActiveItems != null) ? currentActiveItems.FirstOrDefault<PowerStone>() : null;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0005EC64 File Offset: 0x0005CE64
		public ImperialMagisterCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			MBTextManager.SetTextVariable("WINDS_ICON", CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false), false);
			MBTextManager.SetTextVariable("FIRE_ICON", string.Format("<img src=\"{0}\"/>", this._fireIcon), false);
			MBTextManager.SetTextVariable("HEAVENS_ICON", string.Format("<img src=\"{0}\"/>", this._heavensIcon), false);
			MBTextManager.SetTextVariable("LIGHT_ICON", string.Format("<img src=\"{0}\"/>", this._lightIcon), false);
			MBTextManager.SetTextVariable("LIFE_ICON", string.Format("<img src=\"{0}\"/>", this._lifeIcon), false);
			MBTextManager.SetTextVariable("BEAST_ICON", string.Format("<img src=\"{0}\"/>", this._beastIcon), false);
			MBTextManager.SetTextVariable("METAL_ICON", string.Format("<img src=\"{0}\"/>", this._metalIcon), false);
			MBTextManager.SetTextVariable("DEATH_ICON", string.Format("<img src=\"{0}\"/>", this._metalIcon), false);
			this.AvailablePowerStones = this.CreateStoneList();
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0005EDC0 File Offset: 0x0005CFC0
		private List<PowerStone> CreateStoneList()
		{
			List<PowerStone> list = new List<PowerStone>();
			list.AddRange(this.GetLesserPowerstones());
			list.AddRange(this.GetGreaterPowerstones());
			list.AddRange(this.GetMightyPowerStones());
			return list;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0005EE00 File Offset: 0x0005D000
		private List<PowerStone> GetLesserPowerstones()
		{
			return new List<PowerStone>
			{
				new PowerStone("fire_dmg_10", TORTextHelper.GetTextObject("tor_powerstone_fire_dmg_10_name", "Lesser Sparkling Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_dmg_10_desc", "+15% Fire damage", false), "powerstone_fire_trait", 15, 10, "LoreOfFire", PowerSize.Lesser),
				new PowerStone("fire_amp_50", TORTextHelper.GetTextObject("tor_powerstone_fire_amp_50_name", "Lesser Nourishing Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_amp_50_desc", "+50% Fire amplification", false), "powerstone_fire_amp", 15, 10, "LoreOfFire", PowerSize.Lesser),
				new PowerStone("fire_res_20", TORTextHelper.GetTextObject("tor_powerstone_fire_res_20_name", "Lesser Heating Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_res_20_desc", "+20% Frost and Fire resistance", false), "powerstone_fire_res", 15, 10, "LoreOfFire", PowerSize.Lesser),
				new PowerStone("light_res_20", TORTextHelper.GetTextObject("tor_powerstone_light_res_20_name", "Lesser Protecting Lumen Stone", false), TORTextHelper.GetTextObject("tor_powerstone_light_res_20_desc", "+20% physical resistance", false), "powerstone_light_res", 15, 10, "LoreOfLight", PowerSize.Lesser),
				new PowerStone("light_mov_25", TORTextHelper.GetTextObject("tor_powerstone_light_mov_25_name", "Lesser Timewarp Lumen Stone", false), TORTextHelper.GetTextObject("tor_powerstone_light_mov_25_desc", "+25% movementSpeed", false), "powerstone_light_mov", 15, 10, "LoreOfLight", PowerSize.Lesser),
				new PowerStone("light_dmg_15", TORTextHelper.GetTextObject("tor_powerstone_light_dmg_15_name", "Lesser Gleaming Lumen Stone", false), TORTextHelper.GetTextObject("tor_powerstone_light_dmg_15_desc", "+15% physical damage amplification", false), "powerstone_light_dmg", 15, 10, "LoreOfLight", PowerSize.Lesser),
				new PowerStone("beast_range_res_25", TORTextHelper.GetTextObject("tor_powerstone_beast_range_res_25_name", "Lesser Obfuscating Ghost Amber", false), TORTextHelper.GetTextObject("tor_powerstone_beast_range_res_25_desc", "+25% ranged resistance", false), "powerstone_beast_res_range", 15, 10, "LoreOfBeasts", PowerSize.Lesser),
				new PowerStone("beast_phys_15", TORTextHelper.GetTextObject("tor_powerstone_beast_phys_15_name", "Lesser Protecting Ghost Amber", false), TORTextHelper.GetTextObject("tor_powerstone_beast_phys_15_desc", "+15% physical resistance", false), "powerstone_beast_res", 15, 10, "LoreOfBeasts", PowerSize.Lesser),
				new PowerStone("beast_phys_20_ranged", TORTextHelper.GetTextObject("tor_powerstone_beast_phys_20_ranged_name", "Lesser Seeking Ghost Amber", false), TORTextHelper.GetTextObject("tor_powerstone_beast_phys_20_ranged_desc", "Add 20% ranged damage", false), "powerstone_beast_dmg_range", 15, 10, "LoreOfBeasts", PowerSize.Lesser),
				new PowerStone("life_magical_fire_res_25", TORTextHelper.GetTextObject("tor_powerstone_life_magical_fire_res_25_name", "Lesser Dampening Vitaellum", false), TORTextHelper.GetTextObject("tor_powerstone_life_magical_fire_res_25_desc", "Add 25% magical and fire resistance", false), "powerstone_life_res_mag", 15, 10, "LoreOfLife", PowerSize.Lesser),
				new PowerStone("life_res_20", TORTextHelper.GetTextObject("tor_powerstone_life_res_20_name", "Lesser Protecting Vitaellum", false), TORTextHelper.GetTextObject("tor_powerstone_life_res_20_desc", "Add 20% physical resistance", false), "powerstone_life_res_phys", 15, 10, "LoreOfLife", PowerSize.Lesser),
				new PowerStone("life_res_40_debuff", TORTextHelper.GetTextObject("tor_powerstone_life_res_40_debuff_name", "Lesser Heavy Vitaellum", false), TORTextHelper.GetTextObject("tor_powerstone_life_res_40_debuff_desc", "Add 35% physical resistance -35% reduced speed", false), "powerstone_life_res_debuff", 15, 10, "LoreOfLife", PowerSize.Lesser),
				new PowerStone("heavens_dmg_raged_20", TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_raged_20_name", "Lesser Wind Saphire", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_raged_20_desc", "+20% physical ranged damage amplification", false), "powerstone_heavens_dmg_range", 15, 10, "LoreOfHeavens", PowerSize.Lesser),
				new PowerStone("heavens_dmg_20", TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_20_name", "Lesser Conductive Saphire", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_20_desc", "+20% lightning melee damage", false), "powerstone_heavens_trait", 15, 10, "LoreOfHeavens", PowerSize.Lesser),
				new PowerStone("heavens_res_25", TORTextHelper.GetTextObject("tor_powerstone_heavens_res_25_name", "Lesser Dissipation Saphire", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_res_25_desc", "+25% lightning resistance, +25% magical resistance", false), "powerstone_heavens_res", 15, 10, "LoreOfHeavens", PowerSize.Lesser),
				new PowerStone("metal_dmg_15", TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_15_name", "Lesser Hardening Goldstone", false), TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_15_desc", "+15% physical damage", false), "powerstone_metal_dmg1", 15, 10, "LoreOfMetal", PowerSize.Lesser),
				new PowerStone("metal_dmg_20", TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_20_name", "Lesser Sparkling Goldstone", false), TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_20_desc", "+20% physical ranged damage", false), "powerstone_metal_dmg2", 15, 10, "LoreOfMetal", PowerSize.Lesser),
				new PowerStone("metal_res_30_debuff", TORTextHelper.GetTextObject("tor_powerstone_metal_res_30_debuff_name", "Lesser Burdening Goldstone", false), TORTextHelper.GetTextObject("tor_powerstone_metal_res_30_debuff_desc", "+30% physical resistance, 35% reduced speed", false), "powerstone_metal_res_less", 15, 10, "LoreOfMetal", PowerSize.Lesser),
				new PowerStone("death_dmg_15", TORTextHelper.GetTextObject("tor_powerstone_death_dmg_15_name", "Lesser Harming Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_dmg_15_desc", "+15% physical damage", false), "powerstone_metal_dmg1", 15, 10, "LoreOfDeath", PowerSize.Lesser),
				new PowerStone("death_res_mag_20", TORTextHelper.GetTextObject("tor_powerstone_death_res_mag_20_name", "Lesser Encouraging Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_res_mag_20_desc", "+20% magic damage resistance", false), "powerstone_metal_dmg2", 15, 10, "LoreOfDeath", PowerSize.Lesser),
				new PowerStone("death_res_30_debuff", TORTextHelper.GetTextObject("tor_powerstone_death_res_30_debuff_name", "Lesser Deadening Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_res_30_debuff_desc", "+25% physical resistance, 20% reduced swing-speed", false), "powerstone_metal_res_less", 15, 10, "LoreOfDeath", PowerSize.Lesser)
			};
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0005F35C File Offset: 0x0005D55C
		private List<PowerStone> GetGreaterPowerstones()
		{
			return new List<PowerStone>
			{
				new PowerStone("fire_dmg_35", TORTextHelper.GetTextObject("tor_powerstone_fire_dmg_35_name", "Greater Enlightening Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_dmg_35_desc", "+50% Fire amplification, 15% Fire damage+30%", false), "powerstone_fire_trait2", 25, 20, "LoreOfFire", PowerSize.Greater),
				new PowerStone("fire_amp_50", TORTextHelper.GetTextObject("tor_powerstone_fire_amp_50_greater_name", "Greater Nourishing Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_amp_50_greater_desc", "Fire amplification, +20% speed", false), "powerstone_fire_amp_mov", 15, 20, "LoreOfFire", PowerSize.Greater),
				new PowerStone("light_res_phys_magic_40", TORTextHelper.GetTextObject("tor_powerstone_light_res_phys_magic_40_name", "Greater Protecting Lumenstone", false), TORTextHelper.GetTextObject("tor_powerstone_light_res_phys_magic_40_desc", "+40% physical, 40% magical resistance", false), "powerstone_light_res2", 25, 20, "LoreOfLight", PowerSize.Greater),
				new PowerStone("light_mov_dmg_25", TORTextHelper.GetTextObject("tor_powerstone_light_mov_dmg_25_name", "Greater Timewarp Lumenstone", false), TORTextHelper.GetTextObject("tor_powerstone_light_mov_dmg_25_desc", "Add 25% movement Speed and 25% magical melee damage", false), "powerstone_light_trait", 25, 20, "LoreOfLight", PowerSize.Greater),
				new PowerStone("beast_res_wild", TORTextHelper.GetTextObject("tor_powerstone_beast_res_wild_name", "Greater Ghost Amber of the Wild", false), TORTextHelper.GetTextObject("tor_powerstone_beast_res_wild_desc", "Unit is unstoppable, will not show any sign of pain", false), "powerstone_beast_wild", 25, 20, "LoreOfBeasts", PowerSize.Greater),
				new PowerStone("beast_res_range_25", TORTextHelper.GetTextObject("tor_powerstone_beast_res_range_25_name", "Greater Ghost Amber of the Hunter", false), TORTextHelper.GetTextObject("tor_powerstone_beast_res_range_25_desc", "+35% ranged resistance, +25% ranged damage", false), "powerstone_beast_range_res_hunt", 25, 20, "LoreOfBeasts", PowerSize.Greater),
				new PowerStone("life_thorns", TORTextHelper.GetTextObject("tor_powerstone_life_thorns_name", "Greater Spiky Vitalleum", false), TORTextHelper.GetTextObject("tor_powerstone_life_thorns_desc", "Received damage is reapplied by 25% as thorn damage", false), "powerstone_life_thorns", 25, 20, "LoreOfLife", PowerSize.Greater),
				new PowerStone("life_res_ward_35", TORTextHelper.GetTextObject("tor_powerstone_life_res_ward_35_name", "Greater Protecting Vitalleum", false), TORTextHelper.GetTextObject("tor_powerstone_life_res_ward_35_desc", "+35% Wardsave", false), "powerstone_life_res_ward", 25, 20, "LoreOfLife", PowerSize.Greater),
				new PowerStone("heavens_trait2", TORTextHelper.GetTextObject("tor_powerstone_heavens_trait2_name", "Greater Amplifying True Sapphires", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_trait2_desc", "+40% lightning damage", false), "powerstone_heavens_trait2", 25, 20, "LoreOfHeavens", PowerSize.Greater),
				new PowerStone("heavens_res_40", TORTextHelper.GetTextObject("tor_powerstone_heavens_res_40_name", "Greater True Dissipation Sapphires", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_res_40_desc", "+40% physical, magic and lightning resistance", false), "powerstone_heavens_res2", 25, 20, "LoreOfHeavens", PowerSize.Greater),
				new PowerStone("metal_dmg_20", TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_20_greater_name", "Greater Goldstone of Disintegration", false), TORTextHelper.GetTextObject("tor_powerstone_metal_dmg_20_greater_desc", "+20% magical damage, 20% fire damage", false), "powerstone_metal_trait", 20, 4, "LoreOfMetal", PowerSize.Greater),
				new PowerStone("metal_magic_dmg_20", TORTextHelper.GetTextObject("tor_powerstone_metal_magic_dmg_20_name", "Greater Goldstone of Sharpening", false), TORTextHelper.GetTextObject("tor_powerstone_metal_magic_dmg_20_desc", "+50% Armor penetration", false), "powerstone_metal_pen", 20, 4, "LoreOfMetal", PowerSize.Greater),
				new PowerStone("death_trait_undead_bane", TORTextHelper.GetTextObject("tor_powerstone_death_trait_undead_bane_name", "Greater Banishing Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_trait_undead_bane_desc", "50% more damage against undead and vampires", false), "powerstone_death_undead_bane", 20, 4, "LoreOfDeath", PowerSize.Greater),
				new PowerStone("death_dmg_mag_20", TORTextHelper.GetTextObject("tor_powerstone_death_dmg_mag_20_name", "Greater Harming Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_dmg_mag_20_desc", "20% extra magical damage", false), "powerstone_death_dmg_trait", 20, 4, "LoreOfDeath", PowerSize.Greater)
			};
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0005F6F4 File Offset: 0x0005D8F4
		private List<PowerStone> GetMightyPowerStones()
		{
			return new List<PowerStone>
			{
				new PowerStone("fire_amp_150", TORTextHelper.GetTextObject("tor_powerstone_fire_amp_150_name", "Mighty Fire Ruby", false), TORTextHelper.GetTextObject("tor_powerstone_fire_amp_150_desc", "+150% Fire amp., 15% Fire dmg.", false), "powerstone_fire_amp3", 50, 50, "LoreOfFire", PowerSize.Mighty),
				new PowerStone("light_mov_trait", TORTextHelper.GetTextObject("tor_powerstone_light_mov_trait_name", "Mighty Lumen Stone", false), TORTextHelper.GetTextObject("tor_powerstone_light_mov_trait_desc", "40% magical dmg., slows enemies on hit", false), "powerstone_light_trait2", 50, 50, "LoreOfLight", PowerSize.Mighty),
				new PowerStone("beast_res_50", TORTextHelper.GetTextObject("tor_powerstone_beast_res_50_name", "Mighty Ghost Amber", false), TORTextHelper.GetTextObject("tor_powerstone_beast_res_50_desc", "+50% speed, +50% physical resistance", false), "powerstone_beast_range_res2", 50, 50, "LoreOfBeasts", PowerSize.Mighty),
				new PowerStone("life_reg", TORTextHelper.GetTextObject("tor_powerstone_life_reg_name", "Mighty Vitalleum", false), TORTextHelper.GetTextObject("tor_powerstone_life_reg_desc", "Regenerate 1 HP every second", false), "powerstone_life_reg", 50, 50, "LoreOfLife", PowerSize.Mighty),
				new PowerStone("heavens_dmg_elec_frost", TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_elec_frost_name", "Mighty True Saphires", false), TORTextHelper.GetTextObject("tor_powerstone_heavens_dmg_elec_frost_desc", "+20% lightning, +20% frost dmg, 20% slowdown", false), "powerstone_heavens_dmg2", 50, 50, "LoreOfHeavens", PowerSize.Mighty),
				new PowerStone("metal_magic_dmg_phys", TORTextHelper.GetTextObject("tor_powerstone_metal_magic_dmg_phys_name", "Mighty Goldstone", false), TORTextHelper.GetTextObject("tor_powerstone_metal_magic_dmg_phys_desc", "40% Armor penetration, 20% magical, 20% fire", false), "powerstone_metal_trait2", 50, 50, "LoreOfMetal", PowerSize.Mighty),
				new PowerStone("death_magic_surv_100", TORTextHelper.GetTextObject("tor_powerstone_death_magic_surv_100_name", "Mighty Endstone", false), TORTextHelper.GetTextObject("tor_powerstone_death_magic_surv_100_desc", "100% survival Chance for Unit", false), "powerstone_metal_trait2", 50, 50, "LoreOfDeath", PowerSize.Mighty)
			};
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0005F8D0 File Offset: 0x0005DAD0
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
				this._setCharacter = characterObject;
				bool flag3 = !characterObject.IsHero;
				if (flag3)
				{
					flag2 = Hero.MainHero.PartyBelongedTo.MemberRoster.Contains(characterObject);
				}
				else
				{
					flag2 = characterObject.HeroObject.PartyBelongedTo == PartyBase.MainParty.MobileParty;
				}
			}
			return flag2;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0005F93A File Offset: 0x0005DB3A
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			this.PromptSelectPowerstone(characterObject);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0005F948 File Offset: 0x0005DB48
		private void PromptSelectPowerstone(CharacterObject characterObject)
		{
			this._setCharacter = characterObject;
			List<InquiryElement> list = new List<InquiryElement>();
			List<PowerStone> list2 = this.AvailablePowerStones.ToList<PowerStone>();
			float availablePrestige = Hero.MainHero.GetCultureSpecificCustomResourceValue();
			float MaximumWinds = Hero.MainHero.GetExtendedInfo().MaxWindsOfMagic;
			List<PowerStone> list3 = list2.Where((PowerStone x) => Hero.MainHero.HasKnownLore(x.LoreId) && (float)x.Price <= availablePrestige && (float)x.Upkeep < MaximumWinds).ToList<PowerStone>();
			bool flag = Hero.MainHero.HasCareerChoice("CollegeOrdersPassive4");
			if (flag)
			{
				List<LoreObject> partyLores = PowerstoneHelper.GetPartyLores(Hero.MainHero.PartyBelongedTo.GetMemberHeroes());
				using (List<LoreObject>.Enumerator enumerator = partyLores.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						LoreObject lore = enumerator.Current;
						list3.AddRange(list2.Where((PowerStone x) => x.LoreId == lore.ID && (float)x.Price <= availablePrestige));
					}
				}
				list3 = list3.Distinct<PowerStone>().ToList<PowerStone>();
			}
			List<PowerStone> displayedStones = list3.Where((PowerStone x) => x.StoneLevel == PowerSize.Lesser).ToList<PowerStone>();
			bool flag2 = Hero.MainHero.HasUnlockedCareerChoiceTier(2);
			if (flag2)
			{
				displayedStones.AddRange(list3.Where((PowerStone x) => x.StoneLevel == PowerSize.Greater).ToList<PowerStone>());
			}
			bool flag3 = Hero.MainHero.HasUnlockedCareerChoiceTier(3);
			if (flag3)
			{
				displayedStones.AddRange(list3.Where((PowerStone x) => x.StoneLevel == PowerSize.Mighty).ToList<PowerStone>());
			}
			List<PowerStone> allPowerstones = this.GetAllPowerstones();
			IEnumerable<PowerStone> enumerable = allPowerstones;
			Func<PowerStone, PowerStone> <>9__5;
			Func<PowerStone, PowerStone> func;
			if ((func = <>9__5) == null)
			{
				func = (<>9__5 = (PowerStone stone) => displayedStones.FirstOrDefault((PowerStone X) => X.Id == stone.Id));
			}
			foreach (PowerStone powerStone in from alreadyTakenStone in enumerable.Select(func)
				where alreadyTakenStone != null
				select alreadyTakenStone)
			{
				displayedStones.Remove(powerStone);
			}
			PowerStone powerstone = this.GetPowerstone(characterObject);
			bool flag4 = powerstone != null;
			if (flag4)
			{
				displayedStones.Remove(powerstone);
			}
			foreach (PowerStone powerStone2 in displayedStones)
			{
				int upkeep = powerStone2.Upkeep;
				int price = powerStone2.Price;
				string text = "\n";
				string stoneIcon = this.GetStoneIcon(powerStone2.LoreId, true);
				bool flag5 = MaximumWinds > (float)upkeep;
				string text2 = powerStone2.HintText.ToString();
				bool flag6 = !flag5;
				if (flag6)
				{
					text2 = TORTextHelper.GetText("tor_powerstone_not_enough_winds_text", "You don't have enough Winds", false);
				}
				string text3 = string.Format("{{{0}}}{1}{2}{3}{{PRESTIGE_ICON}} Reserved Winds: {4}{{WINDS_ICON}}", new object[] { stoneIcon, powerStone2.StoneName, text, price, upkeep });
				list.Add(new InquiryElement(powerStone2, new TextObject(text3, null).ToString(), null, flag5, text2));
			}
			bool flag7 = powerstone != null;
			if (flag7)
			{
				list.Add(CareerButtonHelper.CreateRemoveOption(powerstone.StoneName.ToString(), "tor_powerstone_remove_hint", "Remove powerstone and recover some prestige."));
			}
			bool flag8 = list.Count > 9;
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_powerstone_choose_title_text", "Choose Power stone", false), TORTextHelper.GetText("tor_powerstone_choose_description_text", "Empower your troop with a permanent magical effect of a Power stone. The effect will reduce your total amount of Winds while the stone is active.", false), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.OnSelectedOption), new Action<List<InquiryElement>>(this.OnCancel), "", flag8);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0005FD8C File Offset: 0x0005DF8C
		private string GetStoneIcon(string stoneLoreId, bool asText = true)
		{
			bool flag = !asText;
			uint num;
			if (flag)
			{
				num = <PrivateImplementationDetails>.ComputeStringHash(stoneLoreId);
				if (num <= 1419479844U)
				{
					if (num != 550777394U)
					{
						if (num != 605311563U)
						{
							if (num == 1419479844U)
							{
								if (stoneLoreId == "LoreOfHeavens")
								{
									return this._heavensIcon;
								}
							}
						}
						else if (stoneLoreId == "LoreOfMetal")
						{
							return this._metalIcon;
						}
					}
					else if (stoneLoreId == "LoreOfLife")
					{
						return this._lifeIcon;
					}
				}
				else if (num <= 2724765858U)
				{
					if (num != 2479806484U)
					{
						if (num == 2724765858U)
						{
							if (stoneLoreId == "LoreOfDeath")
							{
								return this._deathIcon;
							}
						}
					}
					else if (stoneLoreId == "LoreOfLight")
					{
						return this._lightIcon;
					}
				}
				else if (num != 3479621092U)
				{
					if (num == 4092817300U)
					{
						if (stoneLoreId == "LoreOfBeasts")
						{
							return this._beastIcon;
						}
					}
				}
				else if (stoneLoreId == "LoreOfFire")
				{
					return this._fireIcon;
				}
			}
			num = <PrivateImplementationDetails>.ComputeStringHash(stoneLoreId);
			if (num <= 1419479844U)
			{
				if (num != 550777394U)
				{
					if (num != 605311563U)
					{
						if (num == 1419479844U)
						{
							if (stoneLoreId == "LoreOfHeavens")
							{
								return "HEAVENS_ICON";
							}
						}
					}
					else if (stoneLoreId == "LoreOfMetal")
					{
						return "METAL_ICON";
					}
				}
				else if (stoneLoreId == "LoreOfLife")
				{
					return "LIFE_ICON";
				}
			}
			else if (num <= 2724765858U)
			{
				if (num != 2479806484U)
				{
					if (num == 2724765858U)
					{
						if (stoneLoreId == "LoreOfDeath")
						{
							return "DEATH_ICON";
						}
					}
				}
				else if (stoneLoreId == "LoreOfLight")
				{
					return "LIGHT_ICON";
				}
			}
			else if (num != 3479621092U)
			{
				if (num == 4092817300U)
				{
					if (stoneLoreId == "LoreOfBeasts")
					{
						return "BEAST_ICON";
					}
				}
			}
			else if (stoneLoreId == "LoreOfFire")
			{
				return "FIRE_ICON";
			}
			return "{}";
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00060021 File Offset: 0x0005E221
		private void OnCancel(List<InquiryElement> obj)
		{
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00060024 File Offset: 0x0005E224
		private void OnSelectedOption(List<InquiryElement> powerStone)
		{
			PowerStone powerstone = this.GetPowerstone(this._setCharacter);
			object obj;
			if (powerstone == null)
			{
				obj = null;
			}
			else
			{
				(obj = new List<PowerStone>()).Add(powerstone);
			}
			List<PowerStone> list = obj;
			CareerButtonHelper.ProcessSelection<PowerStone>(this._setCharacter, powerStone, list, (PowerStone stone) => stone.Id, delegate(PowerStone stone)
			{
				Hero.MainHero.AddCustomResource("Prestige", (float)(-(float)stone.Price));
			}, delegate(List<PowerStone> stones)
			{
				foreach (PowerStone powerStone2 in stones)
				{
					Hero.MainHero.AddCustomResource("Prestige", powerStone2.ScrapPrestigeGain);
				}
			});
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000600C0 File Offset: 0x0005E2C0
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			bool flag = !characterObject.IsHero && characterObject.Level < 16;
			bool flag2;
			if (flag)
			{
				displayText = TORTextHelper.GetTextObject("tor_powerstone_not_experienced_enough_text", "troop is not expierenced enough (tier 4 and above)", false);
				flag2 = false;
			}
			else
			{
				List<PowerStone> availablePowerStones = this.AvailablePowerStones;
				PowerStone powerstone = this.GetPowerstone(characterObject);
				int num = 0;
				bool flag3 = availablePowerStones.Any<PowerStone>();
				if (flag3)
				{
					num = availablePowerStones.Min((PowerStone x) => x.Price);
				}
				bool flag4 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)num && powerstone == null;
				if (flag4)
				{
					displayText = TORTextHelper.GetTextObject("tor_powerstone_not_enough_prestige_text", "You do not have enough prestige to create power stones", false);
					flag2 = false;
				}
				else
				{
					bool flag5 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)num && powerstone != null;
					if (flag5)
					{
						displayText = TORTextHelper.GetTextObject("tor_powerstone_remove_text", "Remove Powerstone", false);
						flag2 = true;
					}
					else
					{
						bool flag6 = powerstone != null;
						if (flag6)
						{
							displayText = new TextObject(powerstone.HintText.ToString(), null);
						}
						else
						{
							displayText = TORTextHelper.GetTextObject("tor_powerstone_create_text", "Create Powerstone empowering your troop or character", false);
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0400079F RID: 1951
		private string _fireIcon = "aqshy";

		// Token: 0x040007A0 RID: 1952
		private string _lightIcon = "hysh";

		// Token: 0x040007A1 RID: 1953
		private string _heavensIcon = "azyr";

		// Token: 0x040007A2 RID: 1954
		private string _lifeIcon = "ghyran";

		// Token: 0x040007A3 RID: 1955
		private string _beastIcon = "ghur";

		// Token: 0x040007A4 RID: 1956
		private string _metalIcon = "chamon";

		// Token: 0x040007A5 RID: 1957
		private string _deathIcon = "chamon";

		// Token: 0x040007A7 RID: 1959
		private CharacterObject _setCharacter;
	}
}
