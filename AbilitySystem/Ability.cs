using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.Scripts;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D2 RID: 722
	public abstract class Ability : IDisposable
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x000CE530 File Offset: 0x000CC730
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x000CE538 File Offset: 0x000CC738
		public bool IsCasting { get; private set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x000CE541 File Offset: 0x000CC741
		public string StringID { get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x000CE549 File Offset: 0x000CC749
		// (set) Token: 0x060017BF RID: 6079 RVA: 0x000CE551 File Offset: 0x000CC751
		public AbilityTemplate Template { get; protected set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x000CE55A File Offset: 0x000CC75A
		// (set) Token: 0x060017C1 RID: 6081 RVA: 0x000CE562 File Offset: 0x000CC762
		public AbilityScript AbilityScript { get; protected set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x000CE56B File Offset: 0x000CC76B
		// (set) Token: 0x060017C3 RID: 6083 RVA: 0x000CE573 File Offset: 0x000CC773
		public AbilityCrosshair Crosshair { get; private set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x000CE57C File Offset: 0x000CC77C
		// (set) Token: 0x060017C5 RID: 6085 RVA: 0x000CE584 File Offset: 0x000CC784
		public bool IsActivationPending { get; private set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x000CE58D File Offset: 0x000CC78D
		public bool IsActive
		{
			get
			{
				return this.IsCasting || this.IsActivationPending || (this.AbilityScript != null && !this.AbilityScript.IsFading);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x000CE5BB File Offset: 0x000CC7BB
		public AbilityEffectType AbilityEffectType
		{
			get
			{
				return this.Template.AbilityEffectType;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x000CE5C8 File Offset: 0x000CC7C8
		public bool IsSingleTarget
		{
			get
			{
				return this.Template.AbilityTargetType == AbilityTargetType.SingleAlly || this.Template.AbilityTargetType == AbilityTargetType.SingleEnemy;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
		public bool RequiresTargeting
		{
			get
			{
				return this.Template.AbilityTargetType > AbilityTargetType.Self;
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000CE5FC File Offset: 0x000CC7FC
		public bool IsOnCooldown()
		{
			bool flag = Mission.Current == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = this._cooldownEndTime - Mission.Current.CurrentTime;
				bool flag3 = num <= 0f;
				if (flag3)
				{
					this._coolDownLeft = 0;
					flag2 = false;
				}
				else
				{
					this._coolDownLeft = (int)Math.Ceiling((double)num);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000CE65C File Offset: 0x000CC85C
		public int GetCoolDownLeft()
		{
			this.IsOnCooldown();
			return this._coolDownLeft;
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060017CC RID: 6092 RVA: 0x000CE67C File Offset: 0x000CC87C
		// (remove) Token: 0x060017CD RID: 6093 RVA: 0x000CE6B4 File Offset: 0x000CC8B4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Ability.OnCastCompleteHandler OnCastComplete;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060017CE RID: 6094 RVA: 0x000CE6EC File Offset: 0x000CC8EC
		// (remove) Token: 0x060017CF RID: 6095 RVA: 0x000CE724 File Offset: 0x000CC924
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Ability.OnCastStartHandler OnCastStart;

		// Token: 0x060017D0 RID: 6096 RVA: 0x000CE759 File Offset: 0x000CC959
		public Ability(AbilityTemplate template)
		{
			this.StringID = template.StringID;
			this.Template = template;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000CE790 File Offset: 0x000CC990
		public virtual bool IsDisabled(Agent casterAgent, out TextObject disabledReason)
		{
			disabledReason = TORTextHelper.GetTextObject("tor_ability_enabled", "Enabled", false);
			bool flag = casterAgent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Template.BelongsToLoreID == "RuneMagic" && casterAgent.IsMainAgent;
				if (flag3)
				{
					AbilityComponent component = casterAgent.GetComponent<AbilityComponent>();
					bool flag4;
					if (component == null)
					{
						flag4 = false;
					}
					else
					{
						flag4 = component.KnownAbilitySystem.Any((Ability a) => a.Template.StringID == "AnvilOfDoomSpawner");
					}
					bool flag5 = flag4;
					bool flag6 = !flag5;
					if (flag6)
					{
						disabledReason = TORTextHelper.GetTextObject("tor_ability_requires_anvil", "Requires Anvil of Doom", false);
						return true;
					}
					bool flag7 = !component.IsAnvilPlaced;
					if (flag7)
					{
						disabledReason = TORTextHelper.GetTextObject("tor_ability_anvil_not_placed", "Place Anvil of Doom first", false);
						return true;
					}
					float num = casterAgent.Position.Distance(component.AnvilOfDoomPosition);
					bool flag8 = num > 15f;
					if (flag8)
					{
						disabledReason = TORTextHelper.GetTextObject("tor_ability_too_far_from_anvil", "Too far from Anvil of Doom", false);
						return true;
					}
				}
				bool flag9 = this.Template.AbilityEffectType == AbilityEffectType.Summoning && !TORSummonHelper.CanSummon();
				if (flag9)
				{
					disabledReason = TORTextHelper.GetTextObject("tor_ability_mission_agent_limit", "Too many agents on battlefield", false);
					flag2 = true;
				}
				else
				{
					bool flag10 = this.IsOnCooldown();
					if (flag10)
					{
						disabledReason = TORTextHelper.GetTextObject("tor_ability_on_cooldown", "On cooldown", false);
						flag2 = true;
					}
					else
					{
						bool isLocked = this._isLocked;
						if (isLocked)
						{
							disabledReason = TORTextHelper.GetTextObject("tor_ability_mission_over", "Mission is over", false);
							flag2 = true;
						}
						else
						{
							bool isCasting = this.IsCasting;
							if (isCasting)
							{
								disabledReason = TORTextHelper.GetTextObject("tor_ability_casting", "Casting", false);
								flag2 = true;
							}
							else
							{
								bool flag11 = casterAgent.IsMainAgent && casterAgent.GetHero().HasAnyCareer();
								if (flag11)
								{
									bool flag12 = casterAgent.GetCareerAbility().RequiresDisabledCrosshairDuringAbility && casterAgent.GetCareerAbility().IsActive;
									if (flag12)
									{
										disabledReason = TORTextHelper.GetTextObject("tor_ability_in_mistform", "In Mistform", false);
										return true;
									}
								}
								flag2 = false;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000CE9B0 File Offset: 0x000CCBB0
		public bool TryCast(Agent casterAgent, out TextObject failureReason)
		{
			bool flag = this.CanCast(casterAgent, out failureReason);
			bool flag2;
			if (flag)
			{
				this.DoCast(casterAgent);
				failureReason = null;
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000CE9E0 File Offset: 0x000CCBE0
		public virtual bool CanCast(Agent casterAgent, out TextObject failureReason)
		{
			bool flag = this.IsDisabled(casterAgent, out failureReason);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = casterAgent.IsPlayerControlled && !this.IsRightAngleToCast();
				if (flag3)
				{
					failureReason = TORTextHelper.GetTextObject("tor_ability_frontal_cone_only_text", "Can only cast in a frontal cone", false);
					flag2 = false;
				}
				else
				{
					bool flag4 = !casterAgent.IsActive() || casterAgent.Health <= 0f || (casterAgent.IsAIControlled && casterAgent.GetMorale() <= 1f) || !casterAgent.IsAbilityUser();
					if (flag4)
					{
						failureReason = TORTextHelper.GetTextObject("tor_ability_caster_dead_routed_text", "Caster is dead or routed", false);
						flag2 = false;
					}
					else
					{
						failureReason = null;
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000CEA8C File Offset: 0x000CCC8C
		protected virtual void DoCast(Agent casterAgent)
		{
			Ability.OnCastStartHandler onCastStart = this.OnCastStart;
			if (onCastStart != null)
			{
				onCastStart(this);
			}
			this.SetAnimationAction(casterAgent);
			bool flag = this.Template.CastType == CastType.Instant;
			if (flag)
			{
				this.ActivateAbility(casterAgent);
			}
			else
			{
				bool flag2 = this.Template.CastType == CastType.WindUp;
				if (flag2)
				{
					this.IsCasting = true;
					this._windUpCastEndTime = Mission.Current.CurrentTime + this.Template.CastTime;
				}
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x000CEB0B File Offset: 0x000CCD0B
		public void SetCoolDown(int cooldownTime)
		{
			this._coolDownLeft = cooldownTime;
			this._cooldownEndTime = Mission.Current.CurrentTime + (float)this._coolDownLeft + 0.8f;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000CEB34 File Offset: 0x000CCD34
		internal void TickCastingState()
		{
			bool flag = !this.IsCasting || this.IsActivationPending || this.Template.CastType != CastType.WindUp;
			if (!flag)
			{
				bool flag2 = Mission.Current.CurrentTime >= this._windUpCastEndTime;
				if (flag2)
				{
					this.IsActivationPending = true;
				}
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x000CEB8F File Offset: 0x000CCD8F
		public virtual void DeactivateAbility()
		{
			this._isLocked = true;
			AbilityScript abilityScript = this.AbilityScript;
			if (abilityScript != null)
			{
				abilityScript.Stop();
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000CEBAC File Offset: 0x000CCDAC
		public virtual void ActivateAbility(Agent casterAgent)
		{
			bool flag = casterAgent == null;
			if (!flag)
			{
				this.IsActivationPending = false;
				this.IsCasting = false;
				bool flag2 = false;
				ExplainedNumber explainedNumber = new ExplainedNumber((float)this.Template.CoolDown, false, null);
				bool flag3 = Game.Current.GameType is Campaign;
				if (flag3)
				{
					bool isMainAgent = casterAgent.IsMainAgent;
					if (isMainAgent)
					{
						Hero mainHero = Hero.MainHero;
						flag2 = casterAgent.PrayerCooldownIsNotShared();
						AbilityType abilityType = this.Template.AbilityType;
						bool flag4 = abilityType == AbilityType.Spell;
						if (flag4)
						{
							CareerHelper.ApplyBasicCareerPassives(mainHero, ref explainedNumber, PassiveEffectType.WindsCooldownReduction, true, null);
							bool flag5 = casterAgent.IsMainAgent && casterAgent.GetHero().HasCareer(TORCareers.GreyLord);
							if (flag5)
							{
								CareerChoiceObject choice = TORCareerChoices.GetChoice("SecretOfFellfangPassive1");
								bool flag6 = choice != null;
								if (flag6)
								{
									AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
									int num = component.KnownAbilitySystem.Count;
									num--;
									bool flag7 = (float)num < choice.GetPassiveValue();
									if (flag7)
									{
										explainedNumber.AddFactor(-0.5f, null);
									}
								}
							}
							bool flag8 = casterAgent.IsMainAgent && casterAgent.GetHero().HasCareer(TORCareers.Runelord);
							if (flag8)
							{
								CareerChoiceObject choice2 = TORCareerChoices.GetChoice("AnvilOfDoomPassive3");
								bool flag9 = choice2 != null;
								if (flag9)
								{
									IEnumerable<Agent> enumerable = Mission.Current.Agents.WhereQ((Agent x) => x.IsHero && x.BelongsToMainParty());
									foreach (Agent agent in enumerable)
									{
										bool flag10 = agent.GetHero().CharacterObject.IsRunesmith();
										if (flag10)
										{
											explainedNumber.AddFactor(-0.02f, null);
										}
									}
								}
							}
						}
						bool flag11 = abilityType == AbilityType.Prayer;
						if (flag11)
						{
							CareerHelper.ApplyBasicCareerPassives(mainHero, ref explainedNumber, PassiveEffectType.PrayerCoolDownReduction, true, null);
						}
					}
				}
				bool flag12 = this.Template.AbilityType == AbilityType.Prayer && !flag2;
				if (flag12)
				{
					casterAgent.GetComponent<AbilityComponent>().SetPrayerCoolDown((int)explainedNumber.ResultNumber);
				}
				else
				{
					this.SetCoolDown((int)explainedNumber.ResultNumber);
				}
				MatrixFrame matrixFrame = this.GetSpawnFrame(casterAgent);
				bool doNotAlignParticleEffectPrefab = this.Template.DoNotAlignParticleEffectPrefab;
				if (doNotAlignParticleEffectPrefab)
				{
					Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Forward);
					matrixFrame = new MatrixFrame(in mat, in matrixFrame.origin);
				}
				GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, false, true, true);
				gameEntity.SetGlobalFrame(in matrixFrame, true);
				this.AddLight(ref gameEntity);
				bool flag13 = this.ShouldAddPhyics();
				if (flag13)
				{
					this.AddPhysics(ref gameEntity);
				}
				this.AddBehaviour(ref gameEntity, casterAgent);
				Ability.OnCastCompleteHandler onCastComplete = this.OnCastComplete;
				if (onCastComplete != null)
				{
					onCastComplete(this);
				}
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000CEE98 File Offset: 0x000CD098
		private bool IsGroundAbility()
		{
			return this.Template.AbilityTargetType == AbilityTargetType.GroundAtPosition;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x000CEEB8 File Offset: 0x000CD0B8
		private bool IsMissileAbility()
		{
			return this.Template.AbilityEffectType == AbilityEffectType.SeekerMissile || this.Template.AbilityEffectType == AbilityEffectType.Missile;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000CEEEC File Offset: 0x000CD0EC
		private bool ShouldAddPhyics()
		{
			return this.Template.TriggerType == TriggerType.OnCollision;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x000CEF0C File Offset: 0x000CD10C
		protected MatrixFrame GetSpawnFrame(Agent casterAgent)
		{
			bool isPlayerControlled = casterAgent.IsPlayerControlled;
			MatrixFrame matrixFrame;
			if (isPlayerControlled)
			{
				AbilityComponent component = casterAgent.GetComponent<AbilityComponent>();
				bool flag = component != null;
				if (!flag)
				{
					throw new NullReferenceException("casterAgent's abilitycomponent is null");
				}
				matrixFrame = (component.LastCastWasQuickCast ? this.CalculateQuickCastMatrixFrame(casterAgent) : this.CalculatePlayerCastMatrixFrame(casterAgent));
			}
			else
			{
				bool isAIControlled = casterAgent.IsAIControlled;
				if (!isAIControlled)
				{
					throw new ArgumentException("casterAgent's controller is none");
				}
				matrixFrame = this.CalculateAICastMatrixFrame(casterAgent);
			}
			return matrixFrame;
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x000CEF80 File Offset: 0x000CD180
		private MatrixFrame CalculateQuickCastMatrixFrame(Agent casterAgent)
		{
			MatrixFrame lookFrame = casterAgent.LookFrame;
			switch (this.AbilityEffectType)
			{
			case AbilityEffectType.Missile:
			case AbilityEffectType.SeekerMissile:
				lookFrame.origin = casterAgent.GetEyeGlobalPosition();
				break;
			case AbilityEffectType.Wind:
			case AbilityEffectType.Blast:
			{
				float num = 0f;
				Vec3 vec = ((this.AbilityEffectType == AbilityEffectType.Wind) ? Agent.Main.LookFrame.Advance(5f).origin : Agent.Main.LookFrame.Advance(3f).origin);
				Mission.Current.Scene.GetHeightAtPoint(vec.AsVec2, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num);
				bool flag = this.AbilityEffectType == AbilityEffectType.Blast;
				if (flag)
				{
					vec.z = num + 1f;
				}
				else
				{
					vec.z = num;
				}
				lookFrame.origin = vec;
				lookFrame.rotation = Agent.Main.LookFrame.rotation;
				break;
			}
			case AbilityEffectType.Vortex:
			case AbilityEffectType.Bombardment:
			{
				float num2 = 0f;
				Vec3 origin = Agent.Main.LookFrame.Advance(15f).origin;
				Mission.Current.Scene.GetHeightAtPoint(origin.AsVec2, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num2);
				bool flag2 = this.AbilityEffectType == AbilityEffectType.Bombardment;
				if (flag2)
				{
					origin.z = num2 + this.Template.Offset;
				}
				else
				{
					origin.z = num2;
				}
				lookFrame.origin = origin;
				lookFrame.rotation = Agent.Main.LookFrame.rotation;
				break;
			}
			case AbilityEffectType.Heal:
				if (!this.IsGroundAbility())
				{
					float num3 = 0f;
					Vec3 origin2 = Agent.Main.LookFrame.Advance(15f).origin;
					Mission.Current.Scene.GetHeightAtPoint(origin2.AsVec2, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num3);
					origin2.z = num3;
					Agent agent = Mission.Current.GetClosestAllyAgent(Agent.Main.Team, origin2, 5f);
					bool flag3 = agent != null;
					if (flag3)
					{
						lookFrame.origin = agent.Frame.origin;
					}
					else
					{
						agent = Agent.Main;
						lookFrame.origin = agent.Frame.origin;
					}
				}
				else
				{
					lookFrame.origin = Agent.Main.GetWorldPosition().GetGroundVec3MT();
				}
				break;
			case AbilityEffectType.Augment:
			case AbilityEffectType.TacticalReposition:
				lookFrame.origin = Agent.Main.GetWorldPosition().GetGroundVec3MT();
				break;
			case AbilityEffectType.Hex:
			{
				float num4 = 0f;
				Vec3 origin3 = Agent.Main.LookFrame.Advance(15f).origin;
				Mission.Current.Scene.GetHeightAtPoint(origin3.AsVec2, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num4);
				origin3.z = num4;
				MBList<Agent> mblist = new MBList<Agent>();
				mblist = Mission.Current.GetNearbyAgents(origin3.AsVec2, 5f, mblist);
				foreach (Agent agent2 in mblist)
				{
					bool flag4 = agent2.Team != Mission.Current.Teams.PlayerEnemy;
					if (!flag4)
					{
						lookFrame.origin = agent2.Frame.origin;
						break;
					}
				}
				break;
			}
			case AbilityEffectType.Summoning:
			case AbilityEffectType.ArtilleryPlacement:
				lookFrame.origin = Mission.Current.GetRandomPositionAroundPoint(Agent.Main.GetWorldPosition().GetGroundVec3MT(), 3f, 6f, false);
				break;
			case AbilityEffectType.CareerAbilityEffect:
				lookFrame.origin = Agent.Main.GetChestGlobalPosition();
				lookFrame.rotation = Agent.Main.LookFrame.rotation;
				break;
			}
			return lookFrame;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000CF38C File Offset: 0x000CD58C
		private MatrixFrame CalculatePlayerCastMatrixFrame(Agent casterAgent)
		{
			MatrixFrame matrixFrame = casterAgent.LookFrame;
			switch (this.Template.AbilityEffectType)
			{
			case AbilityEffectType.Missile:
			case AbilityEffectType.SeekerMissile:
				matrixFrame.origin = casterAgent.GetEyeGlobalPosition();
				break;
			case AbilityEffectType.Wind:
				matrixFrame = this.Crosshair.Frame;
				break;
			case AbilityEffectType.Vortex:
				matrixFrame = this.Crosshair.Frame;
				matrixFrame.rotation = casterAgent.Frame.rotation;
				break;
			case AbilityEffectType.Heal:
			case AbilityEffectType.Augment:
			case AbilityEffectType.Hex:
			case AbilityEffectType.Summoning:
			case AbilityEffectType.ArtilleryPlacement:
			case AbilityEffectType.TacticalReposition:
			{
				Mat3 mat = Mat3.Identity;
				Vec3 vec = this.Crosshair.Position;
				matrixFrame = new MatrixFrame(in mat, in vec);
				break;
			}
			case AbilityEffectType.Bombardment:
			{
				Mat3 mat = Mat3.Identity;
				Vec3 vec = this.Crosshair.Position;
				matrixFrame = new MatrixFrame(in mat, in vec);
				matrixFrame.origin.z = matrixFrame.origin.z + this.Template.Offset;
				break;
			}
			case AbilityEffectType.Blast:
				matrixFrame = this.Crosshair.Frame.Elevate(1f);
				break;
			case AbilityEffectType.CareerAbilityEffect:
			{
				matrixFrame.origin = casterAgent.GetChestGlobalPosition();
				matrixFrame.rotation = casterAgent.LookFrame.rotation;
				bool flag = this.IsGroundAbility();
				if (flag)
				{
					Mat3 mat = Mat3.Identity;
					Vec3 vec = this.Crosshair.Position;
					matrixFrame = new MatrixFrame(in mat, in vec);
				}
				break;
			}
			}
			return matrixFrame;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000CF510 File Offset: 0x000CD710
		private MatrixFrame CalculateAICastMatrixFrame(Agent casterAgent)
		{
			MatrixFrame matrixFrame = casterAgent.LookFrame;
			WizardAIComponent component = casterAgent.GetComponent<WizardAIComponent>();
			Target currentTarget = component.CurrentCastingBehavior.CurrentTarget;
			switch (this.Template.AbilityEffectType)
			{
			case AbilityEffectType.Missile:
			case AbilityEffectType.SeekerMissile:
				matrixFrame = matrixFrame.Elevate(casterAgent.GetEyeGlobalHeight()).Advance(this.Template.Offset);
				matrixFrame.rotation = component.CurrentCastingBehavior.CalculateSpellRotation(currentTarget.GetPositionPrioritizeCalculated(), matrixFrame.origin);
				break;
			case AbilityEffectType.Wind:
			case AbilityEffectType.Vortex:
			{
				Mat3 mat = Mat3.Identity;
				Vec3 vec = currentTarget.GetPositionPrioritizeCalculated();
				matrixFrame = new MatrixFrame(in mat, in vec)
				{
					rotation = casterAgent.Frame.rotation
				};
				break;
			}
			case AbilityEffectType.Heal:
			case AbilityEffectType.Augment:
			case AbilityEffectType.Hex:
			case AbilityEffectType.Summoning:
			case AbilityEffectType.Bombardment:
			case AbilityEffectType.TacticalReposition:
			{
				Mat3 mat = Mat3.Identity;
				Vec3 vec = currentTarget.GetPositionPrioritizeCalculated();
				matrixFrame = new MatrixFrame(in mat, in vec);
				break;
			}
			case AbilityEffectType.Blast:
			{
				Vec3 vec = currentTarget.GetPositionPrioritizeCalculated();
				matrixFrame = new MatrixFrame(in matrixFrame.rotation, in vec).Advance(-this.Template.Offset).Elevate(1f);
				break;
			}
			case AbilityEffectType.ArtilleryPlacement:
			{
				Mat3 mat = Mat3.Identity;
				Vec3 vec = currentTarget.GetPositionPrioritizeCalculated();
				matrixFrame = new MatrixFrame(in mat, in vec);
				currentTarget.SelectedWorldPosition = Vec3.Zero;
				break;
			}
			case AbilityEffectType.CareerAbilityEffect:
				matrixFrame.origin = casterAgent.GetChestGlobalPosition();
				matrixFrame.rotation = casterAgent.LookFrame.rotation;
				break;
			}
			bool flag = this.IsGroundAbility();
			if (flag)
			{
				matrixFrame.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(matrixFrame.origin, BodyFlags.CommonCollisionExcludeFlags);
				bool flag2 = this.Template.AbilityEffectType == AbilityEffectType.Bombardment;
				if (flag2)
				{
					matrixFrame.origin.z = matrixFrame.origin.z + this.Template.Offset;
				}
			}
			return matrixFrame;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000CF71C File Offset: 0x000CD91C
		protected GameEntity SpawnEntity()
		{
			GameEntity gameEntity = null;
			bool flag = this.Template.ParticleEffectPrefab != "none";
			if (flag)
			{
				gameEntity = GameEntity.Instantiate(Mission.Current.Scene, this.Template.ParticleEffectPrefab, true, true, "");
			}
			bool flag2 = gameEntity == null;
			if (flag2)
			{
				gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			}
			return gameEntity;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000CF790 File Offset: 0x000CD990
		private void AddLight(ref GameEntity entity)
		{
			bool hasLight = this.Template.HasLight;
			if (hasLight)
			{
				Light light = Light.CreatePointLight(this.Template.LightRadius);
				light.Intensity = this.Template.LightIntensity;
				light.LightColor = this.Template.LightColorRGB;
				light.SetShadowType(Light.ShadowType.DynamicShadow);
				light.ShadowEnabled = this.Template.ShadowCastEnabled;
				light.SetLightFlicker(this.Template.LightFlickeringMagnitude, this.Template.LightFlickeringInterval);
				light.Frame = MatrixFrame.Identity;
				light.SetVisibility(true);
				entity.AddLight(light);
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000CF83C File Offset: 0x000CDA3C
		private void AddPhysics(ref GameEntity entity)
		{
			using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
			{
				int num = 1;
				entity.AddSphereAsBody(Vec3.Zero, this.Template.Radius, BodyFlags.Moveable | BodyFlags.DoNotCollideWithRaycast);
				bool useGravity = this.Template.UseGravity;
				if (useGravity)
				{
					entity.AddPhysics((float)num, entity.CenterOfMass, entity.GetBodyShape(), Vec3.Zero, Vec3.Zero, PhysicsMaterial.GetFromName("missile"), false, -1);
				}
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000CF8D8 File Offset: 0x000CDAD8
		protected void AddBehaviour(ref GameEntity entity, Agent casterAgent)
		{
			switch (this.Template.AbilityEffectType)
			{
			case AbilityEffectType.Projectile:
				this.AddExactBehaviour<ProjectileScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Missile:
			case AbilityEffectType.SeekerMissile:
				this.AddExactBehaviour<MissileScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Wind:
				this.AddExactBehaviour<WindScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Vortex:
				this.AddExactBehaviour<VortexScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Heal:
				this.AddExactBehaviour<HealScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Augment:
			case AbilityEffectType.TacticalReposition:
				this.AddExactBehaviour<AugmentScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Hex:
				this.AddExactBehaviour<HexScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Summoning:
				this.AddExactBehaviour<SummoningScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Bombardment:
				this.AddExactBehaviour<BombardmentScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.Blast:
				this.AddExactBehaviour<BlastScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.ArtilleryPlacement:
				this.AddExactBehaviour<ArtilleryPlacementScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.TimeWarpEffect:
				this.AddExactBehaviour<TimeWarpScript>(ref entity, casterAgent);
				break;
			case AbilityEffectType.CareerAbilityEffect:
				this.AddExactBehaviour<CareerAbilityScript>(ref entity, casterAgent);
				break;
			}
			bool isSingleTarget = this.IsSingleTarget;
			if (isSingleTarget)
			{
				bool isAIControlled = casterAgent.IsAIControlled;
				if (isAIControlled)
				{
					WizardAIComponent component = casterAgent.GetComponent<WizardAIComponent>();
					Target currentTarget = component.CurrentCastingBehavior.CurrentTarget;
					this.AbilityScript.SetExplicitTargetAgents(new MBList<Agent> { currentTarget.Agent });
				}
				else
				{
					bool flag = this.Crosshair.CrosshairType == CrosshairType.SingleTarget;
					if (flag)
					{
						this.AbilityScript.SetExplicitTargetAgents(new MBList<Agent> { (this.Crosshair as SingleTargetCrosshair).CachedTarget });
					}
				}
			}
			bool flag2 = this.Template.SeekerParameters != null;
			if (flag2)
			{
				bool isAIControlled2 = casterAgent.IsAIControlled;
				if (isAIControlled2)
				{
					this.AbilityScript.SetTargetSeeking(casterAgent.GetComponent<WizardAIComponent>().CurrentCastingBehavior.CurrentTarget, this.Template.SeekerParameters);
				}
				else
				{
					bool flag3 = this.Crosshair.CrosshairType == CrosshairType.SingleTarget;
					Target target;
					if (flag3)
					{
						target = new Target
						{
							Agent = (this.Crosshair as SingleTargetCrosshair).CachedTarget
						};
					}
					else
					{
						target = new Target
						{
							Formation = casterAgent.Formation.CachedClosestEnemyFormation.Formation
						};
					}
					this.AbilityScript.SetTargetSeeking(target, this.Template.SeekerParameters);
				}
			}
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x000CFB28 File Offset: 0x000CDD28
		protected virtual void AddExactBehaviour<TAbilityScript>(ref GameEntity parentEntity, Agent casterAgent) where TAbilityScript : AbilityScript
		{
			parentEntity.CreateAndAddScriptComponent(typeof(TAbilityScript).Name, false);
			this.AbilityScript = parentEntity.GetFirstScriptOfType<TAbilityScript>();
			GameEntity gameEntity = this.SpawnEntity();
			parentEntity.AddChild(gameEntity, false);
			AbilityScript abilityScript = this.AbilityScript;
			if (abilityScript != null)
			{
				abilityScript.Initialize(this, ref parentEntity);
			}
			AbilityScript abilityScript2 = this.AbilityScript;
			if (abilityScript2 != null)
			{
				abilityScript2.SetCasterAgent(casterAgent);
			}
			parentEntity.CallScriptCallbacks(true);
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000CFBA4 File Offset: 0x000CDDA4
		private void SetAnimationAction(Agent casterAgent)
		{
			bool flag = this.Template.AnimationActionName != "none";
			if (flag)
			{
				int num = 1;
				ActionIndexCache actionIndexCache = ActionIndexCache.Create(this.Template.AnimationActionName);
				casterAgent.SetActionChannel(num, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x000CFC0C File Offset: 0x000CDE0C
		public void SetCrosshair(AbilityCrosshair crosshair)
		{
			this.Crosshair = crosshair;
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x000CFC17 File Offset: 0x000CDE17
		public void Dispose()
		{
			this.Template = null;
			this.OnCastComplete = null;
			this.OnCastStart = null;
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x000CFC30 File Offset: 0x000CDE30
		private bool IsRightAngleToCast()
		{
			bool hasMount = Agent.Main.HasMount;
			bool flag;
			if (hasMount)
			{
				double num = (double)Agent.Main.LookDirection.X;
				double num2 = (double)Agent.Main.LookDirection.Y;
				double num3 = (double)Agent.Main.GetMovementDirection().X;
				double num4 = (double)Agent.Main.GetMovementDirection().Y;
				double num5 = Math.Acos((num * num3 + num2 * num4) / (Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0)) * Math.Sqrt(Math.Pow(num3, 2.0) + Math.Pow(num4, 2.0))));
				flag = num5 < 1.4;
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x04000CBB RID: 3259
		private int _coolDownLeft = 0;

		// Token: 0x04000CBC RID: 3260
		private float _cooldownEndTime;

		// Token: 0x04000CBD RID: 3261
		private float _windUpCastEndTime = -1f;

		// Token: 0x04000CBE RID: 3262
		protected bool _isLocked = false;

		// Token: 0x0200058F RID: 1423
		// (Invoke) Token: 0x060025D4 RID: 9684
		public delegate void OnCastCompleteHandler(Ability ability);

		// Token: 0x02000590 RID: 1424
		// (Invoke) Token: 0x060025D8 RID: 9688
		public delegate void OnCastStartHandler(Ability ability);
	}
}
