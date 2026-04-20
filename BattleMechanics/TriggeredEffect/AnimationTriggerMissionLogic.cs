using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x02000258 RID: 600
	public class AnimationTriggerMissionLogic : MissionLogic
	{
		// Token: 0x0600149E RID: 5278 RVA: 0x000B9A1C File Offset: 0x000B7C1C
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			bool flag = !Mission.Current.HasMissionBehavior<BattleSpawnLogic>() && Game.Current.GameType is Campaign;
			if (!flag)
			{
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					bool flag2 = !agent.IsHero && agent.Character != null && agent.Character.HasAttribute("HasAnimationTriggeredEffects");
					if (flag2)
					{
						this._trackedAgents.Add(agent, new MBList<AnimationTriggerTuple>());
					}
					else
					{
						bool flag3 = agent.IsHero && agent.GetHero() != null && agent.GetHero().HasAttribute("HasAnimationTriggeredEffects");
						if (flag3)
						{
							this._trackedAgents.Add(agent, new MBList<AnimationTriggerTuple>());
						}
					}
				}
			}
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x000B9AD8 File Offset: 0x000B7CD8
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			this._trackedAgents.Remove(affectedAgent);
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x000B9AE8 File Offset: 0x000B7CE8
		public override void OnAgentDeleted(Agent affectedAgent)
		{
			this._trackedAgents.Remove(affectedAgent);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x000B9AF8 File Offset: 0x000B7CF8
		public override void OnMissionTick(float dt)
		{
			foreach (KeyValuePair<Agent, MBList<AnimationTriggerTuple>> keyValuePair in this._trackedAgents.ToMBList<KeyValuePair<Agent, MBList<AnimationTriggerTuple>>>())
			{
				Agent key = keyValuePair.Key;
				bool flag = !key.IsActive() || key.IsFadingOut();
				if (!flag)
				{
					ActionIndexCache anim = key.GetCurrentAction(1);
					bool flag2 = AnimationTriggerManager.HasTriggersForAction(anim.GetName());
					if (flag2)
					{
						bool flag3 = !this._trackedAgents[key].AnyQ((AnimationTriggerTuple x) => x.ActionName == anim.GetName());
						if (flag3)
						{
							this._trackedAgents[key].Add(new AnimationTriggerTuple
							{
								ActionName = anim.GetName(),
								HasTriggered = false
							});
						}
						else
						{
							AnimationTriggerTuple animationTriggerTuple = keyValuePair.Value.FirstOrDefaultQ((AnimationTriggerTuple x) => x.ActionName == anim.GetName());
							AnimationTrigger triggerForAction = AnimationTriggerManager.GetTriggerForAction(animationTriggerTuple.ActionName);
							float currentActionProgress = key.GetCurrentActionProgress(1);
							bool flag4 = !animationTriggerTuple.HasTriggered && currentActionProgress > triggerForAction.AnimationPercent;
							if (flag4)
							{
								this._trackedAgents[key].FirstOrDefaultQ((AnimationTriggerTuple x) => x.ActionName == anim.GetName()).HasTriggered = true;
								Vec3 vec = key.Position;
								MBAgentVisuals agentVisuals = key.AgentVisuals;
								bool flag5 = agentVisuals != null && agentVisuals.IsValid();
								if (flag5)
								{
									Skeleton skeleton = agentVisuals.GetSkeleton();
									bool flag6 = skeleton != null;
									if (flag6)
									{
										vec = agentVisuals.GetGlobalFrame().TransformToParent(in skeleton.GetBoneEntitialFrame(triggerForAction.BoneIndex).origin);
									}
								}
								this.TriggerEffect(triggerForAction.TriggeredEffectId, vec, key);
							}
							else
							{
								bool flag7 = animationTriggerTuple.HasTriggered && currentActionProgress < triggerForAction.AnimationPercent;
								if (flag7)
								{
									this._trackedAgents[key].FirstOrDefaultQ((AnimationTriggerTuple x) => x.ActionName == anim.GetName()).HasTriggered = false;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x000B9D4C File Offset: 0x000B7F4C
		private void TriggerEffect(string effectName, Vec3 position, Agent agent)
		{
			TriggeredEffect triggeredEffect = TriggeredEffectManager.CreateNew(effectName);
			triggeredEffect.Trigger(position, Vec3.Up, agent, null, null, -1);
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x000B9D74 File Offset: 0x000B7F74
		private void ApplySplashDamage(Agent affector, Vec3 position, float explosionRadius, int explosionDamage, float damageVariance)
		{
			MBList<Agent> mblist = new MBList<Agent>();
			foreach (Agent agent in Mission.Current.GetNearbyEnemyAgents(position.AsVec2, explosionRadius, base.Mission.PlayerTeam, mblist).ToArray())
			{
				float num = agent.Position.Distance(position);
				bool flag = num <= explosionRadius;
				if (flag)
				{
					float num2 = (float)explosionDamage * MBRandom.RandomFloatRanged(1f - damageVariance, 1f + damageVariance);
					float num3 = (explosionRadius - num) / explosionRadius * num2;
					agent.ApplyDamage((int)num3, position, affector, true, true, false);
				}
			}
		}

		// Token: 0x04000B2D RID: 2861
		private Dictionary<Agent, MBList<AnimationTriggerTuple>> _trackedAgents = new Dictionary<Agent, MBList<AnimationTriggerTuple>>();
	}
}
