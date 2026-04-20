using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.BattleMechanics.SFX
{
	// Token: 0x02000283 RID: 643
	public class TORSpinner : ScriptComponentBehavior
	{
		// Token: 0x0600158D RID: 5517 RVA: 0x000BE8D2 File Offset: 0x000BCAD2
		protected override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x000BE8E4 File Offset: 0x000BCAE4
		private void Rotate(float dt)
		{
			WeakGameEntity gameEntity = base.GameEntity;
			float num = this.RotationSpeed * 0.001f * dt;
			MatrixFrame frame = gameEntity.GetFrame();
			frame.rotation.RotateAboutUp(num);
			gameEntity.SetFrame(ref frame, true);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x000BE929 File Offset: 0x000BCB29
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000BE933 File Offset: 0x000BCB33
		protected override void OnTickParallel(float dt)
		{
			this.Rotate(dt);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000BE93E File Offset: 0x000BCB3E
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.Rotate(dt);
		}

		// Token: 0x04000B88 RID: 2952
		public float RotationSpeed = 100f;
	}
}
