using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.Utilities
{
	// Token: 0x02000047 RID: 71
	public class TOREntityRotator : ScriptComponentBehavior
	{
		// Token: 0x0600018E RID: 398 RVA: 0x00006EFC File Offset: 0x000050FC
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006F0F File Offset: 0x0000510F
		protected override void OnTick(float dt)
		{
			this.Rotate(dt);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006F1A File Offset: 0x0000511A
		protected override void OnEditorTick(float dt)
		{
			this.Rotate(dt);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006F28 File Offset: 0x00005128
		private void Rotate(float dt)
		{
			float num = this.RotationSpeedX * 0.001f * dt;
			float num2 = this.RotationSpeedY * 0.001f * dt;
			float num3 = this.RotationSpeedZ * 0.001f * dt;
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.rotation.RotateAboutForward(num);
			frame.rotation.RotateAboutSide(num2);
			frame.rotation.RotateAboutUp(num3);
			base.GameEntity.SetFrame(ref frame, true);
		}

		// Token: 0x0400008C RID: 140
		public float RotationSpeedX = 0f;

		// Token: 0x0400008D RID: 141
		public float RotationSpeedY = 0f;

		// Token: 0x0400008E RID: 142
		public float RotationSpeedZ = 10f;
	}
}
