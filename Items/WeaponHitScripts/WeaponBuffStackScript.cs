using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D2 RID: 210
	public class WeaponBuffStackScript : BaseWeaponHitScript
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x0002E31E File Offset: 0x0002C51E
		public WeaponBuffStackScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0002E328 File Offset: 0x0002C528
		public override void OnHit(Agent receiverAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = receiverAgent == null;
			if (!flag)
			{
				string text = this._arguments[0];
				int num;
				bool flag2 = !int.TryParse(this._arguments[1], out num);
				if (!flag2)
				{
					int num2;
					bool flag3 = !int.TryParse(this._arguments[2], out num2);
					if (!flag3)
					{
						StatusEffectComponent component = receiverAgent.GetComponent<StatusEffectComponent>();
						bool flag4 = component == null;
						if (!flag4)
						{
							int activeEffectCount = component.GetActiveEffectCount(text);
							bool flag5 = activeEffectCount >= num;
							if (!flag5)
							{
								receiverAgent.ApplyStatusEffect(text, receiverAgent, (float)num2, false, false, true, -1);
							}
						}
					}
				}
			}
		}
	}
}
