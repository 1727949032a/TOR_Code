using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000E0 RID: 224
	public class BloodLeechingScript : BaseWeaponHitScript
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x0002EB4B File Offset: 0x0002CD4B
		public BloodLeechingScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0002EB58 File Offset: 0x0002CD58
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			int num;
			bool flag = !int.TryParse(this._arguments[0], out num);
			if (!flag)
			{
				int num2;
				bool flag2 = !int.TryParse(this._arguments[1], out num2);
				if (!flag2)
				{
					bool flag3 = attackingAgent.Health < (float)num2;
					if (flag3)
					{
						attackingAgent.Health += (float)num;
					}
				}
			}
		}
	}
}
