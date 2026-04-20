using System;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.Refinement;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200019B RID: 411
	[ViewModelExtension(typeof(RefinementVM), "RefreshValues")]
	public class RefinementVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000C05 RID: 3077 RVA: 0x0007143D File Offset: 0x0006F63D
		public RefinementVMExtension(ViewModel vm)
			: base(vm)
		{
			this._craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
			this.RefreshValues();
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00071460 File Offset: 0x0006F660
		private void EnsureLazyFieldsInitialized()
		{
			bool flag = this._getCurrentCraftingHeroVM != null;
			if (!flag)
			{
				RefinementVM refinementVM = (RefinementVM)this._vm;
				FieldInfo field = typeof(RefinementVM).GetField("_getCurrentHero", BindingFlags.Instance | BindingFlags.NonPublic);
				bool flag2 = field != null;
				if (flag2)
				{
					this._getCurrentCraftingHeroVM = field.GetValue(refinementVM) as Func<CraftingAvailableHeroItemVM>;
				}
				FieldInfo field2 = typeof(RefinementVM).GetField("_onRefinementSelectionChange", BindingFlags.Instance | BindingFlags.NonPublic);
				bool flag3 = field2 != null;
				if (flag3)
				{
					this._onRefinementSelectionChange = field2.GetValue(refinementVM) as Action;
				}
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000714FC File Offset: 0x0006F6FC
		private Hero GetCurrentHero()
		{
			this.EnsureLazyFieldsInitialized();
			Func<CraftingAvailableHeroItemVM> getCurrentCraftingHeroVM = this._getCurrentCraftingHeroVM;
			Hero hero;
			if (getCurrentCraftingHeroVM == null)
			{
				hero = null;
			}
			else
			{
				CraftingAvailableHeroItemVM craftingAvailableHeroItemVM = getCurrentCraftingHeroVM();
				hero = ((craftingAvailableHeroItemVM != null) ? craftingAvailableHeroItemVM.Hero : null);
			}
			return hero ?? Hero.MainHero;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0007153C File Offset: 0x0006F73C
		public override void RefreshValues()
		{
			this.UpdateRefineAllState();
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00071548 File Offset: 0x0006F748
		private void UpdateRefineAllState()
		{
			RefinementVM refinementVM = (RefinementVM)this._vm;
			RefinementActionItemVM currentSelectedAction = refinementVM.CurrentSelectedAction;
			Hero currentHero = this.GetCurrentHero();
			bool flag = currentSelectedAction == null || currentHero == null || !currentSelectedAction.IsEnabled;
			if (flag)
			{
				this.MaxRefinementCount = 0;
				this.CanRefineAll = false;
				this.RefineAllText = TORTextHelper.GetText("tor_refine_all_text", "Refine All", false);
				this.NotifyParentPropertiesChanged();
			}
			else
			{
				int num = this.CalculateMaxRefinements(currentSelectedAction, currentHero);
				this.MaxRefinementCount = num;
				this.CanRefineAll = num > 1;
				this.RefineAllText = ((num > 1) ? string.Format("{0} ({1})", TORTextHelper.GetText("tor_refine_all_text", "Refine All", false), num) : TORTextHelper.GetText("tor_refine_all_text", "Refine All", false));
				this.NotifyParentPropertiesChanged();
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00071619 File Offset: 0x0006F819
		private void NotifyParentPropertiesChanged()
		{
			CraftingVMExtension currentInstance = CraftingVMExtension.CurrentInstance;
			if (currentInstance != null)
			{
				currentInstance.NotifyRefineAllPropertiesChanged();
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00071630 File Offset: 0x0006F830
		private int CalculateMaxRefinements(RefinementActionItemVM action, Hero hero)
		{
			bool flag = action == null || hero == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				Crafting.RefiningFormula refineFormula = action.RefineFormula;
				ItemRoster itemRoster = MobileParty.MainParty.ItemRoster;
				SmithingModel smithingModel = Campaign.Current.Models.SmithingModel;
				int heroCraftingStamina = this._craftingBehavior.GetHeroCraftingStamina(hero);
				int energyCostForRefining = smithingModel.GetEnergyCostForRefining(ref refineFormula, hero);
				int num2 = ((energyCostForRefining > 0) ? (heroCraftingStamina / energyCostForRefining) : 0);
				int num3 = int.MaxValue;
				bool flag2 = refineFormula.Input1Count > 0;
				if (flag2)
				{
					ItemObject craftingMaterialItem = smithingModel.GetCraftingMaterialItem(refineFormula.Input1);
					int itemNumber = itemRoster.GetItemNumber(craftingMaterialItem);
					num3 = Math.Min(num3, itemNumber / refineFormula.Input1Count);
				}
				bool flag3 = refineFormula.Input2Count > 0;
				if (flag3)
				{
					ItemObject craftingMaterialItem2 = smithingModel.GetCraftingMaterialItem(refineFormula.Input2);
					int itemNumber2 = itemRoster.GetItemNumber(craftingMaterialItem2);
					num3 = Math.Min(num3, itemNumber2 / refineFormula.Input2Count);
				}
				num = Math.Min(num2, num3);
			}
			return num;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0007172A File Offset: 0x0006F92A
		public void ExecuteRefineAllFromParent()
		{
			this.ExecuteRefineAll();
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00071734 File Offset: 0x0006F934
		private void ExecuteRefineAll()
		{
			this.EnsureLazyFieldsInitialized();
			RefinementVM refinementVM = (RefinementVM)this._vm;
			RefinementActionItemVM currentSelectedAction = refinementVM.CurrentSelectedAction;
			Hero currentHero = this.GetCurrentHero();
			bool flag = currentSelectedAction == null || currentHero == null || !this.CanRefineAll;
			if (!flag)
			{
				int maxRefinementCount = this.MaxRefinementCount;
				for (int i = 0; i < maxRefinementCount; i++)
				{
					bool flag2 = refinementVM.CurrentSelectedAction == null || !refinementVM.CurrentSelectedAction.IsEnabled;
					if (flag2)
					{
						break;
					}
					int heroCraftingStamina = this._craftingBehavior.GetHeroCraftingStamina(currentHero);
					Crafting.RefiningFormula refineFormula = refinementVM.CurrentSelectedAction.RefineFormula;
					int energyCostForRefining = Campaign.Current.Models.SmithingModel.GetEnergyCostForRefining(ref refineFormula, currentHero);
					bool flag3 = heroCraftingStamina < energyCostForRefining;
					if (flag3)
					{
						break;
					}
					refinementVM.ExecuteSelectedRefinement(currentHero);
				}
				UISoundsHelper.PlayUISound("event:/ui/crafting/refine_success");
				Action onRefinementSelectionChange = this._onRefinementSelectionChange;
				if (onRefinementSelectionChange != null)
				{
					onRefinementSelectionChange();
				}
				Func<CraftingAvailableHeroItemVM> getCurrentCraftingHeroVM = this._getCurrentCraftingHeroVM;
				if (getCurrentCraftingHeroVM != null)
				{
					CraftingAvailableHeroItemVM craftingAvailableHeroItemVM = getCurrentCraftingHeroVM();
					if (craftingAvailableHeroItemVM != null)
					{
						craftingAvailableHeroItemVM.RefreshStamina();
					}
				}
				this.TriggerCraftingVMUpdate();
				this.UpdateRefineAllState();
			}
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00071852 File Offset: 0x0006FA52
		private void TriggerCraftingVMUpdate()
		{
			CraftingVMExtension currentInstance = CraftingVMExtension.CurrentInstance;
			if (currentInstance != null)
			{
				currentInstance.TriggerUpdateAll();
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00071866 File Offset: 0x0006FA66
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00071870 File Offset: 0x0006FA70
		[DataSourceProperty]
		public int MaxRefinementCount
		{
			get
			{
				return this._maxRefinementCount;
			}
			set
			{
				bool flag = this._maxRefinementCount != value;
				if (flag)
				{
					this._maxRefinementCount = value;
					this._vm.OnPropertyChanged("MaxRefinementCount");
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x000718A8 File Offset: 0x0006FAA8
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x000718B0 File Offset: 0x0006FAB0
		[DataSourceProperty]
		public bool CanRefineAll
		{
			get
			{
				return this._canRefineAll;
			}
			set
			{
				bool flag = this._canRefineAll != value;
				if (flag)
				{
					this._canRefineAll = value;
					this._vm.OnPropertyChanged("CanRefineAll");
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x000718E8 File Offset: 0x0006FAE8
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x000718F0 File Offset: 0x0006FAF0
		[DataSourceProperty]
		public string RefineAllText
		{
			get
			{
				return this._refineAllText;
			}
			set
			{
				bool flag = this._refineAllText != value;
				if (flag)
				{
					this._refineAllText = value;
					this._vm.OnPropertyChanged("RefineAllText");
				}
			}
		}

		// Token: 0x04000863 RID: 2147
		private readonly ICraftingCampaignBehavior _craftingBehavior;

		// Token: 0x04000864 RID: 2148
		private Func<CraftingAvailableHeroItemVM> _getCurrentCraftingHeroVM;

		// Token: 0x04000865 RID: 2149
		private Action _onRefinementSelectionChange;

		// Token: 0x04000866 RID: 2150
		private int _maxRefinementCount;

		// Token: 0x04000867 RID: 2151
		private bool _canRefineAll;

		// Token: 0x04000868 RID: 2152
		private string _refineAllText;
	}
}
