using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterDeveloper;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.CharacterDevelopment.CareerSystem;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000194 RID: 404
	[ViewModelExtension(typeof(CharacterDeveloperVM), "RefreshValues")]
	public class CharacterDeveloperVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00070520 File Offset: 0x0006E720
		public CharacterDeveloperVMExtension(ViewModel vm)
			: base(vm)
		{
			this.HasCareer = Hero.MainHero.HasAnyCareer();
			bool flag;
			if (!Hero.MainHero.IsSpellCaster())
			{
				if (Hero.MainHero.PartyBelongedTo != null)
				{
					flag = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsSpellCaster());
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			this.IsSpellCaster = flag;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000705B0 File Offset: 0x0006E7B0
		private void ExecuteNavigateToCareers()
		{
			CharacterDeveloperVM characterDeveloperVM = (CharacterDeveloperVM)this._vm;
			bool flag = characterDeveloperVM != null;
			if (flag)
			{
				characterDeveloperVM.ExecuteDone();
			}
			CareerScreenGameState careerScreenGameState = Game.Current.GameStateManager.CreateState<CareerScreenGameState>();
			Game.Current.GameStateManager.PushState(careerScreenGameState, 0);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00070600 File Offset: 0x0006E800
		private void ExecuteOpenSpells()
		{
			SpellBookState spellBookState = Game.Current.GameStateManager.CreateState<SpellBookState>();
			Game.Current.GameStateManager.PushState(spellBookState, 0);
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00070630 File Offset: 0x0006E830
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00070648 File Offset: 0x0006E848
		[DataSourceProperty]
		public bool IsSpellCaster
		{
			get
			{
				return this._isSpellCaster;
			}
			set
			{
				bool flag = value != this._isSpellCaster;
				if (flag)
				{
					this._isSpellCaster = value;
					this._vm.OnPropertyChangedWithValue(value, "IsSpellcaster");
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00070684 File Offset: 0x0006E884
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x0007069C File Offset: 0x0006E89C
		[DataSourceProperty]
		public bool HasCareer
		{
			get
			{
				return this._hasCareer;
			}
			set
			{
				bool flag = value != this._hasCareer;
				if (flag)
				{
					this._hasCareer = value;
					this._vm.OnPropertyChangedWithValue(value, "HasCareer");
				}
			}
		}

		// Token: 0x04000853 RID: 2131
		private bool _hasCareer = false;

		// Token: 0x04000854 RID: 2132
		private bool _isSpellCaster = false;
	}
}
