using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x02000128 RID: 296
	public static class CareerAbilityChargeSupplier
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x0003B60C File Offset: 0x0003980C
		public static float WitchHunterCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.DamageDone;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = !affectingAgent.BelongsToMainParty();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = affectingAgent.IsMainAgent || (affectingAgent.IsHero && Hero.MainHero.HasCareerChoice("GuiltyByAssociationKeystone"));
					if (flag3)
					{
						ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
						bool flag4 = mask == AttackTypeMask.Ranged || (mask == AttackTypeMask.Melee && Hero.MainHero.HasCareerChoice("HuntTheWickedKeystone"));
						if (flag4)
						{
							bool flag5 = mask == AttackTypeMask.Ranged;
							if (flag5)
							{
								explainedNumber.AddFactor(-0.5f, null);
							}
							bool flag6 = collisionFlag == CareerHelper.ChargeCollisionFlag.HeadShot;
							if (flag6)
							{
								explainedNumber.AddFactor(1f, null);
							}
							explainedNumber.Add((float)chargeValue, null, null);
						}
						num = explainedNumber.ResultNumber;
					}
					else
					{
						num = 0f;
					}
				}
			}
			return num;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0003B700 File Offset: 0x00039900
		public static float NecromancerCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType == ChargeType.Custom;
			float num;
			if (flag)
			{
				num = (float)chargeValue;
			}
			else
			{
				bool flag2 = !affectingAgent.BelongsToMainParty();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = mask == AttackTypeMask.Ranged;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						bool flag4 = mask == AttackTypeMask.Melee && !affectingAgent.IsUndead();
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							bool flag5 = chargeType != ChargeType.DamageDone && chargeType != ChargeType.Healed;
							if (flag5)
							{
								num = 0f;
							}
							else
							{
								ExplainedNumber explainedNumber = default(ExplainedNumber);
								bool flag6 = affectingAgent.IsUndead();
								if (flag6)
								{
									bool flag7 = affectingAgent.IsSummoned();
									if (flag7)
									{
										explainedNumber.AddFactor(-0.75f, null);
									}
								}
								explainedNumber.Add((float)chargeValue, null, null);
								bool flag8 = mask == AttackTypeMask.Spell;
								if (flag8)
								{
									explainedNumber.AddFactor(-0.9f, null);
								}
								explainedNumber.Add((float)chargeValue, null, null);
								num = explainedNumber.ResultNumber;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0003B7FC File Offset: 0x000399FC
		public static float WarriorPriestUlricCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = !affectingAgent.IsMainAgent;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = mask != AttackTypeMask.Melee;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					explainedNumber.Add((float)chargeValue, null, null);
					bool flag3 = Hero.MainHero.HasCareerChoice("FuryOfWarKeystone");
					if (flag3)
					{
						explainedNumber.AddFactor(1f, null);
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0003B878 File Offset: 0x00039A78
		public static float NecrarchCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.DamageDone && chargeType != ChargeType.Healed;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				ExplainedNumber explainedNumber = default(ExplainedNumber);
				bool flag2 = !affectingAgent.IsHero && affectingAgent.IsUndead() && Hero.MainHero.HasCareerChoice("DiscipleOfAccursedKeystone");
				if (flag2)
				{
					explainedNumber.Add((float)chargeValue, null, null);
					explainedNumber.AddFactor(-0.75f, null);
					num = Mathf.Max(explainedNumber.ResultNumber, 1f);
				}
				else
				{
					bool flag3 = Hero.MainHero.HasCareerChoice("DarkVisionKeystone");
					if (flag3)
					{
						explainedNumber.AddFactor(0.25f, null);
					}
					bool isMainAgent = affectingAgent.IsMainAgent;
					if (isMainAgent)
					{
						bool flag4 = Hero.MainHero.HasCareerChoice("DiscipleOfAccursedKeystone");
						if (flag4)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag5 = Hero.MainHero.HasCareerChoice("DarkVisionKeystone");
						if (flag5)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag6 = Hero.MainHero.HasCareerChoice("WitchSightKeystone");
						if (flag6)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag7 = Hero.MainHero.HasCareerChoice("UnhallowedSoulKeystone");
						if (flag7)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag8 = Hero.MainHero.HasCareerChoice("HungerForKnowledgeKeystone");
						if (flag8)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag9 = Hero.MainHero.HasCareerChoice("WellspringOfDharKeystone");
						if (flag9)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
						bool flag10 = Hero.MainHero.HasCareerChoice("EverlingsSecretKeystone");
						if (flag10)
						{
							explainedNumber.AddFactor(-0.1f, null);
						}
					}
					bool flag11 = !affectingAgent.IsHero || mask != AttackTypeMask.Spell;
					if (flag11)
					{
						num = explainedNumber.ResultNumber;
					}
					else
					{
						explainedNumber.Add((float)chargeValue, null, null);
						bool flag12 = !affectingAgent.IsMainAgent && !Hero.MainHero.HasCareerChoice("WellspringOfDharKeystone");
						if (flag12)
						{
							num = 0f;
						}
						else
						{
							num = explainedNumber.ResultNumber;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0003BAA4 File Offset: 0x00039CA4
		public static float GrailDamselCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.DamageDone && chargeType != ChargeType.Healed;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = mask != AttackTypeMask.Spell;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = !affectingAgent.IsHero;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						ExplainedNumber explainedNumber = default(ExplainedNumber);
						bool flag4 = affectingAgent.GetOriginMobileParty() != MobileParty.MainParty;
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							bool flag5 = !affectingAgent.IsMainAgent && !Hero.MainHero.HasCareerChoice("InspirationOfTheLadyKeystone");
							if (flag5)
							{
								num = 0f;
							}
							else
							{
								explainedNumber.Add((float)chargeValue, null, null);
								explainedNumber.AddFactor(-0.9f, null);
								List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
								bool flag6 = allCareerChoices.Contains("VividVisionsKeystone");
								if (flag6)
								{
									CareerChoiceObject choice = TORCareerChoices.GetChoice("VividVisionsKeystone");
									bool flag7 = choice != null;
									if (flag7)
									{
										float passiveValue = choice.GetPassiveValue();
										explainedNumber.AddFactor(passiveValue, null);
									}
								}
								bool flag8 = allCareerChoices.Contains("InspirationOfTheLadyKeystone");
								if (flag8)
								{
									CareerChoiceObject choice2 = TORCareerChoices.GetChoice("InspirationOfTheLadyKeystone");
									bool flag9 = choice2 != null;
									if (flag9)
									{
										explainedNumber.AddFactor(-0.05f, null);
									}
								}
								num = explainedNumber.ResultNumber;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0003BC04 File Offset: 0x00039E04
		public static float MinorVampireCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = affectingAgent.GetOriginMobileParty() != MobileParty.MainParty;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = chargeType != ChargeType.DamageDone;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					explainedNumber.Add((float)chargeValue, null, null);
					bool flag3 = mask == AttackTypeMask.Spell && Hero.MainHero.GetAllCareerChoices().Contains("ArkayneKeystone");
					if (flag3)
					{
						explainedNumber.AddFactor(-0.9f, null);
					}
					bool flag4 = Hero.MainHero.GetAllCareerChoices().Contains("NewBloodKeystone");
					if (flag4)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("NewBloodKeystone");
						bool flag5 = choice != null;
						if (flag5)
						{
							float passiveValue = choice.GetPassiveValue();
							explainedNumber.AddFactor(passiveValue, null);
						}
					}
					bool flag6 = Hero.MainHero.GetAllCareerChoices().Contains("MartialleKeystone");
					if (flag6)
					{
						CareerChoiceObject choice2 = TORCareerChoices.GetChoice("MartialleKeystone");
						bool flag7 = choice2 != null;
						if (flag7)
						{
							float passiveValue2 = choice2.GetPassiveValue();
							explainedNumber.AddFactor(passiveValue2, null);
						}
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0003BD2C File Offset: 0x00039F2C
		public static float BloodKnightCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.NumberOfKills;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = !affectingAgent.IsHero;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					int maxCharge = Hero.MainHero.GetCareer().MaxCharge;
					float num2 = 0f;
					bool flag3 = Hero.MainHero.HasCareerChoice("NightRiderKeystone");
					if (flag3)
					{
						num2 += 1f;
					}
					bool flag4 = Hero.MainHero.HasCareerChoice("BladeMasterKeystone");
					if (flag4)
					{
						num2 += 1f;
					}
					bool flag5 = Hero.MainHero.HasCareerChoice("DoomRiderKeystone");
					if (flag5)
					{
						num2 += 1f;
					}
					bool flag6 = Hero.MainHero.HasCareerChoice("AvatarOfDeathKeystone");
					if (flag6)
					{
						num2 += 1f;
					}
					bool flag7 = Hero.MainHero.HasCareerChoice("ControlledHungerKeystone");
					if (flag7)
					{
						num2 += 1f;
					}
					bool flag8 = Hero.MainHero.HasCareerChoice("DreadKnightKeystone");
					if (flag8)
					{
						num2 += 1f;
					}
					bool flag9 = Hero.MainHero.HasCareerChoice("PeerlessWarriorKeystone");
					if (flag9)
					{
						num2 += 1f;
					}
					num2 = Math.Min(5f, num2);
					float num3 = (float)maxCharge / (5f + num2);
					explainedNumber.Add(num3, null, null);
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0003BE94 File Offset: 0x0003A094
		public static float WarriorPriestCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = mask != AttackTypeMask.Melee;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = chargeType == ChargeType.NumberOfKills;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = affectingAgent.Team == affectedAgent.Team;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						ExplainedNumber explainedNumber = default(ExplainedNumber);
						bool flag4 = (chargeType != ChargeType.DamageTaken && affectedAgent.IsMainAgent) || (affectingAgent.IsMainAgent && Hero.MainHero.HasCareerChoice("BookOfSigmarKeyStone"));
						if (flag4)
						{
							bool flag5 = affectingAgent.IsMainAgent && chargeType == ChargeType.DamageDone;
							if (flag5)
							{
								bool flag6 = collisionFlag == CareerHelper.ChargeCollisionFlag.HitShield;
								if (flag6)
								{
									return 0f;
								}
								explainedNumber.Add((float)chargeValue, null, null);
							}
							else
							{
								float num2 = (float)chargeValue / (float)Hero.MainHero.MaxHitPoints;
								num2 *= 3f;
								explainedNumber.Add(num2 * 300f, null, null);
							}
							bool flag7 = collisionFlag == CareerHelper.ChargeCollisionFlag.HitShield;
							if (flag7)
							{
								explainedNumber.Add(5f, null, null);
							}
						}
						num = explainedNumber.ResultNumber;
					}
				}
			}
			return num;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0003BFB4 File Offset: 0x0003A1B4
		public static float WaywatcherCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = mask != AttackTypeMask.Ranged;
			if (flag)
			{
				bool flag2 = mask == AttackTypeMask.Melee && !Hero.MainHero.HasCareerChoice("PathfinderKeystone");
				if (flag2)
				{
					return 0f;
				}
			}
			bool flag3 = affectedAgent == null;
			float num;
			if (flag3)
			{
				num = 0f;
			}
			else
			{
				bool flag4 = chargeType == ChargeType.NumberOfKills;
				if (flag4)
				{
					num = 0f;
				}
				else
				{
					bool flag5 = collisionFlag == CareerHelper.ChargeCollisionFlag.HitShield;
					if (flag5)
					{
						num = 0f;
					}
					else
					{
						bool flag6 = affectingAgent.Team == affectedAgent.Team;
						if (flag6)
						{
							num = 0f;
						}
						else
						{
							bool flag7 = affectingAgent.IsEnemyOf(Agent.Main);
							if (flag7)
							{
								num = 0f;
							}
							else
							{
								bool flag8 = affectedAgent.Team == Agent.Main.Team;
								if (flag8)
								{
									num = 0f;
								}
								else
								{
									bool flag9 = !affectingAgent.IsMainAgent && affectingAgent.BelongsToMainParty() && !Hero.MainHero.HasCareerChoice("ForestStalkerKeystone");
									if (flag9)
									{
										num = 0f;
									}
									else
									{
										chargeValue = Math.Min(150, chargeValue);
										ExplainedNumber explainedNumber = new ExplainedNumber((float)chargeValue, false, null);
										explainedNumber.LimitMax(75f, null);
										explainedNumber.LimitMin(1f);
										bool flag10 = affectingAgent != Agent.Main;
										if (flag10)
										{
											explainedNumber.AddFactor(-0.95f, null);
										}
										else
										{
											int num2 = Hero.MainHero.GetAllCareerChoices().Count((string x) => x.Contains("Keystone") && !x.Contains("Root"));
											bool flag11 = num2 > 0;
											if (flag11)
											{
												explainedNumber.AddFactor(-0.1f * (float)num2, null);
											}
										}
										bool flag12 = collisionFlag == CareerHelper.ChargeCollisionFlag.HeadShot && Hero.MainHero.HasCareerChoice("HawkeyedPassive2");
										if (flag12)
										{
											explainedNumber.AddFactor(1f, null);
										}
										num = explainedNumber.ResultNumber;
									}
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0003C1AC File Offset: 0x0003A3AC
		public static float SpellsingerCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.DamageDone && chargeType != ChargeType.Healed;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = !affectingAgent.BelongsToMainParty();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = mask == AttackTypeMask.Ranged;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						bool flag4 = affectedAgent == null;
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							bool flag5 = affectingAgent.IsHero && (affectingAgent.GetHero() != Hero.MainHero || mask == AttackTypeMask.Melee);
							if (flag5)
							{
								num = 0f;
							}
							else
							{
								bool flag6 = (affectingAgent.Character as CharacterObject).IsTreeSpirit();
								bool flag7 = !affectingAgent.IsHero && !flag6;
								if (flag7)
								{
									num = 0f;
								}
								else
								{
									bool flag8 = mask == AttackTypeMask.Melee && flag6;
									if (flag8)
									{
										bool flag9 = !Hero.MainHero.HasCareerChoice("HeartOfTheTreeKeystone");
										if (flag9)
										{
											num = 0f;
										}
										else
										{
											float num2 = (float)chargeValue * 0.1f;
											bool flag10 = Hero.MainHero.HasCareerChoice("TreeSingingKeystone");
											if (flag10)
											{
												num2 *= 1.5f;
											}
											num = Mathf.Max(num2, 1f);
										}
									}
									else
									{
										ExplainedNumber explainedNumber = new ExplainedNumber((float)chargeValue, false, null);
										bool flag11 = Hero.MainHero.HasCareerChoice("TreeSingingKeystone");
										if (flag11)
										{
											explainedNumber.AddFactor(0.5f, null);
										}
										num = explainedNumber.ResultNumber;
									}
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0003C324 File Offset: 0x0003A524
		public static float GreyLordCareerCharge(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType != ChargeType.DamageDone && chargeType != ChargeType.Healed;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = !affectingAgent.BelongsToMainParty();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = new ExplainedNumber((float)chargeValue, false, null);
					bool flag3 = chargeType == ChargeType.Healed;
					if (flag3)
					{
						explainedNumber.AddFactor(-0.25f, null);
					}
					bool flag4 = mask == AttackTypeMask.Spell;
					if (flag4)
					{
						bool isMainAgent = affectingAgent.IsMainAgent;
						if (isMainAgent)
						{
							bool flag5 = affectingAgent.GetComponent<AbilityComponent>().CareerAbility.IsOnCooldown();
							if (flag5)
							{
								return 0f;
							}
						}
					}
					bool isMainAgent2 = affectingAgent.IsMainAgent;
					if (isMainAgent2)
					{
						switch (mask)
						{
						case AttackTypeMask.Ranged:
							goto IL_012A;
						case AttackTypeMask.Melee:
							if (!Hero.MainHero.HasCareerChoice("CaelithsWisdomKeystone"))
							{
								return 0f;
							}
							return explainedNumber.ResultNumber * 3f;
						case AttackTypeMask.Spell:
							return explainedNumber.ResultNumber;
						case AttackTypeMask.All:
							goto IL_012A;
						}
						throw new ArgumentOutOfRangeException("mask", mask, null);
						IL_012A:;
					}
					bool flag6 = affectingAgent.IsHero && !affectingAgent.IsMainAgent;
					if (flag6)
					{
						switch (mask)
						{
						case AttackTypeMask.Ranged:
							if (!Hero.MainHero.HasCareerChoice("ForbiddenScrollsOfSapheryKeystone"))
							{
								return 0f;
							}
							return explainedNumber.ResultNumber;
						case AttackTypeMask.Melee:
							if (!Hero.MainHero.HasCareerChoice("ForbiddenScrollsOfSapheryKeystone"))
							{
								return 0f;
							}
							return explainedNumber.ResultNumber * 3f;
						case AttackTypeMask.Spell:
							return explainedNumber.ResultNumber;
						case AttackTypeMask.All:
							goto IL_01E8;
						}
						throw new ArgumentOutOfRangeException("mask", mask, null);
					}
					IL_01E8:
					num = 0f;
				}
			}
			return num;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0003C524 File Offset: 0x0003A724
		public static float KnightOldWorldChargeSupplier(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = chargeType == ChargeType.DamageTaken;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = chargeType == ChargeType.Healed;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = chargeType == ChargeType.NumberOfKills;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						bool flag4 = !affectingAgent.IsHero;
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							bool flag5 = mask == AttackTypeMask.Spell;
							if (flag5)
							{
								num = 0f;
							}
							else
							{
								bool flag6 = Hero.MainHero.HasCareerChoice("PathOfVigilanceKeystone");
								if (flag6)
								{
									chargeValue = (int)((float)chargeValue * 2f);
								}
								num = (float)chargeValue;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0003C5B4 File Offset: 0x0003A7B4
		public static float IronbreakerChargeSupplier(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = affectedAgent == Agent.Main && affectedAgent.GetHero() == Hero.MainHero;
			if (flag)
			{
				bool flag2 = chargeType == ChargeType.DamageTaken;
				if (flag2)
				{
					return (float)chargeValue;
				}
				bool flag3 = chargeType == ChargeType.DamageDone && Hero.MainHero.HasCareerChoice("IronPriceKeystone");
				if (flag3)
				{
					return (float)chargeValue;
				}
			}
			return 0f;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0003C618 File Offset: 0x0003A818
		public static float SlayerChargeSupplier(Agent affectingAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask = AttackTypeMask.Melee, CareerHelper.ChargeCollisionFlag collisionFlag = CareerHelper.ChargeCollisionFlag.None)
		{
			bool flag = !affectingAgent.IsMainAgent;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = chargeType != ChargeType.DamageTaken;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					int num2 = 0;
					bool flag3 = Hero.MainHero.HasCareerChoice("AxeOfGrimnirKeystone");
					if (flag3)
					{
						num2++;
					}
					bool flag4 = Hero.MainHero.HasCareerChoice("ShameOfTheAncestorsKeystone");
					if (flag4)
					{
						num2++;
					}
					bool flag5 = Hero.MainHero.HasCareerChoice("DeadlyDeterminationKeystone");
					if (flag5)
					{
						num2++;
					}
					bool flag6 = Hero.MainHero.HasCareerChoice("UrkSlayerKeystone");
					if (flag6)
					{
						num2++;
					}
					bool flag7 = Hero.MainHero.HasCareerChoice("GiantSlayerKeystone");
					if (flag7)
					{
						num2++;
					}
					bool flag8 = Hero.MainHero.HasCareerChoice("BaneOfChaosKeystone");
					if (flag8)
					{
						num2++;
					}
					bool flag9 = Hero.MainHero.HasCareerChoice("TheLastJourneyKeystone");
					if (flag9)
					{
						num2++;
					}
					bool flag10 = num2 > 0;
					if (flag10)
					{
						chargeValue = (int)((float)chargeValue - (float)chargeValue * (0.1f * (float)num2));
					}
					if (!true)
					{
					}
					int num3;
					if (chargeType != ChargeType.NumberOfKills)
					{
						if (chargeType != ChargeType.DamageDone)
						{
							num3 = chargeValue;
						}
						else
						{
							num3 = chargeValue;
						}
					}
					else
					{
						num3 = 100;
					}
					if (!true)
					{
					}
					num = (float)num3;
				}
			}
			return num;
		}
	}
}
