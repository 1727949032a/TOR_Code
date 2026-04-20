using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x02000172 RID: 370
	public static class CharacterObjectExtensions
	{
		// Token: 0x06000A1E RID: 2590 RVA: 0x00066C30 File Offset: 0x00064E30
		public static bool IsTORTemplate(this CharacterObject characterObject)
		{
			return characterObject.StringId.StartsWith("tor_");
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00066C54 File Offset: 0x00064E54
		public static bool IsTORTemplate(this BasicCharacterObject characterObject)
		{
			return characterObject.StringId.StartsWith("tor_");
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00066C78 File Offset: 0x00064E78
		public static List<string> GetAbilities(this BasicCharacterObject characterObject)
		{
			List<string> list = new List<string>();
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
			bool flag = characterInfoFor != null;
			if (flag)
			{
				list.AddRange(characterInfoFor.Abilities);
			}
			return list;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00066CB4 File Offset: 0x00064EB4
		public static List<string> GetAttributes(this BasicCharacterObject characterObject)
		{
			List<string> list = new List<string>();
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
			bool flag = characterInfoFor != null;
			if (flag)
			{
				list.AddRange(characterInfoFor.CharacterAttributes);
			}
			return list;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00066CF0 File Offset: 0x00064EF0
		public static bool HasAttribute(this BasicCharacterObject characterObject, string attributeName)
		{
			return characterObject.GetAttributes().Contains(attributeName);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00066D10 File Offset: 0x00064F10
		public static bool CanClimbLadders(this BasicCharacterObject characterObject)
		{
			bool flag = characterObject == null;
			return flag || !characterObject.HasAttribute("CannotClimbLadders");
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00066D40 File Offset: 0x00064F40
		public static List<ResistanceTuple> GetDefenseProperties(this BasicCharacterObject characterObject)
		{
			List<ResistanceTuple> list = new List<ResistanceTuple>();
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
			List<ResistanceTuple> list2 = ((characterInfoFor != null) ? characterInfoFor.Resistances : null);
			bool flag = list2 != null;
			if (flag)
			{
				list.AddRange(list2);
			}
			return list;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00066D84 File Offset: 0x00064F84
		public static List<AmplifierTuple> GetAttackProperties(this BasicCharacterObject characterObject)
		{
			List<AmplifierTuple> list = new List<AmplifierTuple>();
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
			List<AmplifierTuple> list2 = ((characterInfoFor != null) ? characterInfoFor.DamageAmplifiers : null);
			bool flag = list2 != null;
			if (flag)
			{
				list.AddRange(list2);
			}
			return list;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00066DC8 File Offset: 0x00064FC8
		public static List<DamageProportionTuple> GetUnitDamageProportions(this BasicCharacterObject characterObject)
		{
			List<DamageProportionTuple> list = new List<DamageProportionTuple>();
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
			List<DamageProportionTuple> list2 = ((characterInfoFor != null) ? characterInfoFor.DamageProportions : null);
			bool flag = list2 != null;
			if (flag)
			{
				list.AddRange(list2);
			}
			else
			{
				TORCommon.Log("Couldn't find damage propotions for " + characterObject.Name.ToString(), LogLevel.Warn);
				DamageProportionTuple damageProportionTuple = new DamageProportionTuple(DamageType.Physical, 1f);
				list.Add(damageProportionTuple);
			}
			return list;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00066E48 File Offset: 0x00065048
		public static bool IsUndead(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsUndead();
			}
			else
			{
				flag = characterObject.GetAttributes().Contains("Undead");
			}
			return flag;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00066E84 File Offset: 0x00065084
		public static bool IsGhost(this CharacterObject characterObject)
		{
			return characterObject.StringId.Contains("spirit_host") || characterObject.StringId.Contains("wraith");
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00066EBC File Offset: 0x000650BC
		public static bool IsVampire(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsVampire();
			}
			else
			{
				flag = characterObject.Race == FaceGen.GetRaceOrDefault("vampire") || characterObject.Race == FaceGen.GetRaceOrDefault("necrarch");
			}
			return flag;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00066F10 File Offset: 0x00065110
		public static bool IsDwarf(this BasicCharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("dwarf");
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00066F34 File Offset: 0x00065134
		public static bool IsDwarf(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsDwarf();
			}
			else
			{
				flag = characterObject.Race == FaceGen.GetRaceOrDefault("dwarf");
			}
			return flag;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00066F74 File Offset: 0x00065174
		public static bool IsOrc(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsOrc();
			}
			else
			{
				flag = characterObject.Race == FaceGen.GetRaceOrDefault("orc");
			}
			return flag;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00066FB4 File Offset: 0x000651B4
		public static bool IsGoblin(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsGoblin();
			}
			else
			{
				flag = characterObject.Race == FaceGen.GetRaceOrDefault("goblin");
			}
			return flag;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00066FF4 File Offset: 0x000651F4
		public static bool IsGreenskin(this CharacterObject characterObject)
		{
			return characterObject.IsOrc() || characterObject.IsGoblin();
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00067018 File Offset: 0x00065218
		public static bool IsTroll(this CharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("troll");
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0006703C File Offset: 0x0006523C
		public static bool IsTroll(this BasicCharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("troll");
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00067060 File Offset: 0x00065260
		public static bool IsMinotaur(this CharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("medium_humanoid_monster") && characterObject.HasAttribute("Minotaur");
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00067094 File Offset: 0x00065294
		public static bool IsLargeTarget(this CharacterObject characterObject)
		{
			return characterObject.IsMounted || characterObject.IsTroll() || characterObject.IsMinotaur();
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x000670C0 File Offset: 0x000652C0
		public static bool IsHuman(this CharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("human") || characterObject.Race == FaceGen.GetRaceOrDefault("marauder") || characterObject.Race == FaceGen.GetRaceOrDefault("bretonnian");
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0006710C File Offset: 0x0006530C
		public static bool IsElf(this CharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("elf");
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00067130 File Offset: 0x00065330
		public static bool IsElf(this BasicCharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("elf");
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00067154 File Offset: 0x00065354
		public static bool IsTreeSpirit(this CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			bool flag;
			if (isHero)
			{
				flag = characterObject.HeroObject.IsTreeSpirit();
			}
			else
			{
				flag = characterObject.GetAttributes().Contains("TreeSpirit");
			}
			return flag;
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00067190 File Offset: 0x00065390
		public static bool IsTreeSpirit(this BasicCharacterObject characterObject)
		{
			return characterObject.GetAttributes().Contains("TreeSpirit");
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000671B4 File Offset: 0x000653B4
		public static bool IsKnightUnit(this CharacterObject characterObject)
		{
			return !characterObject.IsHero && characterObject.IsMounted && (characterObject.IsEliteTroop() || characterObject.HasAttribute("Knightly"));
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000671F0 File Offset: 0x000653F0
		public static bool IsRunesmith(this CharacterObject characterObject)
		{
			return characterObject.IsHero && characterObject.HasAttribute("Runesmith");
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00067218 File Offset: 0x00065418
		public static bool HasUnitRune(this BasicCharacterObject characterObject)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			List<string> value = partyInfoFor.TroopAttributes.FirstOrDefault((KeyValuePair<string, List<string>> x) => x.Key == characterObject.StringId).Value;
			bool flag = value == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				List<string> runes = RunelordCareerButtonBehavior.GetRuneIds;
				flag2 = value.Any((string x) => runes.Contains(x));
			}
			return flag2;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000672A0 File Offset: 0x000654A0
		public static bool IsKnightUnit(this BasicCharacterObject characterObject)
		{
			return !characterObject.IsHero && characterObject.IsMounted && characterObject.IsEliteTroop();
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000672CC File Offset: 0x000654CC
		public static bool IsEliteTroop(this CharacterObject characterObject)
		{
			return characterObject.IsEliteTroop();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x000672E8 File Offset: 0x000654E8
		public static bool IsEliteTroop(this BasicCharacterObject character)
		{
			MBReadOnlyList<CultureObject> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<CultureObject>();
			bool flag = false;
			foreach (CultureObject cultureObject in objectTypeList)
			{
				CharacterObject eliteBasicTroop = cultureObject.EliteBasicTroop;
				bool flag2 = eliteBasicTroop == character;
				if (flag2)
				{
					return true;
				}
				flag = character.IsTroopInUpgradeTree(eliteBasicTroop);
				bool flag3 = flag;
				if (flag3)
				{
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00067374 File Offset: 0x00065574
		private static bool IsTroopInUpgradeTree(this BasicCharacterObject character, CharacterObject basicCharacter)
		{
			bool flag = false;
			bool flag2 = basicCharacter == character;
			if (flag2)
			{
				flag = true;
			}
			else
			{
				bool flag3 = basicCharacter.UpgradeTargets.Count<CharacterObject>() > 0;
				if (flag3)
				{
					foreach (CharacterObject characterObject in basicCharacter.UpgradeTargets)
					{
						bool flag4 = characterObject == character;
						if (flag4)
						{
							flag = true;
							break;
						}
						flag = character.IsTroopInUpgradeTree(characterObject);
						bool flag5 = flag;
						if (flag5)
						{
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000673F0 File Offset: 0x000655F0
		public static CultureObject GetCultureObject(this BasicCharacterObject characterObject)
		{
			return (CultureObject)characterObject.Culture;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00067410 File Offset: 0x00065610
		public static bool IsBeastman(this CharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("ungor");
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00067434 File Offset: 0x00065634
		public static bool IsUndead(this BasicCharacterObject characterObject)
		{
			return characterObject.GetAttributes().Contains("Undead");
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00067458 File Offset: 0x00065658
		public static bool IsGhost(this BasicCharacterObject characterObject)
		{
			return characterObject.StringId.Contains("spirit_host") || characterObject.StringId.Contains("wraith");
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00067490 File Offset: 0x00065690
		public static bool IsIronbreakerUnit(this BasicCharacterObject characterObject)
		{
			return characterObject.IsSoldier && characterObject.Culture.StringId == "sturgia" && characterObject.StringId.Contains("iron");
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000674D4 File Offset: 0x000656D4
		public static bool IsVampire(this BasicCharacterObject characterObject)
		{
			return characterObject.Race == FaceGen.GetRaceOrDefault("vampire");
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x000674F8 File Offset: 0x000656F8
		public static bool IsCultist(this BasicCharacterObject characterObject)
		{
			int? num = ((characterObject != null) ? new int?(characterObject.Race) : null);
			int raceOrDefault = FaceGen.GetRaceOrDefault("chaos_ud_cultist");
			return (num.GetValueOrDefault() == raceOrDefault) & (num != null);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00067544 File Offset: 0x00065744
		public static bool IsBloodDragon(this BasicCharacterObject characterObject)
		{
			return characterObject.GetAttributes().Contains("BloodDragon");
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00067568 File Offset: 0x00065768
		public static bool IsBrassKeepLord(this BasicCharacterObject characterObject)
		{
			return characterObject.GetAttributes().Contains("BrassKeep");
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0006758C File Offset: 0x0006578C
		public static bool IsReligiousUnit(this CharacterObject characterObject)
		{
			return ReligionObject.All.Any((ReligionObject x) => x.ReligiousTroops.Contains(characterObject));
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x000675C4 File Offset: 0x000657C4
		public static bool IsReligiousUnit(this BasicCharacterObject characterObject)
		{
			return ReligionObject.All.Any((ReligionObject x) => x.ReligiousTroops.Contains(characterObject));
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x000675FC File Offset: 0x000657FC
		public static bool UnitBelongsToCult(this CharacterObject characterObject, string cultId)
		{
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == cultId);
			return religionObject != null && religionObject.ReligiousTroops.Contains(characterObject);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00067644 File Offset: 0x00065844
		public static bool UnitBelongsToCult(this BasicCharacterObject characterObject, string cultId)
		{
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == cultId);
			return religionObject != null && religionObject.ReligiousTroops.Contains(characterObject);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0006768C File Offset: 0x0006588C
		public static bool IsReligiousEliteUnit(this CharacterObject characterObject)
		{
			return ReligionObject.All.Any((ReligionObject x) => x.EliteUnits.Contains(characterObject));
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x000676C4 File Offset: 0x000658C4
		public static bool IsReligiousEliteUnit(this BasicCharacterObject characterObject)
		{
			return ReligionObject.All.Any((ReligionObject x) => x.EliteUnits.Contains(characterObject));
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000676FC File Offset: 0x000658FC
		public static ReligionObject GetReligionForReligiousEliteUnit(this CharacterObject characterObject)
		{
			return ReligionObject.All.FirstOrDefault((ReligionObject x) => x.EliteUnits.Contains(characterObject));
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00067734 File Offset: 0x00065934
		public static ReligionObject GetReligionForReligiousEliteUnit(this BasicCharacterObject characterObject)
		{
			return ReligionObject.All.FirstOrDefault((ReligionObject x) => x.EliteUnits.Contains(characterObject));
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0006776C File Offset: 0x0006596C
		public static bool HasCustomResourceUpgradeRequirement(this CharacterObject character)
		{
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(character.StringId);
			bool flag = characterInfoFor != null;
			return flag && characterInfoFor.ResourceCost != null && characterInfoFor.ResourceCost.UpgradeCost > 0;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000677B8 File Offset: 0x000659B8
		public static bool HasCustomResourceUpkeepRequirement(this CharacterObject character)
		{
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(character.StringId);
			bool flag = characterInfoFor != null;
			return flag && characterInfoFor.ResourceCost != null && characterInfoFor.ResourceCost.UpkeepCost > 0;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00067804 File Offset: 0x00065A04
		public static Tuple<CustomResource, int> GetCustomResourceRequiredForUpgrade(this CharacterObject character, bool belongsToMainParty = false)
		{
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(character.StringId);
			bool flag = characterInfoFor != null && character.HasCustomResourceUpgradeRequirement();
			Tuple<CustomResource, int> tuple;
			if (flag)
			{
				int num = characterInfoFor.ResourceCost.UpgradeCost;
				if (belongsToMainParty)
				{
					ExplainedNumber explainedNumber = new ExplainedNumber((float)num, false, null);
					CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.CustomResourceUpgradeCostModifier, true, character);
					bool flag2 = Hero.MainHero.Culture.StringId == "aserai" && characterInfoFor.ResourceCost.ResourceType == "Teef";
					if (flag2)
					{
						bool flag3 = Hero.MainHero.HasAttribute("Wargh4");
						if (flag3)
						{
							explainedNumber.AddFactor(1f, null);
						}
						else
						{
							bool flag4 = Hero.MainHero.HasAttribute("Wargh3");
							if (flag4)
							{
								explainedNumber.AddFactor(0.5f, null);
							}
						}
					}
					num = Math.Max((int)explainedNumber.ResultNumber, 1);
				}
				tuple = new Tuple<CustomResource, int>(CustomResourceManager.GetResourceObject(characterInfoFor.ResourceCost.ResourceType), num);
			}
			else
			{
				tuple = null;
			}
			return tuple;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00067918 File Offset: 0x00065B18
		public static List<TooltipProperty> GetExtendedInfoToolTipText(this CharacterObject character)
		{
			return TORExtendedInfoHelper.GenererateExtendedTroopInfoToolTip(character);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00067930 File Offset: 0x00065B30
		public static Tuple<CustomResource, int> GetCustomResourceRequiredForUpkeep(this CharacterObject character)
		{
			CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(character.StringId);
			bool flag = characterInfoFor != null && character.HasCustomResourceUpkeepRequirement();
			Tuple<CustomResource, int> tuple;
			if (flag)
			{
				tuple = new Tuple<CustomResource, int>(CustomResourceManager.GetResourceObject(characterInfoFor.ResourceCost.ResourceType), characterInfoFor.ResourceCost.UpkeepCost);
			}
			else
			{
				tuple = null;
			}
			return tuple;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00067984 File Offset: 0x00065B84
		public static List<ItemObject> GetCharacterEquipment(this BasicCharacterObject characterObject, EquipmentIndex BeginningFrom = EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex EndingAt = EquipmentIndex.ArmorItemEndSlot)
		{
			List<ItemObject> list = new List<ItemObject>();
			for (int i = (int)BeginningFrom; i <= (int)EndingAt; i++)
			{
				bool flag = characterObject.Equipment[i].Item != null;
				if (flag)
				{
					list.Add(characterObject.Equipment[i].Item);
				}
			}
			return list;
		}
	}
}
