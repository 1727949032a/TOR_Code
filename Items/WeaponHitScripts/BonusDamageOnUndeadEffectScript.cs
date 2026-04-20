using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D6 RID: 214
	public class BonusDamageOnUndeadEffectScript : BaseWeaponHitScript
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x0002E5E3 File Offset: 0x0002C7E3
		public BonusDamageOnUndeadEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002E5F0 File Offset: 0x0002C7F0
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					bool flag3 = blow.InflictedDamage <= 0;
					if (!flag3)
					{
						bool flag4 = !attackedAgent.IsUndead() && !attackedAgent.IsVampire();
						if (!flag4)
						{
							int num;
							bool flag5 = !int.TryParse(this._arguments[0], out num);
							if (!flag5)
							{
								attackedAgent.ApplyDamage((int)((float)blow.InflictedDamage * ((float)num / 100f)), attackedAgent.Position, attackingAgent, true, false, false);
							}
						}
					}
				}
			}
		}
	}
}
