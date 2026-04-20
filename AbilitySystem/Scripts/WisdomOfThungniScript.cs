using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000322 RID: 802
	public class WisdomOfThungniScript : CareerAbilityScript
	{
		// Token: 0x06001A6D RID: 6765 RVA: 0x000DC14C File Offset: 0x000DA34C
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
			bool flag = Agent.Main == null;
			if (!flag)
			{
				Agent main = Agent.Main;
				AbilityComponent component = main.GetComponent<AbilityComponent>();
				float scaleVariable = base.Ability.Template.ScaleVariable1;
				bool flag2 = false;
				int num = (int)(5f + scaleVariable);
				ItemTrait itemTrait = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "magical_weapon_10");
				bool flag3 = itemTrait == null;
				if (!flag3)
				{
					ItemTraitAgentComponent component2 = main.GetComponent<ItemTraitAgentComponent>();
					bool flag4 = component2 != null;
					if (flag4)
					{
						component2.AddTraitToWieldedWeapon(itemTrait, ability.Template.Duration);
					}
					foreach (Ability ability2 in component.KnownAbilitySystem)
					{
						bool flag5 = !ability2.IsOnCooldown();
						if (!flag5)
						{
							bool flag6 = !ability2.Template.IsSpell;
							if (!flag6)
							{
								int coolDownLeft = ability2.GetCoolDownLeft();
								bool flag7 = flag2;
								if (flag7)
								{
									num /= 2;
								}
								ability2.SetCoolDown(coolDownLeft - num);
								bool flag8 = Hero.MainHero.HasAttribute("StoneAndSteelPassive4");
								if (flag8)
								{
									bool flag9 = !ability2.IsOnCooldown();
									if (flag9)
									{
										CareerChoiceObject choice = TORCareerChoices.GetChoice("StoneAndSteelPassive4");
										Agent.Main.ApplyStatusEffect("thungni_stone_and_steel_buff", Agent.Main, choice.GetPassiveValue(), true, false, false, -1);
									}
								}
								bool flag10 = !flag2 && Hero.MainHero.HasCareerChoice("ForgefireBurningKeystone");
								if (flag10)
								{
									flag2 = true;
								}
								else
								{
									bool flag11 = coolDownLeft < num;
									if (!flag11)
									{
										break;
									}
									num -= coolDownLeft;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04000E38 RID: 3640
		private const int BASEVALUE = 5;
	}
}
