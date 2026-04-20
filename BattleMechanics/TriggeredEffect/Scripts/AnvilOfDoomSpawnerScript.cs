using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x0200025D RID: 605
	public class AnvilOfDoomSpawnerScript : ITriggeredScript
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x000BADB4 File Offset: 0x000B8FB4
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x000BADBC File Offset: 0x000B8FBC
		public string PrefabName { get; private set; }

		// Token: 0x060014E5 RID: 5349 RVA: 0x000BADC5 File Offset: 0x000B8FC5
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			this.SpawnAnvil(position, triggeredByAgent);
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x000BADD4 File Offset: 0x000B8FD4
		private void SpawnAnvil(Vec3 position, Agent triggeredByAgent)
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
				gameEntity.SetPhysicsState(true, true);
				MatrixFrame matrixFrame = new MatrixFrame(in mat, in position);
				gameEntity.SetGlobalFrame(in matrixFrame, true);
				AbilityComponent component = triggeredByAgent.GetComponent<AbilityComponent>();
				bool flag2 = component != null;
				if (flag2)
				{
					component.AnvilOfDoomPosition = position;
					component.IsAnvilPlaced = true;
				}
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000BAEFC File Offset: 0x000B90FC
		internal void OnInit(string spawnPrefabName)
		{
			this.PrefabName = spawnPrefabName;
		}
	}
}
