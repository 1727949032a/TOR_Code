using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.AI.TeamAI.TeamBehavior
{
	// Token: 0x020002A2 RID: 674
	public class TORTeamAIGeneral : TeamAIGeneral
	{
		// Token: 0x06001677 RID: 5751 RVA: 0x000C6BA9 File Offset: 0x000C4DA9
		public TORTeamAIGeneral(Mission currentMission, Team currentTeam, float thinkTimerTime = 10f, float applyTimerTime = 1f)
			: base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.OnNotifyTacticalDecision = (TeamAIComponent.TacticalDecisionDelegate)Delegate.Combine(this.OnNotifyTacticalDecision, new TeamAIComponent.TacticalDecisionDelegate(this.RecieveNewTacticalDecision));
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000C6BDA File Offset: 0x000C4DDA
		private void RecieveNewTacticalDecision(in TacticalDecision decision)
		{
			TORCommon.Say(string.Format("Team {0} recieved new tactic: {1}", this.Team.ToString(), base.CurrentTactic.ToString()));
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000C6C04 File Offset: 0x000C4E04
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			bool isServer = GameNetwork.IsServer;
			if (isServer)
			{
				formation.ForceCalculateCaches();
				bool flag = formation.AI.GetBehavior<BehaviorCharge>() != null;
				if (!flag)
				{
					this.AddFormationBehaviors(formation);
				}
			}
			else
			{
				bool flag2 = GameNetwork.IsClientOrReplay || formation.AI.GetBehavior<BehaviorCharge>() != null;
				if (!flag2)
				{
					formation.ForceCalculateCaches();
					this.AddFormationBehaviors(formation);
				}
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x000C6C74 File Offset: 0x000C4E74
		private void AddFormationBehaviors(Formation formation)
		{
			bool flag = formation.FormationIndex == FormationClass.NumberOfRegularFormations;
			if (flag)
			{
				formation.AI.AddAiBehavior(new BehaviorGeneral(formation));
			}
			else
			{
				bool flag2 = formation.FormationIndex == FormationClass.Bodyguard;
				if (flag2)
				{
					formation.AI.AddAiBehavior(new BehaviorProtectGeneral(formation));
				}
			}
			formation.AI.AddAiBehavior(new BehaviorCharge(formation));
			formation.AI.AddAiBehavior(new BehaviorPullBack(formation));
			formation.AI.AddAiBehavior(new BehaviorRegroup(formation));
			formation.AI.AddAiBehavior(new BehaviorReserve(formation));
			formation.AI.AddAiBehavior(new BehaviorRetreat(formation));
			formation.AI.AddAiBehavior(new BehaviorStop(formation));
			formation.AI.AddAiBehavior(new BehaviorTacticalCharge(formation));
			formation.AI.AddAiBehavior(new BehaviorAdvance(formation));
			formation.AI.AddAiBehavior(new BehaviorCautiousAdvance(formation));
			formation.AI.AddAiBehavior(new BehaviorCavalryScreen(formation));
			formation.AI.AddAiBehavior(new BehaviorDefensiveRing(formation));
			formation.AI.AddAiBehavior(new BehaviorFireFromInfantryCover(formation));
			formation.AI.AddAiBehavior(new BehaviorFlank(formation));
			formation.AI.AddAiBehavior(new BehaviorHoldHighGround(formation));
			formation.AI.AddAiBehavior(new BehaviorHorseArcherSkirmish(formation));
			formation.AI.AddAiBehavior(new BehaviorMountedSkirmish(formation));
			formation.AI.AddAiBehavior(new BehaviorProtectFlank(formation));
			formation.AI.AddAiBehavior(new BehaviorScreenedSkirmish(formation));
			formation.AI.AddAiBehavior(new BehaviorSkirmish(formation));
			formation.AI.AddAiBehavior(new BehaviorSkirmishBehindFormation(formation));
			formation.AI.AddAiBehavior(new BehaviorSkirmishLine(formation));
			formation.AI.AddAiBehavior(new BehaviorVanguard(formation));
			formation.AI.AddAiBehavior(new TORBehaviorDefend(formation));
			formation.AI.AddAiBehavior(new TORBehaviorProtectArtillery(formation));
		}
	}
}
