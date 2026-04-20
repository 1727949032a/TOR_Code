using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F3 RID: 755
	public class SpellBookVM : ViewModel
	{
		// Token: 0x0600198A RID: 6538 RVA: 0x000D679C File Offset: 0x000D499C
		public SpellBookVM(Action closeAction, List<Hero> heroes, bool isTrainerMode, string trainerCulture)
		{
			this._closeAction = closeAction;
			this._stats = new MBBindingList<StatItemVM>();
			this._lores = new MBBindingList<LoreObjectVM>();
			this._heroes = heroes;
			this._isTrainerMode = isTrainerMode;
			this._trainerCulture = trainerCulture;
			this.Initialize();
			this.RefreshValues();
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000D67FC File Offset: 0x000D49FC
		private void Initialize()
		{
			this._currentHero = this._heroes[this._currentHeroIndex];
			this.CurrentCharacter = new HeroViewModel(CharacterViewModel.StanceTypes.None);
			this.CurrentCharacter.FillFrom(this._currentHero, -1, false, false);
			this.CurrentCharacter.SetEquipment(EquipmentIndex.ArmorItemEndSlot, default(EquipmentElement));
			this.CurrentCharacter.SetEquipment(EquipmentIndex.HorseHarness, default(EquipmentElement));
			this.CurrentCharacter.SetEquipment(EquipmentIndex.NumAllWeaponSlots, default(EquipmentElement));
			HeroExtendedInfo extendedInfo = this._currentHero.GetExtendedInfo();
			this.StatItems.Clear();
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_hero_name", "Hero name: ", false), this._currentHero.Name.ToString()));
			TextObject textObject = GameTexts.FindText("tor_spellcasting_level", extendedInfo.SpellCastingLevel.ToString());
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_casting_level", "Spell casting level: ", false), textObject.ToString()));
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_max_wom", "Maximum Winds of Magic: ", false), ((int)extendedInfo.MaxWindsOfMagic).ToString() + CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false)));
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_current_wom", "Current Winds of Magic: ", false), ((int)extendedInfo.GetCustomResourceValue("WindsOfMagic")).ToString() + CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false)));
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_spellbook_recharge_rate", "{RATE}{ICON}/ hour", false);
			textObject2.SetTextVariable("RATE", extendedInfo.WindsOfMagicRechargeRate.ToString("0.00"));
			textObject2.SetTextVariable("ICON", CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false));
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_wom_recharge", "Winds of Magic recharge rate: ", false), textObject2.ToString()));
			string text = "";
			for (int i = 0; i < extendedInfo.KnownLores.Count; i++)
			{
				text += extendedInfo.KnownLores[i].Name;
				bool flag = i != extendedInfo.KnownLores.Count - 1;
				if (flag)
				{
					text += ", ";
				}
				bool flag2 = i > 0 && i % 2 == 1;
				if (flag2)
				{
					text += "\n";
				}
			}
			this.StatItems.Add(new StatItemVM(TORTextHelper.GetText("tor_spellbook_known_lores", "Known Magic Schools: ", false), text));
			this.LoreObjects.Clear();
			List<LoreObject> all = LoreObject.GetAll();
			foreach (LoreObject loreObject in all)
			{
				bool flag3 = !this._isTrainerMode;
				if (flag3)
				{
					bool flag4 = extendedInfo.KnownLores.Contains(loreObject);
					if (flag4)
					{
						this.LoreObjects.Add(new LoreObjectVM(this, loreObject, this._currentHero, false));
					}
				}
				else
				{
					bool flag5 = !loreObject.DisabledForCultures.Contains(this._trainerCulture);
					if (flag5)
					{
						this.LoreObjects.Add(new LoreObjectVM(this, loreObject, this._currentHero, this._isTrainerMode));
					}
					else
					{
						bool flag6 = this._isTrainerMode && Hero.MainHero.HasCareer(TORCareers.GrailDamsel) && Hero.MainHero.HasKnownLore(loreObject.ID) && CharacterObject.OneToOneConversationCharacter != null && this._trainerCulture == "vlandia";
						if (flag6)
						{
							this.LoreObjects.Add(new LoreObjectVM(this, loreObject, this._currentHero, this._isTrainerMode));
						}
						else
						{
							bool flag7 = this._isTrainerMode && Hero.MainHero.HasCareer(TORCareers.Necrarch) && Hero.MainHero.HasKnownLore(loreObject.ID) && CharacterObject.OneToOneConversationCharacter != null;
							if (flag7)
							{
								this.LoreObjects.Add(new LoreObjectVM(this, loreObject, this._currentHero, this._isTrainerMode));
							}
							else
							{
								bool flag8 = this._isTrainerMode && Hero.MainHero.HasCareer(TORCareers.Spellsinger) && Hero.MainHero.HasKnownLore(loreObject.ID) && CharacterObject.OneToOneConversationCharacter != null;
								if (flag8)
								{
									this.LoreObjects.Add(new LoreObjectVM(this, loreObject, this._currentHero, this._isTrainerMode));
								}
							}
						}
					}
				}
			}
			this.CurrentLore = this.LoreObjects[0];
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x000D6CFC File Offset: 0x000D4EFC
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x000D6D06 File Offset: 0x000D4F06
		private void ExecuteClose()
		{
			this._closeAction();
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x000D6D18 File Offset: 0x000D4F18
		private void ExecuteSelectPreviousHero()
		{
			bool flag = this._heroes.Count > 1;
			if (flag)
			{
				this._currentHeroIndex--;
				bool flag2 = this._currentHeroIndex < 0;
				if (flag2)
				{
					this._currentHeroIndex = this._heroes.Count - 1;
				}
				this.Initialize();
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x000D6D74 File Offset: 0x000D4F74
		private void ExecuteSelectNextHero()
		{
			bool flag = this._heroes.Count > 1;
			if (flag)
			{
				this._currentHeroIndex++;
				bool flag2 = this._currentHeroIndex > this._heroes.Count - 1;
				if (flag2)
				{
					this._currentHeroIndex = 0;
				}
				this.Initialize();
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000D6DCD File Offset: 0x000D4FCD
		internal void OnLoreObjectSelected(LoreObjectVM loreObjectVM)
		{
			this.CurrentLore.IsSelected = false;
			this.CurrentLore = loreObjectVM;
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x000D6DE8 File Offset: 0x000D4FE8
		// (set) Token: 0x06001992 RID: 6546 RVA: 0x000D6E00 File Offset: 0x000D5000
		[DataSourceProperty]
		public HeroViewModel CurrentCharacter
		{
			get
			{
				return this._currentCharacter;
			}
			set
			{
				bool flag = value != this._currentCharacter;
				if (flag)
				{
					this._currentCharacter = value;
					base.OnPropertyChangedWithValue<HeroViewModel>(value, "CurrentCharacter");
				}
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x000D6E34 File Offset: 0x000D5034
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x000D6E4C File Offset: 0x000D504C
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

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x000D6E80 File Offset: 0x000D5080
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x000D6E98 File Offset: 0x000D5098
		[DataSourceProperty]
		public MBBindingList<LoreObjectVM> LoreObjects
		{
			get
			{
				return this._lores;
			}
			set
			{
				bool flag = value != this._lores;
				if (flag)
				{
					this._lores = value;
					base.OnPropertyChangedWithValue<MBBindingList<LoreObjectVM>>(value, "LoreObjects");
				}
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x000D6ECC File Offset: 0x000D50CC
		// (set) Token: 0x06001998 RID: 6552 RVA: 0x000D6EE4 File Offset: 0x000D50E4
		[DataSourceProperty]
		public LoreObjectVM CurrentLore
		{
			get
			{
				return this._currentLore;
			}
			set
			{
				bool flag = value != this._currentLore;
				if (flag)
				{
					this._currentLore = value;
					base.OnPropertyChangedWithValue<LoreObjectVM>(value, "CurrentLore");
					this.CurrentLore.IsSelected = true;
				}
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x000D6F28 File Offset: 0x000D5128
		// (set) Token: 0x0600199A RID: 6554 RVA: 0x000D6F40 File Offset: 0x000D5140
		[DataSourceProperty]
		public bool IsTrainerMode
		{
			get
			{
				return this._isTrainerMode;
			}
			set
			{
				bool flag = value != this._isTrainerMode;
				if (flag)
				{
					this._isTrainerMode = value;
					base.OnPropertyChangedWithValue(value, "IsTrainerMode");
				}
			}
		}

		// Token: 0x04000DCA RID: 3530
		private Action _closeAction;

		// Token: 0x04000DCB RID: 3531
		private HeroViewModel _currentCharacter;

		// Token: 0x04000DCC RID: 3532
		private List<Hero> _heroes;

		// Token: 0x04000DCD RID: 3533
		private Hero _currentHero;

		// Token: 0x04000DCE RID: 3534
		private MBBindingList<StatItemVM> _stats;

		// Token: 0x04000DCF RID: 3535
		private MBBindingList<LoreObjectVM> _lores;

		// Token: 0x04000DD0 RID: 3536
		private LoreObjectVM _currentLore;

		// Token: 0x04000DD1 RID: 3537
		private int _currentHeroIndex = 0;

		// Token: 0x04000DD2 RID: 3538
		private bool _isTrainerMode;

		// Token: 0x04000DD3 RID: 3539
		private string _trainerCulture;
	}
}
