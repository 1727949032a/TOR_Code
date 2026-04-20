using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.Choices;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x0200012B RID: 299
	public class TORCareerChoices
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0003FF10 File Offset: 0x0003E110
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x0003FF17 File Offset: 0x0003E117
		public static TORCareerChoices Instance { get; private set; }

		// Token: 0x0600078A RID: 1930 RVA: 0x0003FF20 File Offset: 0x0003E120
		public TORCareerChoices()
		{
			TORCareerChoices.Instance = this;
			this.SetBasicTextVariables();
			this._allCareerChoices = new List<TORCareerChoicesBase>(22)
			{
				new WarriorPriestCareerChoices(TORCareers.WarriorPriest),
				new VampireCountCareerChoices(TORCareers.MinorVampire),
				new BloodKnightCareerChoices(TORCareers.BloodKnight),
				new MercenaryCareerChoices(TORCareers.Mercenary),
				new GrailDamselCareerChoices(TORCareers.GrailDamsel),
				new GrailKnightCareerChoices(TORCareers.GrailKnight),
				new WitchHunterCareerChoices(TORCareers.WitchHunter),
				new NecromancerCareerChoices(TORCareers.Necromancer),
				new BlackGrailKnightCareerChoices(TORCareers.BlackGrailKnight),
				new NecrarchCareerChoices(TORCareers.Necrarch),
				new WarriorPriestUlricCareerChoices(TORCareers.WarriorPriestUlric),
				new ImperialMagisterCareerChoices(TORCareers.ImperialMagister),
				new WaywatcherCareerChoices(TORCareers.Waywatcher),
				new SpellsingerCareerChoices(TORCareers.Spellsinger),
				new GreyLordCareerChoices(TORCareers.GreyLord),
				new KnightOldWorldCareerChoices(TORCareers.KnightOldWorld),
				new IronbreakerCareerChoices(TORCareers.Ironbreaker),
				new SlayerCareerChoices(TORCareers.Slayer),
				new WardenCareerChoices(TORCareers.Warden),
				new RunelordCareerChoices(TORCareers.Runelord),
				new OrcBossCareerChoices(TORCareers.OrcBoss),
				new OrcShamanCareerChoices(TORCareers.OrcShaman)
			};
			using (List<CareerObject>.Enumerator enumerator = TORCareers.All.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CareerObject careerObject = enumerator.Current;
					bool flag = this._allCareerChoices.All((TORCareerChoicesBase x) => x.GetID() != careerObject);
					if (flag)
					{
						throw new CareerHasNoChoicesException("No career found with the ID: " + careerObject.StringId);
					}
				}
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0004014C File Offset: 0x0003E34C
		public static CareerChoiceObject GetChoice(string id)
		{
			return Game.Current.ObjectManager.GetObject<CareerChoiceObject>((CareerChoiceObject x) => x.StringId == id);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00040184 File Offset: 0x0003E384
		public TORCareerChoicesBase GetCareerChoices(CareerObject id)
		{
			return this._allCareerChoices.FirstOrDefault((TORCareerChoicesBase x) => x.GetID() == id);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000401BC File Offset: 0x0003E3BC
		private void SetBasicTextVariables()
		{
			foreach (PassiveEffectType passiveEffectType in Enum.GetValues(typeof(PassiveEffectType)).Cast<PassiveEffectType>())
			{
				GameTexts.SetVariable("TOR_CHOICE_" + passiveEffectType.ToString().ToUpper(), GameTexts.FindText("tor_careerchoice_basic", passiveEffectType.ToString()));
			}
		}

		// Token: 0x040003AF RID: 943
		private readonly List<TORCareerChoicesBase> _allCareerChoices;
	}
}
