using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000CE RID: 206
	public class ShieldBreakScript : DefenseTriggerEffectScript
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0002E19D File Offset: 0x0002C39D
		public ShieldBreakScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002E1A8 File Offset: 0x0002C3A8
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool isShieldBroken = collisionData.IsShieldBroken;
			if (isShieldBroken)
			{
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
			}
		}
	}
}
