using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security;
using NLog;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.AI.CastingAI
{
	// Token: 0x020002B8 RID: 696
	public static class AgentCastingBehaviorConfiguration
	{
		// Token: 0x060016FD RID: 5885 RVA: 0x000CAB80 File Offset: 0x000C8D80
		[SecurityCritical]
		[HandleProcessCorruptedStateExceptions]
		public static List<Target> FindTargets(Agent agent, AbilityTemplate abilityTemplate)
		{
			bool flag = abilityTemplate.AbilityTargetType == AbilityTargetType.AlliesInAOE || abilityTemplate.AbilityEffectType == AbilityEffectType.Heal || abilityTemplate.AbilityTargetType == AbilityTargetType.SingleAlly || (abilityTemplate.AssociatedTriggeredEffectTemplates.Count > 0 && abilityTemplate.AssociatedTriggeredEffectTemplates[0].TargetType == TargetType.Friendly);
			List<Target> list;
			if (flag)
			{
				IEnumerable<Formation> enumerable = agent.Team.GetAllyTeams().SelectMany((Team team) => team.GetFormations());
				Func<Formation, bool> func;
				if ((func = AgentCastingBehaviorConfiguration.<>O.<0>__IsValidFormationTarget) == null)
				{
					func = (AgentCastingBehaviorConfiguration.<>O.<0>__IsValidFormationTarget = new Func<Formation, bool>(AgentCastingBehaviorConfiguration.IsValidFormationTarget));
				}
				list = (from form in enumerable.Where(func)
					select new Target
					{
						Formation = form
					}).ToList<Target>();
			}
			else
			{
				bool flag2 = abilityTemplate.AbilityEffectType == AbilityEffectType.Summoning || abilityTemplate.AbilityTargetType == AbilityTargetType.Self;
				if (flag2)
				{
					list = new List<Target>
					{
						new Target
						{
							Formation = agent.Formation,
							Agent = agent
						}
					};
				}
				else
				{
					List<Target> list2;
					try
					{
						IEnumerable<Formation> enumerable2 = agent.Team.GetEnemyTeams().SelectMany((Team team) => team.GetFormations());
						Func<Formation, bool> func2;
						if ((func2 = AgentCastingBehaviorConfiguration.<>O.<0>__IsValidFormationTarget) == null)
						{
							func2 = (AgentCastingBehaviorConfiguration.<>O.<0>__IsValidFormationTarget = new Func<Formation, bool>(AgentCastingBehaviorConfiguration.IsValidFormationTarget));
						}
						list2 = (from form in enumerable2.Where(func2)
							select new Target
							{
								Formation = form
							}).ToList<Target>();
					}
					catch (AccessViolationException ex)
					{
						string text = "AgentCastingBehaviorConfig : access violation exception when creating the list of enemy formations.\n";
						AccessViolationException ex2 = ex;
						TORCommon.Log(text + ((ex2 != null) ? ex2.ToString() : null), LogLevel.Fatal);
						list2 = new List<Target>();
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000CAD5C File Offset: 0x000C8F5C
		public static List<AbstractAgentCastingBehavior> PrepareCastingBehaviors(Agent agent)
		{
			List<AbstractAgentCastingBehavior> list = new List<AbstractAgentCastingBehavior>();
			int num = 0;
			foreach (AbilityTemplate abilityTemplate in agent.GetComponent<AbilityComponent>().GetKnownAbilityTemplates())
			{
				list.Add(AgentCastingBehaviorConfiguration.BehaviorByType.GetValueOrDefault(abilityTemplate.AbilityEffectType, AgentCastingBehaviorConfiguration.BehaviorByType[AbilityEffectType.Missile])(agent, num, abilityTemplate));
				num++;
			}
			list.Add(new PreserveWindsAgentCastingBehavior(agent, new AbilityTemplate
			{
				AbilityTargetType = AbilityTargetType.Self
			}, num));
			return list;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000CAE0C File Offset: 0x000C900C
		private static Func<AbstractAgentCastingBehavior, List<Axis>> CreateSummoningAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 1f, (float x) => 1f - x, CommonAIDecisionFunctions.BalanceOfPower(behavior.Agent), null));
				return list;
			};
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000CAE40 File Offset: 0x000C9040
		private static Func<AbstractAgentCastingBehavior, List<Axis>> CreateArtilleryPlacementAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 100f, (float x) => 1f - x, CommonAIDecisionFunctions.DistanceToTarget(() => behavior.Agent.Team.QuerySystem.MedianPosition.GetGroundVec3MT()), null));
				list.Add(new Axis(0f, 70f, (float x) => x, CommonAIDecisionFunctions.TargetDistanceToHostiles(behavior.Agent.Team), null));
				list.Add(new Axis(0f, 1f, (float x) => x, CommonAIDecisionFunctions.AssessPositionForArtillery(), null));
				return list;
			};
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000CAE74 File Offset: 0x000C9074
		private static Func<AbstractAgentCastingBehavior, List<Axis>> CreateAoEAdjacentSpellAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 1f, (float x) => x, (Target target) => 0.45f, null));
				List<Axis> list2 = list;
				bool flag = behavior.AbilityTemplate.AbilityTargetType > AbilityTargetType.Self;
				if (flag)
				{
					list2.Add(new Axis(0f, 100f, (float x) => 1f - x, CommonAIDecisionFunctions.DistanceToTarget(() => behavior.Agent.Position), null));
					list2.Add(new Axis(0f, 5f, (float x) => 1f - x, CommonAIDecisionFunctions.TargetDistanceToHostiles(null), null));
					list2.Add(new Axis(0f, 3f, (float x) => 1f - x + 0.1f, CommonAIDecisionFunctions.TargetSpeed(), null));
					list2.Add(new Axis(0f, 0.5f, (float x) => x + 0.01f, CommonAIDecisionFunctions.FormationUnderFire(), null));
				}
				return list2;
			};
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x000CAEA8 File Offset: 0x000C90A8
		private static Func<AbstractAgentCastingBehavior, List<Axis>> CreatePreserveWindsAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 1f, (float x) => (float)Math.Min(0.4, (double)(1f - x)), CommonAIDecisionFunctions.WindsOfMagicRemainingRatio(behavior.Agent), null));
				return list;
			};
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x000CAEDC File Offset: 0x000C90DC
		private static Func<AbstractAgentCastingBehavior, List<Axis>> CreateTacticalTeleportAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 1f, (float x) => x, (Target target) => target.UtilityValue, null));
				return list;
			};
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x000CAF10 File Offset: 0x000C9110
		public static Func<AbstractAgentCastingBehavior, List<Axis>> CreateAoETargetedOffensiveSpellAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 120f, (float x) => 1f - x, CommonAIDecisionFunctions.DistanceToTarget(() => behavior.Agent.Position), null));
				list.Add(new Axis(0f, CommonAIDecisionFunctions.CalculateEnemyTotalPower(behavior.Agent.Team) / 4f, (float x) => x, CommonAIDecisionFunctions.FormationPower(), null));
				list.Add(new Axis(0f, 1f, (float x) => x + 0.3f, CommonAIDecisionFunctions.RangedUnitRatio(), null));
				return list;
			};
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x000CAF44 File Offset: 0x000C9144
		public static Func<AbstractAgentCastingBehavior, List<Axis>> CreateBuffSpellAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 50f, (float x) => ScoringFunctions.Logistic(0.4f, 1f, 20f, 1f)(1f - x), CommonAIDecisionFunctions.DistanceToTarget(() => behavior.Agent.Position), null));
				list.Add(new Axis(0f, 20f, (float x) => 1f - x, CommonAIDecisionFunctions.TargetDistanceToHostiles(null), null));
				list.Add(new Axis(0f, CommonAIDecisionFunctions.CalculateTeamTotalPower(behavior.Agent.Team), (float x) => x, CommonAIDecisionFunctions.FormationPower(), null));
				list.Add(new Axis(1f, 2.5f, (float x) => 1f - x, CommonAIDecisionFunctions.Dispersedness(), null));
				return list;
			};
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x000CAF78 File Offset: 0x000C9178
		public static Func<AbstractAgentCastingBehavior, List<Axis>> CreateAoEDirectionalSpellAxis()
		{
			return delegate(AbstractAgentCastingBehavior behavior)
			{
				List<Axis> list = new List<Axis>();
				list.Add(new Axis(0f, 50f, (float x) => ScoringFunctions.Logistic(0.4f, 1f, 20f, 1f)(1f - x), CommonAIDecisionFunctions.DistanceToTarget(() => behavior.Agent.Position), null));
				list.Add(new Axis(0f, 15f, (float x) => 1f - x, CommonAIDecisionFunctions.TargetDistanceToHostiles(null), null));
				list.Add(new Axis(0f, CommonAIDecisionFunctions.CalculateEnemyTotalPower(behavior.Agent.Team), (float x) => x, CommonAIDecisionFunctions.FormationPower(), null));
				list.Add(new Axis(1f, 2.5f, (float x) => 1f - x, CommonAIDecisionFunctions.Dispersedness(), null));
				list.Add(new Axis(0f, 1f, (float x) => 1f - x, CommonAIDecisionFunctions.CavalryUnitRatio(), null));
				return list;
			};
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x000CAFAC File Offset: 0x000C91AC
		private static void ReportInvalidFormationTarget(string reason, Formation formation, Exception exception = null)
		{
			string text = string.Concat(new string[]
			{
				"invalid formation target in IsValidFormationTarget | reason=",
				reason,
				" | formation=",
				(formation != null) ? formation.Index.ToString() : "null",
				(exception != null) ? (" | ex=" + exception.GetType().Name + ": " + exception.Message) : ""
			});
			TORCommon.Log(text, LogLevel.Error);
			bool flag = AgentCastingBehaviorConfiguration._reportedInvalidFormationTargets.Add(text);
			if (flag)
			{
				TORCommon.Say(text);
			}
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000CB048 File Offset: 0x000C9248
		private static bool IsValidFormationTarget(Formation formation)
		{
			bool flag = formation == null;
			bool flag2;
			if (flag)
			{
				AgentCastingBehaviorConfiguration.ReportInvalidFormationTarget("formation null", null, null);
				flag2 = false;
			}
			else
			{
				try
				{
					bool flag3 = formation.QuerySystem == null;
					if (flag3)
					{
						AgentCastingBehaviorConfiguration.ReportInvalidFormationTarget("query system null", formation, null);
						flag2 = false;
					}
					else
					{
						bool flag4 = formation.CountOfUnits > 0;
						if (flag4)
						{
							flag2 = true;
						}
						else
						{
							bool flag5 = formation.GetMedianAgent(false, false, formation.CurrentPosition) != null;
							if (flag5)
							{
								flag2 = true;
							}
							else
							{
								AgentCastingBehaviorConfiguration.ReportInvalidFormationTarget("empty formation/ median agent null", formation, null);
								flag2 = false;
							}
						}
					}
				}
				catch (NullReferenceException ex)
				{
					AgentCastingBehaviorConfiguration.ReportInvalidFormationTarget("null ref during validation", formation, ex);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x04000C79 RID: 3193
		public static readonly Dictionary<AbilityEffectType, Func<Agent, int, AbilityTemplate, AbstractAgentCastingBehavior>> BehaviorByType = new Dictionary<AbilityEffectType, Func<Agent, int, AbilityTemplate, AbstractAgentCastingBehavior>>
		{
			{
				AbilityEffectType.Blast,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new AoETargetedCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Bombardment,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new AoETargetedCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Vortex,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new AoETargetedCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Heal,
				delegate(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate)
				{
					bool flag = abilityTemplate.AbilityTargetType == AbilityTargetType.AlliesInAOE;
					AbstractAgentCastingBehavior abstractAgentCastingBehavior;
					if (flag)
					{
						abstractAgentCastingBehavior = new SelectMultiTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
					}
					else
					{
						bool flag2 = abilityTemplate.AbilityTargetType == AbilityTargetType.Self || abilityTemplate.AbilityTargetType == AbilityTargetType.SingleAlly;
						if (flag2)
						{
							abstractAgentCastingBehavior = new SelectSingleTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
						else
						{
							abstractAgentCastingBehavior = new SelectMultiTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
					}
					return abstractAgentCastingBehavior;
				}
			},
			{
				AbilityEffectType.Hex,
				delegate(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate)
				{
					bool flag3 = abilityTemplate.AbilityTargetType == AbilityTargetType.EnemiesInAOE;
					AbstractAgentCastingBehavior abstractAgentCastingBehavior2;
					if (flag3)
					{
						abstractAgentCastingBehavior2 = new SelectMultiTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
					}
					else
					{
						bool flag4 = abilityTemplate.AbilityTargetType == AbilityTargetType.SingleEnemy;
						if (flag4)
						{
							abstractAgentCastingBehavior2 = new SelectSingleTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
						else
						{
							abstractAgentCastingBehavior2 = new AoETargetedCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
					}
					return abstractAgentCastingBehavior2;
				}
			},
			{
				AbilityEffectType.Augment,
				delegate(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate)
				{
					bool flag5 = abilityTemplate.AbilityTargetType == AbilityTargetType.AlliesInAOE;
					AbstractAgentCastingBehavior abstractAgentCastingBehavior3;
					if (flag5)
					{
						abstractAgentCastingBehavior3 = new SelectMultiTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
					}
					else
					{
						bool flag6 = abilityTemplate.AbilityTargetType == AbilityTargetType.Self || abilityTemplate.AbilityTargetType == AbilityTargetType.SingleAlly;
						if (flag6)
						{
							abstractAgentCastingBehavior3 = new SelectSingleTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
						else
						{
							abstractAgentCastingBehavior3 = new SelectMultiTargetCastingBehavior(agent, abilityTemplate, abilityIndex);
						}
					}
					return abstractAgentCastingBehavior3;
				}
			},
			{
				AbilityEffectType.TacticalReposition,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new TacticalTeleportCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Missile,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new MissileCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.SeekerMissile,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new MissileCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Summoning,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new SummoningCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.Wind,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new AoEDirectionalCastingBehavior(agent, abilityTemplate, abilityIndex)
			},
			{
				AbilityEffectType.ArtilleryPlacement,
				(Agent agent, int abilityIndex, AbilityTemplate abilityTemplate) => new ArtilleryPlacementCastingBehavior(agent, abilityTemplate, abilityIndex)
			}
		};

		// Token: 0x04000C7A RID: 3194
		public static readonly Dictionary<Type, Func<AbstractAgentCastingBehavior, List<Axis>>> UtilityByType = new Dictionary<Type, Func<AbstractAgentCastingBehavior, List<Axis>>>
		{
			{
				typeof(PreserveWindsAgentCastingBehavior),
				AgentCastingBehaviorConfiguration.CreatePreserveWindsAxis()
			},
			{
				typeof(MissileCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateAoETargetedOffensiveSpellAxis()
			},
			{
				typeof(AoETargetedCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateAoETargetedOffensiveSpellAxis()
			},
			{
				typeof(AoEAdjacentCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateAoEAdjacentSpellAxis()
			},
			{
				typeof(AoEDirectionalCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateAoEDirectionalSpellAxis()
			},
			{
				typeof(SelectMultiTargetCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateBuffSpellAxis()
			},
			{
				typeof(SelectSingleTargetCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateBuffSpellAxis()
			},
			{
				typeof(TacticalTeleportCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateTacticalTeleportAxis()
			},
			{
				typeof(SummoningCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateSummoningAxis()
			},
			{
				typeof(ArtilleryPlacementCastingBehavior),
				AgentCastingBehaviorConfiguration.CreateArtilleryPlacementAxis()
			}
		};

		// Token: 0x04000C7B RID: 3195
		private static readonly HashSet<string> _reportedInvalidFormationTargets = new HashSet<string>();

		// Token: 0x02000580 RID: 1408
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001778 RID: 6008
			public static Func<Formation, bool> <0>__IsValidFormationTarget;
		}
	}
}
