using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Utilities
{
	// Token: 0x02000030 RID: 48
	public class TORAnimationLogger : MissionLogic
	{
		// Token: 0x060000BE RID: 190 RVA: 0x000037F8 File Offset: 0x000019F8
		public override void OnMissionTick(float dt)
		{
			bool flag = Agent.Main != null;
			if (flag)
			{
				ActionIndexCache currentAction = Agent.Main.GetCurrentAction(1);
				bool flag2 = this._actionName != currentAction.GetName();
				if (flag2)
				{
					this._actionName = currentAction.GetName();
				}
			}
		}

		// Token: 0x0400003E RID: 62
		private string _actionName = string.Empty;
	}
}
