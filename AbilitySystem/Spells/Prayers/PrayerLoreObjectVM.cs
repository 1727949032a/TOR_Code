using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.Spells.Prayers
{
	// Token: 0x020002FE RID: 766
	public class PrayerLoreObjectVM : ViewModel
	{
		// Token: 0x060019CF RID: 6607 RVA: 0x000D7EF0 File Offset: 0x000D60F0
		public PrayerLoreObjectVM(BattlePrayersVM parent, List<string> prayerIDs, Hero hero)
		{
			this._prayers = new MBBindingList<PrayerItemVM>();
			List<AbilityTemplate> list = new List<AbilityTemplate>();
			foreach (string text in prayerIDs)
			{
				AbilityTemplate template = AbilityFactory.GetTemplate(text);
				bool flag = template != null;
				if (flag)
				{
					list.Add(template);
				}
			}
			foreach (AbilityTemplate abilityTemplate in list)
			{
				this._prayers.Add(new PrayerItemVM(abilityTemplate, hero));
			}
			this.RefreshValues();
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000D7FC8 File Offset: 0x000D61C8
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x000D7FE0 File Offset: 0x000D61E0
		[DataSourceProperty]
		public MBBindingList<PrayerItemVM> PrayerList
		{
			get
			{
				return this._prayers;
			}
			set
			{
				bool flag = value != this._prayers;
				if (flag)
				{
					this._prayers = value;
					base.OnPropertyChangedWithValue<MBBindingList<PrayerItemVM>>(value, "PrayerList");
				}
			}
		}

		// Token: 0x04000DF3 RID: 3571
		private MBBindingList<PrayerItemVM> _prayers;
	}
}
