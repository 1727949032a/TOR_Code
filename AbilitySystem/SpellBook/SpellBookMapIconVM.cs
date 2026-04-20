using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F0 RID: 752
	public class SpellBookMapIconVM : ViewModel
	{
		// Token: 0x06001976 RID: 6518 RVA: 0x000D641B File Offset: 0x000D461B
		public SpellBookMapIconVM()
		{
			this.IconHint = new BasicTooltipViewModel(() => "Open Spell Book");
			this.RefreshValues();
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x000D6458 File Offset: 0x000D4658
		public void ExecuteOpenSpellBook()
		{
			SpellBookState spellBookState = Game.Current.GameStateManager.CreateState<SpellBookState>();
			Game.Current.GameStateManager.PushState(spellBookState, 0);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x000D6488 File Offset: 0x000D4688
		public override void RefreshValues()
		{
			bool flag = MobileParty.MainParty.HasSpellCasterMember();
			if (flag)
			{
				this.IsVisible = true;
			}
			else
			{
				this.IsVisible = false;
			}
			base.RefreshValues();
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x000D64C0 File Offset: 0x000D46C0
		// (set) Token: 0x0600197A RID: 6522 RVA: 0x000D64D8 File Offset: 0x000D46D8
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

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x000D650C File Offset: 0x000D470C
		// (set) Token: 0x0600197C RID: 6524 RVA: 0x000D6524 File Offset: 0x000D4724
		[DataSourceProperty]
		public BasicTooltipViewModel IconHint
		{
			get
			{
				return this._hint;
			}
			set
			{
				bool flag = value != this._hint;
				if (flag)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "IconHint");
				}
			}
		}

		// Token: 0x04000DC3 RID: 3523
		private BasicTooltipViewModel _hint;

		// Token: 0x04000DC4 RID: 3524
		private bool _isVisible;
	}
}
