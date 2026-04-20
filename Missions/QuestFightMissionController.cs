using System;
using System.Linq;
using SandBox.Conversation.MissionLogics;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Missions
{
	// Token: 0x020000A7 RID: 167
	public class QuestFightMissionController : MissionLogic
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00026C1A File Offset: 0x00024E1A
		public QuestFightMissionController(PartyTemplateObject enemyPartyTemplate, int enemyCount, Action<bool> onMissionEnd = null, bool forceUsableMachineActivation = false)
		{
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00026C47 File Offset: 0x00024E47
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00026C4F File Offset: 0x00024E4F
		public bool PlayerCanLeave { get; set; } = false;

		// Token: 0x06000493 RID: 1171 RVA: 0x00026C58 File Offset: 0x00024E58
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<TORMissionAgentHandler>();
			this._missionConversationLogic = base.Mission.GetMissionBehavior<MissionConversationLogic>();
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00026C84 File Offset: 0x00024E84
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.StartUp, true);
			base.Mission.IsInventoryAccessible = false;
			base.Mission.IsQuestScreenAccessible = true;
			base.Mission.DoesMissionRequireCivilianEquipment = false;
			this._missionAgentSpawnLogic.SpawnPlayer(false, true, false, true, true, false, "");
			this._missionAgentSpawnLogic.SpawnEnemies(this._enemyPartyTemplate, this._enemyCount);
			foreach (Agent agent in base.Mission.Agents)
			{
				bool flag = agent != Agent.Main && agent.IsHuman;
				if (flag)
				{
					agent.SetWatchState(Agent.WatchState.Patrolling);
				}
			}
			bool forceUsableMachineActivation = this._forceUsableMachineActivation;
			if (forceUsableMachineActivation)
			{
				foreach (MissionObject missionObject in Mission.Current.MissionObjects)
				{
					UsableMachine usableMachine = missionObject as UsableMachine;
					bool flag2 = usableMachine != null;
					if (flag2)
					{
						usableMachine.Activate();
					}
				}
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00026DCC File Offset: 0x00024FCC
		public override void OnMissionTick(float dt)
		{
			bool flag = !this.IsConversationMission() || this._missionConversationLogic == null;
			if (!flag)
			{
				bool flag2 = !this._conversationFired && !this._battleStarted;
				if (flag2)
				{
					foreach (Agent agent in base.Mission.Agents.Where((Agent x) => x.IsHuman && x != Agent.Main))
					{
						bool flag3 = this.CanAgentSeeAgent(agent, Agent.Main);
						if (flag3)
						{
							this._missionConversationLogic.StartConversation(agent, false, false);
							this._conversationFired = true;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00026EA8 File Offset: 0x000250A8
		private bool IsConversationMission()
		{
			string sceneName = base.Mission.SceneName;
			return sceneName == "TOR_cultist_lair_001" || sceneName == "TOR_quest_nurgle_lair_001";
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00026EE4 File Offset: 0x000250E4
		private void StartBattle()
		{
			this._battleStarted = true;
			base.Mission.SetMissionMode(MissionMode.Battle, false);
			foreach (Agent agent in base.Mission.Agents)
			{
				bool flag = agent.IsAIControlled && agent.IsHuman && agent.IsActive();
				if (flag)
				{
					agent.SetWatchState(Agent.WatchState.Alarmed);
				}
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00026F78 File Offset: 0x00025178
		protected bool CanAgentSeeAgent(Agent agent, Agent targetAgent)
		{
			bool flag = false;
			bool flag2 = (agent.Position - targetAgent.Position).Length < 10f;
			if (flag2)
			{
				Vec3 eyeGlobalPosition = targetAgent.GetEyeGlobalPosition();
				Vec3 eyeGlobalPosition2 = agent.GetEyeGlobalPosition();
				bool flag3 = MathF.Abs(Vec3.AngleBetweenTwoVectors(targetAgent.Position - agent.Position, agent.LookDirection)) < 1.5f;
				if (flag3)
				{
					using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
					{
						float num;
						flag = !Mission.Current.Scene.RayCastForClosestEntityOrTerrain(eyeGlobalPosition2, eyeGlobalPosition, out num, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags);
					}
				}
			}
			return flag;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00027048 File Offset: 0x00025248
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = (base.Mission.MissionResult != null && base.Mission.MissionResult.BattleResolved && base.Mission.MissionResult.PlayerVictory) || this.PlayerCanLeave;
			bool flag = !canLeave;
			if (flag)
			{
				MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_quest_fight_cannot_leave", "You may not leave until finishing the quest scenario.", false), 0, null, null, "");
			}
			return null;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000270C0 File Offset: 0x000252C0
		public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
			base.OnAgentHit(affectedAgent, affectorAgent, in affectorWeapon, in blow, in attackCollisionData);
			bool flag = !this._battleStarted;
			if (flag)
			{
				this.StartBattle();
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000270F0 File Offset: 0x000252F0
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool flag = Agent.Main == null || !Agent.Main.IsActive();
			bool flag2;
			if (flag)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				Action<bool> onMissionEnd = this._onMissionEnd;
				if (onMissionEnd != null)
				{
					onMissionEnd(missionResult.PlayerVictory);
				}
				flag2 = true;
			}
			else
			{
				bool flag3 = base.Mission.GetMemberCountOfSide(BattleSideEnum.Attacker) == 0;
				if (flag3)
				{
					missionResult = ((base.Mission.PlayerTeam.Side == BattleSideEnum.Attacker) ? MissionResult.CreateDefeated(base.Mission) : MissionResult.CreateSuccessful(base.Mission, false));
					Action<bool> onMissionEnd2 = this._onMissionEnd;
					if (onMissionEnd2 != null)
					{
						onMissionEnd2(missionResult.PlayerVictory);
					}
					flag2 = true;
				}
				else
				{
					bool flag4 = base.Mission.GetMemberCountOfSide(BattleSideEnum.Defender) == 0;
					if (flag4)
					{
						missionResult = ((base.Mission.PlayerTeam.Side == BattleSideEnum.Attacker) ? MissionResult.CreateSuccessful(base.Mission, false) : MissionResult.CreateDefeated(base.Mission));
						Action<bool> onMissionEnd3 = this._onMissionEnd;
						if (onMissionEnd3 != null)
						{
							onMissionEnd3(missionResult.PlayerVictory);
						}
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x040001FE RID: 510
		private TORMissionAgentHandler _missionAgentSpawnLogic;

		// Token: 0x040001FF RID: 511
		private MissionConversationLogic _missionConversationLogic;

		// Token: 0x04000200 RID: 512
		private readonly PartyTemplateObject _enemyPartyTemplate = enemyPartyTemplate;

		// Token: 0x04000201 RID: 513
		private readonly int _enemyCount = enemyCount;

		// Token: 0x04000202 RID: 514
		private readonly Action<bool> _onMissionEnd = onMissionEnd;

		// Token: 0x04000203 RID: 515
		private readonly bool _forceUsableMachineActivation = forceUsableMachineActivation;

		// Token: 0x04000204 RID: 516
		private bool _conversationFired;

		// Token: 0x04000205 RID: 517
		private bool _battleStarted;
	}
}
