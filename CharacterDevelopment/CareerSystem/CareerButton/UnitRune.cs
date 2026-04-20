using System;
using System.Collections.Generic;
using TaleWorlds.Localization;
using TOR_Core.Items;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200016A RID: 362
	public class UnitRune
	{
		// Token: 0x0600098B RID: 2443 RVA: 0x00062A7F File Offset: 0x00060C7F
		public UnitRune()
		{
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00062A88 File Offset: 0x00060C88
		public List<string> EnchantmentBluePrintIdList { get; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00062A90 File Offset: 0x00060C90
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x00062A98 File Offset: 0x00060C98
		public TextObject RuneName { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00062AA1 File Offset: 0x00060CA1
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x00062AA9 File Offset: 0x00060CA9
		public string Id { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00062AB2 File Offset: 0x00060CB2
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x00062ABA File Offset: 0x00060CBA
		public string EffectId { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00062AC3 File Offset: 0x00060CC3
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00062ACB File Offset: 0x00060CCB
		public TextObject HintText { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x00062AD4 File Offset: 0x00060CD4
		public int CareerTier { get; }

		// Token: 0x06000996 RID: 2454 RVA: 0x00062ADC File Offset: 0x00060CDC
		public UnitRune(string id, TextObject text, TextObject hintText, string effect, List<string> enchantmentBluePrintIdList, int careerTier)
			: this()
		{
			this.RuneName = text;
			this.HintText = hintText;
			this.Id = id;
			this.EffectId = effect;
			this.EnchantmentBluePrintIdList = enchantmentBluePrintIdList;
			this.CareerTier = careerTier;
		}

		// Token: 0x040007D7 RID: 2007
		private readonly int _price;

		// Token: 0x040007D8 RID: 2008
		private readonly TorTradeGoodType _enchantmentGood;
	}
}
