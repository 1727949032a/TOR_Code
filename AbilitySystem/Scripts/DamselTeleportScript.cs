using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200031D RID: 797
	public class DamselTeleportScript : CareerAbilityScript
	{
		// Token: 0x06001A5F RID: 6751 RVA: 0x000DBB9C File Offset: 0x000D9D9C
		protected override void OnInit()
		{
			this.targetPosition = base.GameEntity.GlobalPosition;
			this._cameraView = Mission.Current.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000DBBD0 File Offset: 0x000D9DD0
		protected override void OnAfterTick(float dt)
		{
			bool flag = base.CasterAgent == null;
			if (flag)
			{
				base.Stop();
			}
			else
			{
				bool flag2 = base.CasterAgent.GetHero().HasCareerChoice("EnvoyOfTheLadyKeystone");
				if (flag2)
				{
					MBList<Agent> nearbyAllyAgents = Mission.Current.GetNearbyAllyAgents(base.CasterAgent.Position.AsVec2, 5f, base.CasterAgent.Team, new MBList<Agent>());
					nearbyAllyAgents.Remove(base.CasterAgent);
					foreach (Agent agent in nearbyAllyAgents)
					{
						agent.TeleportToPosition(Mission.Current.GetRandomPositionAroundPoint(this.targetPosition, 1f, 3f, false));
					}
				}
				this._cameraView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
				base.CasterAgent.TeleportToPosition(this.targetPosition);
				base.Stop();
			}
		}

		// Token: 0x04000E30 RID: 3632
		private MissionCameraFadeView _cameraView;

		// Token: 0x04000E31 RID: 3633
		private Vec3 targetPosition;
	}
}
