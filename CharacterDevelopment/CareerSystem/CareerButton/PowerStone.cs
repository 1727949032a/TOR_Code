using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000161 RID: 353
	public class PowerStone
	{
		// Token: 0x06000956 RID: 2390 RVA: 0x00060368 File Offset: 0x0005E568
		public PowerStone(string id, TextObject text, TextObject hintText, string effect, int price, int upkeep, string loreID, PowerSize stoneLevel)
		{
			this.StoneName = text;
			this.Id = id;
			this.EffectId = effect;
			this._price = price;
			this.LoreId = loreID;
			this.StoneLevel = stoneLevel;
			this._upkeep = upkeep;
			this.HintText = hintText;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x000603BC File Offset: 0x0005E5BC
		public int Upkeep
		{
			get
			{
				float num = (float)this._upkeep;
				float num2 = 1f;
				bool flag = Hero.MainHero.HasCareerChoice("ImperialEnchantmentPassive4");
				if (flag)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("ImperialEnchantmentPassive4");
					num2 -= choice.GetPassiveValue();
				}
				bool flag2 = Hero.MainHero.HasCareerChoice("AncientScrollsPassive4");
				if (flag2)
				{
					List<LoreObject> partyLores = PowerstoneHelper.GetPartyLores(Hero.MainHero.PartyBelongedTo.GetMemberHeroes());
					num2 -= (float)partyLores.Count * 0.05f;
				}
				num = num2 * num;
				return (int)num;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0006044C File Offset: 0x0005E64C
		public float ScrapPrestigeGain
		{
			get
			{
				float num = 0.4f;
				bool flag = Hero.MainHero.HasCareerChoice("AncientScrollsPassive3");
				if (flag)
				{
					num += 0.8f;
				}
				return (float)this.Price * num;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00060488 File Offset: 0x0005E688
		public int Price
		{
			get
			{
				float num = (float)this._price;
				bool flag = Hero.MainHero.HasCareerChoice("TeclisTeachingsPassive4");
				if (flag)
				{
					num *= 0.65f;
				}
				return (int)num;
			}
		}

		// Token: 0x040007A8 RID: 1960
		public string Id;

		// Token: 0x040007A9 RID: 1961
		public TextObject HintText;

		// Token: 0x040007AA RID: 1962
		private readonly int _upkeep;

		// Token: 0x040007AB RID: 1963
		private readonly int _price;

		// Token: 0x040007AC RID: 1964
		public PowerSize StoneLevel;

		// Token: 0x040007AD RID: 1965
		public TextObject StoneName;

		// Token: 0x040007AE RID: 1966
		public string LoreId;

		// Token: 0x040007AF RID: 1967
		public string EffectId;
	}
}
