using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.LinQuick;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000314 RID: 788
	public class LethalShotScript : CareerAbilityScript
	{
		// Token: 0x06001A2B RID: 6699 RVA: 0x000DA288 File Offset: 0x000D8488
		protected override void OnInit()
		{
			float duration = base.Ability.Template.Duration;
			int num = 3;
			List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
			bool flag = allCareerChoices.Any((string x) => x.Contains("ProtectorOfTheWoodsKeystone"));
			if (flag)
			{
				num++;
				num++;
			}
			bool flag2 = allCareerChoices.Any((string x) => x.Contains("PathfinderKeystone"));
			if (flag2)
			{
				num++;
			}
			bool flag3 = allCareerChoices.Any((string x) => x.Contains("ForestStalkerKeystone"));
			if (flag3)
			{
				num++;
			}
			bool flag4 = allCareerChoices.Any((string x) => x.Contains("HailOfArrowsKeystone"));
			if (flag4)
			{
				num++;
			}
			bool flag5 = allCareerChoices.Any((string x) => x.Contains("HawkeyedKeystone"));
			if (flag5)
			{
				num++;
			}
			bool flag6 = allCareerChoices.Any((string x) => x.Contains("StarfireEssenceKeystone"));
			if (flag6)
			{
				num++;
			}
			bool flag7 = allCareerChoices.Any((string x) => x.Contains("EyeOfTheHunterKeystone"));
			if (flag7)
			{
				num -= 2;
			}
			List<ItemTrait> list = new List<ItemTrait>();
			ItemTrait itemTrait = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot");
			bool flag8 = itemTrait != null && itemTrait != ItemTrait.Invalid;
			if (flag8)
			{
				list.Add(itemTrait);
			}
			bool flag9 = Hero.MainHero.HasCareerChoice("PathfinderKeystone");
			if (flag9)
			{
				ItemTrait itemTrait2 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_hagbane");
				bool flag10 = itemTrait2 != null && itemTrait2 != ItemTrait.Invalid;
				if (flag10)
				{
					list.Add(itemTrait2);
				}
			}
			bool flag11 = Hero.MainHero.HasCareerChoice("ForestStalkerKeystone");
			if (flag11)
			{
				ItemTrait itemTrait3 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_loec");
				bool flag12 = itemTrait3 != null && itemTrait3 != ItemTrait.Invalid;
				if (flag12)
				{
					list.Add(itemTrait3);
				}
			}
			bool flag13 = Hero.MainHero.HasCareerChoice("HailOfArrowsKeystone");
			if (flag13)
			{
				ItemTrait itemTrait4 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_scatter");
				bool flag14 = itemTrait4 != null && itemTrait4 != ItemTrait.Invalid;
				if (flag14)
				{
					list.Add(itemTrait4);
				}
				ItemTrait itemTrait5 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_reload");
				bool flag15 = itemTrait5 != null && itemTrait5 != ItemTrait.Invalid;
				if (flag15)
				{
					list.Add(itemTrait5);
				}
			}
			bool flag16 = Hero.MainHero.HasCareerChoice("HawkeyedKeystone");
			if (flag16)
			{
				ItemTrait itemTrait6 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_pierce");
				bool flag17 = itemTrait6 != null && itemTrait6 != ItemTrait.Invalid;
				if (flag17)
				{
					list.Add(itemTrait6);
				}
				ItemTrait itemTrait7 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_swiftshiver");
				bool flag18 = itemTrait7 != null && itemTrait7 != ItemTrait.Invalid;
				if (flag18)
				{
					list.Add(itemTrait7);
				}
				ItemTrait itemTrait8 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_speed");
				bool flag19 = itemTrait8 != null && itemTrait8 != ItemTrait.Invalid;
				if (flag19)
				{
					list.Add(itemTrait8);
				}
			}
			bool flag20 = Hero.MainHero.HasCareerChoice("StarfireEssenceKeystone");
			if (flag20)
			{
				ItemTrait itemTrait9 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_starfire");
				bool flag21 = itemTrait9 != null && itemTrait9 != ItemTrait.Invalid;
				if (flag21)
				{
					list.Add(itemTrait9);
				}
				ItemTrait itemTrait10 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_starfire_shield");
				bool flag22 = itemTrait10 != null && itemTrait10 != ItemTrait.Invalid;
				if (flag22)
				{
					list.Add(itemTrait10);
				}
			}
			bool flag23 = Hero.MainHero.HasCareerChoice("EyeOfTheHunterKeystone");
			if (flag23)
			{
				ItemTrait itemTrait11 = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "ca_lethal_shot_moonfire");
				bool flag24 = itemTrait11 != null && itemTrait11 != ItemTrait.Invalid;
				if (flag24)
				{
					list.Add(itemTrait11);
				}
			}
			for (int i = 0; i < num; i++)
			{
				base.CasterAgent.ApplyStatusEffect("lethal_shot", base.CasterAgent, duration, false, false, true, -1);
			}
			ItemTraitAgentComponent component = base.CasterAgent.GetComponent<ItemTraitAgentComponent>();
			bool flag25 = component != null;
			if (flag25)
			{
				foreach (ItemTrait itemTrait12 in list)
				{
					component.AddTraitToWieldedWeapon(itemTrait12, duration);
				}
			}
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x000DA8E8 File Offset: 0x000D8AE8
		protected override void OnBeforeRemoved(int removeReason)
		{
			base.OnBeforeRemoved(removeReason);
		}
	}
}
