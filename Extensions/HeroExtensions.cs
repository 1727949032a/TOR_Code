using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.BountyMaster;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.CampaignMechanics.SpellTrainers;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017A RID: 378
	public static class HeroExtensions
	{
		// Token: 0x06000A6E RID: 2670 RVA: 0x000681E4 File Offset: 0x000663E4
		public static float GetAggregatedStatEffectFromEquipment(this Hero hero, ItemTraitStatType itemTraitStatType)
		{
			float num = 0f;
			bool flag = hero != null && hero.BattleEquipment != null;
			if (flag)
			{
				Func<ItemTrait, bool> <>9__0;
				for (int i = 0; i < 12; i++)
				{
					EquipmentElement equipmentElement = hero.BattleEquipment[i];
					bool isEmpty = equipmentElement.IsEmpty;
					if (!isEmpty)
					{
						ItemObject item = equipmentElement.Item;
						List<ItemTrait> list = ((item != null) ? item.GetTraits() : null);
						bool flag2;
						if (list != null && list.Count > 0)
						{
							List<ItemTrait> list2 = list;
							Func<ItemTrait, bool> func;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = (ItemTrait x) => x.StatsTuple != null && x.StatsTuple.StatType == itemTraitStatType);
							}
							flag2 = list2.AnyQ(func);
						}
						else
						{
							flag2 = false;
						}
						bool flag3 = flag2;
						if (flag3)
						{
							foreach (ItemTrait itemTrait in list)
							{
								bool flag4 = itemTrait.StatsTuple != null && itemTrait.StatsTuple.StatType == itemTraitStatType;
								if (flag4)
								{
									num += itemTrait.StatsTuple.Value;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00068334 File Offset: 0x00066534
		public static float GetAggregatedSkillEffectFromEquipment(this Hero hero, string skillId)
		{
			float num = 0f;
			bool flag = hero != null && hero.BattleEquipment != null;
			if (flag)
			{
				for (int i = 0; i < 12; i++)
				{
					EquipmentElement equipmentElement = hero.BattleEquipment[i];
					bool isEmpty = equipmentElement.IsEmpty;
					if (!isEmpty)
					{
						ItemObject item = equipmentElement.Item;
						List<ItemTrait> list = ((item != null) ? item.GetTraits() : null);
						bool flag2;
						if (list != null && list.Count > 0)
						{
							flag2 = list.AnyQ((ItemTrait x) => x.StatsTuple != null && x.StatsTuple.StatType == ItemTraitStatType.Skill);
						}
						else
						{
							flag2 = false;
						}
						bool flag3 = flag2;
						if (flag3)
						{
							foreach (ItemTrait itemTrait in list)
							{
								bool flag4 = itemTrait.StatsTuple != null && itemTrait.StatsTuple.StatType == ItemTraitStatType.Skill && itemTrait.StatsTuple.SkillId == skillId;
								if (flag4)
								{
									num += itemTrait.StatsTuple.Value;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00068480 File Offset: 0x00066680
		public static bool IsEnlisted(this Hero hero)
		{
			bool flag = hero != Hero.MainHero;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ServeAsAHirelingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
				bool flag3 = campaignBehavior != null;
				flag2 = flag3 && campaignBehavior.IsEnlisted();
			}
			return flag2;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x000684C4 File Offset: 0x000666C4
		public static Hero GetEnlistingHero(this Hero hero)
		{
			ServeAsAHirelingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
			bool flag = campaignBehavior != null;
			Hero hero2;
			if (flag)
			{
				hero2 = campaignBehavior.EnlistingLord;
			}
			else
			{
				hero2 = null;
			}
			return hero2;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x000684F4 File Offset: 0x000666F4
		public static bool CanRaiseDead(this Hero hero)
		{
			bool flag = !(hero.Culture.StringId == "khuzait") && !(hero.Culture.StringId == "mousillon");
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3;
				if (hero.PartyBelongedTo != null)
				{
					flag3 = hero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsNecromancer());
				}
				else
				{
					flag3 = false;
				}
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0006857C File Offset: 0x0006677C
		public static float GetRaiseDeadChance(this Hero hero)
		{
			bool flag = !hero.IsNecromancer();
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				ExplainedNumber explainedNumber = default(ExplainedNumber);
				int skillValue = hero.GetSkillValue(TORSkills.Spellcraft);
				bool flag2 = hero.HasCareer(TORCareers.BloodKnight);
				if (flag2)
				{
					num = 0.1f;
				}
				else
				{
					float num2 = Mathf.Clamp((float)skillValue * 0.005f, 0.05f, 0.7f);
					explainedNumber.Add(num2, null, null);
					bool flag3 = hero.HasAnyCareer();
					if (flag3)
					{
						List<string> allCareerChoices = hero.GetAllCareerChoices();
						bool flag4 = allCareerChoices.Contains("MasterOfDeadPassive3");
						if (flag4)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("MasterOfDeadPassive3");
							bool flag5 = choice != null;
							if (flag5)
							{
								explainedNumber.AddFactor(choice.GetPassiveValue(), null);
							}
						}
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00068654 File Offset: 0x00066854
		public static float GetTreeSpiritChance(this Hero hero)
		{
			bool flag = !hero.IsSpellCaster();
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				ExplainedNumber explainedNumber = default(ExplainedNumber);
				int skillValue = hero.GetSkillValue(TORSkills.Spellcraft);
				float num2 = Mathf.Clamp((float)skillValue * 0.005f, 0.05f, 0.7f);
				explainedNumber.Add(num2, null, null);
				bool flag2 = hero.HasAnyCareer();
				if (flag2)
				{
					List<string> allCareerChoices = hero.GetAllCareerChoices();
					bool flag3 = allCareerChoices.Contains("MasterOfDeadPassive3");
					if (flag3)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("MasterOfDeadPassive3");
						bool flag4 = choice != null;
						if (flag4)
						{
							explainedNumber.AddFactor(choice.GetPassiveValue(), null);
						}
					}
				}
				num = explainedNumber.ResultNumber;
			}
			return num;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00068710 File Offset: 0x00066910
		public static void AddCustomResource(this Hero hero, string id, float amount)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			if (extendedInfo != null)
			{
				extendedInfo.AddCustomResource(id, amount);
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00068734 File Offset: 0x00066934
		public static float GetCustomResourceValue(this Hero hero, string id)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null;
			float num;
			if (flag)
			{
				num = extendedInfo.GetCustomResourceValue(id);
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00068768 File Offset: 0x00066968
		public static CustomResource GetCultureSpecificCustomResource(this Hero hero)
		{
			bool flag = hero == null;
			CustomResource customResource;
			if (flag)
			{
				customResource = null;
			}
			else
			{
				Func<CustomResource, bool> <>9__1;
				customResource = CustomResourceManager.GetResourceObject(delegate(List<CustomResource> x)
				{
					Func<CustomResource, bool> func;
					if ((func = <>9__1) == null)
					{
						func = (<>9__1 = (CustomResource y) => y.Cultures.Contains(hero.Culture.StringId));
					}
					return x.FirstOrDefault(func);
				});
			}
			return customResource;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000687AC File Offset: 0x000669AC
		public static float GetCalculatedCustomResourceUpkeep(this Hero hero, string CustomResourceId)
		{
			TORCustomResourceModel customResourceModel = Campaign.Current.Models.GetCustomResourceModel();
			bool flag = customResourceModel != null;
			float num;
			if (flag)
			{
				num = customResourceModel.GetCalculatedCustomResourceUpkeep(hero, CustomResourceId).ResultNumber;
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000687F0 File Offset: 0x000669F0
		public static float GetCultureSpecificCustomResourceChange(this Hero hero, string resourceid)
		{
			TORCustomResourceModel customResourceModel = Campaign.Current.Models.GetCustomResourceModel();
			bool flag = customResourceModel != null;
			float num;
			if (flag)
			{
				num = customResourceModel.GetCultureSpecificCustomResourceChange(hero, resourceid).ResultNumber;
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00068834 File Offset: 0x00066A34
		public static float GetCultureSpecificCustomResourceValue(this Hero hero)
		{
			bool flag = hero.GetCultureSpecificCustomResource() != null;
			float num;
			if (flag)
			{
				num = hero.GetCustomResourceValue(hero.GetCultureSpecificCustomResource().StringId);
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00068870 File Offset: 0x00066A70
		public static void AddCultureSpecificCustomResource(this Hero hero, float amount)
		{
			bool flag = hero.GetCultureSpecificCustomResource() != null;
			if (flag)
			{
				hero.AddCustomResource(hero.GetCultureSpecificCustomResource().StringId, amount);
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x000688A0 File Offset: 0x00066AA0
		public static Dictionary<CustomResource, float> GetCustomResources(this Hero hero)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null;
			Dictionary<CustomResource, float> dictionary;
			if (flag)
			{
				dictionary = extendedInfo.GetCustomResources();
			}
			else
			{
				dictionary = null;
			}
			return dictionary;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000688CC File Offset: 0x00066ACC
		public static float AddWindsOfMagic(this Hero hero, float amount)
		{
			float num = 0f;
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			if (extendedInfo != null)
			{
				extendedInfo.AddCustomResource("WindsOfMagic", amount);
			}
			return num;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00068900 File Offset: 0x00066B00
		public static HeroExtendedInfo GetExtendedInfo(this Hero hero)
		{
			return ExtendedInfoManager.Instance.GetHeroInfoFor(hero.GetInfoKey());
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00068924 File Offset: 0x00066B24
		public static int GetEffectiveWindsCostForSpell(this Hero hero, Spell spell)
		{
			return hero.GetEffectiveWindsCostForSpell(spell.Template);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00068944 File Offset: 0x00066B44
		public static int GetEffectiveWindsCostForSpell(this Hero hero, AbilityTemplate spell)
		{
			int num = spell.WindsOfMagicCost;
			bool flag = Game.Current.GameType is Campaign;
			if (flag)
			{
				TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
				bool flag2 = abilityModel != null;
				if (flag2)
				{
					num = abilityModel.GetEffectiveWindsCost(hero.CharacterObject, spell);
				}
			}
			return num;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000689A0 File Offset: 0x00066BA0
		public static int GetPlaceableArtilleryCount(this Hero hero)
		{
			int num = 0;
			bool flag = hero.CanPlaceArtillery() || (hero.HasAttribute("EngineerCompanion") && Hero.MainHero.CanPlaceArtillery());
			if (flag)
			{
				int skillValue = hero.GetSkillValue(DefaultSkills.Engineering);
				num = (int)Math.Truncate(skillValue / 50m);
				bool flag2 = hero != Hero.MainHero && num == 0;
				if (flag2)
				{
					num = 1;
				}
			}
			return num;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00068A20 File Offset: 0x00066C20
		public static bool CanPlaceArtillery(this Hero hero)
		{
			return hero.HasAttribute("CanPlaceArtillery");
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00068A40 File Offset: 0x00066C40
		public static void AddAbility(this Hero hero, string ability)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null && !extendedInfo.AllAbilities.Contains(ability);
			if (flag)
			{
				extendedInfo.AcquiredAbilities.Add(ability);
				TORCampaignEvents.Instance.OnAbilityLearned(hero, ability);
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00068A8C File Offset: 0x00066C8C
		public static void RemoveAttribute(this Hero hero, string attribute)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null && extendedInfo.AllAttributes.Contains(attribute);
			if (flag)
			{
				extendedInfo.AcquiredAttributes.Remove(attribute);
			}
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00068AC8 File Offset: 0x00066CC8
		public static void AddAttribute(this Hero hero, string attribute)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null && !extendedInfo.AllAttributes.Contains(attribute);
			if (flag)
			{
				extendedInfo.AcquiredAttributes.Add(attribute);
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00068B08 File Offset: 0x00066D08
		public static void AddEnchantmentBlueprint(this Hero hero, string bluePrint, bool showNotification = false)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null && !extendedInfo.HasKnownEnchantmentBlueprint(bluePrint);
			if (flag)
			{
				extendedInfo.AddKnownEnchantmentBlueprint(bluePrint);
				if (showNotification)
				{
					ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == bluePrint);
					TextObject textObject = TORTextHelper.GetTextObject("tor_learned_enchantment_text", "{HERO_NAME} learned the enchantment {ENCHANTMENT_NAME}", false);
					textObject.SetTextVariable("HERO_NAME", hero.Name);
					textObject.SetTextVariable("ENCHANTMENT_NAME", itemTrait.ItemTraitName);
					MBInformationManager.AddQuickInformation(textObject, 0, hero.CharacterObject, null, "");
				}
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00068BC0 File Offset: 0x00066DC0
		public static bool HasAttribute(this Hero hero, string attribute)
		{
			bool flag = hero.GetExtendedInfo() != null;
			return flag && hero.GetExtendedInfo().AllAttributes.Contains(attribute);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00068BF8 File Offset: 0x00066DF8
		public static bool HasAbility(this Hero hero, string ability)
		{
			bool flag = hero.GetExtendedInfo() != null;
			return flag && hero.GetExtendedInfo().AllAbilities.Contains(ability);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00068C30 File Offset: 0x00066E30
		public static ChivalryLevel GetChivalryLevel(this Hero hero)
		{
			float customResourceValue = hero.GetCustomResourceValue("Chivalry");
			return ChivalryHelper.GetChivalryLevelForResource(customResourceValue);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00068C54 File Offset: 0x00066E54
		public static ForestHarmonyLevel GetForestHarmonyLevel(this Hero hero)
		{
			float customResourceValue = hero.GetCustomResourceValue("ForestHarmony");
			return ForestHarmonyHelper.GetForestHarmonyLevelForResource(customResourceValue);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00068C78 File Offset: 0x00066E78
		public static bool HasChivalryLevel(this Hero hero, ChivalryLevel level)
		{
			return ChivalryHelper.HasChivalryLevel(hero, level);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00068C94 File Offset: 0x00066E94
		public static void SetSpellCastingLevel(this Hero hero, SpellCastingLevel level)
		{
			bool flag = hero.GetExtendedInfo() != null;
			if (flag)
			{
				hero.GetExtendedInfo().SpellCastingLevel = level;
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00068CBD File Offset: 0x00066EBD
		public static void AddKnownLore(this Hero hero, string loreID)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			if (extendedInfo != null)
			{
				extendedInfo.AddKnownLore(loreID);
			}
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00068CD3 File Offset: 0x00066ED3
		public static void AddKnownEnchantmentBlueprint(this Hero hero, string enchantmentID)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			if (extendedInfo != null)
			{
				extendedInfo.AddKnownEnchantmentBlueprint(enchantmentID);
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00068CEC File Offset: 0x00066EEC
		public static bool HasKnownEnchantmentBlueprint(this Hero hero, string enchantmentID)
		{
			return hero.GetExtendedInfo() != null && hero.GetExtendedInfo().HasKnownEnchantmentBlueprint(enchantmentID);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00068D18 File Offset: 0x00066F18
		public static bool HasKnownLore(this Hero hero, string loreID)
		{
			bool flag = hero.GetExtendedInfo() != null;
			return flag && hero.GetExtendedInfo().HasKnownLore(loreID);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00068D48 File Offset: 0x00066F48
		public static int GetKnownLoreCount(this Hero hero)
		{
			bool flag = hero.GetExtendedInfo() != null;
			int num;
			if (flag)
			{
				num = hero.GetExtendedInfo().GetKnownLoreCount();
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00068D78 File Offset: 0x00066F78
		public static bool IsSpellCaster(this Hero hero)
		{
			return hero.HasAttribute("SpellCaster");
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00068D98 File Offset: 0x00066F98
		public static bool IsAbilityUser(this Hero hero)
		{
			return hero.HasAttribute("AbilityUser");
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00068DB8 File Offset: 0x00066FB8
		public static bool IsNecromancer(this Hero hero)
		{
			return hero.HasAttribute("Necromancer") || hero.HasKnownLore("Necromancy");
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00068DE8 File Offset: 0x00066FE8
		public static bool IsSpellSinger(this Hero hero)
		{
			return hero.Culture.StringId == "battania" && hero.HasAttribute("SpellCaster");
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00068E20 File Offset: 0x00067020
		public static bool IsUndead(this Hero hero)
		{
			return hero.HasAttribute("Undead");
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00068E40 File Offset: 0x00067040
		public static bool IsTreeSpirit(this Hero hero)
		{
			return hero.HasAttribute("TreeSpirit");
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00068E60 File Offset: 0x00067060
		public static bool IsChaos(this Hero hero)
		{
			bool flag = hero.CharacterObject.IsCultist();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = hero.CharacterObject.IsBeastman();
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00068E9C File Offset: 0x0006709C
		public static bool IsOrc(this Hero hero)
		{
			return hero.CharacterObject.Race == FaceGen.GetRaceOrDefault("orc");
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00068EC8 File Offset: 0x000670C8
		public static bool IsGoblin(this Hero hero)
		{
			return hero.CharacterObject.Race == FaceGen.GetRaceOrDefault("goblin");
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00068EF4 File Offset: 0x000670F4
		public static bool IsDwarf(this Hero hero)
		{
			return hero.CharacterObject.Race == FaceGen.GetRaceOrDefault("dwarf");
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00068F20 File Offset: 0x00067120
		public static bool IsVampire(this Hero hero)
		{
			return hero.CharacterObject.Race == FaceGen.GetRaceOrDefault("vampire") || hero.CharacterObject.Race == FaceGen.GetRaceOrDefault("necrarch");
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00068F64 File Offset: 0x00067164
		public static bool IsPriest(this Hero hero)
		{
			HeroExtendedInfo heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag = heroExtendedInfo == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				List<string> allAttributes = heroExtendedInfo.AllAttributes;
				string[] array = new string[] { "Priest", "PriestLady", "PriestSigmar", "PriestUlric", "PriestShallya" };
				foreach (string text in array)
				{
					bool flag3 = allAttributes.Contains(text);
					if (flag3)
					{
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00069000 File Offset: 0x00067200
		public static ReligionObject GetReligionFromAttribute(this Hero hero)
		{
			HeroExtendedInfo heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag = heroExtendedInfo == null;
			ReligionObject religionObject;
			if (flag)
			{
				religionObject = null;
			}
			else
			{
				List<string> allAttributes = heroExtendedInfo.AllAttributes;
				foreach (string text in allAttributes.WhereQ((string x) => !x.Equals("Priest") && x.StartsWith("Priest")))
				{
					string godName = text.ToString().Remove(0, 6);
					godName = godName.ToLower();
					ReligionObject religionObject2 = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId.Contains(godName));
					bool flag2 = religionObject2 != null;
					if (flag2)
					{
						return religionObject2;
					}
				}
				religionObject = null;
			}
			return religionObject;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000690F4 File Offset: 0x000672F4
		public static bool IsAICompanion(this Hero hero)
		{
			return hero.HasAttribute("AICompanion") && hero.Occupation == Occupation.Special;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00069120 File Offset: 0x00067320
		public static bool IsBountyMaster(this Hero hero)
		{
			BountyMasterCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<BountyMasterCampaignBehavior>();
			bool flag = campaignBehavior != null;
			return flag && campaignBehavior.IsBountyMaster(hero);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00069154 File Offset: 0x00067354
		public static bool IsSpellTrainer(this Hero hero)
		{
			SpellTrainerInTownBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<SpellTrainerInTownBehavior>();
			bool flag = campaignBehavior != null;
			return flag && campaignBehavior.IsSpellTrainer(hero);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00069188 File Offset: 0x00067388
		public static bool IsEnchanter(this Hero hero)
		{
			EnchanterTownBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<EnchanterTownBehavior>();
			bool flag = campaignBehavior != null;
			return flag && campaignBehavior.IsEnchanter(hero);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000691BC File Offset: 0x000673BC
		public static bool IsImperialMagister(this Hero hero)
		{
			return hero.Culture.StringId == "empire" && hero.IsSpellCaster();
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000691F0 File Offset: 0x000673F0
		public static bool IsBretonnianKnight(this Hero hero)
		{
			return hero.Culture.StringId == "vlandia" && hero.HasAttribute("BrettonianKnight");
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00069228 File Offset: 0x00067428
		public static bool IsMasterEngineer(this Hero hero)
		{
			bool flag = hero != null && hero.Template != null;
			return flag && hero.Occupation == Occupation.Special && hero.Template.StringId.Contains("nulnengineernpc");
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00069274 File Offset: 0x00067474
		public static bool HasCareerChoice(this Hero hero, string choiceID)
		{
			bool flag = false;
			HeroExtendedInfo heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag2 = heroExtendedInfo != null && hero.HasAnyCareer();
			bool flag3;
			if (flag2)
			{
				flag3 = heroExtendedInfo.CareerChoices.Contains(choiceID);
			}
			else
			{
				flag3 = flag;
			}
			return flag3;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x000692B8 File Offset: 0x000674B8
		public static bool HasCareerChoice(this Hero hero, CareerChoiceObject choice)
		{
			bool flag = false;
			HeroExtendedInfo heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag2 = heroExtendedInfo != null;
			bool flag3;
			if (flag2)
			{
				flag3 = heroExtendedInfo.CareerChoices.Contains(choice.StringId);
			}
			else
			{
				flag3 = flag;
			}
			return flag3;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000692F8 File Offset: 0x000674F8
		public static bool TryAddCareerChoice(this Hero hero, CareerChoiceObject choice)
		{
			bool flag = hero != null;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo != null && !extendedInfo.CareerChoices.Contains(choice.StringId);
				if (flag2)
				{
					int num = Math.Min(hero.Level + 1, TORConfig.MaximumNumberOfCareerPerkPoints + 1);
					bool flag3 = extendedInfo.CareerChoices.Count < num;
					if (flag3)
					{
						extendedInfo.CareerChoices.Add(choice.StringId);
						bool flag4 = hero == Hero.MainHero;
						if (flag4)
						{
							CareerHelper.RefreshCareerChoicesCache();
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00069398 File Offset: 0x00067598
		public static List<string> GetAllCareerChoices(this Hero hero)
		{
			bool flag = !hero.HasAnyCareer();
			List<string> list;
			if (flag)
			{
				list = new List<string>();
			}
			else
			{
				list = hero.GetExtendedInfo().CareerChoices;
			}
			return list;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000693CC File Offset: 0x000675CC
		public static bool TryRemoveCareerChoice(this Hero hero, CareerChoiceObject choice)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = hero != null && extendedInfo != null;
			if (flag)
			{
				bool flag2 = extendedInfo.CareerChoices.Contains(choice.StringId);
				if (flag2)
				{
					extendedInfo.CareerChoices.Remove(choice.StringId);
					bool flag3 = hero == Hero.MainHero;
					if (flag3)
					{
						CareerHelper.RefreshCareerChoicesCache();
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0006943C File Offset: 0x0006763C
		public static bool HasCareer(this Hero hero, CareerObject career)
		{
			bool flag = false;
			HeroExtendedInfo heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag2 = heroExtendedInfo != null;
			bool flag3;
			if (flag2)
			{
				flag3 = heroExtendedInfo.CareerID == career.StringId;
			}
			else
			{
				flag3 = flag;
			}
			return flag3;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0006947B File Offset: 0x0006767B
		public static bool HasAnyCareer(this Hero hero)
		{
			return Game.Current.GameType is Campaign && hero.GetCareer() != null;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0006949C File Offset: 0x0006769C
		public static CareerObject GetCareer(this Hero hero)
		{
			CareerObject careerObject = null;
			HeroExtendedInfo heroInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			bool flag = heroInfo != null && !string.IsNullOrEmpty(heroInfo.CareerID);
			if (flag)
			{
				careerObject = TORCareers.All.FirstOrDefault((CareerObject x) => x.StringId == heroInfo.CareerID);
			}
			return careerObject;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00069504 File Offset: 0x00067704
		public static void AddCareer(this Hero hero, CareerObject career)
		{
			bool flag = hero != null;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo != null;
				if (flag2)
				{
					bool flag3 = hero.HasAnyCareer();
					if (flag3)
					{
						extendedInfo.CareerChoices.Clear();
					}
					extendedInfo.CareerID = career.StringId;
					extendedInfo.CareerChoices.Add(career.RootNode.StringId);
					TORCareerChoicesBase careerChoices = TORCareerChoices.Instance.GetCareerChoices(hero.GetCareer());
					hero.RemoveAttribute("CareerTier" + 1.ToString());
					hero.RemoveAttribute("CareerTier" + 2.ToString());
					hero.RemoveAttribute("CareerTier" + 3.ToString());
					careerChoices.InitialCareerSetup();
				}
			}
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x000695DC File Offset: 0x000677DC
		public static bool HasUnlockedCareerChoiceTier(this Hero hero, int tier)
		{
			string text = "CareerTier";
			return hero.HasAnyCareer() && hero.HasAttribute(text + tier.ToString());
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0006961C File Offset: 0x0006781C
		public static List<ItemObject> GetHeroEquipment(this Hero hero, EquipmentIndex BeginningFrom = EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex EndingAt = EquipmentIndex.ArmorItemEndSlot, bool civilian = true)
		{
			List<ItemObject> list = new List<ItemObject>();
			for (int i = (int)BeginningFrom; i <= (int)EndingAt; i++)
			{
				Equipment battleEquipment = hero.BattleEquipment;
				bool flag = battleEquipment != null;
				if (flag)
				{
					list.Add(hero.BattleEquipment[i].Item);
				}
				bool flag2 = civilian && hero.CivilianEquipment != null;
				if (flag2)
				{
					list.Add(hero.CivilianEquipment[i].Item);
				}
			}
			return list;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000696B6 File Offset: 0x000678B6
		public static bool HasAnyReligion(this Hero hero)
		{
			return hero.GetDominantReligion() != null;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000696C1 File Offset: 0x000678C1
		public static ReligionObject GetDominantReligion(this Hero hero)
		{
			ReligionObject religionObject;
			if (hero == null)
			{
				religionObject = null;
			}
			else
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				religionObject = ((extendedInfo != null) ? extendedInfo.DominantReligion : null);
			}
			return religionObject;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000696DC File Offset: 0x000678DC
		public static DevotionLevel GetDevotionLevelForReligion(this Hero hero, ReligionObject religion)
		{
			bool flag = religion == null;
			DevotionLevel devotionLevel;
			if (flag)
			{
				devotionLevel = DevotionLevel.None;
			}
			else
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				int num = 0;
				bool? flag2;
				if (extendedInfo == null)
				{
					flag2 = null;
				}
				else
				{
					Dictionary<string, int> religionDevotionLevels = extendedInfo.ReligionDevotionLevels;
					flag2 = ((religionDevotionLevels != null) ? new bool?(religionDevotionLevels.TryGetValue(religion.StringId, out num)) : null);
				}
				bool? flag3 = flag2;
				bool value = flag3.Value;
				if (value)
				{
					bool flag4 = num <= 0;
					if (flag4)
					{
						devotionLevel = DevotionLevel.None;
					}
					else
					{
						bool flag5 = num < 50;
						if (flag5)
						{
							devotionLevel = DevotionLevel.Follower;
						}
						else
						{
							bool flag6 = num < 75;
							if (flag6)
							{
								devotionLevel = DevotionLevel.Devoted;
							}
							else
							{
								devotionLevel = DevotionLevel.Fanatic;
							}
						}
					}
				}
				else
				{
					devotionLevel = DevotionLevel.None;
				}
			}
			return devotionLevel;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00069784 File Offset: 0x00067984
		public static void AddReligiousInfluence(this Hero hero, ReligionObject religion, int amount, bool shouldNotify = true)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null;
			if (flag)
			{
				Dictionary<string, int> dictionary = extendedInfo.ReligionDevotionLevels.ToDictionary((KeyValuePair<string, int> x) => x.Key, (KeyValuePair<string, int> x) => x.Value);
				Dictionary<string, DevotionLevel> dictionary2 = new Dictionary<string, DevotionLevel>();
				foreach (ReligionObject religionObject in ReligionObject.All)
				{
					bool flag2 = dictionary.ContainsKey(religionObject.StringId);
					if (flag2)
					{
						bool flag3 = dictionary[religionObject.StringId] <= 0;
						if (flag3)
						{
							dictionary2.Add(religionObject.StringId, DevotionLevel.None);
						}
						else
						{
							bool flag4 = dictionary[religionObject.StringId] < 50;
							if (flag4)
							{
								dictionary2.Add(religionObject.StringId, DevotionLevel.Follower);
							}
							else
							{
								bool flag5 = dictionary[religionObject.StringId] < 75;
								if (flag5)
								{
									dictionary2.Add(religionObject.StringId, DevotionLevel.Devoted);
								}
								else
								{
									dictionary2.Add(religionObject.StringId, DevotionLevel.Fanatic);
								}
							}
						}
					}
					else
					{
						dictionary2.Add(religionObject.StringId, DevotionLevel.None);
					}
				}
				int num = extendedInfo.ReligionDevotionLevels.Sum((KeyValuePair<string, int> x) => x.Value);
				bool flag6 = num + amount <= 100;
				if (flag6)
				{
					bool flag7 = extendedInfo.ReligionDevotionLevels.ContainsKey(religion.StringId);
					if (flag7)
					{
						Dictionary<string, int> religionDevotionLevels = extendedInfo.ReligionDevotionLevels;
						string stringId = religion.StringId;
						religionDevotionLevels[stringId] += amount;
					}
					else
					{
						extendedInfo.ReligionDevotionLevels.Add(religion.StringId, amount);
					}
				}
				else
				{
					int num2 = amount - (100 - num);
					int num3 = extendedInfo.ReligionDevotionLevels.Where((KeyValuePair<string, int> x) => x.Key != religion.StringId).Sum((KeyValuePair<string, int> x) => x.Value);
					int num4 = Math.Min(num2, num3);
					bool flag8 = num4 > 0 && num3 > 0;
					if (flag8)
					{
						foreach (KeyValuePair<string, int> keyValuePair in extendedInfo.ReligionDevotionLevels.ToDictionary((KeyValuePair<string, int> x) => x.Key, (KeyValuePair<string, int> x) => x.Value))
						{
							bool flag9 = keyValuePair.Key != religion.StringId;
							if (flag9)
							{
								float num5 = (float)keyValuePair.Value / (float)num3;
								int num6 = (int)Math.Ceiling((double)((float)num4 * num5));
								extendedInfo.ReligionDevotionLevels[keyValuePair.Key] = Math.Max(0, keyValuePair.Value - num6);
							}
						}
					}
					bool flag10 = extendedInfo.ReligionDevotionLevels.ContainsKey(religion.StringId);
					if (flag10)
					{
						extendedInfo.ReligionDevotionLevels[religion.StringId] = Math.Min(100, extendedInfo.ReligionDevotionLevels[religion.StringId] + amount);
					}
					else
					{
						extendedInfo.ReligionDevotionLevels.Add(religion.StringId, Math.Min(amount, 100));
					}
					List<string> list = (from x in extendedInfo.ReligionDevotionLevels
						where x.Value <= 0
						select x.Key).ToList<string>();
					foreach (string text in list)
					{
						extendedInfo.ReligionDevotionLevels.Remove(text);
					}
				}
				Dictionary<string, DevotionLevel> dictionary3 = new Dictionary<string, DevotionLevel>();
				foreach (ReligionObject religionObject2 in ReligionObject.All)
				{
					bool flag11 = extendedInfo.ReligionDevotionLevels.ContainsKey(religionObject2.StringId);
					if (flag11)
					{
						bool flag12 = extendedInfo.ReligionDevotionLevels[religionObject2.StringId] <= 0;
						if (flag12)
						{
							dictionary3.Add(religionObject2.StringId, DevotionLevel.None);
						}
						else
						{
							bool flag13 = extendedInfo.ReligionDevotionLevels[religionObject2.StringId] < 50;
							if (flag13)
							{
								dictionary3.Add(religionObject2.StringId, DevotionLevel.Follower);
							}
							else
							{
								bool flag14 = extendedInfo.ReligionDevotionLevels[religionObject2.StringId] < 75;
								if (flag14)
								{
									dictionary3.Add(religionObject2.StringId, DevotionLevel.Devoted);
								}
								else
								{
									dictionary3.Add(religionObject2.StringId, DevotionLevel.Fanatic);
								}
							}
						}
					}
					else
					{
						dictionary3.Add(religionObject2.StringId, DevotionLevel.None);
					}
				}
				using (Dictionary<string, DevotionLevel>.Enumerator enumerator5 = dictionary2.GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						KeyValuePair<string, DevotionLevel> entry = enumerator5.Current;
						bool flag15 = dictionary3.ContainsKey(entry.Key);
						if (flag15)
						{
							bool flag16 = dictionary3[entry.Key] != dictionary2[entry.Key] && shouldNotify;
							if (flag16)
							{
								TORCampaignEvents.Instance.OnDevotionLevelChanged(hero, ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == entry.Key), dictionary2[entry.Key], dictionary3[entry.Key]);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00069E10 File Offset: 0x00068010
		public static string GetInfoKey(this Hero hero)
		{
			return hero.StringId;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00069E28 File Offset: 0x00068028
		public static int GetLastPrayerTime(this Hero hero)
		{
			TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
			return (campaignBehavior != null) ? campaignBehavior.LastPrayerTime(hero) : 0;
		}
	}
}
