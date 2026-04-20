using System;
using System.Linq;
using SandBox.Objects.Usables;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.SFX
{
	// Token: 0x0200027F RID: 639
	public class PlayerFlyableObjectScript : ScriptComponentBehavior
	{
		// Token: 0x06001573 RID: 5491 RVA: 0x000BDF80 File Offset: 0x000BC180
		public bool IsReady()
		{
			return this.init && this.seated;
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x000BDFA4 File Offset: 0x000BC1A4
		protected override void OnRemoved(int removeReason)
		{
			bool flag = this.seated;
			if (flag)
			{
				this.DeactivateFlying();
			}
			base.OnRemoved(removeReason);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000BDFD0 File Offset: 0x000BC1D0
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
			Chair chair = base.GameEntity.GetScriptComponents<Chair>().FirstOrDefault<Chair>();
			this.sitingPoint = chair.StandingPoints[0];
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000BE018 File Offset: 0x000BC218
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x000BE024 File Offset: 0x000BC224
		protected override void OnTick(float dt)
		{
			bool flag = !this.init;
			if (!flag)
			{
				base.OnTick(dt);
				Agent main = Agent.Main;
				bool flag2 = ((main != null) ? main.CurrentlyUsedGameObject : null) == this.sitingPoint;
				if (flag2)
				{
					ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_sit_1");
					Agent.Main.SetActionChannel(0, in actionIndexCache, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					this.seated = true;
				}
				bool flag3 = !this.seated;
				if (!flag3)
				{
					bool flag4 = this.seated && !this.animationSkipped2 && Agent.Main.GetCurrentAction(0).GetName().StartsWith("act_stand_up");
					if (flag4)
					{
						ActionIndexCache actionIndexCache2 = ActionIndexCache.Create("act_none");
						Agent.Main.SetActionChannel(0, in actionIndexCache2, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						this.animationSkipped2 = true;
					}
					bool flag5 = this.seated && !this.animationSkipped && Agent.Main.GetCurrentAction(0).GetName().StartsWith("act_sit_down");
					if (flag5)
					{
						ActionIndexCache actionIndexCache3 = ActionIndexCache.Create("act_sit_1");
						Agent.Main.SetActionChannel(0, in actionIndexCache3, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						this.animationSkipped = true;
					}
					Agent.Main.TeleportToPosition(base.GameEntity.GlobalPosition);
				}
			}
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x000BE1D8 File Offset: 0x000BC3D8
		public void Advance(MatrixFrame frame)
		{
			base.GameEntity.SetGlobalFrame(in frame, true);
			base.GameEntity.GetChild(0).SetGlobalFrame(in frame, true);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x000BE214 File Offset: 0x000BC414
		public void ActivateFlying()
		{
			Chair chair = base.GameEntity.GetScriptComponents<Chair>().FirstOrDefault<Chair>();
			StandingPoint standingPoint = chair.StandingPoints[0];
			chair.Activate();
			bool flag = !this.init;
			if (flag)
			{
				standingPoint.SetUserForClient(Agent.Main);
				Agent.Main.TeleportToPosition(base.GameEntity.GlobalPosition + Vec3.Up);
				Agent.Main.UseGameObject(standingPoint, -1);
				this.init = true;
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x000BE29C File Offset: 0x000BC49C
		public void DeactivateFlying()
		{
			Agent main = Agent.Main;
			bool flag = main != null;
			if (flag)
			{
				main.Appear();
				Agent agent = main;
				int num = 0;
				ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_none");
				agent.SetActionChannel(num, in actionIndexCache, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			this.sitingPoint.SetDisabledAndMakeInvisible(false, false);
			this.seated = false;
		}

		// Token: 0x04000B6F RID: 2927
		private StandingPoint sitingPoint;

		// Token: 0x04000B70 RID: 2928
		private bool seated;

		// Token: 0x04000B71 RID: 2929
		private bool init;

		// Token: 0x04000B72 RID: 2930
		private bool animationSkipped;

		// Token: 0x04000B73 RID: 2931
		private bool animationSkipped2;
	}
}
