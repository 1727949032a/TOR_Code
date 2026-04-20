using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000C5 RID: 197
	public class DefenseStackBuffScript : WeaponBuffStackScript
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x0002DDF3 File Offset: 0x0002BFF3
		public DefenseStackBuffScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002DDFD File Offset: 0x0002BFFD
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			base.OnHit(attackedAgent, attackingAgent, blow, missionWeapon, attackCollision);
		}
	}
}
