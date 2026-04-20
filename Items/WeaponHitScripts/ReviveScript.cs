using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000CC RID: 204
	public class ReviveScript : BaseWeaponHitScript
	{
		// Token: 0x060005A9 RID: 1449 RVA: 0x0002E090 File Offset: 0x0002C290
		private static void ResetReviveStateIfMissionChanged()
		{
			bool flag = ReviveScript._trackedMission == Mission.Current;
			if (!flag)
			{
				ReviveScript._trackedMission = Mission.Current;
				ReviveScript._revivedAgentIndices.Clear();
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0002E0C8 File Offset: 0x0002C2C8
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollisionData)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					ReviveScript.ResetReviveStateIfMissionChanged();
					bool flag3 = ReviveScript._revivedAgentIndices.Contains(attackedAgent.Index);
					if (!flag3)
					{
						bool flag4 = attackedAgent.Health > 0f;
						if (!flag4)
						{
							ReviveScript._revivedAgentIndices.Add(attackedAgent.Index);
							attackedAgent.Heal(attackedAgent.HealthLimit * 0.5f);
						}
					}
				}
			}
		}

		// Token: 0x04000289 RID: 649
		private static Mission _trackedMission;

		// Token: 0x0400028A RID: 650
		private static readonly HashSet<int> _revivedAgentIndices = new HashSet<int>();
	}
}
