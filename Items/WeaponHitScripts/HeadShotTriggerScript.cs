using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DD RID: 221
	public class HeadShotTriggerScript : BaseWeaponHitScript
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x0002EA89 File Offset: 0x0002CC89
		public HeadShotTriggerScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0002EA94 File Offset: 0x0002CC94
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = collisionData.VictimHitBodyPart == BoneBodyPartType.Head;
			if (flag)
			{
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
			}
		}
	}
}
