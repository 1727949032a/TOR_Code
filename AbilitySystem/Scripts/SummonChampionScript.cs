using System;
using System.Collections.Generic;
using SandBox.Missions.MissionLogics.Hideout;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200031A RID: 794
	public class SummonChampionScript : CareerAbilityScript
	{
		// Token: 0x06001A50 RID: 6736 RVA: 0x000DB410 File Offset: 0x000D9610
		protected override void OnInit()
		{
			List<TriggeredEffect> effectsToTrigger = this.GetEffectsToTrigger();
			foreach (TriggeredEffect triggeredEffect in effectsToTrigger)
			{
				bool flag = triggeredEffect.SummonedTroopId != "none";
				if (flag)
				{
					this._summonedChampionId = triggeredEffect.SummonedTroopId;
					bool flag2 = this._summonedChampionId.Contains("_plate") && this._summonedChampionId.Contains("two_handed");
					if (flag2)
					{
						this._summonedChampionId = "tor_vc_harbinger_champion_plate_two_handed";
					}
					break;
				}
			}
			HideoutMissionController missionBehavior = Mission.Current.GetMissionBehavior<HideoutMissionController>();
			bool flag3 = missionBehavior != null;
			if (flag3)
			{
				AbilityManagerMissionLogic missionBehavior2 = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
				bool flag4 = missionBehavior2 != null;
				if (flag4)
				{
					missionBehavior2.OnInitHideOutBossFight += this.OnHideOutMissionStateChanged;
				}
				this._isHideOutMission = true;
			}
			Mission.Current.OnBeforeAgentRemoved += this.AgentRemoved;
			this._cameraView = Mission.Current.GetMissionBehavior<MissionCameraFadeView>();
			this._specialMoveKey = HotKeyManager.GetCategory("TORGameKeyContext").GetGameKey(113);
			this._targetPosition = base.GameEntity.GlobalPosition;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000DB55C File Offset: 0x000D975C
		private void OnHideOutMissionStateChanged()
		{
			bool flag = this._champion != null && this._champion.IsActive();
			if (flag)
			{
				this.KillChampion();
				base.CasterAgent.GetComponent<AbilityComponent>().CareerAbility.AddCharge((float)TORCareers.Necromancer.MaxCharge);
				base.Stop();
			}
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x000DB5B8 File Offset: 0x000D97B8
		private void AgentRemoved(Agent affectedagent, Agent affectoragent, AgentState agentstate, KillingBlow killingblow)
		{
			bool flag = affectedagent == this._champion;
			if (flag)
			{
				base.Stop();
			}
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x000DB5DC File Offset: 0x000D97DC
		protected override void OnBeforeTick(float dt)
		{
			bool flag = !this._summoned;
			if (flag)
			{
				this.InitialShiftToChampion();
			}
			bool flag2 = !base.CasterAgent.IsActive() && !this._isDisabled;
			if (flag2)
			{
				this.KillChampion();
				base.Stop();
			}
			bool isDisabled = this._isDisabled;
			if (isDisabled)
			{
				base.Stop();
			}
			bool flag3 = (Input.IsKeyPressed(this._specialMoveKey.KeyboardKey.InputKey) || Input.IsKeyPressed(this._specialMoveKey.ControllerKey.InputKey)) && Hero.MainHero.HasCareerChoice("DeArcanisKadonKeystone");
			if (flag3)
			{
				this.SwitchBetweenAgents();
			}
			bool flag4 = this._champion != null && this._champion.Health <= 1f;
			if (flag4)
			{
				this.KillChampion();
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000DB6B8 File Offset: 0x000D98B8
		protected override void OnBeforeRemoved(int removeReason)
		{
			Mission.Current.OnBeforeAgentRemoved -= this.AgentRemoved;
			bool championIsActive = this._championIsActive;
			if (championIsActive)
			{
				this.ShiftControllerToCaster();
			}
			base.CasterAgent.RemoveStatusEffect("greater_harbinger_ward_protection");
			AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				missionBehavior.OnInitHideOutBossFight -= this.OnHideOutMissionStateChanged;
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000DB728 File Offset: 0x000D9928
		private void InitialShiftToChampion()
		{
			bool flag = !TORSummonHelper.CanSummonCount(1);
			if (flag)
			{
				this._summoned = true;
				this._isDisabled = true;
			}
			else
			{
				AgentBuildData agentBuildData = TORSummonHelper.GetAgentBuildData(base.CasterAgent, this._summonedChampionId);
				this._champion = TORSummonHelper.SpawnAgent(agentBuildData, this._targetPosition, false);
				this._champion.ApplyStatusEffect("greater_harbinger_debuff", null, 9999f, true, false, false, -1);
				bool isHideOutMission = this._isHideOutMission;
				if (isHideOutMission)
				{
					this._champion.Formation = null;
					base.CasterAgent.Team.PlayerOrderController.SelectAllFormations(false);
					base.CasterAgent.Team.PlayerOrderController.SetOrder(OrderType.Charge);
				}
				this.ShiftControllerToChampion();
				this._summoned = true;
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000DB7EC File Offset: 0x000D99EC
		private void ShiftControllerToChampion()
		{
			bool flag = this._champion.Health > 0f;
			if (flag)
			{
				base.CasterAgent.Controller = AgentControllerType.None;
				this._champion.Controller = AgentControllerType.Player;
				base.CasterAgent.SetTargetPosition(base.CasterAgent.Position.AsVec2);
				bool flag2 = Hero.MainHero.HasCareerChoice("CodexMortificaKeystone");
				if (flag2)
				{
					base.CasterAgent.ApplyStatusEffect("greater_harbinger_ward_protection", null, 9999f, true, false, false, -1);
				}
				this._championIsActive = true;
			}
			this._champion.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			this._cameraView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x000DB8AC File Offset: 0x000D9AAC
		private void ShiftControllerToCaster()
		{
			base.CasterAgent.ClearTargetFrame();
			bool isHideOutMission = this._isHideOutMission;
			if (isHideOutMission)
			{
				base.CasterAgent.Team.PlayerOrderController.SelectAllFormations(false);
				base.CasterAgent.Team.PlayerOrderController.SetOrder(OrderType.Charge);
			}
			bool flag = base.CasterAgent.Health > 0f;
			if (flag)
			{
				base.CasterAgent.Controller = AgentControllerType.Player;
				this._champion.Controller = AgentControllerType.AI;
				base.CasterAgent.RemoveStatusEffect("greater_harbinger_ward_protection");
			}
			this._cameraView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
			base.CasterAgent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			this._championIsActive = false;
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x000DB974 File Offset: 0x000D9B74
		private void KillChampion()
		{
			bool flag = this._champion != null;
			if (flag)
			{
				Blow blow = default(Blow);
				blow.OwnerId = base.CasterAgent.Index;
				this._champion.Die(blow, Agent.KillInfo.Invalid);
				this._isDisabled = true;
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000DB9C0 File Offset: 0x000D9BC0
		private void SwitchBetweenAgents()
		{
			bool flag = !this._championIsActive && this._summoned;
			if (flag)
			{
				this.ShiftControllerToChampion();
			}
			else
			{
				this.ShiftControllerToCaster();
			}
		}

		// Token: 0x04000E25 RID: 3621
		private MissionCameraFadeView _cameraView;

		// Token: 0x04000E26 RID: 3622
		private Agent _champion;

		// Token: 0x04000E27 RID: 3623
		private bool _championIsActive;

		// Token: 0x04000E28 RID: 3624
		private bool _isDisabled;

		// Token: 0x04000E29 RID: 3625
		private bool _isHideOutMission;

		// Token: 0x04000E2A RID: 3626
		private bool _summoned;

		// Token: 0x04000E2B RID: 3627
		private GameKey _specialMoveKey;

		// Token: 0x04000E2C RID: 3628
		private string _summonedChampionId;

		// Token: 0x04000E2D RID: 3629
		private Vec3 _targetPosition;
	}
}
