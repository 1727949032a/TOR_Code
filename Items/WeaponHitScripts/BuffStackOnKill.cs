using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D7 RID: 215
	public class BuffStackOnKill : WeaponBuffStackScript
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x0002E67D File Offset: 0x0002C87D
		public BuffStackOnKill(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0002E688 File Offset: 0x0002C888
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackedAgent.Health <= 0f;
			if (flag)
			{
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollision);
			}
		}
	}
}
