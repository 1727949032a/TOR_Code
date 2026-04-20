using System;
using TaleWorlds.CampaignSystem;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Spells.Prayers
{
	// Token: 0x020002FD RID: 765
	public class PrayerItemVM : AbilityItemVM
	{
		// Token: 0x060019CD RID: 6605 RVA: 0x000D7EB4 File Offset: 0x000D60B4
		public PrayerItemVM(AbilityTemplate template, Hero hero)
			: base(template, hero)
		{
			this.RefreshValues();
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x000D7EC7 File Offset: 0x000D60C7
		public override void RefreshValues()
		{
			base.IsKnown = base.Hero.HasAbility(base.Template.StringID);
			base.RefreshValues();
		}
	}
}
