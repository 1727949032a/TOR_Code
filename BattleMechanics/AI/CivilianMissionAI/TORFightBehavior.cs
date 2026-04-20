using System;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CivilianMissionAI
{
	// Token: 0x020002B6 RID: 694
	public class TORFightBehavior : AgentBehavior
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x000CA3C4 File Offset: 0x000C85C4
		public TORFightBehavior(AgentBehaviorGroup behaviorGroup)
			: base(behaviorGroup)
		{
			bool flag = base.OwnerAgent.HumanAIComponent == null;
			if (flag)
			{
				base.OwnerAgent.AddComponent(new HumanAIComponent(base.OwnerAgent));
			}
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x000CA408 File Offset: 0x000C8608
		public override float GetAvailability(bool isSimulation)
		{
			bool flag = !MissionFightHandler.IsAgentAggressive(base.OwnerAgent);
			float num;
			if (flag)
			{
				num = 0.1f;
			}
			else
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000CA43C File Offset: 0x000C863C
		protected override void OnActivate()
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_ai_activate_alarmed", "{p0} {p1} activate alarmed behavior group.", false);
			textObject.SetTextVariable("p0", base.OwnerAgent.Name.ToString());
			textObject.SetTextVariable("p1", base.OwnerAgent.Index.ToString());
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x000CA498 File Offset: 0x000C8698
		protected override void OnDeactivate()
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_ai_deactivate_fight", "{p0} {p1} deactivate fight behavior.", false);
			textObject.SetTextVariable("p0", base.OwnerAgent.Name.ToString());
			textObject.SetTextVariable("p1", base.OwnerAgent.Index.ToString());
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x000CA4F2 File Offset: 0x000C86F2
		public override string GetDebugInfo()
		{
			return "TOR Fight";
		}
	}
}
