using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200019A RID: 410
	[ViewModelExtension(typeof(PartyCharacterVM), "RefreshValues")]
	public class PartyCharacterVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BF5 RID: 3061 RVA: 0x00071098 File Offset: 0x0006F298
		public PartyCharacterVMExtension(ViewModel vm)
			: base(vm)
		{
			this._buttonHint = new BasicTooltipViewModel(new Func<string>(this.GetButtonHintText));
			bool flag = Hero.MainHero.HasAnyCareer();
			if (flag)
			{
				bool flag2 = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
				if (flag2)
				{
					SpecialbuttonEventManagerHandler.Instance.Disable();
				}
				else
				{
					CareerButtonBehaviorBase careerButton = CareerHelper.GetCareerButton();
					bool flag3 = careerButton != null;
					if (flag3)
					{
						careerButton.Register();
					}
					else
					{
						SpecialbuttonEventManagerHandler.Instance.Disable();
					}
				}
			}
			this.RefreshValues();
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00071124 File Offset: 0x0006F324
		public override void RefreshValues()
		{
			CharacterObject character = ((PartyCharacterVM)this._vm).Troop.Character;
			bool isPrisonerOfPlayer = ((PartyCharacterVM)this._vm).IsPrisonerOfPlayer;
			bool flag = character == null;
			if (!flag)
			{
				this.IsTroop = !character.IsHero;
				bool isTroop = this.IsTroop;
				if (isTroop)
				{
					List<TooltipProperty> extendedInfoList = TORExtendedInfoHelper.GenererateExtendedTroopInfoToolTip(character);
					bool flag2 = !extendedInfoList.IsEmpty<TooltipProperty>();
					if (flag2)
					{
						this.ExtendedInfoHint = new BasicTooltipViewModel(() => extendedInfoList);
					}
				}
				this.ShouldButtonBeVisible = SpecialbuttonEventManagerHandler.Instance.ShouldButtonBeVisible(character, isPrisonerOfPlayer);
				TextObject textObject;
				this.IsButtonEnabled = SpecialbuttonEventManagerHandler.Instance.ShouldButtonBeActive(character, out textObject, isPrisonerOfPlayer);
				this.disableReason = textObject;
				this.SpriteTORButton = CareerHelper.GetButtonSprite();
			}
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00071204 File Offset: 0x0006F404
		private string GetButtonHintText()
		{
			return this.disableReason.ToString();
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00071224 File Offset: 0x0006F424
		public void ExecuteButtonClick()
		{
			CharacterObject character = ((PartyCharacterVM)this._vm).Troop.Character;
			bool isPrisonerOfPlayer = ((PartyCharacterVM)this._vm).IsPrisonerOfPlayer;
			bool flag = false;
			bool flag2 = Input.IsKeyDown(InputKey.LeftShift);
			if (flag2)
			{
				flag = true;
			}
			SpecialbuttonEventManagerHandler.Instance.OnButtonClicked(character, isPrisonerOfPlayer, flag);
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00071278 File Offset: 0x0006F478
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00071290 File Offset: 0x0006F490
		[DataSourceProperty]
		public string SpriteTORButton
		{
			get
			{
				return this._spriteTORButton;
			}
			set
			{
				this._spriteTORButton = value;
				this._vm.OnPropertyChangedWithValue<string>(value, "SpriteTORButton");
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x000712AC File Offset: 0x0006F4AC
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x000712C4 File Offset: 0x0006F4C4
		[DataSourceProperty]
		public bool ShouldButtonBeVisible
		{
			get
			{
				return this._shouldButtonBeVisible;
			}
			set
			{
				bool flag = value != this._shouldButtonBeVisible;
				if (flag)
				{
					this._shouldButtonBeVisible = value;
					this._vm.OnPropertyChangedWithValue(value, "ShouldButtonBeVisible");
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x000712FD File Offset: 0x0006F4FD
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x00071308 File Offset: 0x0006F508
		[DataSourceProperty]
		public BasicTooltipViewModel ExtendedInfoHint
		{
			get
			{
				return this._extendedInfoHint;
			}
			set
			{
				bool flag = value == this._extendedInfoHint;
				if (!flag)
				{
					this._extendedInfoHint = value;
					this._vm.OnPropertyChangedWithValue<string>("ExtendedInfoHint", "ExtendedInfoHint");
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00071344 File Offset: 0x0006F544
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x0007135C File Offset: 0x0006F55C
		[DataSourceProperty]
		public bool IsTroop
		{
			get
			{
				return this._isTroop;
			}
			set
			{
				bool flag = value != this._isTroop;
				if (flag)
				{
					this._isTroop = value;
					this._vm.OnPropertyChangedWithValue(value, "IsTroop");
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00071398 File Offset: 0x0006F598
		// (set) Token: 0x06000C02 RID: 3074 RVA: 0x000713B0 File Offset: 0x0006F5B0
		[DataSourceProperty]
		public bool IsButtonEnabled
		{
			get
			{
				return this._isButtonEnabled;
			}
			set
			{
				bool flag = value != this._isButtonEnabled;
				if (flag)
				{
					this._isButtonEnabled = value;
					this._vm.OnPropertyChangedWithValue(value, "IsButtonEnabled");
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x000713EC File Offset: 0x0006F5EC
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00071404 File Offset: 0x0006F604
		[DataSourceProperty]
		public BasicTooltipViewModel ButtonHint
		{
			get
			{
				return this._buttonHint;
			}
			set
			{
				bool flag = value != this._buttonHint;
				if (flag)
				{
					this._buttonHint = value;
					this._vm.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "ButtonHint");
				}
			}
		}

		// Token: 0x0400085C RID: 2140
		private bool _shouldButtonBeVisible;

		// Token: 0x0400085D RID: 2141
		private bool _isButtonEnabled;

		// Token: 0x0400085E RID: 2142
		private bool _isTroop;

		// Token: 0x0400085F RID: 2143
		private BasicTooltipViewModel _buttonHint;

		// Token: 0x04000860 RID: 2144
		private BasicTooltipViewModel _extendedInfoHint;

		// Token: 0x04000861 RID: 2145
		private string _spriteTORButton;

		// Token: 0x04000862 RID: 2146
		private TextObject disableReason;
	}
}
