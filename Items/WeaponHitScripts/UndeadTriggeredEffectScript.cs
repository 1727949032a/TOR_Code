using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D5 RID: 213
	public class UndeadTriggeredEffectScript : WeaponTriggerEffectScript
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x0002E592 File Offset: 0x0002C792
		public UndeadTriggeredEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002E59C File Offset: 0x0002C79C
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					bool flag3 = attackedAgent.IsUndead() || attackedAgent.IsVampire();
					if (flag3)
					{
						base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollision);
					}
				}
			}
		}
	}
}
