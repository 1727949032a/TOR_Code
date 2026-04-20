using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000CD RID: 205
	public class DefenseWindsDrainScript : BaseWeaponHitScript
	{
		// Token: 0x060005AC RID: 1452 RVA: 0x0002E14B File Offset: 0x0002C34B
		public DefenseWindsDrainScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002E158 File Offset: 0x0002C358
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			int num;
			int.TryParse(this._arguments[0], out num);
			bool flag = attackingAgent.IsSpellCaster();
			if (flag)
			{
				bool flag2 = TORSpellBlowHelper.IsSpellBlow(blow);
				if (flag2)
				{
					attackingAgent.GetHero().AddWindsOfMagic((float)(-(float)num));
				}
			}
		}
	}
}
