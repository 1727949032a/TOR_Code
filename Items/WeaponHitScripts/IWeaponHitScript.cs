using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000CF RID: 207
	public interface IWeaponHitScript
	{
		// Token: 0x060005B0 RID: 1456
		void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData);
	}
}
