using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models.CustomBattleModels
{
	// Token: 0x020000A1 RID: 161
	public class TORCustomBattleMoraleModel : CustomBattleMoraleModel
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x000239A0 File Offset: 0x00021BA0
		public override bool CanPanicDueToMorale(Agent agent)
		{
			bool flag = agent.IsUndead() || agent.IsUnbreakable() || agent.Origin is SummonedAgentOrigin;
			return !flag && base.CanPanicDueToMorale(agent);
		}
	}
}
