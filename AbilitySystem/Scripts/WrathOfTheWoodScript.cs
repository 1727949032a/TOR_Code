using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000323 RID: 803
	public class WrathOfTheWoodScript : CareerAbilityScript
	{
		// Token: 0x06001A6F RID: 6767 RVA: 0x000DC339 File Offset: 0x000DA539
		protected override void OnInit()
		{
			base.OnInit();
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x000DC344 File Offset: 0x000DA544
		protected override void OnBeforeTick(float dt)
		{
			bool flag = this.spawned;
			if (!flag)
			{
				int i = 1;
				bool flag2 = Hero.MainHero.HasCareerChoice("TreeSingingKeystone");
				if (flag2)
				{
					i = 5;
				}
				List<string> list = Hero.MainHero.GetAllCareerChoices().WhereQ((string x) => x.Contains("Keystone")).ToListQ<string>();
				float num = Mathf.Clamp(0.5f - 0.1f * (float)list.Count, 0f, 0.5f);
				while (i <= this.maximumSummons)
				{
					float num2 = base.Ability.Template.ScaleVariable1 + num;
					bool flag3 = MBRandom.RandomFloat < num2;
					if (!flag3)
					{
						break;
					}
					i++;
				}
				foreach (TriggeredEffect triggeredEffect in base.EffectsToTrigger)
				{
					bool flag4 = triggeredEffect.SummonedTroopId != "none";
					if (flag4)
					{
						string summonedTroopId = triggeredEffect.SummonedTroopId;
						string text = summonedTroopId;
						if (!(text == "tor_we_dryad"))
						{
							if (text == "tor_we_treeman")
							{
								this.treeSpiritUnitIds.Add(new ValueTuple<string, int>(triggeredEffect.SummonedTroopId, 1));
							}
						}
						else
						{
							this.treeSpiritUnitIds.Add(new ValueTuple<string, int>(triggeredEffect.SummonedTroopId, i));
						}
					}
				}
				int num3 = 0;
				Vec3 vec = base.CasterAgent.Frame.Advance(-10f).origin;
				bool flag5 = !TORSummonHelper.CanSummon();
				if (flag5)
				{
					this.spawned = true;
				}
				else
				{
					foreach (ValueTuple<string, int> valueTuple in this.treeSpiritUnitIds)
					{
						int num4 = valueTuple.Item2;
						bool flag6 = valueTuple.Item1 == "tor_we_treeman" && !Mission.Current.IsFieldBattle;
						AgentBuildData agentBuildData;
						if (flag6)
						{
							agentBuildData = TORSummonHelper.GetAgentBuildData(base.CasterAgent, "tor_we_dryad");
							num4 += 25;
						}
						else
						{
							agentBuildData = TORSummonHelper.GetAgentBuildData(base.CasterAgent, valueTuple.Item1);
						}
						num4 = TORSummonHelper.GetClampedSummonCount(num4);
						for (int j = 0; j < num4; j++)
						{
							vec = Mission.Current.GetRandomPositionAroundPoint(vec, 0.1f, 2.5f, false);
							TORSummonHelper.SpawnAgent(agentBuildData, vec, false);
							num3++;
						}
					}
					bool flag7 = Hero.MainHero.HasCareerChoice("VitalSurgeKeystone");
					if (flag7)
					{
						foreach (Hero hero in Agent.Main.GetOriginMobileParty().GetMemberHeroes())
						{
							hero.Heal(num3, false);
						}
					}
					this.spawned = true;
				}
			}
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000DC688 File Offset: 0x000DA888
		protected override void OnAfterTick(float dt)
		{
			base.OnAfterTick(dt);
			IEnumerable<Agent> enumerable = Mission.Current.Agents.WhereQ((Agent x) => x.Team == Agent.Main.Team && x.Character.StringId == "tor_we_dryad");
			bool flag = Hero.MainHero.HasCareerChoice("PathShapingKeystone");
			if (flag)
			{
				foreach (Agent agent in enumerable)
				{
					agent.ApplyStatusEffect("path_shaping_buff", null, 10f, true, false, false, -1);
					agent.ApplyStatusEffect("path_shaping_buff_ats", null, 10f, true, false, false, -1);
				}
			}
			bool flag2 = Hero.MainHero.HasCareerChoice("MagicOfAthelLorenKeystone");
			if (flag2)
			{
				foreach (Agent agent2 in enumerable)
				{
					agent2.ApplyStatusEffect("magic_athel_loren_windslink", null, 20f, true, false, false, -1);
				}
			}
		}

		// Token: 0x04000E39 RID: 3641
		private int maximumSummons = 25;

		// Token: 0x04000E3A RID: 3642
		[TupleElementNames(new string[] { "id", "count" })]
		private List<ValueTuple<string, int>> treeSpiritUnitIds = new List<ValueTuple<string, int>>();

		// Token: 0x04000E3B RID: 3643
		private const string dryadID = "tor_we_dryad";

		// Token: 0x04000E3C RID: 3644
		private const string treemanID = "tor_we_treeman";

		// Token: 0x04000E3D RID: 3645
		private bool spawned;
	}
}
