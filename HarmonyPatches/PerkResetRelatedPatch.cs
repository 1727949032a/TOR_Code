using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000118 RID: 280
	[HarmonyPatch]
	public static class PerkResetRelatedPatch
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x000384CC File Offset: 0x000366CC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PerkResetCampaignBehavior), "ClearPermanentBonusesIfExists")]
		public static void ResetExtraPerks(Hero hero, PerkObject perk)
		{
			bool flag = !hero.GetPerkValue(perk);
			if (!flag)
			{
				bool flag2 = perk == TORPerks.GunPowder.FiringDrills;
				if (flag2)
				{
					hero.HeroDeveloper.RemoveAttribute(TORAttributes.Discipline, 1);
				}
				bool flag3 = perk == TORPerks.Faith.DivineMission;
				if (flag3)
				{
					hero.HeroDeveloper.RemoveFocus(DefaultSkills.Medicine, 1);
				}
				bool flag4 = perk == TORPerks.Faith.ForeSight;
				if (flag4)
				{
					hero.HeroDeveloper.UnspentAttributePoints--;
				}
				bool flag5 = hero.IsPriest();
				if (flag5)
				{
					List<ValueTuple<string, int>> priestPrayerList = CareerHelper.GetPriestPrayerList(hero);
					int rank = 0;
					bool flag6 = perk == TORPerks.Faith.NovicePrayers;
					if (flag6)
					{
						rank = 2;
					}
					else
					{
						bool flag7 = perk == TORPerks.Faith.AdeptPrayers;
						if (flag7)
						{
							rank = 3;
						}
						else
						{
							bool flag8 = perk == TORPerks.Faith.GrandPrayers;
							if (flag8)
							{
								rank = 4;
							}
						}
					}
					IEnumerable<ValueTuple<string, int>> enumerable = priestPrayerList.Where(([TupleElementNames(new string[] { "PrayerID", "Rank" })] ValueTuple<string, int> X) => X.Item2 == rank);
					HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
					foreach (ValueTuple<string, int> valueTuple in enumerable)
					{
						extendedInfo.RemoveAbility(valueTuple.Item1);
					}
				}
			}
		}
	}
}
