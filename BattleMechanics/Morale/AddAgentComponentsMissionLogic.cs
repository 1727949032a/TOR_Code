using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.Voice;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Morale
{
	// Token: 0x02000284 RID: 644
	public class AddAgentComponentsMissionLogic : MissionLogic
	{
		// Token: 0x06001593 RID: 5523 RVA: 0x000BE968 File Offset: 0x000BCB68
		public override void OnAgentCreated(Agent agent)
		{
			bool flag = agent.IsUndead();
			if (flag)
			{
				agent.AddComponent(new UndeadMoraleAgentComponent(agent));
			}
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				agent.AddComponent(new AgentVoiceComponent(agent));
			}
		}
	}
}
