using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Scripts;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000247 RID: 583
	public class CareerPerkMissionBehavior : MissionLogic
	{
		// Token: 0x06001423 RID: 5155 RVA: 0x000B6928 File Offset: 0x000B4B28
		public override void AfterStart()
		{
			this.CareerMissionVariables = new float[5];
			base.AfterStart();
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x000B6940 File Offset: 0x000B4B40
		public override void OnMissionTick(float dt)
		{
			this._currentTime += dt;
			bool flag = this._currentTime > this._frequency;
			if (flag)
			{
				this._currentTime = 0f;
				this.TickEvents();
			}
			bool flag2 = base.Mission.InputManager.IsGameKeyDown(24);
			if (flag2)
			{
				this.ZoomKeyDownEvents();
			}
			bool flag3 = this._zoomKeyEventStarted && base.Mission.InputManager.IsGameKeyReleased(24);
			if (flag3)
			{
				this.ZoomKeyUpEvents();
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x000B69CC File Offset: 0x000B4BCC
		private void ZoomKeyDownEvents()
		{
			bool zoomKeyEventStarted = this._zoomKeyEventStarted;
			if (!zoomKeyEventStarted)
			{
				bool isFriendlyMission = Mission.Current.IsFriendlyMission;
				if (!isFriendlyMission)
				{
					this._zoomKeyEventStarted = true;
				}
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x000B69FE File Offset: 0x000B4BFE
		private void ZoomKeyUpEvents()
		{
			this._zoomKeyEventStarted = false;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x000B6A08 File Offset: 0x000B4C08
		private void TickEvents()
		{
			bool flag = Agent.Main != null && Hero.MainHero.HasCareer(TORCareers.Necrarch);
			if (flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("HungerForKnowledgeKeystone");
				if (flag2)
				{
					AbilityComponent component = Mission.Current.MainAgent.GetComponent<AbilityComponent>();
					bool flag3 = component != null;
					if (flag3)
					{
						float calculatedCareerAbilityCharge = TORCareers.Necrarch.GetCalculatedCareerAbilityCharge(Mission.Current.MainAgent, null, ChargeType.DamageDone, 15, AttackTypeMask.Spell, CareerHelper.ChargeCollisionFlag.None);
						component.CareerAbility.AddCharge(calculatedCareerAbilityCharge);
					}
				}
			}
			bool isSiegeBattle = Mission.Current.IsSiegeBattle;
			if (isSiegeBattle)
			{
				bool flag4 = !Mission.Current.IsMissionEnding;
				if (flag4)
				{
					bool flag5 = Agent.Main != null && Hero.MainHero.HasCareer(TORCareers.GreyLord);
					if (flag5)
					{
						bool flag6 = Mission.Current.Teams.PlayerEnemy.ActiveAgents.Count == 0;
						if (flag6)
						{
							List<Agent> list = Mission.Current.PlayerTeam.ActiveAgents.WhereQ((Agent x) => x.HasAttribute("FellfangMark")).ToList<Agent>();
							for (int i = list.Count - 1; i >= 0; i--)
							{
								list[i].ApplyDamage(2000, list[i].Position, null, true, false, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x000B6B8C File Offset: 0x000B4D8C
		public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
		{
			bool flag = victim == null || attacker == null;
			if (!flag)
			{
				bool flag2 = victim.IsMainAgent && victim.BelongsToMainParty() && victim.IsEnemyOf(attacker) && Hero.MainHero.HasCareer(TORCareers.Ironbreaker) && Hero.MainHero.HasCareerChoice("GromrilArmorKeystone");
				if (flag2)
				{
					bool flag3 = Agent.Main.HasAttribute("Impenetrable");
					if (flag3)
					{
						this.GromrilArmorBehavior();
					}
				}
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000B6C08 File Offset: 0x000B4E08
		public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
			bool flag = !CareerHelper.IsValidCareerMissionInteractionBetweenAgents(affectorAgent, affectedAgent);
			if (!flag)
			{
				bool flag2 = affectorAgent.BelongsToMainParty() && ((Hero.MainHero.HasCareer(TORCareers.WitchHunter) && affectorAgent.IsMainAgent) || (Agent.Main != null && Agent.Main.IsActive() && Hero.MainHero.HasCareerChoice("GuiltyByAssociationKeystone") && (affectorAgent.IsHero || affectorAgent.Character.StringId.Contains("retinue"))));
				if (flag2)
				{
					this.WitchHunterAccusationBehavior(affectorAgent, affectedAgent, blow.InflictedDamage);
				}
				bool flag3 = affectedAgent.HasAttribute("Thorns");
				if (flag3)
				{
					affectorAgent.ApplyDamage((int)((float)blow.InflictedDamage * 0.25f), affectedAgent.Position, null, true, false, true);
				}
			}
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000B6CDE File Offset: 0x000B4EDE
		private void GromrilArmorBehavior()
		{
			this.CareerMissionVariables[0] += 1f;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000B6CF8 File Offset: 0x000B4EF8
		private void WitchHunterAccusationBehavior(Agent affectorAgent, Agent affectedAgent, int inflictedDamge)
		{
			StatusEffectComponent component = affectedAgent.GetComponent<StatusEffectComponent>();
			bool flag = component == null;
			if (!flag)
			{
				List<string> temporaryAttributes = component.GetTemporaryAttributes(false);
				bool flag2 = !temporaryAttributes.Contains("AccusationMark");
				if (!flag2)
				{
					List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
					CareerAbility careerAbility = Agent.Main.GetComponent<AbilityComponent>().CareerAbility;
					float num = 0.6f;
					num = Mathf.Clamp(num, 0.1f, 1f);
					MBList<Agent> mblist = new MBList<Agent>();
					bool flag3 = allCareerChoices.Contains("EndsJustifiesMeansKeystone") && affectedAgent.HealthLimit <= (float)inflictedDamge;
					if (flag3)
					{
						int num2 = AccusationScript.CalculateAdditonalTargetAmount(careerAbility.Template.ScaleVariable1);
						mblist.AddRange(AccusationScript.GetAdditionalAccusationMarkTargets(affectedAgent.Position.AsVec2, num2 + 1));
					}
					CareerAbilityScript careerAbilityScript = (CareerAbilityScript)careerAbility.AbilityScript;
					foreach (TriggeredEffect triggeredEffect in careerAbilityScript.EffectsToTrigger)
					{
						mblist.Add(affectedAgent);
						bool flag4 = MBRandom.RandomFloat <= num || allCareerChoices.Contains("NoRestAgainstEvilKeystone");
						if (flag4)
						{
							mblist.Add(affectedAgent);
						}
						else
						{
							affectedAgent.RemoveStatusEffect("accusation_debuff");
						}
						bool flag5 = triggeredEffect == null;
						if (flag5)
						{
							break;
						}
						foreach (Agent agent in mblist)
						{
							foreach (string text in triggeredEffect.StatusEffects)
							{
								agent.ApplyStatusEffect(text, affectorAgent, triggeredEffect.ImbuedStatusEffectDuration, true, true, false, -1);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000B6F10 File Offset: 0x000B5110
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				bool flag2 = affectorAgent != null && !affectorAgent.IsHero && affectorAgent.BelongsToMainParty() && Hero.MainHero.HasCareerChoice("TeachingsOfThungniKeystone");
				if (flag2)
				{
					bool flag3 = affectorAgent.Character.HasUnitRune() && Agent.Main != null && Agent.Main.IsActive();
					if (flag3)
					{
						CareerAbility careerAbility = Agent.Main.GetCareerAbility();
						bool flag4 = careerAbility != null;
						if (flag4)
						{
							int coolDownLeft = careerAbility.GetCoolDownLeft();
							careerAbility.SetCoolDown(coolDownLeft - 1);
						}
					}
				}
			}
			bool flag5 = Hero.MainHero.HasCareer(TORCareers.GreyLord);
			if (flag5)
			{
				bool flag6 = affectedAgent.HasAttribute("FellfangMark");
				if (flag6)
				{
					bool flag7 = Hero.MainHero.HasCareerChoice("UnrestrictedMagicKeystone");
					if (flag7)
					{
						bool flag8 = Agent.Main == null || !Agent.Main.IsActive();
						if (flag8)
						{
							return;
						}
						TriggeredEffect triggeredEffect = TriggeredEffectManager.CreateNew("apply_fellfang_explosion");
						triggeredEffect.Trigger(affectedAgent.Position, Vec3.Up, Agent.Main, Agent.Main.GetCareerAbility().Template, null, -1);
					}
				}
			}
			bool flag9 = (affectorAgent == null || (!affectorAgent.HasAttribute("WindsLink") && !affectedAgent.HasAttribute("WindsDeathLink"))) && !CareerHelper.IsValidCareerMissionInteractionBetweenAgents(affectorAgent, affectedAgent);
			if (!flag9)
			{
				Hero hero = affectorAgent.GetHero();
				BoneBodyPartType victimBodyPart = blow.VictimBodyPart;
				bool flag10 = Hero.MainHero.HasCareer(TORCareers.Slayer);
				if (flag10)
				{
					bool flag11 = affectedAgent.BelongsToMainParty();
					if (flag11)
					{
						bool flag12 = Hero.MainHero.HasCareerChoice("ShameOfTheAncestorsKeystone") && affectedAgent.IsSlayer();
						if (flag12)
						{
							this.CareerMissionVariables[0] += 1f;
						}
					}
				}
				bool flag13 = affectorAgent.HasAttribute("WindsLink");
				if (flag13)
				{
					Hero.MainHero.AddWindsOfMagic(0.5f);
				}
				bool flag14 = affectedAgent.HasAttribute("WindsDeathLink");
				if (flag14)
				{
					Hero.MainHero.AddWindsOfMagic(-0.15f);
				}
				bool isMainAgent = affectorAgent.IsMainAgent;
				if (isMainAgent)
				{
					List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
					bool flag15 = Hero.MainHero.HasCareer(TORCareers.Slayer) && Agent.Main.HasAttribute("DoomSeeking");
					if (flag15)
					{
						this.CareerMissionVariables[0] += 1f;
					}
					bool flag16 = victimBodyPart == BoneBodyPartType.Head || victimBodyPart == BoneBodyPartType.Neck;
					if (flag16)
					{
						bool flag17 = allCareerChoices.Contains("CourtleyPassive4");
						if (flag17)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("CourtleyPassive4");
							bool flag18 = choice != null;
							if (flag18)
							{
								float passiveValue = choice.GetPassiveValue();
								hero.AddWindsOfMagic(passiveValue);
							}
						}
						bool flag19 = allCareerChoices.Contains("GuiltyByAssociationPassive4");
						if (flag19)
						{
							CareerChoiceObject choice2 = TORCareerChoices.GetChoice("GuiltyByAssociationPassive4");
							bool flag20 = choice2 != null;
							if (flag20)
							{
								affectorAgent.ApplyStatusEffect("accusation_buff_ats", affectorAgent, choice2.GetPassiveValue(), false, false, false, -1);
								affectorAgent.ApplyStatusEffect("accusation_buff_rls", affectorAgent, choice2.GetPassiveValue(), false, false, false, -1);
							}
						}
						bool flag21 = allCareerChoices.Contains("ToolsOfJudgementPassive4");
						if (flag21)
						{
							int num = 1;
							bool flag22 = affectedAgent.Character != null;
							if (flag22)
							{
								num = affectedAgent.Character.Level;
								bool flag23 = affectedAgent.HasAttribute("AccusationMark");
								if (flag23)
								{
									num *= 2;
								}
							}
							int num2 = blow.InflictedDamage * num / 10;
							Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, (float)num2);
						}
						bool flag24 = allCareerChoices.Contains("ChiselAndHammerPassive2");
						if (flag24)
						{
							int num3 = blow.InflictedDamage / 10;
							bool flag25 = affectorAgent.WieldedWeapon.Item.HasAnyTrait();
							if (flag25)
							{
								Hero.MainHero.AddSkillXp(TORSkills.Spellcraft, (float)num3);
							}
						}
					}
					bool flag26 = allCareerChoices.Contains("ControlledHungerPassive4");
					if (flag26)
					{
						CareerChoiceObject choice3 = TORCareerChoices.GetChoice("ControlledHungerPassive4");
						bool flag27 = choice3 != null;
						if (flag27)
						{
							int num4 = blow.InflictedDamage;
							bool flag28 = num4 >= 200;
							if (flag28)
							{
								num4 /= 200;
								int num5 = Mathf.Clamp(num4, 0, 5);
								affectorAgent.Heal((float)num5);
							}
						}
					}
					bool flag29 = allCareerChoices.Contains("DreadKnightKeystone");
					if (flag29)
					{
						CareerChoiceObject choice4 = TORCareerChoices.GetChoice("DreadKnightKeystone");
						bool flag30 = choice4 != null;
						if (flag30)
						{
							AbilityComponent component = affectorAgent.GetComponent<AbilityComponent>();
							Ability ability = ((component != null) ? component.CareerAbility : null);
							bool flag31 = ability != null && ability.IsActive;
							if (flag31)
							{
								RedFuryScript redFuryScript = (RedFuryScript)ability.AbilityScript;
								foreach (TriggeredEffect triggeredEffect2 in redFuryScript.EffectsToTrigger)
								{
									foreach (string text in triggeredEffect2.StatusEffects)
									{
										affectorAgent.ApplyStatusEffect(text, affectorAgent, 3f, true, false, false, -1);
										redFuryScript.ExtendLifeTime(3f);
									}
								}
							}
						}
					}
					bool flag32 = affectedAgent.IsUndead() || affectedAgent.Character.IsCultist();
					if (flag32)
					{
						bool flag33 = allCareerChoices.Contains("SilverHammerPassive1") || allCareerChoices.Contains("TemplarOrdersPassive2");
						if (flag33)
						{
							Hero.MainHero.AddSkillXp(TORSkills.Faith, 10f);
						}
					}
					bool flag34 = allCareerChoices.Contains("AxeOfGrimnirPassive3");
					if (flag34)
					{
						Hero.MainHero.AddSkillXp(TORSkills.Faith, 10f);
					}
					bool flag35 = allCareerChoices.Contains("SwampRiderPassive3");
					if (flag35)
					{
						CareerChoiceObject choice5 = TORCareerChoices.GetChoice("SwampRiderPassive3");
						bool flag36 = choice5 != null;
						if (flag36)
						{
							bool flag37 = affectedAgent.IsEnemyOf(affectorAgent) && !blow.IsMissile;
							if (flag37)
							{
								Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, (float)blow.InflictedDamage);
							}
						}
					}
					bool flag38 = affectorAgent.HasAttribute("NecromancerChampion");
					if (flag38)
					{
						bool flag39 = allCareerChoices.Contains("GrimoireNecrisKeystone");
						if (flag39)
						{
							affectorAgent.Heal(2f);
						}
						bool flag40 = allCareerChoices.Contains("BooksOfNagashKeystone");
						if (flag40)
						{
							Hero.MainHero.AddWindsOfMagic(1f);
						}
						int num6 = 1;
						bool flag41 = affectedAgent.Character != null;
						if (flag41)
						{
							num6 = affectedAgent.Character.Level;
						}
						Hero.MainHero.AddSkillXp(TORSkills.Spellcraft, (float)(5 * num6));
						bool flag42 = Hero.MainHero.HasCareerChoice("LiberNecrisPassive2");
						if (flag42)
						{
							Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, (float)(5 * num6));
						}
					}
				}
			}
		}

		// Token: 0x04000B04 RID: 2820
		private float _currentTime;

		// Token: 0x04000B05 RID: 2821
		private readonly float _frequency = 1f;

		// Token: 0x04000B06 RID: 2822
		private bool _zoomKeyEventStarted;

		// Token: 0x04000B07 RID: 2823
		private const int TimeRequestId = 10001;

		// Token: 0x04000B08 RID: 2824
		public float[] CareerMissionVariables = new float[5];
	}
}
