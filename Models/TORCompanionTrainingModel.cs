using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000079 RID: 121
	public class TORCompanionTrainingModel : GameModel
	{
		// Token: 0x0600033B RID: 827 RVA: 0x00016CE4 File Offset: 0x00014EE4
		public bool HeroIsEligibleForTraining(Hero hero, SkillObject skillObject)
		{
			bool flag = hero == Hero.MainHero;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int skillValue = hero.GetSkillValue(skillObject);
				TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroLevelForTraining = this.GetMainHeroLevelForTraining();
				TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroTierForSkillTraining = mainHeroLevelForTraining;
				if (mainHeroTierForSkillTraining <= TORCompanionTrainingModel.MainHeroTierForSkillTraining.Novice)
				{
					if (mainHeroTierForSkillTraining == TORCompanionTrainingModel.MainHeroTierForSkillTraining.None)
					{
						goto IL_0065;
					}
					if (mainHeroTierForSkillTraining != TORCompanionTrainingModel.MainHeroTierForSkillTraining.Novice)
					{
						goto IL_0065;
					}
					if (skillValue > 100)
					{
						goto IL_0065;
					}
				}
				else if (mainHeroTierForSkillTraining != TORCompanionTrainingModel.MainHeroTierForSkillTraining.Adept)
				{
					if (mainHeroTierForSkillTraining != TORCompanionTrainingModel.MainHeroTierForSkillTraining.Master)
					{
						goto IL_0065;
					}
					if (skillValue > 300)
					{
						goto IL_0065;
					}
				}
				else if (skillValue > 200)
				{
					goto IL_0065;
				}
				return true;
				IL_0065:
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00016D5C File Offset: 0x00014F5C
		public int DailySkillGainForTraining(Hero hero, SkillObject skillObject)
		{
			int num = hero.GetSkillValue(skillObject);
			num = Math.Max(num, 1);
			return MBRandom.RandomInt(100, 250) * num;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00016D90 File Offset: 0x00014F90
		public bool ReachedSkillCap(Hero hero, SkillObject skillObject, int pendingValue)
		{
			int skillValue = hero.GetSkillValue(skillObject);
			int maximumSkillLevels = this.GetMaximumSkillLevels(skillValue);
			return skillValue > maximumSkillLevels;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00016DC0 File Offset: 0x00014FC0
		private int GetMaximumSkillLevels(int value)
		{
			TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroLevelForTraining = this.GetMainHeroLevelForTraining();
			TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroTierForSkillTraining = mainHeroLevelForTraining;
			TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroTierForSkillTraining2 = mainHeroTierForSkillTraining;
			if (mainHeroTierForSkillTraining2 <= TORCompanionTrainingModel.MainHeroTierForSkillTraining.Novice)
			{
				if (mainHeroTierForSkillTraining2 == TORCompanionTrainingModel.MainHeroTierForSkillTraining.None)
				{
					return 100;
				}
				if (mainHeroTierForSkillTraining2 == TORCompanionTrainingModel.MainHeroTierForSkillTraining.Novice)
				{
					return 100;
				}
			}
			else
			{
				if (mainHeroTierForSkillTraining2 == TORCompanionTrainingModel.MainHeroTierForSkillTraining.Adept)
				{
					return 200;
				}
				if (mainHeroTierForSkillTraining2 == TORCompanionTrainingModel.MainHeroTierForSkillTraining.Master)
				{
					return 300;
				}
			}
			return 0;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00016E18 File Offset: 0x00015018
		[return: TupleElementNames(new string[] { "goldcost", "customResourceCost" })]
		public ValueTuple<int, int> GetCostForTraining(Hero hero, SkillObject skillObject)
		{
			int skillValue = hero.GetSkillValue(skillObject);
			int num = 1;
			int num2 = 1;
			int num3 = 0;
			int num4 = skillValue;
			int num5 = num4;
			if (num5 < 200)
			{
				if (num5 >= 100)
				{
					num = 2;
					num2 = 5;
					num3 = 200;
				}
				else
				{
					num = 1;
					num2 = 1;
					num3 = 100;
				}
			}
			else if (num5 > 200)
			{
				num = 3;
				num2 = 5;
				num3 = 300;
			}
			float num6 = 1000f;
			TORCustomResourceModel customResourceModel = Campaign.Current.Models.GetCustomResourceModel();
			float num7 = 5f * customResourceModel.GetFactorForGeneralizedCosts(Hero.MainHero.GetCultureSpecificCustomResource());
			int num8 = (int)num6 * (num3 - skillValue) * num2;
			int num9 = (int)num7 * (num3 - skillValue) * num;
			return new ValueTuple<int, int>(num8, num9);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00016ED0 File Offset: 0x000150D0
		public TORCompanionTrainingModel.MainHeroTierForSkillTraining GetMainHeroLevelForTraining()
		{
			Hero mainHero = Hero.MainHero;
			int level = mainHero.Level;
			if (!true)
			{
			}
			TORCompanionTrainingModel.MainHeroTierForSkillTraining mainHeroTierForSkillTraining;
			if (level <= 10)
			{
				if (level >= 10)
				{
					mainHeroTierForSkillTraining = TORCompanionTrainingModel.MainHeroTierForSkillTraining.Novice;
				}
				else
				{
					mainHeroTierForSkillTraining = TORCompanionTrainingModel.MainHeroTierForSkillTraining.None;
				}
			}
			else if (level > 25)
			{
				mainHeroTierForSkillTraining = TORCompanionTrainingModel.MainHeroTierForSkillTraining.Master;
			}
			else
			{
				mainHeroTierForSkillTraining = TORCompanionTrainingModel.MainHeroTierForSkillTraining.Adept;
			}
			if (!true)
			{
			}
			return mainHeroTierForSkillTraining;
		}

		// Token: 0x02000369 RID: 873
		public enum MainHeroTierForSkillTraining
		{
			// Token: 0x04000F49 RID: 3913
			None,
			// Token: 0x04000F4A RID: 3914
			Novice = 10,
			// Token: 0x04000F4B RID: 3915
			Adept = 20,
			// Token: 0x04000F4C RID: 3916
			Master = 25
		}
	}
}
