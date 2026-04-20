using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.SupportMissionLogic
{
	// Token: 0x020002BA RID: 698
	public class QuerySystemExtensionsMissionLogic : MissionLogic
	{
		// Token: 0x0600170B RID: 5899 RVA: 0x000CB359 File Offset: 0x000C9559
		public QuerySystemExtensionsMissionLogic()
		{
			QuerySystemExtensionsMissionLogic._mostPowerfulAgentsByTeam = new Dictionary<Team, List<Agent>>();
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x000CB370 File Offset: 0x000C9570
		public override void OnMissionTick(float dt)
		{
			this._dtSinceLastOccasional += dt;
			bool flag = this._dtSinceLastOccasional >= QuerySystemExtensionsMissionLogic.EvalInterval;
			if (flag)
			{
				this.TickOccasionally();
			}
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000CB3A7 File Offset: 0x000C95A7
		private void TickOccasionally()
		{
			this.MostPowerfulAgentsByTeam();
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x000CB3B1 File Offset: 0x000C95B1
		private void MostPowerfulAgentsByTeam()
		{
			base.Mission.Teams.ToList<Team>().ForEach(delegate(Team team)
			{
				QuerySystemExtensionsMissionLogic._mostPowerfulAgentsByTeam[team] = base.Mission.AttackerTeam.ActiveAgents.OrderByDescending((Agent x) => x.Character.GetBattlePower()).Take(5).ToList<Agent>();
			});
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x000CB3D8 File Offset: 0x000C95D8
		public static List<Agent> GetMostPowerfulAgentsByTeam(Team team)
		{
			return QuerySystemExtensionsMissionLogic._mostPowerfulAgentsByTeam[team];
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000CB3F8 File Offset: 0x000C95F8
		public override void OnAgentDeleted(Agent affectedAgent)
		{
			QuerySystemExtensionsMissionLogic._mostPowerfulAgentsByTeam.Values.ToList<List<Agent>>().ForEach(delegate(List<Agent> agents)
			{
				agents.RemoveIfExists(affectedAgent);
			});
		}

		// Token: 0x04000C7C RID: 3196
		private static readonly float EvalInterval = 5f;

		// Token: 0x04000C7D RID: 3197
		private static Dictionary<Team, List<Agent>> _mostPowerfulAgentsByTeam;

		// Token: 0x04000C7E RID: 3198
		private float _dtSinceLastOccasional;
	}
}
