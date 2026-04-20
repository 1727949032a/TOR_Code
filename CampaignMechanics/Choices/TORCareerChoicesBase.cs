using System;
using TaleWorlds.CampaignSystem;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Choices
{
	// Token: 0x020001AF RID: 431
	public abstract class TORCareerChoicesBase
	{
		// Token: 0x06000CBB RID: 3259 RVA: 0x00078238 File Offset: 0x00076438
		public CareerObject GetID()
		{
			return this.CareerID;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00078250 File Offset: 0x00076450
		public TORCareerChoicesBase(CareerObject careerId)
		{
			this.CareerID = careerId;
			this.RegisterAll();
			this.InitializePassives();
			this.InitializeKeyStones();
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0007827D File Offset: 0x0007647D
		protected TORCareerChoicesBase()
		{
			this.RegisterAll();
			this.InitializePassives();
			this.InitializeKeyStones();
		}

		// Token: 0x06000CBE RID: 3262
		protected abstract void RegisterAll();

		// Token: 0x06000CBF RID: 3263
		protected abstract void InitializeKeyStones();

		// Token: 0x06000CC0 RID: 3264
		protected abstract void InitializePassives();

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000782A4 File Offset: 0x000764A4
		public void UnlockCareerBenefits(int tier)
		{
			Hero mainHero = Hero.MainHero;
			string text = "CareerTier";
			bool flag = mainHero.HasUnlockedCareerChoiceTier(tier);
			if (!flag)
			{
				switch (tier)
				{
				case 1:
					this.UnlockCareerBenefitsTier1();
					break;
				case 2:
					this.UnlockCareerBenefitsTier2();
					break;
				case 3:
					this.UnlockCareerBenefitsTier3();
					break;
				}
				mainHero.AddAttribute(text + tier.ToString());
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00078316 File Offset: 0x00076516
		protected virtual void UnlockCareerBenefitsTier1()
		{
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00078319 File Offset: 0x00076519
		protected virtual void UnlockCareerBenefitsTier2()
		{
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0007831C File Offset: 0x0007651C
		protected virtual void UnlockCareerBenefitsTier3()
		{
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0007831F File Offset: 0x0007651F
		public virtual void InitialCareerSetup()
		{
		}

		// Token: 0x040008B0 RID: 2224
		protected CareerObject CareerID = null;
	}
}
