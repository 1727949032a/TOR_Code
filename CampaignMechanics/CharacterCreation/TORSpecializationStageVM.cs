using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000237 RID: 567
	public class TORSpecializationStageVM : ViewModel
	{
		// Token: 0x06001350 RID: 4944 RVA: 0x000B0848 File Offset: 0x000AEA48
		public TORSpecializationStageVM(CharacterCreationManager characterCreationManager, string title, string description, Action onNextStage, TextObject affirmativeText, Action onPreviousStage, TextObject negativeText, Action<SpecializationOptionVM> onOptionSelected = null)
		{
			this.TitleText = title;
			this.DescriptionText = description;
			this._onNextStage = onNextStage;
			this._onPreviousStage = onPreviousStage;
			this._onOptionSelected = onOptionSelected;
			this.AffirmativeText = ((affirmativeText != null) ? affirmativeText.ToString() : null) ?? "Continue";
			this._negativeText = ((negativeText != null) ? negativeText.ToString() : null) ?? "Back";
			this._canAdvance = false;
			this._options = new MBBindingList<SpecializationOptionVM>();
			this._currentCharacter = new CharacterViewModel();
			this._currentCharacter.FillFrom(CharacterObject.PlayerCharacter, -1, null);
			this._currentCharacter.OnPropertyChangedWithValue<string>("BodyProperties", CharacterObject.PlayerCharacter.GetBodyProperties(CharacterObject.PlayerCharacter.Equipment, -1).ToString());
			this._gainedPropertiesController = new TORSpecializationGainedPropertiesVM(characterCreationManager);
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x000B0930 File Offset: 0x000AEB30
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x000B0938 File Offset: 0x000AEB38
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				bool flag = this._titleText != value;
				if (flag)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x000B096C File Offset: 0x000AEB6C
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x000B0974 File Offset: 0x000AEB74
		[DataSourceProperty]
		public string DescriptionText
		{
			get
			{
				return this._descriptionText;
			}
			set
			{
				bool flag = this._descriptionText != value;
				if (flag)
				{
					this._descriptionText = value;
					base.OnPropertyChangedWithValue<string>(value, "DescriptionText");
				}
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x000B09A8 File Offset: 0x000AEBA8
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x000B09B0 File Offset: 0x000AEBB0
		[DataSourceProperty]
		public string AffirmativeText
		{
			get
			{
				return this._affirmativeText;
			}
			set
			{
				bool flag = this._affirmativeText != value;
				if (flag)
				{
					this._affirmativeText = value;
					base.OnPropertyChangedWithValue<string>(value, "AffirmativeText");
				}
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x000B09E4 File Offset: 0x000AEBE4
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x000B09EC File Offset: 0x000AEBEC
		[DataSourceProperty]
		public string NegativeText
		{
			get
			{
				return this._negativeText;
			}
			set
			{
				bool flag = this._negativeText != value;
				if (flag)
				{
					this._negativeText = value;
					base.OnPropertyChangedWithValue<string>(value, "NegativeText");
				}
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x000B0A20 File Offset: 0x000AEC20
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x000B0A28 File Offset: 0x000AEC28
		[DataSourceProperty]
		public bool CanAdvance
		{
			get
			{
				return this._canAdvance;
			}
			set
			{
				bool flag = this._canAdvance != value;
				if (flag)
				{
					this._canAdvance = value;
					base.OnPropertyChangedWithValue(value, "CanAdvance");
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x000B0A5C File Offset: 0x000AEC5C
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x000B0A64 File Offset: 0x000AEC64
		[DataSourceProperty]
		public MBBindingList<SpecializationOptionVM> Options
		{
			get
			{
				return this._options;
			}
			set
			{
				bool flag = this._options != value;
				if (flag)
				{
					this._options = value;
					base.OnPropertyChangedWithValue<MBBindingList<SpecializationOptionVM>>(value, "Options");
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x000B0A98 File Offset: 0x000AEC98
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x000B0AA0 File Offset: 0x000AECA0
		[DataSourceProperty]
		public CharacterViewModel CurrentCharacter
		{
			get
			{
				return this._currentCharacter;
			}
			set
			{
				bool flag = this._currentCharacter != value;
				if (flag)
				{
					this._currentCharacter = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "CurrentCharacter");
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x000B0AD4 File Offset: 0x000AECD4
		// (set) Token: 0x06001360 RID: 4960 RVA: 0x000B0ADC File Offset: 0x000AECDC
		[DataSourceProperty]
		public SpecializationOptionVM SelectedOption
		{
			get
			{
				return this._selectedOption;
			}
			set
			{
				bool flag = this._selectedOption != value;
				if (flag)
				{
					this._selectedOption = value;
					base.OnPropertyChangedWithValue<SpecializationOptionVM>(value, "SelectedOption");
					this.HasSelection = value != null;
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x000B0B1B File Offset: 0x000AED1B
		// (set) Token: 0x06001362 RID: 4962 RVA: 0x000B0B24 File Offset: 0x000AED24
		[DataSourceProperty]
		public bool HasSelection
		{
			get
			{
				return this._hasSelection;
			}
			set
			{
				bool flag = this._hasSelection != value;
				if (flag)
				{
					this._hasSelection = value;
					base.OnPropertyChangedWithValue(value, "HasSelection");
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x000B0B58 File Offset: 0x000AED58
		// (set) Token: 0x06001364 RID: 4964 RVA: 0x000B0B60 File Offset: 0x000AED60
		[DataSourceProperty]
		public string SelectedDescription
		{
			get
			{
				return this._selectedDescription;
			}
			set
			{
				bool flag = this._selectedDescription != value;
				if (flag)
				{
					this._selectedDescription = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectedDescription");
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x000B0B94 File Offset: 0x000AED94
		// (set) Token: 0x06001366 RID: 4966 RVA: 0x000B0B9C File Offset: 0x000AED9C
		[DataSourceProperty]
		public string SelectedPositiveEffect
		{
			get
			{
				return this._selectedPositiveEffect;
			}
			set
			{
				bool flag = this._selectedPositiveEffect != value;
				if (flag)
				{
					this._selectedPositiveEffect = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectedPositiveEffect");
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x000B0BD0 File Offset: 0x000AEDD0
		// (set) Token: 0x06001368 RID: 4968 RVA: 0x000B0BD8 File Offset: 0x000AEDD8
		[DataSourceProperty]
		public string SelectedNegativeEffect
		{
			get
			{
				return this._selectedNegativeEffect;
			}
			set
			{
				bool flag = this._selectedNegativeEffect != value;
				if (flag)
				{
					this._selectedNegativeEffect = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectedNegativeEffect");
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001369 RID: 4969 RVA: 0x000B0C0C File Offset: 0x000AEE0C
		// (set) Token: 0x0600136A RID: 4970 RVA: 0x000B0C14 File Offset: 0x000AEE14
		[DataSourceProperty]
		public bool HasPositiveEffect
		{
			get
			{
				return this._hasPositiveEffect;
			}
			set
			{
				bool flag = this._hasPositiveEffect != value;
				if (flag)
				{
					this._hasPositiveEffect = value;
					base.OnPropertyChangedWithValue(value, "HasPositiveEffect");
				}
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x000B0C48 File Offset: 0x000AEE48
		// (set) Token: 0x0600136C RID: 4972 RVA: 0x000B0C50 File Offset: 0x000AEE50
		[DataSourceProperty]
		public bool HasNegativeEffect
		{
			get
			{
				return this._hasNegativeEffect;
			}
			set
			{
				bool flag = this._hasNegativeEffect != value;
				if (flag)
				{
					this._hasNegativeEffect = value;
					base.OnPropertyChangedWithValue(value, "HasNegativeEffect");
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x000B0C84 File Offset: 0x000AEE84
		// (set) Token: 0x0600136E RID: 4974 RVA: 0x000B0C8C File Offset: 0x000AEE8C
		[DataSourceProperty]
		public TORSpecializationGainedPropertiesVM GainedPropertiesController
		{
			get
			{
				return this._gainedPropertiesController;
			}
			set
			{
				bool flag = this._gainedPropertiesController != value;
				if (flag)
				{
					this._gainedPropertiesController = value;
					base.OnPropertyChangedWithValue<TORSpecializationGainedPropertiesVM>(value, "GainedPropertiesController");
				}
			}
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x000B0CC0 File Offset: 0x000AEEC0
		public void AddOption(string name, string description, object data, string iconSprite = "", string positiveEffect = "", string negativeEffect = "")
		{
			SpecializationOptionVM specializationOptionVM = new SpecializationOptionVM(name, description, data, new Action<SpecializationOptionVM>(this.OnOptionSelected), iconSprite, positiveEffect, negativeEffect);
			this._options.Add(specializationOptionVM);
			bool flag = this._options.Count == 1;
			if (flag)
			{
				this.OnOptionSelected(specializationOptionVM);
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x000B0D14 File Offset: 0x000AEF14
		public void UpdateCharacterEquipment(Equipment equipment)
		{
			bool flag = this._currentCharacter != null && equipment != null;
			if (flag)
			{
				this._currentCharacter.SetEquipment(equipment);
			}
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x000B0D44 File Offset: 0x000AEF44
		private void OnOptionSelected(SpecializationOptionVM selectedOption)
		{
			foreach (SpecializationOptionVM specializationOptionVM in this._options)
			{
				specializationOptionVM.IsSelected = specializationOptionVM == selectedOption;
			}
			this.SelectedOption = selectedOption;
			this.CanAdvance = true;
			this.SelectedDescription = selectedOption.Description;
			this.SelectedPositiveEffect = selectedOption.PositiveEffect;
			this.SelectedNegativeEffect = selectedOption.NegativeEffect;
			this.HasPositiveEffect = selectedOption.HasPositiveEffect;
			this.HasNegativeEffect = selectedOption.HasNegativeEffect;
			Action<SpecializationOptionVM> onOptionSelected = this._onOptionSelected;
			if (onOptionSelected != null)
			{
				onOptionSelected(selectedOption);
			}
			TORSpecializationGainedPropertiesVM gainedPropertiesController = this._gainedPropertiesController;
			if (gainedPropertiesController != null)
			{
				gainedPropertiesController.UpdateFromOption(selectedOption.Data as SpecializationOption);
			}
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000B0E1C File Offset: 0x000AF01C
		public object GetSelectedData()
		{
			SpecializationOptionVM selectedOption = this._selectedOption;
			return (selectedOption != null) ? selectedOption.Data : null;
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000B0E40 File Offset: 0x000AF040
		public void OnNextStage()
		{
			Action onNextStage = this._onNextStage;
			if (onNextStage != null)
			{
				onNextStage();
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000B0E55 File Offset: 0x000AF055
		public void OnPreviousStage()
		{
			Action onPreviousStage = this._onPreviousStage;
			if (onPreviousStage != null)
			{
				onPreviousStage();
			}
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x000B0E6A File Offset: 0x000AF06A
		public override void OnFinalize()
		{
			base.OnFinalize();
			CharacterViewModel currentCharacter = this._currentCharacter;
			if (currentCharacter != null)
			{
				currentCharacter.OnFinalize();
			}
			TORSpecializationGainedPropertiesVM gainedPropertiesController = this._gainedPropertiesController;
			if (gainedPropertiesController != null)
			{
				gainedPropertiesController.OnFinalize();
			}
		}

		// Token: 0x04000ABB RID: 2747
		private string _titleText;

		// Token: 0x04000ABC RID: 2748
		private string _descriptionText;

		// Token: 0x04000ABD RID: 2749
		private string _affirmativeText;

		// Token: 0x04000ABE RID: 2750
		private string _negativeText;

		// Token: 0x04000ABF RID: 2751
		private bool _canAdvance;

		// Token: 0x04000AC0 RID: 2752
		private bool _hasSelection;

		// Token: 0x04000AC1 RID: 2753
		private string _selectedDescription;

		// Token: 0x04000AC2 RID: 2754
		private string _selectedPositiveEffect;

		// Token: 0x04000AC3 RID: 2755
		private string _selectedNegativeEffect;

		// Token: 0x04000AC4 RID: 2756
		private bool _hasPositiveEffect;

		// Token: 0x04000AC5 RID: 2757
		private bool _hasNegativeEffect;

		// Token: 0x04000AC6 RID: 2758
		private MBBindingList<SpecializationOptionVM> _options;

		// Token: 0x04000AC7 RID: 2759
		private SpecializationOptionVM _selectedOption;

		// Token: 0x04000AC8 RID: 2760
		private CharacterViewModel _currentCharacter;

		// Token: 0x04000AC9 RID: 2761
		private TORSpecializationGainedPropertiesVM _gainedPropertiesController;

		// Token: 0x04000ACA RID: 2762
		private readonly Action _onNextStage;

		// Token: 0x04000ACB RID: 2763
		private readonly Action _onPreviousStage;

		// Token: 0x04000ACC RID: 2764
		private readonly Action<SpecializationOptionVM> _onOptionSelected;
	}
}
