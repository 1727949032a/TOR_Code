using System;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Missions
{
	// Token: 0x020000A5 RID: 165
	public class GraveyardFightMissionController : MissionLogic
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x00025389 File Offset: 0x00023589
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<MissionAgentSpawnLogic>();
			this._mapEvent = MapEvent.PlayerMapEvent;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000253B0 File Offset: 0x000235B0
		public override void AfterStart()
		{
			int num = MathF.Min(this._mapEvent.GetNumberOfInvolvedMen(BattleSideEnum.Defender), 4);
			int numberOfInvolvedMen = this._mapEvent.GetNumberOfInvolvedMen(BattleSideEnum.Attacker);
			int num2 = num;
			int num3 = numberOfInvolvedMen;
			base.Mission.DoesMissionRequireCivilianEquipment = false;
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Defender, false);
			this._missionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Attacker, false);
			MissionAgentSpawnLogic missionAgentSpawnLogic = this._missionAgentSpawnLogic;
			int num4 = num;
			int num5 = numberOfInvolvedMen;
			int num6 = num2;
			int num7 = num3;
			bool flag = true;
			bool flag2 = true;
			MissionSpawnSettings missionSpawnSettings = MissionSpawnSettings.CreateDefaultSpawnSettings();
			missionAgentSpawnLogic.InitWithSinglePhase(num4, num5, num6, num7, flag, flag2, in missionSpawnSettings);
		}

		// Token: 0x040001E9 RID: 489
		private MissionAgentSpawnLogic _missionAgentSpawnLogic;

		// Token: 0x040001EA RID: 490
		private MapEvent _mapEvent;
	}
}
