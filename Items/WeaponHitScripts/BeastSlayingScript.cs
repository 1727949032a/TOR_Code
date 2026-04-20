using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DB RID: 219
	public class BeastSlayingScript : BaseWeaponHitScript
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x0002E940 File Offset: 0x0002CB40
		public BeastSlayingScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0002E94C File Offset: 0x0002CB4C
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = !attackedAgent.IsMount && !attackedAgent.HasAttribute("Minotaur");
			if (!flag)
			{
				bool flag2 = blow.InflictedDamage <= 0;
				if (!flag2)
				{
					int num;
					bool flag3 = int.TryParse(this._arguments[0], out num);
					float num2;
					if (flag3)
					{
						num2 = (float)num / 100f;
					}
					else
					{
						num2 = 0.25f;
					}
					int num3 = (int)((float)blow.InflictedDamage * num2);
					bool flag4 = num3 <= 0;
					if (!flag4)
					{
						attackedAgent.ApplyDamage(num3, attackedAgent.Position, attackingAgent, true, false, false);
					}
				}
			}
		}
	}
}
