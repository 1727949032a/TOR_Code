using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Quests
{
	// Token: 0x0200005E RID: 94
	public static class TORQuestHelper
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0000B292 File Offset: 0x00009492
		public static void StartCareerQuest(string questPath)
		{
			TORQuestHelper.StartCareerQuestwithQuestPath(questPath);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000B29C File Offset: 0x0000949C
		private static void StartCareerQuestwithQuestPath(string questPath)
		{
			bool flag = questPath == null;
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				CampaignTime campaignTime = CampaignTime.YearsFromNow(1000f);
				string id = questPath.Split(new char[] { '.' }).LastOrDefault<string>();
				int num = 0;
				Type type = Type.GetType("TOR_Core." + questPath);
				bool flag2 = Campaign.Current.QuestManager.Quests.Any((QuestBase x) => x.StringId == id && x.IsOngoing);
				if (!flag2)
				{
					QuestBase questBase = Activator.CreateInstance(type, new object[] { id, mainHero, campaignTime, num }) as QuestBase;
					bool flag3 = questBase != null;
					if (flag3)
					{
						questBase.StartQuest();
					}
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000B374 File Offset: 0x00009574
		public static T GetCurrentActiveIfExists<T>() where T : QuestBase
		{
			QuestBase questBase = null;
			bool flag = Campaign.Current.QuestManager.Quests.Any((QuestBase x) => x is T && x.IsOngoing);
			if (flag)
			{
				questBase = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase x) => x is T && x.IsOngoing);
			}
			return (T)((object)questBase);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000B3FC File Offset: 0x000095FC
		public static bool IsQuestActive<T>() where T : QuestBase
		{
			return Campaign.Current.QuestManager.Quests.Any((QuestBase x) => x is T && x.IsOngoing);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000B444 File Offset: 0x00009644
		public static T GetCurrentQuest<T>(string id, bool checkForExistence, TORQuestHelper.HeroFunction heroRetrievalFunction, out bool existent) where T : QuestBase
		{
			existent = false;
			if (checkForExistence)
			{
				T currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<T>();
				bool flag = currentActiveIfExists != null;
				if (flag)
				{
					existent = true;
					return currentActiveIfExists;
				}
			}
			Hero hero = Hero.OneToOneConversationHero;
			bool flag2 = hero == null || !heroRetrievalFunction(hero);
			if (flag2)
			{
				hero = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => heroRetrievalFunction(x));
			}
			return (T)((object)Activator.CreateInstance(typeof(T), new object[]
			{
				id,
				hero,
				CampaignTime.YearsFromNow(10000f),
				100
			}));
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000B50C File Offset: 0x0000970C
		public static EngineerQuest GetNewEngineerQuest(bool checkForExisting)
		{
			if (checkForExisting)
			{
				EngineerQuest currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<EngineerQuest>();
				bool flag = currentActiveIfExists != null;
				if (flag)
				{
					return currentActiveIfExists;
				}
			}
			Hero hero = Hero.OneToOneConversationHero;
			bool flag2 = hero == null || !hero.IsMasterEngineer();
			if (flag2)
			{
				hero = Hero.AllAliveHeroes.Where((Hero x) => x.IsMasterEngineer()).TakeRandom(1).FirstOrDefault<Hero>();
			}
			return new EngineerQuest("engineerQuest", hero, CampaignTime.DaysFromNow(1000f), 100);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000B5A4 File Offset: 0x000097A4
		public static SpecializeLoreQuest GetNewSpecializeLoreQuest(bool checkForExisting)
		{
			if (checkForExisting)
			{
				SpecializeLoreQuest currentActiveIfExists = TORQuestHelper.GetCurrentActiveIfExists<SpecializeLoreQuest>();
				bool flag = currentActiveIfExists != null;
				if (flag)
				{
					return currentActiveIfExists;
				}
			}
			Hero hero = Hero.OneToOneConversationHero;
			bool flag2 = hero == null || !hero.IsSpellTrainer();
			if (flag2)
			{
				hero = Hero.AllAliveHeroes.Where((Hero x) => x.IsSpellTrainer()).TakeRandom(1).FirstOrDefault<Hero>();
			}
			return new SpecializeLoreQuest("practicemagic", hero, CampaignTime.DaysFromNow(1000f), 100);
		}

		// Token: 0x02000356 RID: 854
		// (Invoke) Token: 0x06001B60 RID: 7008
		public delegate bool HeroFunction(Hero hero);
	}
}
