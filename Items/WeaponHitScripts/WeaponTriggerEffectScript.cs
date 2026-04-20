using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D3 RID: 211
	public class WeaponTriggerEffectScript : BaseWeaponHitScript
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x0002E3BD File Offset: 0x0002C5BD
		public WeaponTriggerEffectScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollision)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool flag2 = attackedAgent == null;
				if (!flag2)
				{
					bool flag3 = this._triggererAgent == null;
					if (flag3)
					{
						this._triggererAgent = attackingAgent;
					}
					string text = this._arguments[0];
					bool flag4 = false;
					bool flag5 = this._arguments.Length >= 2;
					if (flag5)
					{
						bool flag6 = !bool.TryParse(this._arguments[1], out flag4);
						if (flag6)
						{
						}
					}
					bool flag7 = false;
					bool flag8 = this._arguments.Length >= 3;
					if (flag8)
					{
						bool.TryParse(this._arguments[2], out flag7);
					}
					TriggeredEffect triggeredEffect = TriggeredEffectManager.CreateNew(text);
					bool flag9 = !flag7;
					if (flag9)
					{
						Vec3 vec = (flag4 ? attackingAgent.Position : attackedAgent.Position);
						triggeredEffect.Trigger(vec, Vec3.Up, this._triggererAgent, null, null, -1);
					}
					else
					{
						Vec3 position = attackedAgent.Position;
						Agent agent = (flag4 ? attackingAgent : attackedAgent);
						triggeredEffect.Trigger(position, Vec3.Up, this._triggererAgent, null, new MBList<Agent> { agent }, -1);
					}
				}
			}
		}

		// Token: 0x0400028C RID: 652
		protected Agent _triggererAgent;
	}
}
