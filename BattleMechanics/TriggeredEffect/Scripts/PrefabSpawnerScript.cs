using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.Artillery;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000272 RID: 626
	public class PrefabSpawnerScript : ITriggeredScript
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x000BBD4D File Offset: 0x000B9F4D
		// (set) Token: 0x06001511 RID: 5393 RVA: 0x000BBD55 File Offset: 0x000B9F55
		public string PrefabName { get; private set; }

		// Token: 0x06001512 RID: 5394 RVA: 0x000BBD5E File Offset: 0x000B9F5E
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			this.SpawnPrefab(position, triggeredByAgent);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000BBD6C File Offset: 0x000B9F6C
		private void SpawnPrefab(Vec3 position, Agent triggeredByAgent)
		{
			Team team = Mission.Current.GetEnemyTeamsOf(triggeredByAgent.Team).FirstOrDefault<Team>();
			Vec3 vec = Vec3.Invalid;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				vec = team.GetMedianPosition(team.GetAveragePosition()).GetGroundVec3MT();
			}
			bool flag = !vec.IsValid;
			if (!flag)
			{
				Vec3 vec2 = vec - position;
				Vec3 vec3 = vec2.NormalizedCopy();
				vec2 = -vec3;
				Mat3 mat = Mat3.CreateMat3WithForward(in vec2);
				GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, this.PrefabName, true, true, "");
				gameEntity.SetMobility(GameEntity.Mobility.Dynamic);
				gameEntity.EntityFlags |= EntityFlags.DontSaveToScene;
				MatrixFrame matrixFrame = new MatrixFrame(in mat, in position);
				gameEntity.SetGlobalFrame(in matrixFrame, true);
				BaseFieldSiegeWeapon firstScriptInFamilyDescending = gameEntity.GetFirstScriptInFamilyDescending<BaseFieldSiegeWeapon>();
				bool flag2 = firstScriptInFamilyDescending != null;
				if (flag2)
				{
					firstScriptInFamilyDescending.SetSide(triggeredByAgent.Team.Side);
					firstScriptInFamilyDescending.Team = triggeredByAgent.Team;
					firstScriptInFamilyDescending.SetForcedUse(!triggeredByAgent.Team.IsPlayerTeam);
				}
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000BBEB0 File Offset: 0x000BA0B0
		internal void OnInit(string spawnPrefabName)
		{
			this.PrefabName = spawnPrefabName;
		}
	}
}
