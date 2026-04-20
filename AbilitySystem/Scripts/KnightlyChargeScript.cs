using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000312 RID: 786
	public class KnightlyChargeScript : CareerAbilityScript
	{
		// Token: 0x06001A26 RID: 6694 RVA: 0x000D9D30 File Offset: 0x000D7F30
		protected override void OnInit()
		{
			base.OnInit();
			this.propagateToCompanions = Hero.MainHero.HasCareerChoice("BlackGrailVowKeystone") || Hero.MainHero.HasCareerChoice("HolyCrusaderKeystone");
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000D9D64 File Offset: 0x000D7F64
		protected override void OnBeforeTick(float dt)
		{
			bool flag = !this.propagateToCompanions || this.targetsSet;
			if (!flag)
			{
				MBList<Agent> mblist = new MBList<Agent>();
				List<Hero> memberHeroes = Agent.Main.GetOriginMobileParty().GetMemberHeroes();
				using (List<Hero>.Enumerator enumerator = memberHeroes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Hero hero = enumerator.Current;
						Agent agent = Mission.Current.Agents.WhereQ((Agent x) => x.GetHero() == hero).FirstOrDefault<Agent>();
						bool flag2 = agent != null;
						if (flag2)
						{
							MBList<Agent> mblist2 = Mission.Current.GetNearbyAgents(agent.Position.AsVec2, 5f, new MBList<Agent>()).WhereQ((Agent x) => x.BelongsToMainParty()).ToMBList<Agent>();
							bool flag3 = !mblist2.IsEmpty<Agent>();
							if (flag3)
							{
								mblist.AddRange(mblist2);
							}
						}
					}
				}
				bool flag4 = mblist.IsEmpty<Agent>();
				if (!flag4)
				{
					MBList<Agent> mblist3 = mblist.Distinct<Agent>().ToMBList<Agent>();
					base.SetExplicitTargetAgents(mblist3);
					this.targetsSet = true;
				}
			}
		}

		// Token: 0x04000E15 RID: 3605
		private bool propagateToCompanions;

		// Token: 0x04000E16 RID: 3606
		private bool targetsSet = false;
	}
}
