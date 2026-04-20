using System;
using NLog;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Morale
{
	// Token: 0x02000285 RID: 645
	public class UndeadMoraleAgentComponent : AgentComponent
	{
		// Token: 0x06001595 RID: 5525 RVA: 0x000BE9B1 File Offset: 0x000BCBB1
		public UndeadMoraleAgentComponent(Agent agent)
			: base(agent)
		{
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x000BE9D2 File Offset: 0x000BCBD2
		public override void Initialize()
		{
			base.Initialize();
			this._moraleComponent = this.Agent.GetComponent<CommonAIComponent>();
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x000BE9F0 File Offset: 0x000BCBF0
		public override void OnTick(float dt)
		{
			bool flag = this._moraleComponent != null;
			if (flag)
			{
				bool flag2 = this.Agent == null;
				if (flag2)
				{
					TORCommon.Log("UndeadMoraleAgentComponent : agent is null.", LogLevel.Warn);
				}
				this._timeElapsed += dt;
				bool flag3 = (double)this._timeElapsed >= 0.5;
				if (flag3)
				{
					this._timeElapsed = 0f;
					try
					{
						bool flag4 = this.Agent.IsActive() || this.Agent.IsRetreating();
						if (flag4)
						{
							bool flag5 = this._moraleComponent.Morale < this._crumbleThreshold;
							if (flag5)
							{
								this.ApplyCrumble();
							}
						}
					}
					catch (Exception ex)
					{
						TORCommon.Log("UndeadMoraleAgentComponent : Attempted to apply crumbling to agent. Error: " + ex.Message, LogLevel.Error);
					}
				}
			}
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x000BEADC File Offset: 0x000BCCDC
		private void ApplyCrumble()
		{
			this.Agent.ApplyStatusEffect("crumble", this.Agent, 600f, false, false, false, -1);
		}

		// Token: 0x04000B89 RID: 2953
		private float _crumbleThreshold = 15f;

		// Token: 0x04000B8A RID: 2954
		private float _timeElapsed = 0f;

		// Token: 0x04000B8B RID: 2955
		private CommonAIComponent _moraleComponent;
	}
}
