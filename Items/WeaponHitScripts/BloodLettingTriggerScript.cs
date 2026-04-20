using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DF RID: 223
	public class BloodLettingTriggerScript : WeaponTriggerEffectScript
	{
		// Token: 0x060005D0 RID: 1488 RVA: 0x0002EAFE File Offset: 0x0002CCFE
		public BloodLettingTriggerScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002EB08 File Offset: 0x0002CD08
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
			int num;
			bool flag = int.TryParse(this._arguments[5], out num);
			if (flag)
			{
				attackingAgent.ApplyDamage(num, attackedAgent.Position, null, true, false, true);
			}
		}
	}
}
