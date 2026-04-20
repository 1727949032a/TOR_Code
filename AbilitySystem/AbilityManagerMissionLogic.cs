using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.SpellCasting;
using TOR_Core.Battle.CrosshairMissionBehavior;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.Crosshairs;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Missions;
using TOR_Core.Models;
using TOR_Core.Quests;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D7 RID: 727
	public class AbilityManagerMissionLogic : MissionLogic
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600182B RID: 6187 RVA: 0x000D16EC File Offset: 0x000CF8EC
		// (remove) Token: 0x0600182C RID: 6188 RVA: 0x000D1724 File Offset: 0x000CF924
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event AbilityManagerMissionLogic.OnHideOutBossFightInit OnInitHideOutBossFight;

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x000D175C File Offset: 0x000CF95C
		private static ActionIndexCache IdleAnimation
		{
			get
			{
				bool flag = AbilityManagerMissionLogic._idleAnimation == null;
				if (flag)
				{
					AbilityManagerMissionLogic._idleAnimation = new ActionIndexCache?(ActionIndexCache.Create("act_spellcasting_idle"));
				}
				return AbilityManagerMissionLogic._idleAnimation.Value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x000D179D File Offset: 0x000CF99D
		public AbilityModeState CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x000D17A5 File Offset: 0x000CF9A5
		public bool ShouldSuppressCombatActions
		{
			get
			{
				return this.CurrentState == AbilityModeState.Targeting || this.CurrentState == AbilityModeState.Casting || this._disableCombatActionsAfterCast;
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x000D17C2 File Offset: 0x000CF9C2
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.Mission.OnItemPickUp += this.OnItemPickup;
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000D17E4 File Offset: 0x000CF9E4
		public void InitHideOutBossFight()
		{
			AbilityManagerMissionLogic.OnHideOutBossFightInit onInitHideOutBossFight = this.OnInitHideOutBossFight;
			if (onInitHideOutBossFight != null)
			{
				onInitHideOutBossFight();
			}
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000D17FC File Offset: 0x000CF9FC
		public override void EarlyStart()
		{
			base.EarlyStart();
			this._hasAppliedStartingPerkEffects = false;
			this.OnInitHideOutBossFight = null;
			this._abilityView = Mission.Current.GetMissionBehavior<AbilityHUDMissionView>();
			Game.Current.EventManager.RegisterEvent<MissionPlayerToggledOrderViewEvent>(new Action<MissionPlayerToggledOrderViewEvent>(this.OnPlayerToggleOrder));
			this._quickCastMenuKey = HotKeyManager.GetCategory("TORGameKeyContext").GetGameKey(111);
			this._quickCast = HotKeyManager.GetCategory("TORGameKeyContext").GetGameKey(112);
			this._specialMoveKey = HotKeyManager.GetCategory("TORGameKeyContext").GetGameKey(113);
			TORSummonHelper.ResetInitialSpawnedTroopCount();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<MissionAgentSpawnLogic>();
			bool flag = this._missionAgentSpawnLogic != null;
			if (flag)
			{
				this._missionAgentSpawnLogic.OnInitialTroopsSpawned += this.OnInitialTroopsSpawned;
			}
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x000D18D0 File Offset: 0x000CFAD0
		public override void OnPreMissionTick(float dt)
		{
			this.ProcessPendingSpellSessions();
			TriggeredEffect.ProcessPendingDisposals(Mission.Current.CurrentTime);
			this._elapsedTimeSinceLastActivation += dt;
			bool flag = this._disableCombatActionsAfterCast && this._elapsedTimeSinceLastActivation > this._lastActivationDeltaTime + this._disableCombatActionsDuration;
			if (flag)
			{
				this._disableCombatActionsAfterCast = false;
			}
			bool flag2 = !this._hasInitializedForMainAgent;
			if (flag2)
			{
				bool flag3 = Agent.Main != null;
				if (flag3)
				{
					this._abilityComponent = Agent.Main.GetComponent<AbilityComponent>();
					this.SetUpCastStanceParticles();
					bool flag4 = !this._hasAppliedStartingPerkEffects;
					if (flag4)
					{
						this.AddPerkEffectsToStartingWindsOfMagic();
						this._hasAppliedStartingPerkEffects = true;
					}
					this._hasInitializedForMainAgent = true;
				}
			}
			else
			{
				bool flag5 = this._shouldSheathWeapon || this._shouldWieldWeapon;
				if (flag5)
				{
					this.UpdateWieldedItems();
				}
				bool flag6 = this.IsAbilityModeAvailableForMainAgent();
				if (flag6)
				{
					this.CheckIfMainAgentHasPendingActivation();
					this.HandleInput(dt);
					this.HandleAnimations();
				}
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000D19D0 File Offset: 0x000CFBD0
		public override void OnClearScene()
		{
			bool flag = this._missionAgentSpawnLogic != null;
			if (flag)
			{
				this._missionAgentSpawnLogic.OnInitialTroopsSpawned -= this.OnInitialTroopsSpawned;
				this._missionAgentSpawnLogic = null;
			}
			TORSummonHelper.ResetInitialSpawnedTroopCount();
			base.OnClearScene();
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x000D1A19 File Offset: 0x000CFC19
		private void OnInitialTroopsSpawned(BattleSideEnum battleSide, int numberOfTroopsSpawned)
		{
			TORSummonHelper.RegisterInitialTroopsSpawned(numberOfTroopsSpawned);
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x000D1A24 File Offset: 0x000CFC24
		private void CacheWieldedItemsForRestore()
		{
			bool shouldWieldWeapon = this._shouldWieldWeapon;
			if (!shouldWieldWeapon)
			{
				this._wieldOffHandStaff = false;
				this._mainHand = Agent.Main.GetPrimaryWieldedItemIndex();
				this._offHand = Agent.Main.GetOffhandWieldedItemIndex();
			}
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x000D1A68 File Offset: 0x000CFC68
		private static bool ShouldKeepOffhandStaffWielded(MissionWeapon offhandWeapon)
		{
			bool isEmpty = offhandWeapon.IsEmpty;
			return !isEmpty && offhandWeapon.Item.StringId.IndexOf("staff", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
		private void EnableTargetingMode()
		{
			this.CacheWieldedItemsForRestore();
			this._currentState = AbilityModeState.Targeting;
			MissionScreen missionScreen = this._abilityView.MissionScreen;
			if (missionScreen != null)
			{
				missionScreen.UnregisterRadialMenuObject(this._abilityView);
			}
			this.ChangeKeyBindings();
			this.SlowDownTime(true);
			this.SwitchOffhandStanceForStaffs();
			bool flag = this._abilityComponent.CurrentAbility.Template.AbilityType == AbilityType.Spell || this._abilityComponent.CurrentAbility.Template.AbilityType == AbilityType.Prayer;
			if (flag)
			{
				this._shouldSheathWeapon = true;
				this._shouldPlayIdleCastStanceAnim = true;
				ItemTraitAgentComponent component = Agent.Main.GetComponent<ItemTraitAgentComponent>();
				if (component != null)
				{
					component.EnableAllParticles(false);
				}
				this.EnableCastStanceParticles(true);
			}
			else
			{
				this._shouldSheathWeapon = false;
				this._shouldPlayIdleCastStanceAnim = false;
			}
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x000D1B70 File Offset: 0x000CFD70
		private void SwitchOffhandStanceForStaffs()
		{
			this._wieldOffHandStaff = AbilityManagerMissionLogic.ShouldKeepOffhandStaffWielded(Agent.Main.WieldedOffhandWeapon);
			AbilityManagerMissionLogic._idleAnimation = new ActionIndexCache?(this._wieldOffHandStaff ? ActionIndexCache.Create("act_ready_continue_throwing_axe_with_handshield") : ActionIndexCache.Create("act_spellcasting_idle"));
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x000D1BB0 File Offset: 0x000CFDB0
		private void EnableQuickSelectionMenuMode()
		{
			this._currentState = AbilityModeState.QuickMenuSelection;
			MissionScreen missionScreen = this._abilityView.MissionScreen;
			if (missionScreen != null)
			{
				missionScreen.RegisterRadialMenuObject<AbilityHUDMissionView>(this._abilityView);
			}
			this.CacheWieldedItemsForRestore();
			this.ChangeKeyBindings();
			this.SlowDownTime(true);
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x000D1BF0 File Offset: 0x000CFDF0
		private void SlowDownTime(bool enable)
		{
			float num;
			bool requestedTimeSpeed = Mission.Current.GetRequestedTimeSpeed(this._timeRequestID, out num);
			bool flag = requestedTimeSpeed && !enable;
			if (flag)
			{
				Mission.Current.RemoveTimeSpeedRequest(this._timeRequestID);
			}
			else
			{
				bool flag2 = !requestedTimeSpeed && enable;
				if (flag2)
				{
					Mission.TimeSpeedRequest timeSpeedRequest = new Mission.TimeSpeedRequest(0.3f, this._timeRequestID);
					this._timeRequestID = timeSpeedRequest.RequestID;
					Mission.Current.AddTimeSpeedRequest(timeSpeedRequest);
				}
			}
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000D1C6C File Offset: 0x000CFE6C
		private void DisableAbilityMode(bool isTakingNewWeapon, TextObject errorMessage)
		{
			if (isTakingNewWeapon)
			{
				this._mainHand = EquipmentIndex.None;
				this._offHand = EquipmentIndex.None;
			}
			else
			{
				Agent main = Agent.Main;
				EquipmentIndex equipmentIndex = ((main != null) ? main.GetPrimaryWieldedItemIndex() : EquipmentIndex.None);
				Agent main2 = Agent.Main;
				EquipmentIndex equipmentIndex2 = ((main2 != null) ? main2.GetOffhandWieldedItemIndex() : EquipmentIndex.None);
				bool flag = this._mainHand != EquipmentIndex.None && equipmentIndex != this._mainHand;
				bool flag2 = !this._wieldOffHandStaff && this._offHand != EquipmentIndex.None && equipmentIndex2 != this._offHand;
				this._shouldWieldWeapon = flag || flag2;
			}
			this._currentState = AbilityModeState.Off;
			bool flag3 = this._abilityComponent != null;
			if (flag3)
			{
				this._abilityComponent.LastCastWasQuickCast = false;
			}
			this.ChangeKeyBindings();
			this.SlowDownTime(false);
			MissionScreen missionScreen = this._abilityView.MissionScreen;
			if (missionScreen != null)
			{
				missionScreen.UnregisterRadialMenuObject(this._abilityView);
			}
			ItemTraitAgentComponent component = Agent.Main.GetComponent<ItemTraitAgentComponent>();
			if (component != null)
			{
				component.EnableAllParticles(true);
			}
			this.EnableCastStanceParticles(false);
			bool flag4 = errorMessage != null;
			if (flag4)
			{
				this._abilityView.DisplayErrorMessage(errorMessage.ToString());
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000D1D90 File Offset: 0x000CFF90
		private void ClearMainAgentAbilityStateAfterRemoval()
		{
			this._shouldSheathWeapon = false;
			this._shouldWieldWeapon = false;
			this._shouldPlayIdleCastStanceAnim = false;
			this._disableCombatActionsAfterCast = false;
			this._elapsedTimeSinceLastActivation = 0f;
			this._wieldOffHandStaff = false;
			this._mainHand = EquipmentIndex.None;
			this._offHand = EquipmentIndex.None;
			this._currentState = AbilityModeState.Off;
			bool flag = this._abilityComponent != null;
			if (flag)
			{
				this._abilityComponent.LastCastWasQuickCast = false;
			}
			this.SlowDownTime(false);
			AbilityHUDMissionView abilityView = this._abilityView;
			if (abilityView != null)
			{
				MissionScreen missionScreen = abilityView.MissionScreen;
				if (missionScreen != null)
				{
					missionScreen.UnregisterRadialMenuObject(this._abilityView);
				}
			}
			this.EnableCastStanceParticles(false);
			this.BindWeaponKeys();
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000D1E38 File Offset: 0x000D0038
		internal void OnCastStart(Ability ability, Agent agent)
		{
			bool flag = agent == Agent.Main;
			if (flag)
			{
				this._currentState = AbilityModeState.Casting;
				this.SlowDownTime(false);
			}
			bool flag2 = agent.GetHero().HasAnyCareer();
			if (flag2)
			{
				Hero hero = agent.GetHero();
				List<string> allCareerChoices = hero.GetAllCareerChoices();
				bool flag3 = allCareerChoices.Contains("SecretsOfTheGrailPassive3");
				if (flag3)
				{
					bool flag4 = ability.Template.AbilityType == AbilityType.Prayer;
					if (flag4)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("SecretsOfTheGrailPassive3");
						bool flag5 = choice != null;
						if (flag5)
						{
							float num = MBRandom.RandomFloatRanged(0f, 1f);
							bool flag6 = num < choice.GetPassiveValue();
							if (flag6)
							{
								hero.AddWindsOfMagic(10f);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000D1EF8 File Offset: 0x000D00F8
		internal void OnCastComplete(Ability ability, Agent agent)
		{
			bool flag = ability is ItemBoundAbility && ability.Template.AbilityEffectType == AbilityEffectType.ArtilleryPlacement && ability.Template.StringID != "AnvilOfDoomSpawner";
			if (flag)
			{
				bool flag2 = this._artillerySlots.ContainsKey(agent.Team);
				if (flag2)
				{
					Dictionary<Team, int> artillerySlots = this._artillerySlots;
					Team team = agent.Team;
					int num = artillerySlots[team];
					artillerySlots[team] = num - 1;
				}
			}
			bool flag3 = agent == Agent.Main;
			if (flag3)
			{
				bool flag4 = this.CurrentState == AbilityModeState.Casting;
				if (flag4)
				{
					this.DisableAbilityMode(false, null);
				}
				bool flag5 = Game.Current.GameType is Campaign;
				if (flag5)
				{
					SpecializeLoreQuest currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<SpecializeLoreQuest>();
					if (currentActiveIfExists != null)
					{
						currentActiveIfExists.IncrementCast();
					}
				}
			}
			bool flag6 = agent.IsHero && Game.Current.GameType is Campaign;
			if (flag6)
			{
				Hero hero = agent.GetHero();
				TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
				bool flag7 = abilityModel != null && hero != null;
				if (flag7)
				{
					SkillObject relevantSkillForAbility = abilityModel.GetRelevantSkillForAbility(ability.Template);
					bool flag8 = relevantSkillForAbility != null;
					if (flag8)
					{
						int skillXpForCastingAbility = abilityModel.GetSkillXpForCastingAbility(ability.Template);
						hero.AddSkillXp(relevantSkillForAbility, (float)skillXpForCastingAbility);
					}
				}
			}
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x000D2054 File Offset: 0x000D0254
		private void HandleInput(float dt)
		{
			bool flag = Input.IsKeyDown(InputKey.Tab);
			if (!flag)
			{
				bool flag2 = this._currentState == AbilityModeState.QuickMenuSelection || this._currentState == AbilityModeState.Targeting;
				if (flag2)
				{
					bool flag3 = Input.IsKeyPressed(InputKey.RightMouseButton);
					if (flag3)
					{
						this.DisableAbilityMode(false, null);
						return;
					}
				}
				switch (this._currentState)
				{
				case AbilityModeState.Off:
				{
					bool flag4 = Input.IsKeyPressed(InputKey.RightMouseButton) || Input.IsKeyPressed(InputKey.LeftMouseButton);
					if (flag4)
					{
						bool flag5 = this._abilityComponent.CareerAbility != null && this._abilityComponent.CareerAbility.IsActive;
						if (flag5)
						{
							this._abilityComponent.OnInterrupt();
						}
					}
					else
					{
						bool flag6 = Input.IsKeyPressed(this._quickCastMenuKey.KeyboardKey.InputKey) || Input.IsKeyPressed(this._quickCastMenuKey.ControllerKey.InputKey);
						if (flag6)
						{
							this.EnableQuickSelectionMenuMode();
						}
						else
						{
							bool flag7 = Input.IsKeyPressed(this._specialMoveKey.KeyboardKey.InputKey) || Input.IsKeyPressed(this._specialMoveKey.ControllerKey.InputKey);
							if (flag7)
							{
								TextObject textObject = new TextObject("Error Casting Career Ability", null);
								bool flag8 = this._abilityComponent.CareerAbility != null && !this._abilityComponent.CareerAbility.IsDisabled(Agent.Main, out textObject) && this.IsSniperScopeDisabled();
								if (flag8)
								{
									this._abilityComponent.SelectAbility(this._abilityComponent.CareerAbility);
									bool requiresTargeting = this._abilityComponent.CurrentAbility.RequiresTargeting;
									if (requiresTargeting)
									{
										this.EnableTargetingMode();
									}
									else
									{
										this.CacheWieldedItemsForRestore();
										TextObject textObject2;
										bool flag9 = !Agent.Main.TryCastCurrentAbility(out textObject2);
										if (flag9)
										{
											this.DisableAbilityMode(false, textObject2);
										}
										else
										{
											this._lastActivationDeltaTime = dt;
											this._elapsedTimeSinceLastActivation = 0f;
											this._disableCombatActionsAfterCast = true;
										}
									}
								}
								else
								{
									this._abilityView.DisplayErrorMessage(textObject.ToString());
								}
							}
							else
							{
								bool flag10 = Input.IsKeyPressed(this._quickCast.KeyboardKey.InputKey) || Input.IsKeyPressed(this._quickCast.ControllerKey.InputKey);
								if (flag10)
								{
									TextObject textObject3;
									bool flag11 = this._abilityComponent.CurrentAbility != null && !this._abilityComponent.CurrentAbility.IsDisabled(Agent.Main, out textObject3) && this.IsSniperScopeDisabled();
									if (flag11)
									{
										this.CacheWieldedItemsForRestore();
										this._abilityComponent.LastCastWasQuickCast = true;
										TextObject textObject4;
										bool flag12 = !Agent.Main.TryCastCurrentAbility(out textObject4);
										if (flag12)
										{
											this.DisableAbilityMode(false, textObject4);
										}
									}
								}
							}
						}
					}
					break;
				}
				case AbilityModeState.QuickMenuSelection:
				{
					bool flag13 = !Input.IsKeyDown(this._quickCastMenuKey.KeyboardKey.InputKey) && !Input.IsKeyDown(this._quickCastMenuKey.ControllerKey.InputKey);
					if (flag13)
					{
						TextObject textObject5;
						bool flag14 = this._abilityComponent.CurrentAbility.IsDisabled(Agent.Main, out textObject5);
						if (flag14)
						{
							this.DisableAbilityMode(false, textObject5);
						}
						else
						{
							bool requiresTargeting2 = this._abilityComponent.CurrentAbility.RequiresTargeting;
							if (requiresTargeting2)
							{
								this.EnableTargetingMode();
							}
							else
							{
								this.CacheWieldedItemsForRestore();
								bool flag15 = !Agent.Main.TryCastCurrentAbility(out textObject5);
								if (flag15)
								{
									this.DisableAbilityMode(false, textObject5);
								}
								else
								{
									this._lastActivationDeltaTime = dt;
									this._elapsedTimeSinceLastActivation = 0f;
									this._disableCombatActionsAfterCast = true;
								}
							}
						}
					}
					break;
				}
				case AbilityModeState.Targeting:
				{
					bool flag16 = Input.IsKeyPressed(InputKey.LeftMouseButton);
					if (flag16)
					{
						bool flag17 = this._abilityComponent.CurrentAbility.Crosshair == null || !this._abilityComponent.CurrentAbility.Crosshair.IsVisible || (this._abilityComponent.CurrentAbility.Crosshair.CrosshairType == CrosshairType.SingleTarget && !((SingleTargetCrosshair)this._abilityComponent.CurrentAbility.Crosshair).IsTargetLocked);
						bool flag18 = !flag17;
						if (flag18)
						{
							TextObject textObject6;
							bool flag19 = !Agent.Main.TryCastCurrentAbility(out textObject6);
							if (flag19)
							{
								this.DisableAbilityMode(false, textObject6);
							}
							else
							{
								this._lastActivationDeltaTime = dt;
								this._elapsedTimeSinceLastActivation = 0f;
								this._disableCombatActionsAfterCast = true;
							}
						}
					}
					else
					{
						bool flag20 = Input.IsKeyPressed(this._quickCastMenuKey.KeyboardKey.InputKey) || Input.IsKeyPressed(this._quickCastMenuKey.ControllerKey.InputKey);
						if (flag20)
						{
							this.EnableQuickSelectionMenuMode();
						}
					}
					break;
				}
				}
			}
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000D2514 File Offset: 0x000D0714
		private void CheckIfMainAgentHasPendingActivation()
		{
			bool isActivationPending = this._abilityComponent.CurrentAbility.IsActivationPending;
			if (isActivationPending)
			{
				this._abilityComponent.CurrentAbility.ActivateAbility(Agent.Main);
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000D254C File Offset: 0x000D074C
		private void HandleAnimations()
		{
			bool flag = this.CurrentState > AbilityModeState.Off;
			if (flag)
			{
				ActionIndexCache currentAction = Agent.Main.GetCurrentAction(1);
				bool flag2;
				if (this.CurrentState == AbilityModeState.Targeting && this._shouldPlayIdleCastStanceAnim)
				{
					ActionIndexCache actionIndexCache = currentAction;
					ActionIndexCache? idleAnimation = AbilityManagerMissionLogic._idleAnimation;
					flag2 = actionIndexCache != idleAnimation;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					Agent main = Agent.Main;
					int num = 1;
					ActionIndexCache actionIndexCache = AbilityManagerMissionLogic.IdleAnimation;
					main.SetActionChannel(num, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				}
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x000D25EC File Offset: 0x000D07EC
		private void UpdateWieldedItems()
		{
			bool flag = Agent.Main == null || !Agent.Main.IsActive();
			if (flag)
			{
				this.ClearMainAgentAbilityStateAfterRemoval();
			}
			else
			{
				bool flag2 = this._currentState == AbilityModeState.Targeting && this._shouldSheathWeapon;
				if (flag2)
				{
					bool flag3 = Agent.Main.GetPrimaryWieldedItemIndex() != EquipmentIndex.None;
					if (flag3)
					{
						Agent.Main.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.WithAnimation);
						return;
					}
					bool flag4 = Agent.Main.GetOffhandWieldedItemIndex() != EquipmentIndex.None;
					if (flag4)
					{
						bool flag5 = !AbilityManagerMissionLogic.ShouldKeepOffhandStaffWielded(Agent.Main.WieldedOffhandWeapon);
						if (flag5)
						{
							Agent.Main.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.WithAnimation);
							return;
						}
					}
					this._shouldSheathWeapon = false;
				}
				bool flag6 = this._currentState == AbilityModeState.Off && this._shouldWieldWeapon;
				if (flag6)
				{
					bool disableCombatActionsAfterCast = this._disableCombatActionsAfterCast;
					if (!disableCombatActionsAfterCast)
					{
						EquipmentIndex primaryWieldedItemIndex = Agent.Main.GetPrimaryWieldedItemIndex();
						EquipmentIndex offhandWieldedItemIndex = Agent.Main.GetOffhandWieldedItemIndex();
						bool flag7 = this._mainHand == EquipmentIndex.None || primaryWieldedItemIndex == this._mainHand;
						bool flag8 = this._wieldOffHandStaff || this._offHand == EquipmentIndex.None || offhandWieldedItemIndex == this._offHand;
						bool flag9 = flag7 && flag8;
						if (flag9)
						{
							this._shouldWieldWeapon = false;
						}
						else
						{
							bool flag10 = this._mainHand != EquipmentIndex.None && !flag7;
							if (flag10)
							{
								Agent.Main.TryToWieldWeaponInSlot(this._mainHand, Agent.WeaponWieldActionType.WithAnimation, false);
							}
							else
							{
								bool flag11 = !this._wieldOffHandStaff && this._offHand != EquipmentIndex.None && !flag8;
								if (flag11)
								{
									Agent.Main.TryToWieldWeaponInSlot(this._offHand, Agent.WeaponWieldActionType.WithAnimation, false);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x000D27A0 File Offset: 0x000D09A0
		public int GetArtillerySlotsLeftForTeam(Team team)
		{
			int num;
			this._artillerySlots.TryGetValue(team, out num);
			return num;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x000D27C2 File Offset: 0x000D09C2
		public override void OnTeamDeployed(Team team)
		{
			this.InitTeam(team);
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000D27D0 File Offset: 0x000D09D0
		private void InitTeam(Team team)
		{
			bool flag = team == null || team.TeamAgents.IsEmpty<Agent>();
			if (!flag)
			{
				bool flag2 = team.Side == BattleSideEnum.Attacker && this._attackerSummoningCombatant == null;
				if (flag2)
				{
					BasicCultureObject basicCultureObject = ((team.Leader == null) ? team.TeamAgents.FirstOrDefault<Agent>().Character.Culture : team.Leader.Character.Culture);
					this._attackerSummoningCombatant = new SummonedCombatant(team, basicCultureObject);
				}
				else
				{
					bool flag3 = team.Side == BattleSideEnum.Defender && this._defenderSummoningCombatant == null;
					if (flag3)
					{
						BasicCultureObject basicCultureObject2 = ((team.Leader == null) ? team.TeamAgents.FirstOrDefault<Agent>().Character.Culture : team.Leader.Character.Culture);
						this._defenderSummoningCombatant = new SummonedCombatant(team, basicCultureObject2);
					}
				}
				this.RefreshMaxArtilleryCountForTeam(team);
			}
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000D28B4 File Offset: 0x000D0AB4
		private void RefreshMaxArtilleryCountForTeam(Team team)
		{
			bool flag = this._artillerySlots.ContainsKey(team);
			if (flag)
			{
				this._artillerySlots[team] = 0;
				foreach (Agent agent in team.TeamAgents)
				{
					bool flag2 = agent.CanPlaceArtillery() || (agent.IsHero && agent.HasAttribute("EngineerCompanion"));
					if (flag2)
					{
						Dictionary<Team, int> artillerySlots = this._artillerySlots;
						artillerySlots[team] += agent.GetPlaceableArtilleryCount();
					}
				}
			}
			else
			{
				this._artillerySlots.Add(team, 0);
				this.RefreshMaxArtilleryCountForTeam(team);
			}
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000D2990 File Offset: 0x000D0B90
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			bool flag = missionResult.PlayerDefeated || missionResult.PlayerVictory;
			if (flag)
			{
				this.FinalizeAllPendingSessions();
				AgentReadOnlyList agents = Mission.Current.Agents;
				foreach (Agent agent in agents)
				{
					bool flag2 = agent.IsMainAgent && agent.IsActive();
					if (flag2)
					{
						this.DisableAbilityMode(true, null);
					}
					AbilityComponent component = agent.GetComponent<AbilityComponent>();
					bool flag3 = component != null;
					if (flag3)
					{
						List<Ability> knownAbilitySystem = component.KnownAbilitySystem;
						foreach (Ability ability in knownAbilitySystem)
						{
							ability.DeactivateAbility();
						}
					}
					StatusEffectComponent component2 = agent.GetComponent<StatusEffectComponent>();
					if (component2 != null)
					{
						component2.Dispose();
					}
				}
			}
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x000D2AAC File Offset: 0x000D0CAC
		protected override void OnEndMission()
		{
			base.OnEndMission();
			bool flag = this._missionAgentSpawnLogic != null;
			if (flag)
			{
				this._missionAgentSpawnLogic.OnInitialTroopsSpawned -= this.OnInitialTroopsSpawned;
				this._missionAgentSpawnLogic = null;
			}
			TORSummonHelper.ResetInitialSpawnedTroopCount();
			this.BindWeaponKeys();
			base.Mission.OnItemPickUp -= this.OnItemPickup;
			TriggeredEffect.ClearPendingDisposals(Mission.Current.CurrentTime);
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x000D2B24 File Offset: 0x000D0D24
		public override void OnAgentCreated(Agent agent)
		{
			bool flag = this.IsCastingMission();
			if (flag)
			{
				bool flag2 = agent.IsAbilityUser();
				if (flag2)
				{
					AbilityComponent abilityComponent = new AbilityComponent(agent);
					agent.AddComponent(abilityComponent);
					bool flag3 = agent.IsAIControlled && abilityComponent.KnownAbilitySystem.Count > 0;
					if (flag3)
					{
						agent.AddComponent(new WizardAIComponent(agent));
					}
				}
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x000D2B88 File Offset: 0x000D0D88
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = affectedAgent == Agent.Main;
			if (flag)
			{
				this.ClearMainAgentAbilityStateAfterRemoval();
			}
			bool flag2 = CareerHelper.IsValidCareerMissionInteractionBetweenAgents(affectorAgent, affectedAgent);
			if (flag2)
			{
				AttackTypeMask attackTypeMask = TORDamageHelper.DetermineMask(blow);
				CareerHelper.ApplyCareerAbilityCharge(1, ChargeType.NumberOfKills, attackTypeMask, affectorAgent, affectedAgent, default(AttackCollisionData));
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x000D2BD4 File Offset: 0x000D0DD4
		public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
			bool flag = CareerHelper.IsValidCareerMissionInteractionBetweenAgents(affectorAgent, affectedAgent);
			if (flag)
			{
				AttackTypeMask attackTypeMask = TORDamageHelper.DetermineMask(blow);
				CareerHelper.ApplyCareerAbilityCharge(blow.InflictedDamage, ChargeType.DamageDone, attackTypeMask, affectorAgent, affectedAgent, attackCollisionData);
				CareerHelper.ApplyCareerAbilityCharge(blow.InflictedDamage, ChargeType.DamageTaken, attackTypeMask, affectorAgent, affectedAgent, attackCollisionData);
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x000D2C2C File Offset: 0x000D0E2C
		protected override void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
			bool flag = agent.Controller == AgentControllerType.Player;
			if (flag)
			{
				this._hasInitializedForMainAgent = false;
			}
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000D2C50 File Offset: 0x000D0E50
		private bool IsSniperScopeDisabled()
		{
			CustomCrosshairMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<CustomCrosshairMissionBehavior>();
			bool flag = missionBehavior == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = missionBehavior.CurrentCrosshair is SniperScope;
				flag2 = !flag3 || !missionBehavior.CurrentCrosshair.IsVisible;
			}
			return flag2;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x000D2CA0 File Offset: 0x000D0EA0
		public bool IsCastingMission()
		{
			bool flag = base.Mission.GetMissionBehavior<TrollCaveMissionController>() != null;
			return flag || (!base.Mission.IsFriendlyMission && base.Mission.CombatType != Mission.MissionCombatType.ArenaCombat && base.Mission.CombatType != Mission.MissionCombatType.NoCombat);
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x000D2CF8 File Offset: 0x000D0EF8
		private bool IsAbilityModeAvailableForMainAgent()
		{
			return Agent.Main != null && Agent.Main.IsActive() && !ScreenManager.GetMouseVisibility() && this.IsCastingMission() && !base.Mission.IsInPhotoMode && !base.Mission.IsOrderMenuOpen && (base.Mission.Mode == MissionMode.Battle || base.Mission.Mode == MissionMode.Stealth) && this._abilityComponent != null && this._abilityComponent.CurrentAbility != null;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000D2D7C File Offset: 0x000D0F7C
		private void EnableCastStanceParticles(bool enable)
		{
			bool flag = this._psys != null;
			if (flag)
			{
				bool wieldOffHandStaff = this._wieldOffHandStaff;
				if (wieldOffHandStaff)
				{
					this._psys[0].SetEnable(enable);
				}
				else
				{
					foreach (ParticleSystem particleSystem in this._psys)
					{
						if (particleSystem != null)
						{
							particleSystem.SetEnable(enable);
						}
					}
				}
			}
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x000D2DE4 File Offset: 0x000D0FE4
		private void ChangeKeyBindings()
		{
			bool flag = this._abilityComponent != null && this._currentState > AbilityModeState.Off;
			if (flag)
			{
				this.UnbindWeaponKeys();
			}
			else
			{
				this.BindWeaponKeys();
			}
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x000D2E20 File Offset: 0x000D1020
		private void BindWeaponKeys()
		{
			this._keyContext.GetGameKey(11).KeyboardKey.ChangeKey(InputKey.MouseScrollUp);
			this._keyContext.GetGameKey(12).KeyboardKey.ChangeKey(InputKey.MouseScrollDown);
			this._keyContext.GetGameKey(18).KeyboardKey.ChangeKey(InputKey.Numpad1);
			this._keyContext.GetGameKey(19).KeyboardKey.ChangeKey(InputKey.Numpad2);
			this._keyContext.GetGameKey(20).KeyboardKey.ChangeKey(InputKey.Numpad3);
			this._keyContext.GetGameKey(21).KeyboardKey.ChangeKey(InputKey.Numpad4);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000D2ED0 File Offset: 0x000D10D0
		private void UnbindWeaponKeys()
		{
			this._keyContext.GetGameKey(11).KeyboardKey.ChangeKey(InputKey.Invalid);
			this._keyContext.GetGameKey(12).KeyboardKey.ChangeKey(InputKey.Invalid);
			this._keyContext.GetGameKey(18).KeyboardKey.ChangeKey(InputKey.Invalid);
			this._keyContext.GetGameKey(19).KeyboardKey.ChangeKey(InputKey.Invalid);
			this._keyContext.GetGameKey(20).KeyboardKey.ChangeKey(InputKey.Invalid);
			this._keyContext.GetGameKey(21).KeyboardKey.ChangeKey(InputKey.Invalid);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000D2F74 File Offset: 0x000D1174
		private void OnItemPickup(Agent agent, SpawnedItemEntity item)
		{
			bool flag = agent == Agent.Main;
			if (flag)
			{
				this.DisableAbilityMode(true, null);
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000D2F98 File Offset: 0x000D1198
		public SummonedCombatant GetSummoningCombatant(Team team)
		{
			bool flag = this._attackerSummoningCombatant == null || this._defenderSummoningCombatant == null;
			if (flag)
			{
				this.InitTeam(Mission.Current.Teams.Attacker);
				this.InitTeam(Mission.Current.Teams.Defender);
			}
			SummonedCombatant summonedCombatant = ((team.Side == BattleSideEnum.Attacker) ? this._attackerSummoningCombatant : ((team.Side == BattleSideEnum.Defender) ? this._defenderSummoningCombatant : null));
			if (summonedCombatant == null)
			{
				throw new NullReferenceException(string.Format("Summoning combatant for team: {0} is null!", team.Side));
			}
			return summonedCombatant;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000D3034 File Offset: 0x000D1234
		private void SetUpCastStanceParticles()
		{
			bool flag = this._abilityComponent != null;
			if (flag)
			{
				this._psys = new ParticleSystem[2];
				GameEntity gameEntity;
				this._psys[0] = TORParticleSystem.ApplyParticleToAgentBone(Agent.Main, this._castingStanceParticleName, Game.Current.DefaultMonster.MainHandItemBoneIndex, out gameEntity, 0f, default(Vec3));
				this._psys[1] = TORParticleSystem.ApplyParticleToAgentBone(Agent.Main, this._castingStanceParticleName, Game.Current.DefaultMonster.OffHandItemBoneIndex, out gameEntity, 0f, default(Vec3));
				this.EnableCastStanceParticles(false);
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000D30D8 File Offset: 0x000D12D8
		private void AddPerkEffectsToStartingWindsOfMagic()
		{
			bool flag = !this.IsCastingMission();
			if (!flag)
			{
				Game game = Game.Current;
				bool flag2 = !(((game != null) ? game.GameType : null) is Campaign);
				if (!flag2)
				{
					MobileParty mainParty = Campaign.Current.MainParty;
					MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
					bool flag3 = playerMapEvent == null || AbilityManagerMissionLogic._lastCatalystGrantedMapEvent != playerMapEvent;
					MBList<TroopRosterElement> troopRoster = mainParty.MemberRoster.GetTroopRoster();
					for (int i = 0; i < troopRoster.Count; i++)
					{
						TroopRosterElement troopRosterElement = troopRoster[i];
						bool flag4 = !troopRosterElement.Character.IsHero;
						if (!flag4)
						{
							Hero heroObject = troopRosterElement.Character.HeroObject;
							HeroExtendedInfo extendedInfo = heroObject.GetExtendedInfo();
							bool flag5 = extendedInfo == null;
							if (!flag5)
							{
								bool flag6 = heroObject.GetPerkValue(TORPerks.Spellcraft.Improvision) && extendedInfo.GetCustomResourceValue("WindsOfMagic") < TORPerks.Spellcraft.Improvision.PrimaryBonus;
								if (flag6)
								{
									extendedInfo.SetCustomResourceValue("WindsOfMagic", TORPerks.Spellcraft.Improvision.PrimaryBonus);
								}
								bool flag7 = flag3 && heroObject.GetPerkValue(TORPerks.Spellcraft.Catalyst);
								if (flag7)
								{
									int num = 0;
									for (int j = 0; j < 12; j++)
									{
										ItemObject item = heroObject.BattleEquipment.GetEquipmentFromSlot((EquipmentIndex)j).Item;
										bool flag8 = item != null && item.IsMagicalItem();
										if (flag8)
										{
											num++;
										}
									}
									bool flag9 = num > 0;
									if (flag9)
									{
										extendedInfo.AddCustomResource("WindsOfMagic", (float)num * TORPerks.Spellcraft.Catalyst.PrimaryBonus);
									}
								}
							}
						}
					}
					bool flag10 = flag3 && playerMapEvent != null;
					if (flag10)
					{
						AbilityManagerMissionLogic._lastCatalystGrantedMapEvent = playerMapEvent;
					}
					Agent main = Agent.Main;
					Hero hero = ((main != null) ? main.GetHero() : null);
					bool flag11 = hero != null && hero.HasAnyCareer();
					if (flag11)
					{
						AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
						if (component != null)
						{
							component.SetIntialPrayerCoolDown();
						}
					}
				}
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000D32F0 File Offset: 0x000D14F0
		private void OnPlayerToggleOrder(MissionPlayerToggledOrderViewEvent @event)
		{
			bool isOrderEnabled = @event.IsOrderEnabled;
			if (isOrderEnabled)
			{
				bool flag = this._currentState == AbilityModeState.Targeting || this._currentState == AbilityModeState.QuickMenuSelection;
				if (flag)
				{
					this.DisableAbilityMode(false, null);
				}
			}
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x000D3330 File Offset: 0x000D1530
		public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = affectedAgent == Agent.Main;
			if (flag)
			{
				this.SlowDownTime(false);
			}
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x000D3354 File Offset: 0x000D1554
		public int CreateSpellSession(Agent caster, AbilityTemplate abilityTemplate)
		{
			int nextCastId = this._nextCastId;
			this._nextCastId = nextCastId + 1;
			int num = nextCastId;
			SpellCastSession spellCastSession = new SpellCastSession(num, caster, abilityTemplate);
			this._activeSpellSessions[num] = spellCastSession;
			return num;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x000D3390 File Offset: 0x000D1590
		public void BookSpellDamage(int castId, Agent victim, int damageDealt, int damageAbsorbed, DamageType damageType)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.BookDamage(victim, damageDealt, damageAbsorbed, damageType);
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x000D33C0 File Offset: 0x000D15C0
		public void BookSpellHealing(int castId, Agent target, int healingDone)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.BookHealing(target, healingDone);
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x000D33EC File Offset: 0x000D15EC
		public void BookSpellKill(int castId, Agent victim)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.BookKill(victim);
			}
			else
			{
				SpellCastSession spellCastSession2 = this._pendingCollectSessions.Find((SpellCastSession s) => s.CastID == castId);
				if (spellCastSession2 != null)
				{
					spellCastSession2.BookKill(victim);
				}
			}
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000D3450 File Offset: 0x000D1650
		public void RecordSpellTick(int castId)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.RecordTick();
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x000D347C File Offset: 0x000D167C
		public void BookSpellStatusEffect(int castId, Agent target)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.BookStatusEffect(target);
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000D34A8 File Offset: 0x000D16A8
		public void ExtendSessionCollectTime(int castId, float duration)
		{
			SpellCastSession spellCastSession;
			bool flag = this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (flag)
			{
				spellCastSession.ExtendCollectTime(duration);
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000D34D4 File Offset: 0x000D16D4
		public void CollectSpellSession(int castId)
		{
			SpellCastSession spellCastSession;
			bool flag = !this._activeSpellSessions.TryGetValue(castId, out spellCastSession);
			if (!flag)
			{
				this._activeSpellSessions.Remove(castId);
				bool flag2 = !spellCastSession.IsReadyToCollect;
				if (flag2)
				{
					this._pendingCollectSessions.Add(spellCastSession);
				}
				else
				{
					this.FinalizeSession(spellCastSession);
				}
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000D352C File Offset: 0x000D172C
		private void ProcessPendingSpellSessions()
		{
			for (int i = this._pendingCollectSessions.Count - 1; i >= 0; i--)
			{
				SpellCastSession spellCastSession = this._pendingCollectSessions[i];
				bool isReadyToCollect = spellCastSession.IsReadyToCollect;
				if (isReadyToCollect)
				{
					this._pendingCollectSessions.RemoveAt(i);
					this.FinalizeSession(spellCastSession);
				}
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000D358C File Offset: 0x000D178C
		private void FinalizeAllPendingSessions()
		{
			foreach (SpellCastSession spellCastSession in this._activeSpellSessions.Values)
			{
				this.FinalizeSession(spellCastSession);
			}
			this._activeSpellSessions.Clear();
			foreach (SpellCastSession spellCastSession2 in this._pendingCollectSessions)
			{
				this.FinalizeSession(spellCastSession2);
			}
			this._pendingCollectSessions.Clear();
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000D364C File Offset: 0x000D184C
		private void FinalizeSession(SpellCastSession session)
		{
			bool flag = !session.HasData;
			if (!flag)
			{
				Agent caster = session.Caster;
				bool flag2 = caster == Agent.Main || caster.BelongsToMainParty();
				bool flag3 = flag2;
				if (flag3)
				{
					AbilityTemplate abilityTemplate = session.AbilityTemplate;
					string text;
					if (abilityTemplate == null)
					{
						text = null;
					}
					else
					{
						string name = abilityTemplate.Name;
						text = ((name != null) ? name.ToString() : null);
					}
					string text2 = text;
					bool flag4 = session.TotalDamageDealt > 0;
					if (flag4)
					{
						TORDamageDisplay.DisplayAggregateSpellDamage(session.PrimaryDamageType, session.TotalDamageDealt, session.AgentsDamagedCount, session.AgentsKilledCount, text2);
					}
					bool flag5 = session.TotalHealingDone > 0;
					if (flag5)
					{
						TORDamageDisplay.DisplayAggregateSpellHealing(session.TotalHealingDone, session.AgentsHealedCount, text2);
					}
					bool flag6 = session.TotalFriendlyFireDamage > 0;
					if (flag6)
					{
						TORDamageDisplay.DisplayAggregateSpellFriendlyFire(session.TotalFriendlyFireDamage, session.AgentsFriendlyFiredCount, session.AgentsFriendlyKilledCount, text2);
					}
				}
				bool flag7 = Game.Current.GameType is Campaign && session.CasterHero != null;
				if (flag7)
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					bool flag8 = abilityModel != null;
					if (flag8)
					{
						SkillObject relevantSkillForAbility = abilityModel.GetRelevantSkillForAbility(session.AbilityTemplate);
						bool flag9 = relevantSkillForAbility != null;
						if (flag9)
						{
							int num = abilityModel.CalculateSpellSessionXp(session);
							bool flag10 = num > 0;
							if (flag10)
							{
								session.CasterHero.AddSkillXp(relevantSkillForAbility, (float)num);
								bool flag11 = session.CasterHero.HasAnyCareer() && session.CasterHero.HasCareerChoice("DarkVisionPassive3");
								if (flag11)
								{
									session.CasterHero.AddSkillXp(DefaultSkills.Roguery, (float)num);
								}
							}
						}
					}
					bool flag12 = session.Caster != null;
					if (flag12)
					{
						bool flag13 = session.TotalDamageDealt > 0;
						if (flag13)
						{
							CareerHelper.ApplyCareerAbilityCharge(session.TotalDamageDealt, ChargeType.DamageDone, AttackTypeMask.Spell, session.Caster, null, default(AttackCollisionData));
						}
						bool flag14 = session.TotalHealingDone > 0;
						if (flag14)
						{
							CareerHelper.ApplyCareerAbilityCharge(session.TotalHealingDone, ChargeType.Healed, AttackTypeMask.Spell, session.Caster, null, default(AttackCollisionData));
						}
					}
				}
			}
		}

		// Token: 0x04000CE8 RID: 3304
		private MissionAgentSpawnLogic _missionAgentSpawnLogic;

		// Token: 0x04000CE9 RID: 3305
		private bool _shouldSheathWeapon;

		// Token: 0x04000CEA RID: 3306
		private bool _shouldWieldWeapon;

		// Token: 0x04000CEB RID: 3307
		private bool _shouldPlayIdleCastStanceAnim;

		// Token: 0x04000CEC RID: 3308
		private bool _hasInitializedForMainAgent;

		// Token: 0x04000CED RID: 3309
		private bool _hasAppliedStartingPerkEffects;

		// Token: 0x04000CEE RID: 3310
		private static MapEvent _lastCatalystGrantedMapEvent;

		// Token: 0x04000CEF RID: 3311
		private AbilityModeState _currentState = AbilityModeState.Off;

		// Token: 0x04000CF0 RID: 3312
		private EquipmentIndex _mainHand = EquipmentIndex.None;

		// Token: 0x04000CF1 RID: 3313
		private EquipmentIndex _offHand = EquipmentIndex.None;

		// Token: 0x04000CF2 RID: 3314
		private AbilityComponent _abilityComponent;

		// Token: 0x04000CF3 RID: 3315
		private GameKeyContext _keyContext = HotKeyManager.GetCategory("CombatHotKeyCategory");

		// Token: 0x04000CF4 RID: 3316
		private static ActionIndexCache? _idleAnimation;

		// Token: 0x04000CF5 RID: 3317
		private ParticleSystem[] _psys = null;

		// Token: 0x04000CF6 RID: 3318
		private readonly string _castingStanceParticleName = "psys_spellcasting_stance";

		// Token: 0x04000CF7 RID: 3319
		private SummonedCombatant _defenderSummoningCombatant;

		// Token: 0x04000CF8 RID: 3320
		private SummonedCombatant _attackerSummoningCombatant;

		// Token: 0x04000CF9 RID: 3321
		private readonly float DamagePortionForChargingCareerAbility = 1f;

		// Token: 0x04000CFA RID: 3322
		private Dictionary<Team, int> _artillerySlots = new Dictionary<Team, int>();

		// Token: 0x04000CFB RID: 3323
		private GameKey _quickCastMenuKey;

		// Token: 0x04000CFC RID: 3324
		private GameKey _quickCast;

		// Token: 0x04000CFD RID: 3325
		private GameKey _specialMoveKey;

		// Token: 0x04000CFE RID: 3326
		private AbilityHUDMissionView _abilityView;

		// Token: 0x04000CFF RID: 3327
		private int _timeRequestID = 1338;

		// Token: 0x04000D00 RID: 3328
		private float _lastActivationDeltaTime;

		// Token: 0x04000D01 RID: 3329
		private float _disableCombatActionsDuration = 0.3f;

		// Token: 0x04000D02 RID: 3330
		private bool _disableCombatActionsAfterCast;

		// Token: 0x04000D03 RID: 3331
		private float _elapsedTimeSinceLastActivation;

		// Token: 0x04000D04 RID: 3332
		private bool _wieldOffHandStaff;

		// Token: 0x04000D05 RID: 3333
		private readonly Dictionary<int, SpellCastSession> _activeSpellSessions = new Dictionary<int, SpellCastSession>();

		// Token: 0x04000D06 RID: 3334
		private readonly List<SpellCastSession> _pendingCollectSessions = new List<SpellCastSession>();

		// Token: 0x04000D07 RID: 3335
		private int _nextCastId = 1;

		// Token: 0x02000595 RID: 1429
		// (Invoke) Token: 0x060025EB RID: 9707
		public delegate void OnHideOutBossFightInit();
	}
}
