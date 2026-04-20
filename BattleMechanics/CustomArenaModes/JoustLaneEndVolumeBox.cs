using System;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Missions;

namespace TOR_Core.BattleMechanics.CustomArenaModes
{
	// Token: 0x02000294 RID: 660
	public class JoustLaneEndVolumeBox : MissionObject
	{
		// Token: 0x060015F0 RID: 5616 RVA: 0x000C224C File Offset: 0x000C044C
		protected override void OnInit()
		{
			this._missionController = Mission.Current.GetMissionBehavior<JoustFightMissionController>();
			int.TryParse(base.GameEntity.Name.Split(new char[] { '_' }).Last<string>(), out this._teamIndex);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000C229C File Offset: 0x000C049C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickOccasionally;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x000C22B0 File Offset: 0x000C04B0
		protected override void OnTickOccasionally(float currentFrameDeltaTime)
		{
			bool flag = this._missionController != null && this._teamIndex >= 0 && this._missionController.CurrentState == JoustFightMissionController.JoustFightState.MountedCombat;
			if (flag)
			{
				MBList<Agent> mblist = new MBList<Agent>();
				mblist = Mission.Current.GetNearbyAgents(base.GameEntity.GetGlobalFrame().origin.AsVec2, 7f, mblist);
				bool flag2 = mblist.Any((Agent x) => x.Team.TeamIndex == this._teamIndex);
				if (flag2)
				{
					this._missionController.RestartMatch();
				}
			}
		}

		// Token: 0x04000BCC RID: 3020
		private JoustFightMissionController _missionController;

		// Token: 0x04000BCD RID: 3021
		private int _teamIndex = -1;
	}
}
