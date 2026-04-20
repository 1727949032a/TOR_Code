using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DE RID: 222
	public class TriggerOnKillScript : WeaponTriggerEffectScript
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x0002EAC0 File Offset: 0x0002CCC0
		public TriggerOnKillScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002EACC File Offset: 0x0002CCCC
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = attackedAgent.Health <= 0f;
			if (flag)
			{
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
			}
		}
	}
}
