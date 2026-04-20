using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.Missions
{
	// Token: 0x020000A4 RID: 164
	public class DuelFightMissionController : MissionLogic
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x00025070 File Offset: 0x00023270
		public DuelFightMissionController(Action<bool> onMissionEnd, Hero duelHero = null, bool useRapier = true)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0002508E File Offset: 0x0002328E
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<TORMissionAgentHandler>();
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000250AC File Offset: 0x000232AC
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.Duel, true);
			base.Mission.IsInventoryAccessible = false;
			base.Mission.IsQuestScreenAccessible = false;
			base.Mission.DoesMissionRequireCivilianEquipment = false;
			this._missionAgentSpawnLogic.SpawnPlayer(false, true, false, true, false, this._useRapier, "");
			this._duelAgent = this._missionAgentSpawnLogic.SpawnEnemyDuelist(this.<duelHero>P);
			this.SpawnHorses();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00025129 File Offset: 0x00023329
		private void SpawnSpectators()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00025134 File Offset: 0x00023334
		private void SpawnHorses()
		{
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("sp_horse"))
			{
				MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
				string text = gameEntity.Tags[1];
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
				ItemRosterElement itemRosterElement = new ItemRosterElement(@object, 1, null);
				ItemRosterElement itemRosterElement2 = default(ItemRosterElement);
				bool hasHorseComponent = @object.HasHorseComponent;
				if (hasHorseComponent)
				{
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					Mission mission = Mission.Current;
					ItemRosterElement itemRosterElement3 = itemRosterElement;
					ItemRosterElement itemRosterElement4 = itemRosterElement2;
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					Agent agent = mission.SpawnMonster(itemRosterElement3, itemRosterElement4, in globalFrame.origin, in asVec, -1);
					AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(gameEntity, agent);
					int num = 10 + MBRandom.RandomInt(90);
					for (int i = 0; i < num; i++)
					{
						agent.TickActionChannels(0.1f);
						Vec3 vec = agent.ComputeAnimationDisplacement(0.1f);
						bool flag = vec.LengthSquared > 0f;
						if (flag)
						{
							agent.TeleportToPosition(agent.Position + vec);
						}
						agent.AgentVisuals.GetSkeleton().TickAnimations(0.1f, agent.AgentVisuals.GetGlobalFrame(), true);
					}
				}
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000252C0 File Offset: 0x000234C0
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = affectedAgent == Agent.Main || affectedAgent == this._duelAgent;
			if (flag)
			{
				this._duelEnded = true;
				GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
				MBInformationManager.AddQuickInformation(GameTexts.FindText("str_duel_has_ended", null), 0, null, null, "");
				bool flag2 = this.<onMissionEnd>P != null;
				if (flag2)
				{
					this.<onMissionEnd>P(affectedAgent != Agent.Main);
				}
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0002534C File Offset: 0x0002354C
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = this._duelEnded;
			bool flag = !canLeave;
			if (flag)
			{
				MBInformationManager.AddQuickInformation(GameTexts.FindText("str_can_not_retreat_duel_ongoing", null), 0, null, null, "");
			}
			return null;
		}

		// Token: 0x040001E3 RID: 483
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action<bool> <onMissionEnd>P = onMissionEnd;

		// Token: 0x040001E4 RID: 484
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Hero <duelHero>P = duelHero;

		// Token: 0x040001E5 RID: 485
		private TORMissionAgentHandler _missionAgentSpawnLogic;

		// Token: 0x040001E6 RID: 486
		private Agent _duelAgent;

		// Token: 0x040001E7 RID: 487
		private bool _duelEnded;

		// Token: 0x040001E8 RID: 488
		private readonly bool _useRapier = useRapier;
	}
}
