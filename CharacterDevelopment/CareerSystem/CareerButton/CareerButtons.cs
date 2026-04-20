using System;
using System.Collections.Generic;
using TOR_Core.CharacterDevelopment.CareerSystem.Button;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015C RID: 348
	public class CareerButtons
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0005E3B4 File Offset: 0x0005C5B4
		public static CareerButtons Instance
		{
			get
			{
				bool flag = CareerButtons._instance == null;
				CareerButtons careerButtons;
				if (flag)
				{
					CareerButtons._instance = new CareerButtons();
					careerButtons = CareerButtons._instance;
				}
				else
				{
					careerButtons = CareerButtons._instance;
				}
				return careerButtons;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0005E3EC File Offset: 0x0005C5EC
		public CareerButtons()
		{
			this._careerButtons.Add(TORCareers.Mercenary.StringId, new MercenaryCareerButtonBehavior(TORCareers.Mercenary));
			this._careerButtons.Add(TORCareers.GrailKnight.StringId, new GrailKnightCareerButtonBehavior(TORCareers.GrailKnight));
			this._careerButtons.Add(TORCareers.WitchHunter.StringId, new WitchHunterCareerButtonBehavior(TORCareers.WitchHunter));
			this._careerButtons.Add(TORCareers.BlackGrailKnight.StringId, new BlackGrailKnightCareerButtonBehavior(TORCareers.BlackGrailKnight));
			this._careerButtons.Add(TORCareers.Necrarch.StringId, new NecrarchCareerButtonBehavior(TORCareers.Necrarch));
			this._careerButtons.Add(TORCareers.ImperialMagister.StringId, new ImperialMagisterCareerButtonBehavior(TORCareers.ImperialMagister));
			this._careerButtons.Add(TORCareers.Waywatcher.StringId, new WaywatcherCareerButtonBehavior(TORCareers.Waywatcher));
			this._careerButtons.Add(TORCareers.KnightOldWorld.StringId, new KnightOldWorldCareerButtonBehavior(TORCareers.KnightOldWorld));
			this._careerButtons.Add(TORCareers.Ironbreaker.StringId, new IronbreakerCareerButtonBehavior(TORCareers.Ironbreaker));
			this._careerButtons.Add(TORCareers.Slayer.StringId, new SlayerCareerButtonBehavior(TORCareers.Slayer));
			this._careerButtons.Add(TORCareers.Runelord.StringId, new RunelordCareerButtonBehavior(TORCareers.Runelord));
			this._careerButtons.Add(TORCareers.OrcBoss.StringId, new OrcBossCareerButton(TORCareers.OrcBoss));
			this._careerButtons.Add(TORCareers.OrcShaman.StringId, new OrcShamanCareerButton(TORCareers.OrcShaman));
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0005E5AC File Offset: 0x0005C7AC
		public CareerButtonBehaviorBase GetCareerButton(CareerObject careerObject)
		{
			CareerButtonBehaviorBase careerButtonBehaviorBase;
			return (careerObject != null && this._careerButtons.TryGetValue(careerObject.StringId, out careerButtonBehaviorBase)) ? careerButtonBehaviorBase : null;
		}

		// Token: 0x0400079C RID: 1948
		private readonly Dictionary<string, CareerButtonBehaviorBase> _careerButtons = new Dictionary<string, CareerButtonBehaviorBase>();

		// Token: 0x0400079D RID: 1949
		private static CareerButtons _instance;
	}
}
