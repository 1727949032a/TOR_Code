using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200031C RID: 796
	public class TeleportScript : CareerAbilityScript
	{
		// Token: 0x06001A5C RID: 6748 RVA: 0x000DBA08 File Offset: 0x000D9C08
		protected override void OnInit()
		{
			this.targetPosition = base.GameEntity.GlobalPosition;
			this._cameraView = Mission.Current.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000DBA3C File Offset: 0x000D9C3C
		protected override void OnAfterTick(float dt)
		{
			bool flag = base.CasterAgent == null;
			if (flag)
			{
				base.Stop();
			}
			else
			{
				float num = 5f;
				bool flag2 = base.EffectsToTrigger != null && base.EffectsToTrigger.Count > 0;
				if (flag2)
				{
					num = ((base.EffectsToTrigger[0].EffectRadius <= 0f) ? 5f : base.EffectsToTrigger[0].EffectRadius);
				}
				MBList<Agent> nearbyAllyAgents = Mission.Current.GetNearbyAllyAgents(base.CasterAgent.Position.AsVec2, num, base.CasterAgent.Team, new MBList<Agent>());
				nearbyAllyAgents.Remove(base.CasterAgent);
				foreach (Agent agent in nearbyAllyAgents)
				{
					agent.TeleportToPosition(Mission.Current.GetRandomPositionAroundPoint(this.targetPosition, 1f, 3f, false));
				}
				this._cameraView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
				base.CasterAgent.TeleportToPosition(this.targetPosition);
				base.Stop();
			}
		}

		// Token: 0x04000E2E RID: 3630
		private MissionCameraFadeView _cameraView;

		// Token: 0x04000E2F RID: 3631
		protected Vec3 targetPosition;
	}
}
