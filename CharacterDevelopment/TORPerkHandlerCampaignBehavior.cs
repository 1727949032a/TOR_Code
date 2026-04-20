using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x0200012F RID: 303
	public class TORPerkHandlerCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060007B6 RID: 1974 RVA: 0x00040F51 File Offset: 0x0003F151
		public override void RegisterEvents()
		{
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, new Action<Hero, PerkObject>(this.OnPerkPicked));
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00040F6C File Offset: 0x0003F16C
		private void OnPerkPicked(Hero hero, PerkObject perk)
		{
			bool flag = hero != null && perk != null;
			if (flag)
			{
				bool flag2 = perk == TORPerks.GunPowder.FiringDrills;
				if (flag2)
				{
					bool flag3 = hero.GetAttributeValue(TORAttributes.Discipline) < Campaign.Current.Models.CharacterDevelopmentModel.MaxAttribute;
					if (flag3)
					{
						hero.HeroDeveloper.AddAttribute(TORAttributes.Discipline, 1, false);
					}
					else
					{
						hero.HeroDeveloper.UnspentAttributePoints++;
					}
				}
				bool flag4 = perk == TORPerks.Faith.DivineMission;
				if (flag4)
				{
					bool flag5 = hero.HeroDeveloper.GetFocus(DefaultSkills.Medicine) < Campaign.Current.Models.CharacterDevelopmentModel.MaxFocusPerSkill;
					if (flag5)
					{
						hero.HeroDeveloper.AddFocus(DefaultSkills.Medicine, 1, false);
					}
					else
					{
						hero.HeroDeveloper.UnspentFocusPoints++;
					}
				}
				bool flag6 = perk == TORPerks.Faith.ForeSight;
				if (flag6)
				{
					hero.HeroDeveloper.UnspentAttributePoints++;
				}
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag7 = extendedInfo != null;
				if (flag7)
				{
					bool flag8 = hero.IsSpellCaster() || hero.HasAttribute("Runesmith");
					if (flag8)
					{
						bool flag9 = perk == TORPerks.Spellcraft.EntrySpells;
						if (flag9)
						{
							bool flag10 = extendedInfo.SpellCastingLevel < SpellCastingLevel.Entry;
							if (flag10)
							{
								hero.SetSpellCastingLevel(SpellCastingLevel.Entry);
							}
						}
						bool flag11 = perk == TORPerks.Spellcraft.AdeptSpells;
						if (flag11)
						{
							bool flag12 = extendedInfo.SpellCastingLevel < SpellCastingLevel.Adept;
							if (flag12)
							{
								hero.SetSpellCastingLevel(SpellCastingLevel.Adept);
							}
						}
						bool flag13 = perk == TORPerks.Spellcraft.MasterSpells;
						if (flag13)
						{
							bool flag14 = extendedInfo.SpellCastingLevel < SpellCastingLevel.Master;
							if (flag14)
							{
								hero.SetSpellCastingLevel(SpellCastingLevel.Master);
							}
						}
					}
					bool flag15 = hero.IsPriest();
					if (flag15)
					{
						List<ValueTuple<string, int>> priestPrayerList = CareerHelper.GetPriestPrayerList(hero);
						int rank = 0;
						bool flag16 = perk == TORPerks.Faith.NovicePrayers;
						if (flag16)
						{
							rank = 2;
						}
						else
						{
							bool flag17 = perk == TORPerks.Faith.AdeptPrayers;
							if (flag17)
							{
								rank = 3;
							}
							else
							{
								bool flag18 = perk == TORPerks.Faith.GrandPrayers;
								if (flag18)
								{
									rank = 4;
								}
							}
						}
						IEnumerable<ValueTuple<string, int>> enumerable = priestPrayerList.Where(([TupleElementNames(new string[] { "PrayerID", "Rank" })] ValueTuple<string, int> X) => X.Item2 == rank);
						foreach (ValueTuple<string, int> valueTuple in enumerable)
						{
							hero.AddAbility(valueTuple.Item1);
						}
					}
				}
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000411F4 File Offset: 0x0003F3F4
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
