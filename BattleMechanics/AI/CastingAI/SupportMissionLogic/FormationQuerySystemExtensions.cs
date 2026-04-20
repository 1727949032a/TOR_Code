using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.CastingAI.SupportMissionLogic
{
	// Token: 0x020002B9 RID: 697
	public static class FormationQuerySystemExtensions
	{
		// Token: 0x0600170A RID: 5898 RVA: 0x000CB328 File Offset: 0x000C9528
		public static Agent ProvideMostPowerfulAgentForTeam(this Team team)
		{
			List<Agent> mostPowerfulAgentsByTeam = QuerySystemExtensionsMissionLogic.GetMostPowerfulAgentsByTeam(team);
			bool flag = !mostPowerfulAgentsByTeam.IsEmpty<Agent>();
			Agent agent;
			if (flag)
			{
				agent = mostPowerfulAgentsByTeam[0];
			}
			else
			{
				agent = null;
			}
			return agent;
		}
	}
}
