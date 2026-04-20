using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.AbilitySystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x02000081 RID: 129
	public class TOREnchantmentCraftingModel : GameModel
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x0001CF90 File Offset: 0x0001B190
		public int MaximumAmountOfEnchantments(List<Hero> heroes)
		{
			int num = 1;
			foreach (Hero hero in heroes)
			{
				bool perkValue = hero.GetPerkValue(TORPerks.Spellcraft.TrueTransmutation);
				if (perkValue)
				{
					CultureObject culture = hero.Culture;
					num = ((((culture != null) ? culture.StringId : null) == "sturgia") ? Math.Max(num, 3) : Math.Max(num, 2));
				}
				bool perkValue2 = hero.GetPerkValue(TORPerks.Faith.Miracle);
				if (perkValue2)
				{
					CultureObject culture2 = hero.Culture;
					num = ((((culture2 != null) ? culture2.StringId : null) == "sturgia") ? Math.Max(num, 3) : Math.Max(num, 2));
				}
				bool flag;
				if (hero == Hero.MainHero)
				{
					CultureObject culture3 = Hero.MainHero.Culture;
					flag = ((culture3 != null) ? culture3.StringId : null) == "sturgia";
				}
				else
				{
					flag = false;
				}
				bool flag2 = flag;
				if (flag2)
				{
					return Math.Max(num, 2);
				}
			}
			return num;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		public int GetEffectiveIngredientAmount(List<Hero> heroes, ItemTrait itemTrait, TorTradeGoodType ingerdient)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)itemTrait.IngredientAmount, false, null);
			foreach (Hero hero in heroes)
			{
				bool flag = hero.HasKnownEnchantmentBlueprint(itemTrait.ItemTraitStringId);
				if (flag)
				{
					CareerHelper.ApplyBasicCareerPassives(hero, ref explainedNumber, PassiveEffectType.EnchantmentCostReduction, true, null);
					bool flag2 = hero.HasCareerChoice("ForbiddenScrollsOfSapheryPassive3");
					if (flag2)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("ForbiddenScrollsOfSapheryPassive3");
						bool flag3 = choice != null;
						if (flag3)
						{
							IEnumerable<string> allAbilities = hero.GetExtendedInfo().AllAbilities;
							Func<string, AbilityTemplate> func;
							if ((func = TOREnchantmentCraftingModel.<>O.<0>__GetTemplate) == null)
							{
								func = (TOREnchantmentCraftingModel.<>O.<0>__GetTemplate = new Func<string, AbilityTemplate>(AbilityFactory.GetTemplate));
							}
							int num = allAbilities.Select(func).Count((AbilityTemplate ability) => ability != null && ability.IsSpell);
							float num2 = (float)num * choice.GetPassiveValue();
							explainedNumber.AddFactor(num2 / 100f, null);
						}
					}
				}
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x0200037C RID: 892
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000F89 RID: 3977
			public static Func<string, AbilityTemplate> <0>__GetTemplate;
		}
	}
}
