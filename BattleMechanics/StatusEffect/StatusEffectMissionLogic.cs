using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.StatusEffect
{
	// Token: 0x0200027C RID: 636
	public class StatusEffectMissionLogic : MissionLogic
	{
		// Token: 0x0600154A RID: 5450 RVA: 0x000BD864 File Offset: 0x000BBA64
		public override void OnAgentCreated(Agent agent)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				StatusEffectComponent statusEffectComponent = new StatusEffectComponent(agent);
				agent.AddComponent(statusEffectComponent);
			}
			this._unprocessedAgents.Enqueue(agent);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000BD89C File Offset: 0x000BBA9C
		public override void OnAgentMount(Agent agent)
		{
			StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
			component.SynchronizeBaseValues(true);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x000BD8BC File Offset: 0x000BBABC
		public override void OnMissionTick(float dt)
		{
			foreach (Agent agent in Mission.Current.AllAgents)
			{
				bool flag = agent == null;
				if (flag)
				{
					TORCommon.Log("StatusEffectMissionLogic : null agent checked for status - probably dead and removed from the list due to reinforcements.", LogLevel.Warn);
				}
				else
				{
					bool flag2 = ((agent != null) ? agent.GetComponent<StatusEffectComponent>() : null) != null;
					if (flag2)
					{
						bool flag3 = agent.IsActive() && agent.Health > 1f;
						if (flag3)
						{
							StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
							component.OnTick(dt);
						}
					}
				}
			}
			while (this._unprocessedAgents.Count > 0)
			{
				Agent agent2 = this._unprocessedAgents.Dequeue();
				this.CheckUnitForAddingPermanentEffects(agent2);
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000BD9A0 File Offset: 0x000BBBA0
		private void CheckUnitForAddingPermanentEffects(Agent agent)
		{
			Agent agent2 = agent;
			bool flag = ((agent2 != null) ? agent2.Character : null) == null;
			if (!flag)
			{
				bool isEmpty = agent.WieldedWeapon.IsEmpty;
				if (!isEmpty)
				{
					MobileParty originMobileParty = agent.GetOriginMobileParty();
					bool flag2 = originMobileParty != null && originMobileParty.HasBlessing("cult_of_loec");
					if (flag2)
					{
						CareerHelper.AddDefaultPermanentMissionEffect(agent, "loec_blessing_mvs");
						CareerHelper.AddDefaultPermanentMissionEffect(agent, "loec_blessing_ats");
					}
					bool flag3 = agent.HasAttribute("TrollRegeneration");
					if (flag3)
					{
						CareerHelper.AddDefaultPermanentMissionEffect(agent, "troll_regeneration");
					}
					bool flag4 = !agent.BelongsToMainParty();
					if (!flag4)
					{
						Hero mainHero = Hero.MainHero;
						bool flag5 = mainHero.HasCareer(TORCareers.ImperialMagister);
						if (flag5)
						{
							CareerHelper.PowerstoneEffectAssignment(agent);
						}
						else
						{
							bool flag6 = mainHero.HasCareer(TORCareers.KnightOldWorld);
							if (flag6)
							{
								CareerHelper.PuritySealAssignment(agent);
							}
							else
							{
								bool flag7 = mainHero.HasCareer(TORCareers.Runelord);
								if (flag7)
								{
									CareerHelper.UnitRuneAssignment(agent);
								}
								else
								{
									bool flag8 = mainHero.HasCareer(TORCareers.OrcBoss);
									if (flag8)
									{
										CareerHelper.ExtorsionAssignment(agent);
									}
									else
									{
										bool flag9 = mainHero.HasCareer(TORCareers.Waywatcher);
										if (flag9)
										{
											MobilePartyExtendedInfo partyInfo = mainHero.PartyBelongedTo.GetPartyInfo();
											KeyValuePair<string, List<string>> keyValuePair = partyInfo.TroopAttributes.FirstOrDefault((KeyValuePair<string, List<string>> x) => x.Key == agent.Character.StringId);
											bool flag10 = keyValuePair.Key != null;
											if (flag10)
											{
												foreach (string text in keyValuePair.Value)
												{
													CareerHelper.AddDefaultPermanentMissionEffect(agent, text);
												}
												bool flag11 = mainHero.HasCareerChoice("HailOfArrowsPassive4") && keyValuePair.Value.Contains("apply_swift_shiver_trait");
												if (flag11)
												{
													CareerHelper.AddDefaultPermanentMissionEffect(agent, "swiftshiver_reload_bonus");
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04000B5E RID: 2910
		private Queue<Agent> _unprocessedAgents = new Queue<Agent>();
	}
}
