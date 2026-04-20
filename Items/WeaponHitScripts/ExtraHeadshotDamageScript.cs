using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DC RID: 220
	public class ExtraHeadshotDamageScript : BaseWeaponHitScript
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		public ExtraHeadshotDamageScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0002E9F8 File Offset: 0x0002CBF8
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = collisionData.VictimHitBodyPart > BoneBodyPartType.Head;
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
