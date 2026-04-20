using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior;
using TOR_Core.BattleMechanics.Artillery;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.TeamAI.TeamBehavior.Tactics
{
	// Token: 0x020002A3 RID: 675
	public class TORTacticPositionalArtillery : TacticDefensiveLine
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x000C6E74 File Offset: 0x000C5074
		public List<Axis> PositionScoring
		{
			get
			{
				List<Axis> list;
				if ((list = this._positionScoring) == null)
				{
					list = (this._positionScoring = this.CreateArtilleryPositionAssessment());
				}
				return list;
			}
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x000C6E9C File Offset: 0x000C509C
		public TORTacticPositionalArtillery(Team Team)
			: base(Team)
		{
			this._artilleryFormation = new Formation(base.Team, 11);
			base.Team.FormationsIncludingSpecialAndEmpty.Add(this._artilleryFormation);
			this._guardFormation = new Formation(base.Team, 12);
			base.Team.FormationsIncludingSpecialAndEmpty.Add(this._guardFormation);
			this._artilleryPlacerComponents = new List<WizardAIComponent>();
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x000C6F18 File Offset: 0x000C5118
		protected override float GetTacticWeight()
		{
			bool flag = base.Team.GeneralAgent != null;
			bool flag2 = flag && base.Team.GeneralAgent.IsAbilityUser();
			bool flag3;
			if (flag2)
			{
				flag3 = base.Team.GeneralAgent.GetComponent<AbilityComponent>().GetKnownAbilityTemplates().Exists((AbilityTemplate item) => item.AbilityEffectType == AbilityEffectType.ArtilleryPlacement);
			}
			else
			{
				flag3 = false;
			}
			bool flag4 = flag3;
			int num = base.Team.ActiveAgents.Count((Agent agent) => agent.HasAttribute("ArtilleryCrew"));
			bool flag5 = num >= 2;
			int artillerySlotsLeftForTeam = Mission.Current.GetArtillerySlotsLeftForTeam(base.Team);
			bool flag6 = artillerySlotsLeftForTeam > 0;
			bool flag7 = false;
			bool flag8 = flag4;
			if (flag8)
			{
				AbilityTemplate abilityTemplate = base.Team.GeneralAgent.GetComponent<AbilityComponent>().GetKnownAbilityTemplates().FirstOrDefault((AbilityTemplate item) => item.AbilityEffectType == AbilityEffectType.ArtilleryPlacement);
				bool flag9 = abilityTemplate != null;
				if (flag9)
				{
					Agent generalAgent = base.Team.GeneralAgent;
					List<Ability> list = ((generalAgent != null) ? generalAgent.GetComponent<AbilityComponent>().KnownAbilitySystem : null);
					bool flag10 = list == null;
					if (flag10)
					{
						return 0f;
					}
					foreach (Ability ability in list)
					{
						ItemBoundAbility itemBoundAbility = ability as ItemBoundAbility;
						bool flag11 = itemBoundAbility == null;
						if (!flag11)
						{
							bool flag12 = itemBoundAbility.GetRemainingCharges() <= 0;
							if (!flag12)
							{
								flag7 = true;
								break;
							}
						}
					}
				}
			}
			bool flag13 = !flag || !flag2 || !flag4 || !flag5 || !flag6 || !flag7;
			float num2;
			if (flag13)
			{
				num2 = 0f;
			}
			else
			{
				bool flag14 = !base.Team.TeamAI.IsCurrentTactic(this) || this._mainDefensiveLinePosition == null;
				if (flag14)
				{
					this.DeterminePositions();
				}
				bool flag15 = this._chosenArtilleryPosition != null && !float.IsNaN(this._chosenArtilleryPosition.UtilityValue);
				if (flag15)
				{
					float num3 = (base.Team.QuerySystem.InfantryRatio + base.Team.QuerySystem.RangedRatio * 10f) * 1.2f * this._chosenArtilleryPosition.UtilityValue * 2.5f / MathF.Sqrt(base.Team.QuerySystem.RemainingPowerRatio);
					bool flag16 = this.IsArtilleryAtPosition(this._chosenArtilleryPosition.TacticalPosition);
					if (flag16)
					{
						num3 += 5f;
					}
					num2 = num3;
				}
				else
				{
					num2 = 0f;
				}
			}
			return num2;
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x000C71E8 File Offset: 0x000C53E8
		protected override void ManageFormationCounts()
		{
			base.AssignTacticFormations1121();
			List<Formation> list = base.Team.FormationsIncludingSpecialAndEmpty.ToList<Formation>();
			List<Formation> list2 = base.Team.GetFormationsIncludingSpecial().ToList<Formation>().FindAll((Formation formation) => formation.QuerySystem.IsInfantryFormation);
			List<Formation> updatedFormations = new List<Formation>();
			(from unit in list.SelectMany((Formation form) => form.Arrangement.GetAllUnits()).ToList<IFormationUnit>()
				select (Agent)unit).ToList<Agent>().ForEach(delegate(Agent agent)
			{
				bool flag4 = agent.HasAttribute("ArtilleryCrew");
				if (flag4)
				{
					bool flag5 = !updatedFormations.Contains(agent.Formation);
					if (flag5)
					{
						updatedFormations.Add(agent.Formation);
					}
					bool flag6 = !updatedFormations.Contains(this._artilleryFormation);
					if (flag6)
					{
						updatedFormations.Add(this._artilleryFormation);
					}
					agent.Formation = this._artilleryFormation;
				}
				WizardAIComponent component = agent.GetComponent<WizardAIComponent>();
				bool flag7 = component != null;
				if (flag7)
				{
					this._artilleryPlacerComponents.Add(component);
				}
			});
			bool flag = list2.Count > 0;
			if (flag)
			{
				double count = (double)list2.Sum((Formation form) => form.Arrangement.UnitCount) * 0.1;
				count += (double)((count < (double)this._artilleryFormation.Arrangement.UnitCount) ? 10 : 0);
				count -= (double)this._guardFormation.Arrangement.UnitCount;
				(from unit in list2.SelectMany((Formation form) => form.Arrangement.GetAllUnits()).ToList<IFormationUnit>()
					select (Agent)unit).ToList<Agent>().ForEach(delegate(Agent agent)
				{
					count += -1.0;
					bool flag8 = count >= 0.0;
					if (flag8)
					{
						bool flag9 = !updatedFormations.Contains(agent.Formation);
						if (flag9)
						{
							updatedFormations.Add(agent.Formation);
						}
						bool flag10 = !updatedFormations.Contains(this._artilleryFormation);
						if (flag10)
						{
							updatedFormations.Add(this._guardFormation);
						}
						agent.Formation = this._guardFormation;
					}
				});
			}
			updatedFormations.ForEach(delegate(Formation formation)
			{
				this.Team.TriggerOnFormationsChanged(formation);
			});
			bool flag2 = this._artilleryFormation.CountOfUnits > 0;
			if (flag2)
			{
				base.Team.TeamAI.OnUnitAddedToFormationForTheFirstTime(this._artilleryFormation);
			}
			bool flag3 = this._guardFormation.CountOfUnits > 0;
			if (flag3)
			{
				base.Team.TeamAI.OnUnitAddedToFormationForTheFirstTime(this._guardFormation);
			}
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x000C7440 File Offset: 0x000C5640
		public override void TickOccasionally()
		{
			bool flag = !base.AreFormationsCreated;
			if (!flag)
			{
				bool flag2 = this.HasBattleBeenJoined();
				bool flag3 = this.CheckAndSetAvailableFormationsChanged();
				this.DeterminePositions();
				bool flag4 = this._chosenArtilleryPosition == null || flag3 || flag2 != this._hasBattleBeenJoined || this.IsTacticReapplyNeeded;
				if (flag4)
				{
					bool flag5 = flag3;
					if (flag5)
					{
						this.ManageFormationCounts();
					}
					this._hasBattleBeenJoined = flag2;
					bool hasBattleBeenJoined = this._hasBattleBeenJoined;
					if (hasBattleBeenJoined)
					{
						this.Engage();
					}
					else
					{
						this.Defend();
						bool flag6 = this._chosenArtilleryPosition != null;
						if (flag6)
						{
							bool flag7 = !this._usingMachines;
							if (flag7)
							{
								this.ResumeUsingMachines();
							}
						}
					}
					this.IsTacticReapplyNeeded = false;
				}
			}
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x000C7500 File Offset: 0x000C5700
		public bool IsArtilleryAtPosition(TacticalPosition position)
		{
			return Mission.Current.GetActiveEntitiesWithScriptComponentOfType<BaseFieldSiegeWeapon>().Any((WeakGameEntity entity) => entity.GlobalPosition.Distance(position.Position.GetGroundVec3MT()) < 30f);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x000C753C File Offset: 0x000C573C
		public void DeterminePositions()
		{
			bool flag = this._positionScoring != null;
			if (flag)
			{
				float num = base.Team.QuerySystem.AveragePosition.Distance(base.Team.QuerySystem.AverageEnemyPosition);
				bool flag2 = num > 10f;
				if (flag2)
				{
					this._positionScoring = null;
				}
			}
			bool flag3 = this._chosenArtilleryPosition == null || !this.IsArtilleryAtPosition(this._chosenArtilleryPosition.TacticalPosition);
			if (flag3)
			{
				List<TacticalPosition> list = this.GatherCandidatePositions().ToList<TacticalPosition>();
				int count = list.Count;
				this._latestScoredPositions = list.Select((TacticalPosition pos) => new Target
				{
					TacticalPosition = pos
				}).Select(delegate(Target target)
				{
					float num3 = this.PositionScoring[0].Evaluate(target);
					float num4 = this.PositionScoring[1].Evaluate(target);
					float num5 = this.PositionScoring[2].Evaluate(target);
					float num6 = this.PositionScoring[3].Evaluate(target);
					target.UtilityValue = this.PositionScoring.GeometricMean(target);
					return target;
				}).ToList<Target>();
				int count2 = this._latestScoredPositions.Count;
				bool flag4 = this._latestScoredPositions.Count > 0;
				if (flag4)
				{
					Target target2 = this._latestScoredPositions.MaxBy((Target target) => target.UtilityValue);
					float num2 = ((target2 != null) ? target2.UtilityValue : float.NaN);
					bool flag5 = float.IsNaN(num2);
					bool flag6 = (double)num2 == 0.0;
					bool flag7 = float.IsNaN(target2.UtilityValue);
					if (flag7)
					{
						this._positionScoring = null;
					}
					bool flag8 = target2 != null && (double)target2.UtilityValue != 0.0 && !float.IsNaN(target2.UtilityValue);
					if (flag8)
					{
						this._chosenArtilleryPosition = target2;
					}
				}
				else
				{
					this._chosenArtilleryPosition = null;
				}
			}
			bool flag9 = this._chosenArtilleryPosition != null;
			if (flag9)
			{
				TacticalPosition tacticalPosition = this._chosenArtilleryPosition.TacticalPosition;
				Vec2 vec = (base.Team.QuerySystem.AverageEnemyPosition - tacticalPosition.Position.AsVec2).Normalized();
				TacticalPosition tacticalPosition2 = new TacticalPosition(new WorldPosition(Mission.Current.Scene, tacticalPosition.Position.GetGroundVec3MT() + vec.ToVec3(0f) * 50f), vec, tacticalPosition.Width, tacticalPosition.Slope, tacticalPosition.IsInsurmountable, tacticalPosition.TacticalPositionType, tacticalPosition.TacticalRegionMembership);
				bool flag10 = tacticalPosition2 != this._mainDefensiveLinePosition;
				if (flag10)
				{
					this._mainDefensiveLinePosition = tacticalPosition2;
					this.IsTacticReapplyNeeded = true;
				}
				bool flag11 = this._mainDefensiveLinePosition.LinkedTacticalPositions.Count > 0;
				if (flag11)
				{
					TacticalPosition tacticalPosition3 = this._mainDefensiveLinePosition.LinkedTacticalPositions.FirstOrDefault<TacticalPosition>();
					bool flag12 = tacticalPosition3 == this._linkedRangedDefensivePosition;
					if (flag12)
					{
						return;
					}
					this._linkedRangedDefensivePosition = tacticalPosition3;
					this.IsTacticReapplyNeeded = true;
				}
				else
				{
					this._linkedRangedDefensivePosition = null;
				}
				this.UpdateArtilleryPlacementTargets();
			}
			else
			{
				this._mainDefensiveLinePosition = null;
				this._linkedRangedDefensivePosition = null;
			}
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x000C783C File Offset: 0x000C5A3C
		private List<TacticalPosition> GatherCandidatePositions()
		{
			List<TacticalPosition> tacticalPositions = base.Team.TeamAI.TacticalPositions;
			IEnumerable<TacticalPosition> enumerable = base.Team.TeamAI.TacticalRegions.SelectMany((TacticalRegion region) => this.ExtractPossibleTacticalPositionsFromTacticalRegion(region));
			TacticalPosition tacticalPosition = new TacticalPosition(base.Team.QuerySystem.MedianPosition, (base.Team.QuerySystem.AverageEnemyPosition - base.Team.QuerySystem.MedianPosition.AsVec2).Normalized(), 50f, 0f, false, TacticalPosition.TacticalPositionTypeEnum.Regional, TacticalRegion.TacticalRegionTypeEnum.Opening);
			Vec2 averageEnemyPosition = base.Team.QuerySystem.AverageEnemyPosition;
			float num = 0f;
			Mission.Current.Scene.GetHeightAtPoint(averageEnemyPosition, BodyFlags.CommonCollisionExcludeFlagsForCombat, ref num);
			Vec3 enemyPosition = averageEnemyPosition.ToVec3(num);
			return (from position in tacticalPositions.Concat(enumerable).AddItem(tacticalPosition)
				where this.LineOfSightAllowsArtillery(position, enemyPosition)
				where this.IsPositionValidForArtillery(position)
				select position).ToList<TacticalPosition>();
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000C7964 File Offset: 0x000C5B64
		private bool IsPositionValidForArtillery(TacticalPosition position)
		{
			Vec2 asVec = position.Position.AsVec2;
			Vec3 groundVec3MT = position.Position.GetGroundVec3MT();
			Scene scene = Mission.Current.Scene;
			Vec3 vec;
			Vec3 vec2;
			scene.GetBoundingBox(out vec, out vec2);
			float num = 30f;
			bool flag = groundVec3MT.x < vec.x + num || groundVec3MT.x > vec2.x - num || groundVec3MT.y < vec.y + num || groundVec3MT.y > vec2.y - num;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Vec3 navMeshVec = position.Position.GetNavMeshVec3();
				bool flag3 = !navMeshVec.IsValid || !navMeshVec.IsNonZero;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					float num2 = 250f;
					float num3 = asVec.Distance(base.Team.QuerySystem.MedianPosition.AsVec2);
					bool flag4 = num3 > num2;
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x000C7A7C File Offset: 0x000C5C7C
		private bool LineOfSightAllowsArtillery(TacticalPosition position, Vec3 enemyPosition)
		{
			return true;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000C7A90 File Offset: 0x000C5C90
		private List<Axis> CreateArtilleryPositionAssessment()
		{
			List<Axis> list = new List<Axis>();
			float num = base.Team.QuerySystem.AveragePosition.Distance(base.Team.QuerySystem.AverageEnemyPosition);
			bool flag = num < 10f;
			if (flag)
			{
				num = 150f;
			}
			float num2;
			float num3;
			Mission.Current.Scene.GetTerrainMinMaxHeight(out num2, out num3);
			float num4 = num3 - num2;
			bool flag2 = num4 < 1f;
			if (flag2)
			{
				num2 = 0f;
				num3 = 100f;
			}
			list.Add(new Axis(0f, num, (float x) => x, CommonAIDecisionFunctions.TargetDistanceToHostiles(base.Team), null));
			list.Add(new Axis(0f, num, (float x) => 1f - x, CommonAIDecisionFunctions.TargetDistanceToOwnArmy(base.Team), null));
			list.Add(new Axis(0f, 1f, (float x) => x, CommonAIDecisionFunctions.AssessPositionForArtillery(), null));
			list.Add(new Axis(num2, num3, (float x) => x, CommonAIDecisionFunctions.PositionHeight(), null));
			return list;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x000C7C0C File Offset: 0x000C5E0C
		private List<TacticalPosition> ExtractPossibleTacticalPositionsFromTacticalRegion(TacticalRegion tacticalRegion)
		{
			List<TacticalPosition> list = new List<TacticalPosition>();
			list.AddRange(tacticalRegion.LinkedTacticalPositions);
			bool flag = tacticalRegion.tacticalRegionType == TacticalRegion.TacticalRegionTypeEnum.Forest;
			if (flag)
			{
				Vec2 vec = (base.Team.QuerySystem.AverageEnemyPosition - tacticalRegion.Position.AsVec2).Normalized();
				TacticalPosition tacticalPosition = new TacticalPosition(tacticalRegion.Position, vec, tacticalRegion.radius, 0f, false, TacticalPosition.TacticalPositionTypeEnum.Regional, TacticalRegion.TacticalRegionTypeEnum.Forest);
				list.Add(tacticalPosition);
				float num = tacticalRegion.radius * 0.87f;
				TacticalPosition tacticalPosition2 = new TacticalPosition(new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, tacticalRegion.Position.GetNavMeshVec3() + (num * vec).ToVec3(0f), false), vec, tacticalRegion.radius, 0f, false, TacticalPosition.TacticalPositionTypeEnum.Regional, TacticalRegion.TacticalRegionTypeEnum.Forest);
				list.Add(tacticalPosition2);
				TacticalPosition tacticalPosition3 = new TacticalPosition(new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, tacticalRegion.Position.GetNavMeshVec3() - (num * vec).ToVec3(0f), false), vec, tacticalRegion.radius, 0f, false, TacticalPosition.TacticalPositionTypeEnum.Regional, TacticalRegion.TacticalRegionTypeEnum.Forest);
				list.Add(tacticalPosition3);
			}
			return list;
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x000C7D61 File Offset: 0x000C5F61
		private void UpdateArtilleryPlacementTargets()
		{
			this._artilleryPlacerComponents.ForEach(delegate(WizardAIComponent component)
			{
				component.UpdateArtilleryTargetPosition(this._chosenArtilleryPosition);
			});
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x000C7D7C File Offset: 0x000C5F7C
		private bool HasBattleBeenJoined()
		{
			Formation mainInfantry = this._mainInfantry;
			return ((mainInfantry != null) ? mainInfantry.QuerySystem.ClosestSignificantlyLargeEnemyFormation : null) == null || this._mainInfantry.AI.ActiveBehavior is BehaviorCharge || this._mainInfantry.AI.ActiveBehavior is BehaviorTacticalCharge || (double)this._mainInfantry.CachedMedianPosition.AsVec2.Distance(this._mainInfantry.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.AsVec2) / (double)this._mainInfantry.QuerySystem.ClosestSignificantlyLargeEnemyFormation.MovementSpeedMaximum <= 5.0 + (this._hasBattleBeenJoined ? 5.0 : 0.0);
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x000C7E5C File Offset: 0x000C605C
		protected override bool CheckAndSetAvailableFormationsChanged()
		{
			int num = base.FormationsIncludingSpecialAndEmpty.ToList<Formation>().FindAll((Formation form) => form.CountOfUnits > 0).Count((Formation f) => f.IsAIControlled);
			bool flag = num != this._AIControlledFormationCount;
			bool flag2;
			if (flag)
			{
				this._AIControlledFormationCount = num;
				this.IsTacticReapplyNeeded = true;
				flag2 = true;
			}
			else
			{
				bool flag3 = (this._mainInfantry != null && (this._mainInfantry.CountOfUnits == 0 || !this._mainInfantry.QuerySystem.IsInfantryFormation)) || (this._archers != null && (this._archers.CountOfUnits == 0 || !this._archers.QuerySystem.IsRangedFormation)) || (this._leftCavalry != null && (this._leftCavalry.CountOfUnits == 0 || !this._leftCavalry.QuerySystem.IsCavalryFormation)) || (this._rightCavalry != null && (this._rightCavalry.CountOfUnits == 0 || !this._rightCavalry.QuerySystem.IsCavalryFormation)) || (this._artilleryFormation != null && this._artilleryFormation.CountOfUnits == 0) || (this._guardFormation != null && this._guardFormation.CountOfUnits == 0);
				flag2 = flag3 || (this._rangedCavalry != null && (this._rangedCavalry.CountOfUnits == 0 || !this._rangedCavalry.QuerySystem.IsRangedCavalryFormation));
			}
			return flag2;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x000C7FF4 File Offset: 0x000C61F4
		private void Defend()
		{
			bool flag = base.Team.IsPlayerTeam && !base.Team.IsPlayerGeneral && base.Team.IsPlayerSergeant;
			if (flag)
			{
				base.SoundTacticalHorn(TacticComponent.MoveHornSoundIndex);
			}
			bool flag2 = this._mainInfantry != null;
			if (flag2)
			{
				this._mainInfantry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._mainInfantry);
				this._mainInfantry.AI.SetBehaviorWeight<BehaviorDefend>(5f).TacticalDefendPosition = this._mainDefensiveLinePosition;
				this._mainInfantry.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
			}
			bool flag3 = this._artilleryFormation != null && this._artilleryFormation.CountOfUnits > 0 && this._chosenArtilleryPosition != null;
			if (flag3)
			{
				this._artilleryFormation.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._artilleryFormation);
				Vec2 vec = (this._chosenArtilleryPosition.TacticalPosition.Position.AsVec2 - base.Team.QuerySystem.AverageEnemyPosition).Normalized();
				WorldPosition worldPosition = new WorldPosition(Mission.Current.Scene, this._chosenArtilleryPosition.TacticalPosition.Position.GetGroundVec3MT() + vec.ToVec3(0f) * 35f);
				this._artilleryFormation.AI.SetBehaviorWeight<BehaviorDefend>(5f).DefensePosition = worldPosition;
				this._artilleryFormation.AI.SetBehaviorWeight<BehaviorSkirmishLine>(3f);
				this._artilleryFormation.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
			}
			bool flag4 = this._guardFormation != null && this._guardFormation.CountOfUnits > 0 && this._chosenArtilleryPosition != null;
			if (flag4)
			{
				this._guardFormation.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._guardFormation);
				this._guardFormation.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
				this._guardFormation.AI.SetBehaviorWeight<TORBehaviorProtectArtillery>(15f);
				this._guardFormation.AI.SetBehaviorWeight<BehaviorDefend>(10f).TacticalDefendPosition = this._chosenArtilleryPosition.TacticalPosition;
			}
			bool flag5 = this._archers != null;
			if (flag5)
			{
				this._archers.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._archers);
				this._archers.AI.SetBehaviorWeight<BehaviorSkirmishLine>(1f);
				this._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
				bool flag6 = this._linkedRangedDefensivePosition != null;
				if (flag6)
				{
					this._archers.AI.SetBehaviorWeight<BehaviorDefend>(10f).TacticalDefendPosition = this._linkedRangedDefensivePosition;
				}
			}
			bool flag7 = this._leftCavalry != null;
			if (flag7)
			{
				this._leftCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._leftCavalry);
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = FormationAI.BehaviorSide.Left;
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorCavalryScreen>(1f);
			}
			bool flag8 = this._rightCavalry != null;
			if (flag8)
			{
				this._rightCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rightCavalry);
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorProtectFlank>(1f).FlankSide = FormationAI.BehaviorSide.Right;
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorCavalryScreen>(1f);
			}
			bool flag9 = this._rangedCavalry == null;
			if (!flag9)
			{
				this._rangedCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rangedCavalry);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorHorseArcherSkirmish>(1f);
			}
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x000C83E4 File Offset: 0x000C65E4
		private void Engage()
		{
			bool flag = base.Team.IsPlayerTeam && !base.Team.IsPlayerGeneral && base.Team.IsPlayerSergeant;
			if (flag)
			{
				base.SoundTacticalHorn(TacticComponent.AttackHornSoundIndex);
			}
			bool flag2 = this._mainInfantry != null;
			if (flag2)
			{
				this._mainInfantry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._mainInfantry);
				this._mainInfantry.AI.SetBehaviorWeight<BehaviorDefend>(1f).TacticalDefendPosition = this._mainDefensiveLinePosition;
				this._mainInfantry.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
			}
			bool flag3 = this._archers != null;
			if (flag3)
			{
				this._archers.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._archers);
				this._archers.AI.SetBehaviorWeight<BehaviorSkirmish>(1f);
				this._archers.AI.SetBehaviorWeight<BehaviorScreenedSkirmish>(1f);
				bool flag4 = this._linkedRangedDefensivePosition != null;
				if (flag4)
				{
					this._archers.AI.SetBehaviorWeight<BehaviorDefend>(1f).TacticalDefendPosition = this._linkedRangedDefensivePosition;
				}
			}
			bool flag5 = this._leftCavalry != null;
			if (flag5)
			{
				this._leftCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._leftCavalry);
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorFlank>(1f);
				this._leftCavalry.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
			}
			bool flag6 = this._rightCavalry != null;
			if (flag6)
			{
				this._rightCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rightCavalry);
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorFlank>(1f);
				this._rightCavalry.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
			}
			bool flag7 = this._rangedCavalry == null;
			if (!flag7)
			{
				this._rangedCavalry.AI.ResetBehaviorWeights();
				TacticComponent.SetDefaultBehaviorWeights(this._rangedCavalry);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorMountedSkirmish>(1f);
				this._rangedCavalry.AI.SetBehaviorWeight<BehaviorHorseArcherSkirmish>(1f);
			}
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x000C8620 File Offset: 0x000C6820
		protected override void OnCancel()
		{
			this._usingMachines = false;
			this.StopUsingAllMachines();
			(from unit in this._artilleryFormation.Arrangement.GetAllUnits()
				select (Agent)unit).ToList<Agent>().ForEach(delegate(Agent agent)
			{
				agent.Formation = this._archers;
			});
			(from unit in this._guardFormation.Arrangement.GetAllUnits()
				select (Agent)unit).ToList<Agent>().ForEach(delegate(Agent agent)
			{
				agent.Formation = this._mainInfantry;
			});
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000C86D4 File Offset: 0x000C68D4
		protected override void StopUsingAllMachines()
		{
			bool usingMachines = this._usingMachines;
			if (!usingMachines)
			{
				base.StopUsingAllMachines();
			}
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x000C86F8 File Offset: 0x000C68F8
		protected void ResumeUsingMachines()
		{
			foreach (UsableMachine usableMachine in this._artilleryFormation.GetUsedMachines().ToList<UsableMachine>())
			{
				this._artilleryFormation.StartUsingMachine(usableMachine, false);
			}
			this._usingMachines = true;
		}

		// Token: 0x04000C3F RID: 3135
		private readonly Formation _artilleryFormation;

		// Token: 0x04000C40 RID: 3136
		private readonly Formation _guardFormation;

		// Token: 0x04000C41 RID: 3137
		private List<Axis> _positionScoring;

		// Token: 0x04000C42 RID: 3138
		private List<Target> _latestScoredPositions;

		// Token: 0x04000C43 RID: 3139
		private readonly List<WizardAIComponent> _artilleryPlacerComponents;

		// Token: 0x04000C44 RID: 3140
		private Target _chosenArtilleryPosition;

		// Token: 0x04000C45 RID: 3141
		private TacticalPosition _mainDefensiveLinePosition;

		// Token: 0x04000C46 RID: 3142
		private TacticalPosition _linkedRangedDefensivePosition;

		// Token: 0x04000C47 RID: 3143
		private bool _usingMachines = true;

		// Token: 0x04000C48 RID: 3144
		private bool _hasBattleBeenJoined;
	}
}
