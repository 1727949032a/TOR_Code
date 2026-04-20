using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TOR_Core.BattleMechanics.TriggeredEffect.Scripts;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200031E RID: 798
	public class TeleportTriggeredScript : ITriggeredScript
	{
		// Token: 0x06001A62 RID: 6754 RVA: 0x000DBCFC File Offset: 0x000D9EFC
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = triggeredByAgent == null || !triggeredByAgent.IsActive();
			if (!flag)
			{
				Vec3 position2 = triggeredByAgent.Position;
				bool isPlayerControlled = triggeredByAgent.IsPlayerControlled;
				if (isPlayerControlled)
				{
					Mission mission = Mission.Current;
					MissionCameraFadeView missionCameraFadeView = ((mission != null) ? mission.GetMissionBehavior<MissionCameraFadeView>() : null);
					if (missionCameraFadeView != null)
					{
						missionCameraFadeView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
					}
				}
				triggeredByAgent.TeleportToPosition(position);
				MBList<Agent> nearbyAllyAgents = Mission.Current.GetNearbyAllyAgents(position2.AsVec2, 8f, triggeredByAgent.Team, new MBList<Agent>());
				nearbyAllyAgents.Remove(triggeredByAgent);
				foreach (Agent agent in nearbyAllyAgents)
				{
					bool flag2 = agent != null && agent.IsActive();
					if (flag2)
					{
						Vec3 randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(position, 1f, 3f, false);
						agent.TeleportToPosition(randomPositionAroundPoint);
					}
				}
			}
		}

		// Token: 0x04000E32 RID: 3634
		private const float TELEPORT_RADIUS = 8f;
	}
}
