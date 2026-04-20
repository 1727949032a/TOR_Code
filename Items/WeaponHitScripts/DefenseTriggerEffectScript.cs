using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000C6 RID: 198
	public class DefenseTriggerEffectScript : WeaponTriggerEffectScript
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x0002DE0E File Offset: 0x0002C00E
		public DefenseTriggerEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0002DE18 File Offset: 0x0002C018
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackedAgent == null;
			if (!flag)
			{
				this._triggererAgent = attackedAgent;
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollision);
			}
		}
	}
}
