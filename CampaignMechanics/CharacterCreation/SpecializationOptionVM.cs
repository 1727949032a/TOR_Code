using System;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000236 RID: 566
	public class SpecializationOptionVM : ViewModel
	{
		// Token: 0x0600133F RID: 4927 RVA: 0x000B05C8 File Offset: 0x000AE7C8
		public SpecializationOptionVM(string name, string description, object data, Action<SpecializationOptionVM> onSelect, string iconSprite = "", string positiveEffect = "", string negativeEffect = "")
		{
			bool flag = string.IsNullOrEmpty(name);
			if (flag)
			{
				throw new ArgumentNullException("name", "Specialization option name cannot be null or empty");
			}
			bool flag2 = onSelect == null;
			if (flag2)
			{
				throw new ArgumentNullException("onSelect", "OnSelect callback cannot be null");
			}
			this._name = name;
			this._description = description ?? string.Empty;
			this._positiveEffect = positiveEffect ?? string.Empty;
			this._negativeEffect = negativeEffect ?? string.Empty;
			this._iconSprite = iconSprite ?? "traits_magic_icon";
			this._data = data;
			this._onSelect = onSelect;
			this._isSelected = false;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x000B0670 File Offset: 0x000AE870
		// (set) Token: 0x06001341 RID: 4929 RVA: 0x000B0678 File Offset: 0x000AE878
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				bool flag = this._name != value;
				if (flag)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x000B06AC File Offset: 0x000AE8AC
		// (set) Token: 0x06001343 RID: 4931 RVA: 0x000B06B4 File Offset: 0x000AE8B4
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				bool flag = this._description != value;
				if (flag)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x000B06E8 File Offset: 0x000AE8E8
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x000B06F0 File Offset: 0x000AE8F0
		[DataSourceProperty]
		public string PositiveEffect
		{
			get
			{
				return this._positiveEffect;
			}
			set
			{
				bool flag = this._positiveEffect != value;
				if (flag)
				{
					this._positiveEffect = value;
					base.OnPropertyChangedWithValue<string>(value, "PositiveEffect");
					base.OnPropertyChangedWithValue(!string.IsNullOrEmpty(value), "HasPositiveEffect");
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x000B0739 File Offset: 0x000AE939
		// (set) Token: 0x06001347 RID: 4935 RVA: 0x000B0744 File Offset: 0x000AE944
		[DataSourceProperty]
		public string NegativeEffect
		{
			get
			{
				return this._negativeEffect;
			}
			set
			{
				bool flag = this._negativeEffect != value;
				if (flag)
				{
					this._negativeEffect = value;
					base.OnPropertyChangedWithValue<string>(value, "NegativeEffect");
					base.OnPropertyChangedWithValue(!string.IsNullOrEmpty(value), "HasNegativeEffect");
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x000B078D File Offset: 0x000AE98D
		[DataSourceProperty]
		public bool HasPositiveEffect
		{
			get
			{
				return !string.IsNullOrEmpty(this._positiveEffect);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x000B079D File Offset: 0x000AE99D
		[DataSourceProperty]
		public bool HasNegativeEffect
		{
			get
			{
				return !string.IsNullOrEmpty(this._negativeEffect);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000B07AD File Offset: 0x000AE9AD
		// (set) Token: 0x0600134B RID: 4939 RVA: 0x000B07B8 File Offset: 0x000AE9B8
		[DataSourceProperty]
		public string IconSprite
		{
			get
			{
				return this._iconSprite;
			}
			set
			{
				bool flag = this._iconSprite != value;
				if (flag)
				{
					this._iconSprite = value;
					base.OnPropertyChangedWithValue<string>(value, "IconSprite");
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x000B07EC File Offset: 0x000AE9EC
		// (set) Token: 0x0600134D RID: 4941 RVA: 0x000B07F4 File Offset: 0x000AE9F4
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				bool flag = this._isSelected != value;
				if (flag)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x000B0828 File Offset: 0x000AEA28
		public object Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x000B0830 File Offset: 0x000AEA30
		public void ExecuteSelect()
		{
			Action<SpecializationOptionVM> onSelect = this._onSelect;
			if (onSelect != null)
			{
				onSelect(this);
			}
		}

		// Token: 0x04000AB3 RID: 2739
		private string _name;

		// Token: 0x04000AB4 RID: 2740
		private string _description;

		// Token: 0x04000AB5 RID: 2741
		private string _positiveEffect;

		// Token: 0x04000AB6 RID: 2742
		private string _negativeEffect;

		// Token: 0x04000AB7 RID: 2743
		private bool _isSelected;

		// Token: 0x04000AB8 RID: 2744
		private string _iconSprite;

		// Token: 0x04000AB9 RID: 2745
		private object _data;

		// Token: 0x04000ABA RID: 2746
		private readonly Action<SpecializationOptionVM> _onSelect;
	}
}
