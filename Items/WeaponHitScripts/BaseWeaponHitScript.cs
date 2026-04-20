using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D0 RID: 208
	public class BaseWeaponHitScript : IWeaponHitScript
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x0002E1D1 File Offset: 0x0002C3D1
		protected BaseWeaponHitScript(string[] arguments)
		{
			this._arguments = arguments;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0002E1E2 File Offset: 0x0002C3E2
		protected BaseWeaponHitScript()
		{
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0002E1EC File Offset: 0x0002C3EC
		public virtual void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
		}

		// Token: 0x0400028B RID: 651
		protected string[] _arguments;
	}
}
