using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Spells.Prayers
{
	// Token: 0x020002FC RID: 764
	public class BattlePrayersVM : ViewModel
	{
		// Token: 0x060019C3 RID: 6595 RVA: 0x000D7C57 File Offset: 0x000D5E57
		public BattlePrayersVM(Action closeAction)
		{
			this._closeAction = closeAction;
			this._stats = new MBBindingList<StatItemVM>();
			this.Initialize();
			this.RefreshValues();
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000D7C84 File Offset: 0x000D5E84
		private void Initialize()
		{
			this.StatItems.Clear();
			string religionID = CareerHelper.GetGodCareerIsDevotedTo(Hero.MainHero.GetCareer());
			ReligionObject religionObject = ReligionObject.All.Where((ReligionObject x) => x.StringId == religionID).FirstOrDefault<ReligionObject>();
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_prayerbook_devoted_to", "Devoted to: ", false), religionObject.DeityName.ToString()));
			List<ValueTuple<string, int>> priestPrayerList = CareerHelper.GetPriestPrayerList(Hero.MainHero);
			int num = priestPrayerList.Max(([TupleElementNames(new string[] { "PrayerID", "Rank" })] ValueTuple<string, int> x) => x.Item2);
			string text = "tor_prayer_level";
			PrayerLevel prayerLevel = (PrayerLevel)num;
			TextObject textObject = GameTexts.FindText(text, prayerLevel.ToString());
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_prayerbook_prayer_level", "Prayer level: ", false), textObject.ToString()));
			List<string> list = priestPrayerList.ConvertAll<string>(([TupleElementNames(new string[] { "PrayerID", "Rank" })] ValueTuple<string, int> input) => input.Item1);
			this._loreObjectVm = new PrayerLoreObjectVM(this, list, Hero.MainHero);
			foreach (PrayerItemVM prayerItemVM in this._loreObjectVm.PrayerList)
			{
				bool flag = !prayerItemVM.IsKnown;
				if (flag)
				{
					prayerItemVM.IsDisabled = true;
				}
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x000D7E10 File Offset: 0x000D6010
		[DataSourceProperty]
		public PrayerLoreObjectVM PrayerLore
		{
			get
			{
				return this._loreObjectVm;
			}
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000D7E18 File Offset: 0x000D6018
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x000D7E22 File Offset: 0x000D6022
		private void ExecuteClose()
		{
			this._closeAction();
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x000D7E31 File Offset: 0x000D6031
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._loreObjectVm != null;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000D7E3C File Offset: 0x000D603C
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x000D7E44 File Offset: 0x000D6044
		[DataSourceProperty]
		public MBBindingList<StatItemVM> StatItems
		{
			get
			{
				return this._stats;
			}
			set
			{
				bool flag = value != this._stats;
				if (flag)
				{
					this._stats = value;
					base.OnPropertyChangedWithValue<MBBindingList<StatItemVM>>(value, "StatItems");
				}
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x000D7E78 File Offset: 0x000D6078
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x000D7E80 File Offset: 0x000D6080
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				bool flag = value != this._isVisible;
				if (flag)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x04000DEF RID: 3567
		private MBBindingList<StatItemVM> _stats;

		// Token: 0x04000DF0 RID: 3568
		private Action _closeAction;

		// Token: 0x04000DF1 RID: 3569
		private PrayerLoreObjectVM _loreObjectVm;

		// Token: 0x04000DF2 RID: 3570
		private bool _isVisible;
	}
}
