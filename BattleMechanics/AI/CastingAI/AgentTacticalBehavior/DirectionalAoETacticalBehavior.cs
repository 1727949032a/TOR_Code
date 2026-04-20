using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior
{
	// Token: 0x020002BE RID: 702
	public class DirectionalAoETacticalBehavior : AbstractAgentTacticalBehavior
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x000CB958 File Offset: 0x000C9B58
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x000CB960 File Offset: 0x000C9B60
		public AbstractAgentCastingBehavior CastingBehavior { get; set; }

		// Token: 0x0600172F RID: 5935 RVA: 0x000CB969 File Offset: 0x000C9B69
		public DirectionalAoETacticalBehavior(Agent agent, HumanAIComponent aiComponent, AbstractAgentCastingBehavior castingBehavior)
			: base(agent, aiComponent)
		{
			this.CastingBehavior = castingBehavior;
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000CB980 File Offset: 0x000C9B80
		private Vec3 CalculateCastingPosition(Formation targetFormation)
		{
			Vec2 estimatedDirection = targetFormation.QuerySystem.EstimatedDirection;
			Agent medianAgent = targetFormation.GetMedianAgent(true, false, targetFormation.GetAveragePositionOfUnits(true, false));
			bool flag = medianAgent == null;
			Vec3 vec;
			if (flag)
			{
				vec = Vec3.Zero;
			}
			else
			{
				float num = targetFormation.Width / 1.95f;
				Vec3 vec2 = medianAgent.Position + estimatedDirection.LeftVec().ToVec3(0f) * num;
				Vec3 vec3 = medianAgent.Position + estimatedDirection.RightVec().ToVec3(0f) * num;
				vec = ((this.Agent.Position.Distance(vec2) < this.Agent.Position.Distance(vec3)) ? vec2 : vec3);
			}
			return vec;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x000CBA55 File Offset: 0x000C9C55
		public override void ApplyBehaviorParams()
		{
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x000CBA58 File Offset: 0x000C9C58
		public override void Tick()
		{
			bool flag = CommonAIStateFunctions.CanAgentMoveFreely(this.Agent);
			if (flag)
			{
				Target currentTarget = this.CastingBehavior.CurrentTarget;
				this.CastingPosition = ((currentTarget.Formation != null) ? this.CalculateCastingPosition(currentTarget.Formation) : this.Agent.Position);
				this.CastingPosition = ((this.CastingPosition != Vec3.Zero) ? this.CastingPosition : this.Agent.Position);
				WorldPosition worldPosition = new WorldPosition(Mission.Current.Scene, this.CastingPosition);
				this.Agent.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
			}
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x000CBAFF File Offset: 0x000C9CFF
		public override void SetCurrentTarget(Target target)
		{
			this.CastingBehavior.SetCurrentTarget(target);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000CBB0F File Offset: 0x000C9D0F
		public override void Terminate()
		{
			this.Agent.DisableScriptedMovement();
		}

		// Token: 0x04000C88 RID: 3208
		public Vec3 CastingPosition;
	}
}
