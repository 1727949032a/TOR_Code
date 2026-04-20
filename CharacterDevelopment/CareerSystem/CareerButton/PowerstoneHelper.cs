using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000160 RID: 352
	public static class PowerstoneHelper
	{
		// Token: 0x06000955 RID: 2389 RVA: 0x000601E4 File Offset: 0x0005E3E4
		public static List<LoreObject> GetPartyLores(List<Hero> heroes)
		{
			List<LoreObject> result = new List<LoreObject>();
			using (List<Hero>.Enumerator enumerator = heroes.GetEnumerator())
			{
				Func<LoreObject, bool> <>9__1;
				while (enumerator.MoveNext())
				{
					Hero hero = enumerator.Current;
					bool flag = hero == Hero.MainHero;
					if (!flag)
					{
						bool flag2 = hero.Culture.StringId != "empire";
						if (!flag2)
						{
							bool flag3 = !hero.IsSpellCaster();
							if (!flag3)
							{
								List<LoreObject> all = LoreObject.GetAll();
								IEnumerable<LoreObject> enumerable = all;
								Func<LoreObject, bool> func;
								Func<LoreObject, bool> <>9__0;
								if ((func = <>9__0) == null)
								{
									func = (<>9__0 = (LoreObject lore) => hero.HasKnownLore(lore.ID));
								}
								IEnumerable<LoreObject> enumerable2 = enumerable.Where(func);
								Func<LoreObject, bool> func2;
								if ((func2 = <>9__1) == null)
								{
									func2 = (<>9__1 = (LoreObject lore) => !result.Contains(lore));
								}
								foreach (LoreObject loreObject in enumerable2.Where(func2))
								{
									result.Add(loreObject);
								}
							}
						}
					}
				}
			}
			return result;
		}
	}
}
