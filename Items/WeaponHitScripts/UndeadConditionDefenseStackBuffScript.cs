using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000C9 RID: 201
	public class UndeadConditionDefenseStackBuffScript : DefenseStackBuffScript
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x0002DF98 File Offset: 0x0002C198
		public UndeadConditionDefenseStackBuffScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0002DFA4 File Offset: 0x0002C1A4
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					bool flag3 = attackingAgent.IsUndead() || attackedAgent.IsVampire();
					if (flag3)
					{
						base.OnHit(attackingAgent, attackingAgent, blow, missionWeapon, collisionData);
					}
				}
			}
		}
	}
}
