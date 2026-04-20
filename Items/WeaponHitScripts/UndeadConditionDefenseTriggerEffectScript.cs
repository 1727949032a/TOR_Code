using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000C7 RID: 199
	public class UndeadConditionDefenseTriggerEffectScript : DefenseTriggerEffectScript
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x0002DE45 File Offset: 0x0002C045
		public UndeadConditionDefenseTriggerEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0002DE50 File Offset: 0x0002C050
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					bool flag3 = attackingAgent.IsUndead() || attackingAgent.IsVampire();
					if (flag3)
					{
						base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollision);
					}
				}
			}
		}
	}
}
