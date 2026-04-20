using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000E1 RID: 225
	public class RaceTriggerScript : WeaponTriggerEffectScript
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x0002EBBA File Offset: 0x0002CDBA
		public RaceTriggerScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			int raceOrDefault = TaleWorlds.Core.FaceGen.GetRaceOrDefault(this._arguments[3]);
			bool flag = attackedAgent.Character.Race == raceOrDefault;
			if (flag)
			{
				base.OnHit(attackingAgent, attackedAgent, blow, missionWeapon, collisionData);
			}
		}
	}
}
