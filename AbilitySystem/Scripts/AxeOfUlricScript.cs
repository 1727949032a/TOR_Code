using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000307 RID: 775
	public class AxeOfUlricScript : CareerAbilityScript
	{
		// Token: 0x06001A0B RID: 6667 RVA: 0x000D9720 File Offset: 0x000D7920
		protected override void OnInit()
		{
			base.OnInit();
			bool flag = this.init;
			if (!flag)
			{
				bool flag2 = !Hero.MainHero.HasCareerChoice("FlameOfUlricKeystone");
				if (!flag2)
				{
					AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
					bool flag3 = component == null;
					if (!flag3)
					{
						List<Ability> list = component.KnownAbilitySystem.Where((Ability x) => x.StringID != "AxeOfUlric" && x.GetCoolDownLeft() > 0).ToList<Ability>();
						Ability ability = list.TakeRandom(1).FirstOrDefault<Ability>();
						bool flag4 = ability == null;
						if (!flag4)
						{
							ability.SetCoolDown(0);
							this.init = true;
						}
					}
				}
			}
		}

		// Token: 0x04000E12 RID: 3602
		private bool init;
	}
}
