using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000254 RID: 596
	internal sealed class MonsterGateDetachment : IDetachment
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000B8A95 File Offset: 0x000B6C95
		public MBReadOnlyList<Formation> UserFormations
		{
			get
			{
				return this._userFormations;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x000B8A9D File Offset: 0x000B6C9D
		public bool IsLoose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000B8AA0 File Offset: 0x000B6CA0
		public bool IsAgentUsingOrInterested(Agent agent)
		{
			return this._agents.Contains(agent);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x000B8AC0 File Offset: 0x000B6CC0
		public float? GetWeightOfNextSlot(BattleSideEnum side)
		{
			return null;
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000B8ADC File Offset: 0x000B6CDC
		public float GetDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x000B8AF4 File Offset: 0x000B6CF4
		public float ComputeAndCacheDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000B8B0C File Offset: 0x000B6D0C
		public float GetDetachmentWeightFromCache()
		{
			return float.MinValue;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000B8B23 File Offset: 0x000B6D23
		public void GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples)
		{
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000B8B28 File Offset: 0x000B6D28
		public bool IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent)
		{
			return false;
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000B8B3C File Offset: 0x000B6D3C
		public bool IsAgentEligible(Agent agent)
		{
			return agent.Detachment == this;
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x000B8B57 File Offset: 0x000B6D57
		public void AddAgentAtSlotIndex(Agent agent, int slotIndex)
		{
			this.AddAgent(agent, slotIndex, Agent.AIScriptedFrameFlags.None);
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, true);
			}
			agent.Detachment = this;
			agent.SetDetachmentWeight(1f);
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x000B8B8C File Offset: 0x000B6D8C
		public Agent GetMovingAgentAtSlotIndex(int slotIndex)
		{
			return (slotIndex >= 0 && slotIndex < this._agents.Count) ? this._agents[slotIndex] : null;
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x000B8BBF File Offset: 0x000B6DBF
		public void MarkSlotAtIndex(int slotIndex)
		{
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x000B8BC4 File Offset: 0x000B6DC4
		public bool IsDetachmentRecentlyEvaluated()
		{
			return true;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x000B8BD7 File Offset: 0x000B6DD7
		public void UnmarkDetachment()
		{
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x000B8BDC File Offset: 0x000B6DDC
		public float? GetWeightOfAgentAtNextSlot(List<Agent> candidates, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x000B8BFC File Offset: 0x000B6DFC
		public float? GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> agentTemplateScores, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000B8C1C File Offset: 0x000B6E1C
		public float GetTemplateWeightOfAgent(Agent candidate)
		{
			return float.MaxValue;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x000B8C34 File Offset: 0x000B6E34
		public List<float> GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue)
		{
			return oldValue;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000B8C48 File Offset: 0x000B6E48
		public float GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex)
		{
			return float.MaxValue;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x000B8C60 File Offset: 0x000B6E60
		public float GetWeightOfOccupiedSlot(Agent detachedAgent)
		{
			return float.MinValue;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000B8C78 File Offset: 0x000B6E78
		public float? GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> candidates, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000B8C98 File Offset: 0x000B6E98
		public bool IsStandingPointAvailableForAgent(Agent agent)
		{
			return false;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000B8CAC File Offset: 0x000B6EAC
		public void AddAgent(Agent agent, int slotIndex = -1, Agent.AIScriptedFrameFlags customFlags = Agent.AIScriptedFrameFlags.None)
		{
			bool flag = !this._agents.Contains(agent);
			if (flag)
			{
				this._agents.Add(agent);
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000B8CDC File Offset: 0x000B6EDC
		public void RemoveAgent(Agent detachedAgent)
		{
			this._agents.Remove(detachedAgent);
			detachedAgent.DisableScriptedMovement();
			detachedAgent.DisableScriptedCombatMovement();
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000B8CFC File Offset: 0x000B6EFC
		public int GetNumberOfUsableSlots()
		{
			return int.MaxValue;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x000B8D14 File Offset: 0x000B6F14
		public void FormationStartUsing(Formation formation)
		{
			bool flag = !this._userFormations.Contains(formation);
			if (flag)
			{
				this._userFormations.Add(formation);
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x000B8D44 File Offset: 0x000B6F44
		public void FormationStopUsing(Formation formation)
		{
			this._userFormations.Remove(formation);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x000B8D54 File Offset: 0x000B6F54
		public bool IsUsedByFormation(Formation formation)
		{
			return this._userFormations.Contains(formation);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x000B8D74 File Offset: 0x000B6F74
		public WorldFrame? GetAgentFrame(Agent detachedAgent)
		{
			return null;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000B8D8F File Offset: 0x000B6F8F
		public void ResetEvaluation()
		{
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x000B8D94 File Offset: 0x000B6F94
		public bool IsEvaluated()
		{
			return true;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000B8DA7 File Offset: 0x000B6FA7
		public void SetAsEvaluated()
		{
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000B8DAC File Offset: 0x000B6FAC
		public void OnFormationLeave(Formation formation)
		{
			for (int i = this._agents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._agents[i];
				bool flag = agent.Formation == formation && !agent.IsPlayerControlled;
				if (flag)
				{
					this.RemoveAgent(agent);
					formation.AttachUnit(agent);
				}
			}
		}

		// Token: 0x04000B1A RID: 2842
		private readonly MBList<Formation> _userFormations = new MBList<Formation>();

		// Token: 0x04000B1B RID: 2843
		private readonly List<Agent> _agents = new List<Agent>();
	}
}
