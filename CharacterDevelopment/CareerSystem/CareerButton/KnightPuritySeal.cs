using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000165 RID: 357
	public class KnightPuritySeal
	{
		// Token: 0x0600096B RID: 2411 RVA: 0x000611FC File Offset: 0x0005F3FC
		public KnightPuritySeal()
		{
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0006121C File Offset: 0x0005F41C
		public KnightPuritySeal(string sealId, string triggeredEffectIdId, string deityCultId, int price, string sealIcon, int tier)
			: this()
		{
			TextObject textObject;
			this.Name = (GameTexts.TryGetText("TORKnightPuritySealName", out textObject, sealId) ? textObject : new TextObject(sealId, null));
			TextObject textObject2;
			this.Description = (GameTexts.TryGetText("TORKnightPuritySealDescription", out textObject2, sealId) ? textObject2 : TORTextHelper.GetTextObject("tor_purity_seal_no_description_text", "No description found", false));
			this.triggeredEffectId = triggeredEffectIdId;
			this.Price = price;
			this.DeityCultId = deityCultId;
			this.SealId = sealId;
			this.SealIcon = sealIcon;
			this.Tier = tier;
		}

		// Token: 0x040007C0 RID: 1984
		public TextObject Name = TextObject.GetEmpty();

		// Token: 0x040007C1 RID: 1985
		public TextObject Description = TextObject.GetEmpty();

		// Token: 0x040007C2 RID: 1986
		public string SealId;

		// Token: 0x040007C3 RID: 1987
		public string triggeredEffectId;

		// Token: 0x040007C4 RID: 1988
		public int Price;

		// Token: 0x040007C5 RID: 1989
		public string DeityCultId;

		// Token: 0x040007C6 RID: 1990
		public string SealIcon;

		// Token: 0x040007C7 RID: 1991
		public int Tier;
	}
}
