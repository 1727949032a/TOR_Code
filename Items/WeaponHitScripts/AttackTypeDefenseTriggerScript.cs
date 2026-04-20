using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000C8 RID: 200
	public class AttackTypeDefenseTriggerScript : DefenseTriggerEffectScript
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0002DE97 File Offset: 0x0002C097
		public AttackTypeDefenseTriggerScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0002DEA4 File Offset: 0x0002C0A4
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData attackCollisionData)
		{
			bool flag = attackingAgent == null;
			if (!flag)
			{
				bool isEmpty = missionWeapon.IsEmpty;
				if (!isEmpty)
				{
					string text = this._arguments[3];
					string text2 = text;
					string text3 = text2;
					AttackTypeMask attackTypeMask;
					if (!(text3 == "melee"))
					{
						if (!(text3 == "ranged"))
						{
							if (!(text3 == "spell"))
							{
								return;
							}
							attackTypeMask = AttackTypeMask.Spell;
						}
						else
						{
							attackTypeMask = AttackTypeMask.Ranged;
						}
					}
					else
					{
						attackTypeMask = AttackTypeMask.Melee;
					}
					bool flag2 = attackTypeMask == AttackTypeMask.Spell;
					if (flag2)
					{
						bool flag3 = !TORSpellBlowHelper.IsSpellBlow(blow);
						if (flag3)
						{
							return;
						}
					}
					bool flag4 = attackTypeMask == AttackTypeMask.Ranged && missionWeapon.GetWeaponComponentDataForUsage(missionWeapon.CurrentUsageIndex).IsRangedWeapon;
					if (flag4)
					{
						base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollisionData);
					}
					bool flag5 = attackTypeMask == AttackTypeMask.Melee && missionWeapon.GetWeaponComponentDataForUsage(missionWeapon.CurrentUsageIndex).IsMeleeWeapon;
					if (flag5)
					{
						base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, attackCollisionData);
					}
				}
			}
		}
	}
}
