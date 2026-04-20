using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000300 RID: 768
	public class AccusationScript : CareerAbilityScript
	{
		// Token: 0x060019F7 RID: 6647 RVA: 0x000D8BE0 File Offset: 0x000D6DE0
		protected override void OnBeforeTick(float dt)
		{
			bool flag = base.ExplicitTargetAgents.Count == 0;
			if (!flag)
			{
				float scaleVariable = base.Ability.Template.ScaleVariable1;
				int num = AccusationScript.CalculateAdditonalTargetAmount(scaleVariable);
				MBList<Agent> additionalAccusationMarkTargets = AccusationScript.GetAdditionalAccusationMarkTargets(base.ExplicitTargetAgents[0].Position.AsVec2, num);
				MBList<Agent> mblist = new MBList<Agent> { base.ExplicitTargetAgents[0] };
				mblist.AddRange(additionalAccusationMarkTargets);
				base.SetExplicitTargetAgents(mblist);
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x000D8C68 File Offset: 0x000D6E68
		public static int CalculateAdditonalTargetAmount(float chance)
		{
			int num = 0;
			bool flag = chance > 1f;
			if (flag)
			{
				num = 9;
			}
			else
			{
				for (int i = 0; i < 9; i++)
				{
					float num2 = MBRandom.RandomFloatRanged(0f, 1f);
					bool flag2 = num2 <= chance;
					if (!flag2)
					{
						break;
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x000D8CD0 File Offset: 0x000D6ED0
		public static MBList<Agent> GetAdditionalAccusationMarkTargets(Vec2 pos, int limit = 0)
		{
			MBList<Agent> mblist = Mission.Current.GetNearbyAgents(pos, 5f, new MBList<Agent>()).TakeRandom(limit).ToMBList<Agent>();
			MBList<Agent> mblist2 = new MBList<Agent>();
			bool flag = limit > 0 && mblist.Count < limit;
			if (flag)
			{
				List<Agent> list = mblist.ToList<Agent>();
				mblist = list.TakeRandom(limit).ToMBList<Agent>();
			}
			for (int i = 0; i < mblist.Count; i++)
			{
				Agent agent = mblist[i];
				bool flag2 = agent != null && agent.State == AgentState.Active && !agent.IsFadingOut() && agent.Team.MBTeam.IsValid && !agent.Team.IsPlayerTeam;
				if (flag2)
				{
					mblist2.Add(agent);
				}
				List<string> temporaryAttributes = agent.GetComponent<StatusEffectComponent>().GetTemporaryAttributes(false);
				bool flag3 = temporaryAttributes.Contains("AccusationMark");
				if (flag3)
				{
					mblist2.Remove(agent);
				}
			}
			return mblist2;
		}
	}
}
