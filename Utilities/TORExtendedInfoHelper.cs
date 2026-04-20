using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000049 RID: 73
	public static class TORExtendedInfoHelper
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00007090 File Offset: 0x00005290
		public static List<TooltipProperty> GenererateExtendedTroopInfoToolTip(CharacterObject characterObject)
		{
			bool flag = characterObject == null;
			List<TooltipProperty> list;
			if (flag)
			{
				list = new List<TooltipProperty>();
			}
			else
			{
				string text = "Unit Attributes";
				CharacterStatsModel characterStatsModel = Campaign.Current.Models.CharacterStatsModel;
				float resultNumber = characterStatsModel.MaxHitpoints(characterObject, false).ResultNumber;
				CharacterExtendedInfo characterInfoFor = ExtendedInfoManager.GetCharacterInfoFor(characterObject.StringId);
				List<TooltipProperty> list2 = new List<TooltipProperty>();
				bool flag2 = characterInfoFor == null;
				if (flag2)
				{
					list = list2;
				}
				else
				{
					list2.Add(new TooltipProperty("Health", new Func<string>(resultNumber.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
					list2.AddRange(TORExtendedInfoHelper.GenerateDamageDisplay(characterObject, characterInfoFor));
					list2.AddRange(TORExtendedInfoHelper.GenerateAmplifierDisplay(characterInfoFor));
					list2.AddRange(TORExtendedInfoHelper.GenerateResistanceDisplay(characterInfoFor));
					list2.AddRange(TORExtendedInfoHelper.GenerateAttributeDisplay(characterInfoFor));
					bool flag3 = !list2.IsEmpty<TooltipProperty>();
					if (flag3)
					{
						list2.Insert(0, new TooltipProperty(text, "", 0, false, TooltipProperty.TooltipPropertyFlags.Title));
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000719C File Offset: 0x0000539C
		private static List<TooltipProperty> GenerateAttributeDisplay(CharacterExtendedInfo info)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			bool flag = !info.CharacterAttributes.Any<string>();
			List<TooltipProperty> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				foreach (string text in info.CharacterAttributes)
				{
					TextObject textObject;
					bool flag2 = GameTexts.TryGetText("tor_extendedInfo", out textObject, text);
					if (flag2)
					{
						list.Add(new TooltipProperty("", new Func<string>(textObject.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.MultiLine));
					}
				}
				bool flag3 = list.Any<TooltipProperty>();
				if (flag3)
				{
					list.Insert(0, new TooltipProperty("-", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00007278 File Offset: 0x00005478
		private static List<TooltipProperty> GenerateResistanceDisplay(CharacterExtendedInfo info)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			foreach (ResistanceTuple resistanceTuple in info.Resistances)
			{
				string text = resistanceTuple.ReductionPercent.ToString("P0");
				bool flag = resistanceTuple.ResistedDamageType != DamageType.All;
				if (flag)
				{
					list.Add(new TooltipProperty(resistanceTuple.ResistedDamageType.ToString(), text, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
				else
				{
					list.Add(new TooltipProperty("Wardsave", text, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			bool flag2 = !list.IsEmpty<TooltipProperty>();
			if (flag2)
			{
				list.Insert(0, new TooltipProperty("-", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Insert(1, new TooltipProperty("Damage Resistances", "", 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
			}
			return list;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00007380 File Offset: 0x00005580
		private static List<TooltipProperty> GenerateAmplifierDisplay(CharacterExtendedInfo info)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			foreach (AmplifierTuple amplifierTuple in info.DamageAmplifiers)
			{
				string text = amplifierTuple.DamageAmplifier.ToString("P0");
				list.Add(new TooltipProperty(amplifierTuple.AmplifiedDamageType.ToString(), text, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			bool flag = !list.IsEmpty<TooltipProperty>();
			if (flag)
			{
				list.Insert(0, new TooltipProperty("-", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Insert(1, new TooltipProperty("Damage Amplification", "", 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
			}
			return list;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00007460 File Offset: 0x00005660
		private static List<TooltipProperty> GenerateDamageDisplay(CharacterObject characterObject, CharacterExtendedInfo info)
		{
			List<ValueTuple<int, string>> list = new List<ValueTuple<int, string>>();
			List<ItemObject> characterEquipment = characterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3);
			foreach (ItemObject itemObject in characterEquipment)
			{
				bool isRanged = characterObject.IsRanged;
				if (isRanged)
				{
					bool flag = itemObject.PrimaryWeapon.IsRangedWeapon && !itemObject.PrimaryWeapon.IsAmmo;
					if (flag)
					{
						list.Add(new ValueTuple<int, string>(itemObject.PrimaryWeapon.MissileDamage, "Ranged"));
					}
				}
				bool isMeleeWeapon = itemObject.PrimaryWeapon.IsMeleeWeapon;
				if (isMeleeWeapon)
				{
					string text = "Melee";
					bool flag2 = itemObject.PrimaryWeapon.RelevantSkill == DefaultSkills.Polearm;
					if (flag2)
					{
						text = "Lance/Spear";
					}
					int num = Math.Max(itemObject.PrimaryWeapon.SwingDamage, itemObject.PrimaryWeapon.ThrustDamage);
					list.Add(new ValueTuple<int, string>(num, text));
				}
			}
			List<TooltipProperty> list2 = new List<TooltipProperty>();
			foreach (ValueTuple<int, string> valueTuple in list)
			{
				int num2 = 0;
				List<TooltipProperty> list3 = new List<TooltipProperty>();
				foreach (DamageProportionTuple damageProportionTuple in info.DamageProportions)
				{
					int num3 = (int)((float)valueTuple.Item1 * damageProportionTuple.Percent);
					num2 += num3;
					list3.Add(new TooltipProperty(new Func<string>(damageProportionTuple.DamageType.ToString), new Func<string>(num3.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
				list2.Add(new TooltipProperty(valueTuple.Item2 + " Damage ", new Func<string>(num2.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
				bool flag3 = list3.Count > 1;
				if (flag3)
				{
					list3.Insert(0, new TooltipProperty("-", "", 0, false, TooltipProperty.TooltipPropertyFlags.RundownSeperator));
					list2.AddRange(list3);
				}
			}
			list2.Insert(0, new TooltipProperty("-", "-", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			return list2;
		}
	}
}
