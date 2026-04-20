using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.TwoDimension;
using TOR_Core.CampaignMechanics.CustomResources;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200018F RID: 399
	[ViewModelExtension(typeof(PartyVM), "RefreshCurrentCharacterInformation")]
	public class PartyVMExtension : BaseViewModelExtension
	{
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0006E8AB File Offset: 0x0006CAAB
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0006E8B2 File Offset: 0x0006CAB2
		public static PartyVM ViewModelInstance { get; private set; }

		// Token: 0x06000B90 RID: 2960 RVA: 0x0006E8BC File Offset: 0x0006CABC
		public PartyVMExtension(ViewModel vm)
			: base(vm)
		{
			PartyVM partyVM = vm as PartyVM;
			PartyVMExtension.ViewModelInstance = partyVM;
			this._hintViewModel = new HintViewModel(TORTextHelper.GetTextObject("tor_upkeep", "Upkeep", false), null);
			this._pendingResourceCosts = new MBBindingList<PendingResourceCostVM>();
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0006E914 File Offset: 0x0006CB14
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.PendingResourceCosts.Clear();
			Dictionary<CustomResource, int> pendingResources = CustomResourceManager.GetPendingResources();
			((PartyVM)this._vm).CurrentCharacter.InitializeUpgrades();
			foreach (KeyValuePair<CustomResource, int> keyValuePair in pendingResources)
			{
				MBTextManager.SetTextVariable("PAY_OR_GET", (keyValuePair.Value > 0) ? 0 : 1);
				MBTextManager.SetTextVariable("TRADE_AMOUNT", MathF.Abs(keyValuePair.Value));
				string text = ((keyValuePair.Value == 0) ? "" : (GameTexts.FindText("str_customresource_trade_label", null).ToString() + keyValuePair.Key.GetCustomResourceIconAsText(false)));
				this.PendingResourceCosts.Add(new PendingResourceCostVM(text));
			}
			CharacterObject character = ((PartyVM)this._vm).CurrentCharacter.Character;
			bool flag = character.HasCustomResourceUpkeepRequirement();
			if (flag)
			{
				this.CustomResourceUpkeepVisible = true;
				Tuple<CustomResource, int> customResourceRequiredForUpkeep = character.GetCustomResourceRequiredForUpkeep();
				this.CustomResourceUpkeepText = customResourceRequiredForUpkeep.Item2.ToString();
				this.CustomResourceUpkeepSprite = UIResourceManager.SpriteData.GetSprite(customResourceRequiredForUpkeep.Item1.LargeIconName);
			}
			else
			{
				this.CustomResourceUpkeepVisible = false;
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0006EA80 File Offset: 0x0006CC80
		public override void OnFinalize()
		{
			base.OnFinalize();
			PartyVMExtension.ViewModelInstance = null;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0006EA94 File Offset: 0x0006CC94
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x0006EAAC File Offset: 0x0006CCAC
		[DataSourceProperty]
		public bool CustomResourceUpkeepVisible
		{
			get
			{
				return this._customResourceUpkeepVisible;
			}
			set
			{
				bool flag = value != this._customResourceUpkeepVisible;
				if (flag)
				{
					this._customResourceUpkeepVisible = value;
					this._vm.OnPropertyChangedWithValue(value, "CustomResourceUpkeepVisible");
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x0006EB00 File Offset: 0x0006CD00
		[DataSourceProperty]
		public string CustomResourceUpkeepText
		{
			get
			{
				return this._customResourceUpkeepText;
			}
			set
			{
				bool flag = value != this._customResourceUpkeepText;
				if (flag)
				{
					this._customResourceUpkeepText = value;
					this._vm.OnPropertyChangedWithValue<string>(value, "CustomResourceUpkeepText");
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0006EB3C File Offset: 0x0006CD3C
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x0006EB54 File Offset: 0x0006CD54
		[DataSourceProperty]
		public HintViewModel CustomResourceUpkeepHint
		{
			get
			{
				return this._hintViewModel;
			}
			set
			{
				bool flag = value != this._hintViewModel;
				if (flag)
				{
					this._hintViewModel = value;
					this._vm.OnPropertyChangedWithValue<HintViewModel>(value, "CustomResourceUpkeepHint");
				}
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0006EB90 File Offset: 0x0006CD90
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x0006EBA8 File Offset: 0x0006CDA8
		[DataSourceProperty]
		public Sprite CustomResourceUpkeepSprite
		{
			get
			{
				return this._customResourceUpkeepSprite;
			}
			set
			{
				bool flag = value != this._customResourceUpkeepSprite;
				if (flag)
				{
					this._customResourceUpkeepSprite = value;
					this._vm.OnPropertyChangedWithValue<Sprite>(value, "CustomResourceUpkeepSprite");
				}
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0006EBE4 File Offset: 0x0006CDE4
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x0006EBFC File Offset: 0x0006CDFC
		[DataSourceProperty]
		public MBBindingList<PendingResourceCostVM> PendingResourceCosts
		{
			get
			{
				return this._pendingResourceCosts;
			}
			set
			{
				bool flag = value != this._pendingResourceCosts;
				if (flag)
				{
					this._pendingResourceCosts = value;
					this._vm.OnPropertyChangedWithValue<MBBindingList<PendingResourceCostVM>>(value, "PendingResourceCosts");
				}
			}
		}

		// Token: 0x0400082C RID: 2092
		private bool _customResourceUpkeepVisible;

		// Token: 0x0400082D RID: 2093
		private string _customResourceUpkeepText = string.Empty;

		// Token: 0x0400082E RID: 2094
		private HintViewModel _hintViewModel;

		// Token: 0x0400082F RID: 2095
		private Sprite _customResourceUpkeepSprite;

		// Token: 0x04000830 RID: 2096
		private MBBindingList<PendingResourceCostVM> _pendingResourceCosts;
	}
}
