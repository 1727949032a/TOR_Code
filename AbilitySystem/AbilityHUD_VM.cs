using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D6 RID: 726
	public class AbilityHUD_VM : ViewModel
	{
		// Token: 0x06001812 RID: 6162 RVA: 0x000D10F8 File Offset: 0x000CF2F8
		public override void RefreshValues()
		{
			this._ability = Agent.Main.GetCurrentAbility();
			bool flag = this._abilityLogic == null;
			if (flag)
			{
				this._abilityLogic = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			}
			this.IsVisible = this._ability != null && this._abilityLogic != null && (Mission.Current.Mode == MissionMode.Battle || Mission.Current.Mode == MissionMode.Stealth);
			bool isVisible = this.IsVisible;
			if (isVisible)
			{
				this.AbilityType = "(" + this._ability.Template.AbilityType.ToString() + ")";
				this.IsSpell = this._ability is Spell;
				this.SpriteName = this._ability.Template.SpriteName;
				this.Name = new TextObject(this._ability.Template.Name, null).ToString();
				this.WindsCost = this._ability.Template.WindsOfMagicCost.ToString();
				this.CoolDownLeft = this._ability.GetCoolDownLeft().ToString();
				this.IsOnCoolDown = this._ability.IsOnCooldown();
				TextObject textObject;
				bool flag2 = this._ability.IsDisabled(Agent.Main, out textObject);
				if (flag2)
				{
					this.IsDisabled = true;
					this.DisabledText = textObject.ToString();
				}
				else
				{
					this.IsDisabled = false;
					this.DisabledText = string.Empty;
				}
				bool flag3 = Game.Current.GameType is Campaign;
				if (flag3)
				{
					bool flag4 = Agent.Main != null && Agent.Main.IsSpellCaster();
					if (flag4)
					{
						Agent main = Agent.Main;
						float? num;
						if (main == null)
						{
							num = null;
						}
						else
						{
							Hero hero = main.GetHero();
							num = ((hero != null) ? new float?(hero.GetCustomResourceValue("WindsOfMagic")) : null);
						}
						float? num2 = num;
						this.SetWindsOfMagicValue(num2.Value);
					}
					Agent main2 = Agent.Main;
					this.WindsCost = this.AddPerkEffectsToWindsCost((main2 != null) ? main2.GetHero() : null, this._ability.Template).ToString();
				}
			}
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x000D1344 File Offset: 0x000CF544
		private int AddPerkEffectsToWindsCost(Hero hero, AbilityTemplate template)
		{
			int num = template.WindsOfMagicCost;
			TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
			bool flag = abilityModel != null && hero != null;
			if (flag)
			{
				num = abilityModel.GetEffectiveWindsCost(hero.CharacterObject, template);
			}
			return num;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000D138C File Offset: 0x000CF58C
		private void SetWindsOfMagicValue(float value)
		{
			this._windsOfMagicValue = value;
			this._WindsOfMagicLeft = ((int)this._windsOfMagicValue).ToString();
			this.WindsOfMagicLeft = this._WindsOfMagicLeft;
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x000D13C4 File Offset: 0x000CF5C4
		// (set) Token: 0x06001816 RID: 6166 RVA: 0x000D13DC File Offset: 0x000CF5DC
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

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x000D1410 File Offset: 0x000CF610
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x000D1428 File Offset: 0x000CF628
		[DataSourceProperty]
		public string WindsOfMagicLeft
		{
			get
			{
				return this._WindsOfMagicLeft;
			}
			set
			{
				this._WindsOfMagicLeft = value;
				base.OnPropertyChangedWithValue<string>(value, "WindsOfMagicLeft");
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x000D1440 File Offset: 0x000CF640
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x000D1458 File Offset: 0x000CF658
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x000D148C File Offset: 0x000CF68C
		// (set) Token: 0x0600181C RID: 6172 RVA: 0x000D14A4 File Offset: 0x000CF6A4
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x000D14D8 File Offset: 0x000CF6D8
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x000D14F0 File Offset: 0x000CF6F0
		[DataSourceProperty]
		public string CoolDownLeft
		{
			get
			{
				return this._coolDownLeft;
			}
			set
			{
				bool flag = value != this._coolDownLeft;
				if (flag)
				{
					this._coolDownLeft = value;
					base.OnPropertyChangedWithValue<string>(value, "CoolDownLeft");
				}
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x000D1524 File Offset: 0x000CF724
		// (set) Token: 0x06001820 RID: 6176 RVA: 0x000D153C File Offset: 0x000CF73C
		[DataSourceProperty]
		public bool IsOnCoolDown
		{
			get
			{
				return this._onCoolDown;
			}
			set
			{
				bool flag = value != this._onCoolDown;
				if (flag)
				{
					this._onCoolDown = value;
					base.OnPropertyChangedWithValue(value, "IsOnCoolDown");
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x000D1570 File Offset: 0x000CF770
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x000D1588 File Offset: 0x000CF788
		[DataSourceProperty]
		public string WindsCost
		{
			get
			{
				return this._windsCost;
			}
			set
			{
				bool flag = value != this._windsCost;
				if (flag)
				{
					this._windsCost = value;
					base.OnPropertyChangedWithValue<string>(value, "WindsCost");
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x000D15BC File Offset: 0x000CF7BC
		// (set) Token: 0x06001824 RID: 6180 RVA: 0x000D15D4 File Offset: 0x000CF7D4
		[DataSourceProperty]
		public bool IsSpell
		{
			get
			{
				return this._isSpell;
			}
			set
			{
				bool flag = value != this._isSpell;
				if (flag)
				{
					this._isSpell = value;
					base.OnPropertyChangedWithValue(value, "IsSpell");
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x000D1608 File Offset: 0x000CF808
		// (set) Token: 0x06001826 RID: 6182 RVA: 0x000D1620 File Offset: 0x000CF820
		[DataSourceProperty]
		public string AbilityType
		{
			get
			{
				return this._abilityType;
			}
			set
			{
				bool flag = value != this._abilityType;
				if (flag)
				{
					this._abilityType = value;
					base.OnPropertyChangedWithValue<string>(value, "AbilityType");
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x000D1654 File Offset: 0x000CF854
		// (set) Token: 0x06001828 RID: 6184 RVA: 0x000D166C File Offset: 0x000CF86C
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				bool flag = value != this._isDisabled;
				if (flag)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x000D16A0 File Offset: 0x000CF8A0
		// (set) Token: 0x0600182A RID: 6186 RVA: 0x000D16B8 File Offset: 0x000CF8B8
		[DataSourceProperty]
		public string DisabledText
		{
			get
			{
				return this._disabledText;
			}
			set
			{
				bool flag = value != this._disabledText;
				if (flag)
				{
					this._disabledText = value;
					base.OnPropertyChangedWithValue<string>(value, "DisabledText");
				}
			}
		}

		// Token: 0x04000CDA RID: 3290
		private Ability _ability = null;

		// Token: 0x04000CDB RID: 3291
		private string _name = "";

		// Token: 0x04000CDC RID: 3292
		private string _spriteName = "";

		// Token: 0x04000CDD RID: 3293
		private string _coolDownLeft = "";

		// Token: 0x04000CDE RID: 3294
		private string _WindsOfMagicLeft = "-";

		// Token: 0x04000CDF RID: 3295
		private bool _isVisible;

		// Token: 0x04000CE0 RID: 3296
		private bool _onCoolDown;

		// Token: 0x04000CE1 RID: 3297
		private bool _isSpell;

		// Token: 0x04000CE2 RID: 3298
		private float _windsOfMagicValue;

		// Token: 0x04000CE3 RID: 3299
		private string _windsCost = "";

		// Token: 0x04000CE4 RID: 3300
		private AbilityManagerMissionLogic _abilityLogic;

		// Token: 0x04000CE5 RID: 3301
		private bool _isDisabled;

		// Token: 0x04000CE6 RID: 3302
		private string _disabledText;

		// Token: 0x04000CE7 RID: 3303
		private string _abilityType;
	}
}
