using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200030A RID: 778
	public class BombardmentScript : AbilityScript
	{
		// Token: 0x06001A11 RID: 6673 RVA: 0x000D98F8 File Offset: 0x000D7AF8
		protected override void OnAfterTick(float dt)
		{
			bool flag = !this._impulseGiven && base.Ability.Template.TriggerType == TriggerType.OnCollision;
			if (flag)
			{
				this._impulseGiven = true;
				base.GameEntity.ApplyLocalImpulseToDynamicBody(base.GameEntity.CenterOfMass, new Vec3(0f, 0f, -100f, -1f));
			}
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000D9964 File Offset: 0x000D7B64
		protected override void HandleCollision(Vec3 position, Vec3 normal)
		{
			normal.RotateAboutX(90f.ToRadians());
			base.HandleCollision(position, normal);
		}

		// Token: 0x04000E14 RID: 3604
		private bool _impulseGiven;
	}
}
