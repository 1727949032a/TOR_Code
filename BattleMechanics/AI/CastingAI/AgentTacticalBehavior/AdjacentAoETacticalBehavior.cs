using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior
{
	// Token: 0x020002BD RID: 701
	public class AdjacentAoETacticalBehavior : AbstractAgentTacticalBehavior
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x000CB81B File Offset: 0x000C9A1B
		// (set) Token: 0x06001725 RID: 5925 RVA: 0x000CB823 File Offset: 0x000C9A23
		public AbstractAgentCastingBehavior CastingBehavior { get; set; }

		// Token: 0x06001726 RID: 5926 RVA: 0x000CB82C File Offset: 0x000C9A2C
		public AdjacentAoETacticalBehavior(Agent agent, HumanAIComponent aiComponent, AbstractAgentCastingBehavior castingBehavior)
			: base(agent, aiComponent)
		{
			this.CastingBehavior = castingBehavior;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000CB840 File Offset: 0x000C9A40
		private void CalculateCastingTarget(Target target)
		{
			Vec3 vec;
			if (target.Formation == null)
			{
				Vec3 selectedWorldPosition = target.SelectedWorldPosition;
				vec = ((target.SelectedWorldPosition != Vec3.Zero) ? target.SelectedWorldPosition : ((target.TacticalPosition != null) ? target.TacticalPosition.Position.GetGroundVec3MT() : this.Agent.Position));
			}
			else
			{
				vec = AdjacentAoETacticalBehavior.CalculateCastingPosition(target.Formation);
			}
			this.CastingPosition = vec;
			WorldPosition worldPosition = new WorldPosition(Mission.Current.Scene, this.CastingPosition);
			this.Agent.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x000CB8DC File Offset: 0x000C9ADC
		private static Vec3 CalculateCastingPosition(Formation targetFormation)
		{
			WorldPosition cachedMedianPosition = targetFormation.CachedMedianPosition;
			return cachedMedianPosition.GetGroundVec3MT() + (targetFormation.Direction * targetFormation.CachedMovementSpeed).ToVec3(cachedMedianPosition.GetGroundZMT());
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x000CB921 File Offset: 0x000C9B21
		public override void ApplyBehaviorParams()
		{
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x000CB924 File Offset: 0x000C9B24
		public override void Tick()
		{
			this.CalculateCastingTarget(this.CastingBehavior.CurrentTarget);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x000CB939 File Offset: 0x000C9B39
		public override void SetCurrentTarget(Target target)
		{
			this.CastingBehavior.SetCurrentTarget(target);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000CB949 File Offset: 0x000C9B49
		public override void Terminate()
		{
			this.Agent.DisableScriptedMovement();
		}

		// Token: 0x04000C86 RID: 3206
		public Vec3 CastingPosition;
	}
}
