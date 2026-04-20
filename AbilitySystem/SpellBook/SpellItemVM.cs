using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F4 RID: 756
	public class SpellItemVM : AbilityItemVM
	{
		// Token: 0x0600199B RID: 6555 RVA: 0x000D6F74 File Offset: 0x000D5174
		public SpellItemVM(AbilityTemplate template, Hero currentHero, bool isTrainerMode = false)
			: base(template, currentHero)
		{
			this._isTrainerMode = isTrainerMode;
			this.RefreshValues();
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x000D6F98 File Offset: 0x000D5198
		private void ExecuteLearnSpell()
		{
			Hero hero = (base.Hero.IsPartyLeader ? base.Hero : ((base.Hero.PartyBelongedTo != null) ? base.Hero.PartyBelongedTo.Owner : base.Hero));
			bool flag = hero.Gold >= this._goldCost;
			if (flag)
			{
				hero.ChangeHeroGold(-this._goldCost);
				base.Hero.AddAbility(base.Template.StringID);
				TextObject textObject = TORTextHelper.GetTextObject("tor_learned_spell_text", "Successfully learned spell: {SPELL_NAME}", false);
				textObject.SetTextVariable("SPELL_NAME", base.Template.Name);
				MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
			}
			else
			{
				MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_not_enough_gold_text", "Not enough gold", false), 0, null, null, "");
			}
			this.RefreshValues();
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x000D7080 File Offset: 0x000D5280
		protected override void ExecuteSelectAbility()
		{
			bool flag = !this._isTrainerMode;
			if (flag)
			{
				base.ExecuteSelectAbility();
			}
			this.RefreshValues();
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x000D70AC File Offset: 0x000D52AC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._goldCost = base.Template.GoldCost;
			TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
			HeroExtendedInfo extendedInfo = base.Hero.GetExtendedInfo();
			bool flag = abilityModel != null;
			if (flag)
			{
				this._goldCost = abilityModel.GetSpellGoldCostForHero(base.Hero, base.Template);
			}
			TextObject textObject = TORTextHelper.GetTextObject("tor_learnSpell", "Learn {GOLDCOST} {COINIMAGE}", false);
			MBTextManager.SetTextVariable("COINIMAGE", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"4\">", false);
			textObject.SetTextVariable("GOLDCOST", this._goldCost);
			this.LearnText = textObject.ToString();
			base.IsSelected = !this._isTrainerMode && extendedInfo.IsAbilitySelected(base.Template.StringID);
			bool isDisabled = base.IsDisabled;
			if (isDisabled)
			{
				this.CanLearn = this._isTrainerMode && base.Template.SpellTier <= (int)extendedInfo.SpellCastingLevel && base.Hero.HasKnownLore(base.Template.BelongsToLoreID);
				bool flag2 = !extendedInfo.KnownLores.Any((LoreObject x) => x.ID == base.Template.BelongsToLoreID);
				if (flag2)
				{
					base.DisabledReason = TORTextHelper.GetText("tor_learnSpellDisabled_lore", "Unfamiliar lore", false);
				}
				else
				{
					bool flag3 = base.Template.SpellTier > (int)extendedInfo.SpellCastingLevel;
					if (flag3)
					{
						base.DisabledReason = TORTextHelper.GetText("tor_learnSpellDisabled_spellTier", "Insufficient caster level", false);
					}
					else
					{
						base.DisabledReason = TORTextHelper.GetText("tor_learnSpellDisabled_canLearn", "Can learn", false);
					}
				}
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x000D7248 File Offset: 0x000D5448
		// (set) Token: 0x060019A0 RID: 6560 RVA: 0x000D7260 File Offset: 0x000D5460
		[DataSourceProperty]
		public bool CanLearn
		{
			get
			{
				return this._canLearn;
			}
			set
			{
				bool flag = value != this._canLearn;
				if (flag)
				{
					this._canLearn = value;
					base.OnPropertyChangedWithValue(value, "CanLearn");
				}
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x000D7294 File Offset: 0x000D5494
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x000D72AC File Offset: 0x000D54AC
		[DataSourceProperty]
		public string LearnText
		{
			get
			{
				return this._learnText;
			}
			set
			{
				bool flag = value != this._learnText;
				if (flag)
				{
					this._learnText = value;
					base.OnPropertyChangedWithValue<string>(value, "LearnText");
				}
			}
		}

		// Token: 0x04000DD4 RID: 3540
		private bool _isTrainerMode;

		// Token: 0x04000DD5 RID: 3541
		private bool _canLearn = false;

		// Token: 0x04000DD6 RID: 3542
		private string _learnText;

		// Token: 0x04000DD7 RID: 3543
		private int _goldCost;
	}
}
