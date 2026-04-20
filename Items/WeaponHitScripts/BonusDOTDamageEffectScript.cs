using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D4 RID: 212
	public class BonusDOTDamageEffectScript : BaseWeaponHitScript
	{
		// Token: 0x060005BA RID: 1466 RVA: 0x0002E4E5 File Offset: 0x0002C6E5
		public BonusDOTDamageEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002E4F0 File Offset: 0x0002C6F0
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
						StatusEffectComponent component = attackedAgent.GetComponent<StatusEffectComponent>();
						bool flag4 = component == null;
						if (!flag4)
						{
							int num;
							bool flag5 = !int.TryParse(this._arguments[0], out num);
							if (!flag5)
							{
								float damageOverTimeAggregate = component.GetDamageOverTimeAggregate();
								bool flag6 = damageOverTimeAggregate > 0f;
								if (flag6)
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
}
