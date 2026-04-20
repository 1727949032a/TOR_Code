using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D8 RID: 216
	public class KnockOutCheckTriggerScript : WeaponTriggerEffectScript
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x0002E6BA File Offset: 0x0002C8BA
		public KnockOutCheckTriggerScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0002E6C4 File Offset: 0x0002C8C4
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = attackedAgent.Health > 0f;
			if (!flag)
			{
				WeaponFlags weaponFlags = WeaponFlags.MeleeWeapon;
				bool flag2 = !missionWeapon.IsEmpty && missionWeapon.CurrentUsageItem != null;
				if (flag2)
				{
					weaponFlags = missionWeapon.CurrentUsageItem.WeaponFlags;
				}
				MissionGameModels missionGameModels = MissionGameModels.Current;
				AgentDecideKilledOrUnconsciousModel agentDecideKilledOrUnconsciousModel = ((missionGameModels != null) ? missionGameModels.AgentDecideKilledOrUnconsciousModel : null);
				bool flag3 = agentDecideKilledOrUnconsciousModel == null;
				if (!flag3)
				{
					float num;
					float agentStateProbability = agentDecideKilledOrUnconsciousModel.GetAgentStateProbability(attackingAgent, attackedAgent, blow.DamageType, weaponFlags, out num);
					float randomFloat = MBRandom.RandomFloat;
					bool flag4 = randomFloat < agentStateProbability;
					if (flag4)
					{
						base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
					}
				}
			}
		}
	}
}
