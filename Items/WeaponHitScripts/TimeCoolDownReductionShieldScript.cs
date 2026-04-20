using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000CB RID: 203
	public class TimeCoolDownReductionShieldScript : BaseWeaponHitScript
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x0002E000 File Offset: 0x0002C200
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollisionData)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					Hero hero = attackedAgent.GetHero();
					bool flag3 = hero == null;
					if (!flag3)
					{
						bool flag4 = hero.HasAnyCareer();
						if (flag4)
						{
							AbilityComponent component = attackedAgent.GetComponent<AbilityComponent>();
							bool flag5 = component.CareerAbility.IsOnCooldown();
							if (flag5)
							{
								int num = component.CareerAbility.GetCoolDownLeft();
								num--;
								attackedAgent.GetComponent<AbilityComponent>().CareerAbility.SetCoolDown(num);
							}
						}
					}
				}
			}
		}
	}
}
