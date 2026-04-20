using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000303 RID: 771
	public class CallOfDaGreen : CareerAbilityScript
	{
		// Token: 0x06001A00 RID: 6656 RVA: 0x000D9224 File Offset: 0x000D7424
		protected override void OnAfterTick(float dt)
		{
			base.OnAfterTick(dt);
			bool flag = !this._initialized;
			if (flag)
			{
				this._initialized = true;
				this.ApplyLinkAttributeToNearbyGreenskins();
				this.ApplyResistanceBuffsToCaster();
			}
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x000D9260 File Offset: 0x000D7460
		private void ApplyLinkAttributeToNearbyGreenskins()
		{
			bool flag = base.CasterAgent == null || !base.CasterAgent.IsActive();
			if (!flag)
			{
				float radius = base.Ability.Template.Radius;
				float duration = base.Ability.Template.Duration;
				MBList<Agent> mblist = new MBList<Agent>();
				Mission.Current.GetNearbyAgents(base.CasterAgent.Position.AsVec2, radius, mblist);
				foreach (Agent agent in mblist)
				{
					bool flag2 = !agent.IsActive();
					if (!flag2)
					{
						bool flag3 = agent == base.CasterAgent;
						if (!flag3)
						{
							bool flag4 = !agent.Team.IsPlayerAlly;
							if (!flag4)
							{
								CharacterObject characterObject = agent.Character as CharacterObject;
								bool flag5 = characterObject == null;
								if (!flag5)
								{
									bool flag6 = characterObject.IsOrc() || characterObject.IsGoblin();
									if (flag6)
									{
										agent.ApplyStatusEffect("callofdagreen_windslink", base.CasterAgent, duration, false, false, false, -1);
										bool flag7 = !(agent.Character as CharacterObject).IsGoblin();
										if (flag7)
										{
											agent.ApplyStatusEffect("callofdagreen_windsdeathlink", base.CasterAgent, duration, false, false, false, -1);
										}
										bool flag8 = Hero.MainHero.HasCareerChoice("BrutalCunninKeystone");
										if (flag8)
										{
											agent.ApplyStatusEffect("callofdagreen_physical_resistance_10", base.CasterAgent, duration, false, false, false, -1);
										}
										bool flag9 = Hero.MainHero.HasCareerChoice("CunninBrutalityKeystone");
										if (flag9)
										{
											agent.ApplyStatusEffect("callofdagreen_damage_15", base.CasterAgent, duration, false, false, false, -1);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x000D9458 File Offset: 0x000D7658
		private void ApplyResistanceBuffsToCaster()
		{
			bool flag = base.CasterAgent == null || !base.CasterAgent.IsActive();
			if (!flag)
			{
				float duration = base.Ability.Template.Duration;
				bool flag2 = Hero.MainHero.HasCareerChoice("BrutalCunninKeystone");
				if (flag2)
				{
					base.CasterAgent.ApplyStatusEffect("callofdagreen_physical_resistance_10", base.CasterAgent, duration, false, false, false, -1);
				}
				bool flag3 = Hero.MainHero.HasCareerChoice("CunninBrutalityKeystone");
				if (flag3)
				{
					base.CasterAgent.ApplyStatusEffect("callofdagreen_damage_15", base.CasterAgent, duration, false, false, false, -1);
				}
				bool flag4 = Hero.MainHero.HasCareerChoice("PowerUvDaWaaaghKeystone");
				if (flag4)
				{
					base.CasterAgent.ApplyStatusEffect("physical_resistance_50", base.CasterAgent, duration, false, false, false, -1);
				}
			}
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x000D9530 File Offset: 0x000D7730
		protected override void OnBeforeRemoved(int removeReason)
		{
			base.OnBeforeRemoved(removeReason);
			bool flag = Hero.MainHero.HasCareerChoice("VisionsUvDaOrcayneKeystone");
			if (flag)
			{
				this.MakeGazeUvMorkFreeAndReady();
			}
			this._initialized = false;
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x000D956C File Offset: 0x000D776C
		private void MakeGazeUvMorkFreeAndReady()
		{
			bool flag = Agent.Main == null;
			if (!flag)
			{
				AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
				bool flag2 = component == null;
				if (!flag2)
				{
					List<Ability> knownAbilitySystem = component.KnownAbilitySystem;
					Ability ability = knownAbilitySystem.FirstOrDefaultQ((Ability a) => a.StringID == "GazeUvMork");
					bool flag3 = ability != null;
					if (flag3)
					{
						ability.SetCoolDown(0);
						Hero.MainHero.AddAttribute("FreeGazeUvMorkNextCast");
					}
				}
			}
		}

		// Token: 0x04000E09 RID: 3593
		private const string GAZE_UV_MORK_ID = "GazeUvMork";

		// Token: 0x04000E0A RID: 3594
		private const string FREE_GAZE_UV_MORK_NEXT_CAST_ATTRIBUTE = "FreeGazeUvMorkNextCast";

		// Token: 0x04000E0B RID: 3595
		private const string WINDS_LINK_EFFECT = "callofdagreen_windslink";

		// Token: 0x04000E0C RID: 3596
		private const string WINDS_DEATH_LINK_EFFECT = "callofdagreen_windsdeathlink";

		// Token: 0x04000E0D RID: 3597
		private const string PHYSICAL_RESISTANCE_10_EFFECT = "callofdagreen_physical_resistance_10";

		// Token: 0x04000E0E RID: 3598
		private const string PHYSICAL_RESISTANCE_50_EFFECT = "physical_resistance_50";

		// Token: 0x04000E0F RID: 3599
		private const string DAMAGE_BONUS_15_EFFECT = "callofdagreen_damage_15";

		// Token: 0x04000E10 RID: 3600
		private bool _initialized;
	}
}
