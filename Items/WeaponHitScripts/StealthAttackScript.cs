using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000DA RID: 218
	public class StealthAttackScript : BaseWeaponHitScript
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x0002E81F File Offset: 0x0002CA1F
		public StealthAttackScript(string[] arguments)
			: base(arguments)
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002E82C File Offset: 0x0002CA2C
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow inflictedDamge, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			int num;
			bool flag = int.TryParse(this._arguments[0], out num);
			float num2;
			if (flag)
			{
				num2 = (float)num / 100f;
			}
			else
			{
				num2 = 0.25f;
			}
			Vec3 lookDirection = attackedAgent.LookDirection;
			Vec3 vec = collisionData.WeaponBlowDir.NormalizedCopy();
			bool flag2 = false;
			bool flag3 = lookDirection.Length != 0f && vec.Length != 0f;
			if (flag3)
			{
				float num3 = Vec3.AngleBetweenTwoVectors(lookDirection, vec).ToDegrees();
				flag2 = num3 < 90f;
			}
			bool flag4 = flag2 || !attackedAgent.AIStateFlags.HasFlag(Agent.AIStateFlag.Alarmed);
			if (flag4)
			{
				InformationManager.DisplayMessage(new InformationMessage(TORTextHelper.GetText("tor_stealth_attack_text", "Stealth Attack!", false), new Color(255f, 165f, 85f, 1f)));
				attackedAgent.ApplyDamage((int)((float)collisionData.InflictedDamage * num2), attackedAgent.Position, null, true, false, true);
			}
		}
	}
}
