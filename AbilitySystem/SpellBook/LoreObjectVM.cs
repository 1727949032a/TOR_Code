using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Spells;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002EF RID: 751
	public class LoreObjectVM : ViewModel
	{
		// Token: 0x06001968 RID: 6504 RVA: 0x000D615C File Offset: 0x000D435C
		public LoreObjectVM(SpellBookVM parent, LoreObject lore, Hero _currentHero, bool isTrainerMode = false)
		{
			this._parent = parent;
			this._lore = lore;
			this._spells = new MBBindingList<SpellItemVM>();
			IOrderedEnumerable<AbilityTemplate> orderedEnumerable = from x in AbilityFactory.GetAllTemplates()
				where x.AbilityType == AbilityType.Spell && x.BelongsToLoreID == this._lore.ID
				orderby x.SpellTier
				select x;
			foreach (AbilityTemplate abilityTemplate in orderedEnumerable)
			{
				this._spells.Add(new SpellItemVM(abilityTemplate, _currentHero, isTrainerMode));
			}
			this.IsVisible = true;
			this.RefreshValues();
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x000D6224 File Offset: 0x000D4424
		private void ExecuteSelectLoreObject()
		{
			this._parent.OnLoreObjectSelected(this);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x000D6234 File Offset: 0x000D4434
		public override void RefreshValues()
		{
			this.Name = new TextObject(this._lore.Name, null).ToString();
			this.SpriteName = this._lore.SpriteName;
			base.RefreshValues();
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x000D6270 File Offset: 0x000D4470
		// (set) Token: 0x0600196C RID: 6508 RVA: 0x000D6288 File Offset: 0x000D4488
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				bool flag = value != this._name;
				if (flag)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000D62BC File Offset: 0x000D44BC
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x000D62D4 File Offset: 0x000D44D4
		[DataSourceProperty]
		public string SpriteName
		{
			get
			{
				return this._spriteName;
			}
			set
			{
				bool flag = value != this._spriteName;
				if (flag)
				{
					this._spriteName = value;
					base.OnPropertyChangedWithValue<string>(value, "SpriteName");
				}
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x000D6308 File Offset: 0x000D4508
		// (set) Token: 0x06001970 RID: 6512 RVA: 0x000D6320 File Offset: 0x000D4520
		[DataSourceProperty]
		public MBBindingList<SpellItemVM> SpellList
		{
			get
			{
				return this._spells;
			}
			set
			{
				bool flag = value != this._spells;
				if (flag)
				{
					this._spells = value;
					base.OnPropertyChangedWithValue<MBBindingList<SpellItemVM>>(value, "SpellList");
				}
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x000D6354 File Offset: 0x000D4554
		// (set) Token: 0x06001972 RID: 6514 RVA: 0x000D636C File Offset: 0x000D456C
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

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x000D63A0 File Offset: 0x000D45A0
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x000D63B8 File Offset: 0x000D45B8
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				bool flag = value != this._isSelected;
				if (flag)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
					this.IsVisible = !value;
				}
			}
		}

		// Token: 0x04000DBC RID: 3516
		private string _name;

		// Token: 0x04000DBD RID: 3517
		private LoreObject _lore;

		// Token: 0x04000DBE RID: 3518
		private SpellBookVM _parent;

		// Token: 0x04000DBF RID: 3519
		private MBBindingList<SpellItemVM> _spells;

		// Token: 0x04000DC0 RID: 3520
		private bool _isVisible;

		// Token: 0x04000DC1 RID: 3521
		private bool _isSelected;

		// Token: 0x04000DC2 RID: 3522
		private string _spriteName;
	}
}
