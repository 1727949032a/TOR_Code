using System;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200031F RID: 799
	public class TimeWarpScript : AbilityScript
	{
		// Token: 0x06001A64 RID: 6756 RVA: 0x000DBE1C File Offset: 0x000DA01C
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
			Mission.TimeSpeedRequest timeSpeedRequest = new Mission.TimeSpeedRequest(0.6f, this._timeRequestID);
			this._timeRequestID = timeSpeedRequest.RequestID;
			Mission.Current.AddTimeSpeedRequest(timeSpeedRequest);
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x000DBE60 File Offset: 0x000DA060
		protected override void OnBeforeRemoved(int removeReason)
		{
			float num;
			bool requestedTimeSpeed = Mission.Current.GetRequestedTimeSpeed(this._timeRequestID, out num);
			if (requestedTimeSpeed)
			{
				Mission.Current.RemoveTimeSpeedRequest(this._timeRequestID);
			}
		}

		// Token: 0x04000E33 RID: 3635
		private int _timeRequestID = 1444;
	}
}
