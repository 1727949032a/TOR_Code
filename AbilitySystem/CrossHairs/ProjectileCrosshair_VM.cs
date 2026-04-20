using System;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x0200032A RID: 810
	public class ProjectileCrosshair_VM : ViewModel
	{
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000DDB00 File Offset: 0x000DBD00
		// (set) Token: 0x06001A9F RID: 6815 RVA: 0x000DDB18 File Offset: 0x000DBD18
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x000DDB4C File Offset: 0x000DBD4C
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x000DDB64 File Offset: 0x000DBD64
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x000DDB98 File Offset: 0x000DBD98
		// (set) Token: 0x06001AA3 RID: 6819 RVA: 0x000DDBA0 File Offset: 0x000DBDA0
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				this._isVisible = value;
				base.OnPropertyChangedWithValue(value, "IsVisible");
			}
		}

		// Token: 0x04000E60 RID: 3680
		private string _name = "Projectile Crosshair";

		// Token: 0x04000E61 RID: 3681
		private string _spriteName = "test_spell_crosshair";

		// Token: 0x04000E62 RID: 3682
		private bool _isVisible;
	}
}
