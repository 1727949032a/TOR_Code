using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.LinQuick;
using TaleWorlds.TwoDimension;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000313 RID: 787
	public class KnightlyStrike : CareerAbilityScript
	{
		// Token: 0x06001A29 RID: 6697 RVA: 0x000D9EC8 File Offset: 0x000D80C8
		protected override void OnInit()
		{
			float duration = base.Ability.Template.Duration;
			float num = (float)Hero.MainHero.GetAllCareerChoices().WhereQ((string x) => x.Contains("Keystone")).Count<string>();
			num += base.Ability.Template.ScaleVariable1;
			int num2 = (int)Mathf.Clamp(num, 1f, 15f);
			List<ItemTrait> list = new List<ItemTrait>();
			bool flag = Hero.MainHero.HasCareerChoice("PathOfConquestKeystone");
			if (flag)
			{
				ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knightlystrike_cleave");
				bool flag2 = itemTrait != null && itemTrait != ItemTrait.Invalid;
				if (flag2)
				{
					list.Add(itemTrait);
				}
			}
			bool flag3 = Hero.MainHero.HasCareerChoice("SecularOrdersKeystone");
			if (flag3)
			{
				num += 1f;
			}
			bool flag4 = Hero.MainHero.HasCareerChoice("SquiresKeystone");
			if (flag4)
			{
				ItemTrait itemTrait2 = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knightlystrike_extra_damage");
				bool flag5 = itemTrait2 != null && itemTrait2 != ItemTrait.Invalid;
				if (flag5)
				{
					list.Add(itemTrait2);
				}
			}
			bool flag6 = Hero.MainHero.HasCareerChoice("TemplarOrdersKeystone");
			if (flag6)
			{
				num += 1f;
			}
			bool flag7 = Hero.MainHero.HasCareerChoice("PathOfVigilanceKeystone");
			if (flag7)
			{
				ItemTrait itemTrait3 = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knightlystrike_swing_speed");
				bool flag8 = itemTrait3 != null && itemTrait3 != ItemTrait.Invalid;
				if (flag8)
				{
					list.Add(itemTrait3);
				}
			}
			bool flag9 = Hero.MainHero.HasCareerChoice("WrathAgainstChaosKeystone");
			if (flag9)
			{
				ItemTrait itemTrait4 = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knightlystrike_extra_armorpen");
				bool flag10 = itemTrait4 != null && itemTrait4 != ItemTrait.Invalid;
				if (flag10)
				{
					list.Add(itemTrait4);
				}
			}
			bool flag11 = Hero.MainHero.HasCareerChoice("PathOfGloryKeystone");
			if (flag11)
			{
				ItemTrait traitForReligion = CareerHelper.GetTraitForReligion(Hero.MainHero, Hero.MainHero.GetDominantReligion());
				bool flag12 = traitForReligion != null && traitForReligion != ItemTrait.Invalid;
				if (flag12)
				{
					list.Add(traitForReligion);
				}
			}
			ItemTrait itemTrait5 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_knightlystrike");
			bool flag13 = itemTrait5 != null;
			if (flag13)
			{
				list.Add(itemTrait5);
			}
			base.CasterAgent.ApplyStatusEffect("knightly_strike", base.CasterAgent, duration, false, false, true, -1);
			for (int i = 0; i < num2; i++)
			{
				base.CasterAgent.ApplyStatusEffect("knightly_strike", base.CasterAgent, duration, false, false, true, -1);
			}
			ItemTraitAgentComponent component = base.CasterAgent.GetComponent<ItemTraitAgentComponent>();
			bool flag14 = component != null;
			if (flag14)
			{
				foreach (ItemTrait itemTrait6 in list)
				{
					component.AddTraitToWieldedWeapon(itemTrait6, duration);
				}
			}
		}
	}
}
