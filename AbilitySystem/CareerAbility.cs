using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.Scripts;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002E4 RID: 740
	public class CareerAbility : Ability
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000D4B45 File Offset: 0x000D2D45
		public bool RequiresDisabledCrosshairDuringAbility
		{
			get
			{
				return this._requiresDisabledCrosshair;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000D4B4D File Offset: 0x000D2D4D
		public ChargeType ChargeType { get; } = ChargeType.CooldownOnly;

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x000D4B55 File Offset: 0x000D2D55
		public float ChargeLevel
		{
			get
			{
				return this._currentCharge / (float)this._maxCharge;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x000D4B65 File Offset: 0x000D2D65
		public bool IsCharged
		{
			get
			{
				return this.ChargeType == ChargeType.CooldownOnly || this._currentCharge >= (float)this._maxCharge;
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000D4B84 File Offset: 0x000D2D84
		public CareerAbility(AbilityTemplate template, Agent agent)
			: base(template)
		{
			this.usageCounter = 0;
			this._ownerHero = agent.GetHero();
			bool flag = this._ownerHero != null;
			if (flag)
			{
				this._career = this._ownerHero.GetCareer();
				bool flag2 = this._career != null;
				if (flag2)
				{
					this.ChargeType = this._career.ChargeType;
					this._maxCharge = this._career.MaxCharge;
					CareerChoiceObject rootNode = this._career.RootNode;
					base.Template = (AbilityTemplate)template.Clone(template.StringID + "*cloned*" + this._ownerHero.StringId);
					this._career.MutateAbility(base.Template, agent);
					bool flag3 = base.Template.StringID.Contains("ShadowStep");
					if (flag3)
					{
						this._requiresDisabledCrosshair = true;
					}
				}
				bool flag4 = Hero.MainHero.HasCareer(TORCareers.WitchHunter) || Hero.MainHero.HasCareer(TORCareers.Runelord) || Hero.MainHero.HasCareerChoice("LegendsOfMalokKeystone") || Hero.MainHero.HasCareerChoice("CourtleyKeystone") || Hero.MainHero.HasCareerChoice("EnhancedHorseCombatKeystone") || Hero.MainHero.HasCareerChoice("SwampRiderKeystone") || Hero.MainHero.HasCareerChoice("LiberMortisKeystone") || Hero.MainHero.HasCareerChoice("WellspringOfDharKeystone") || Hero.MainHero.HasCareerChoice("ProtectorOfTheWoodsKeystone") || Hero.MainHero.HasCareerChoice("ArielsBlessingKeystone") || Hero.MainHero.HasCareerChoice("SecularOrdersKeystone") || Hero.MainHero.HasCareerChoice("TunnelWatchKeystone") || Hero.MainHero.HasCareerChoice("GiantSlayerKeystone") || Hero.MainHero.HasCareerChoice("WardenOfCythralKeystone") || Hero.MainHero.HasCareerChoice("BonesAnFirepitzKeystone");
				if (flag4)
				{
					this._currentCharge = (float)this._maxCharge;
				}
				else
				{
					base.SetCoolDown(base.Template.CoolDown);
				}
			}
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000D4DC8 File Offset: 0x000D2FC8
		protected override void AddExactBehaviour<TAbilityScript>(ref GameEntity parentEntity, Agent casterAgent)
		{
			bool flag = this._career.AbilityScriptType != null;
			if (flag)
			{
				parentEntity.CreateAndAddScriptComponent(this._career.AbilityScriptType.Name, false);
				base.AbilityScript = parentEntity.GetFirstScriptOfType<CareerAbilityScript>();
				GameEntity gameEntity = base.SpawnEntity();
				parentEntity.AddChild(gameEntity, false);
				AbilityScript abilityScript = base.AbilityScript;
				if (abilityScript != null)
				{
					abilityScript.Initialize(this, ref parentEntity);
				}
				AbilityScript abilityScript2 = base.AbilityScript;
				if (abilityScript2 != null)
				{
					abilityScript2.SetCasterAgent(casterAgent);
				}
				parentEntity.CallScriptCallbacks(true);
			}
			else
			{
				base.AddExactBehaviour<TAbilityScript>(ref parentEntity, casterAgent);
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x000D4E64 File Offset: 0x000D3064
		public override void ActivateAbility(Agent casterAgent)
		{
			base.ActivateAbility(casterAgent);
			bool flag = this.ChargeType > ChargeType.CooldownOnly;
			if (flag)
			{
				this._currentCharge = 0f;
			}
			List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
			bool flag2 = (allCareerChoices.Contains("SecretsOfTheGrailKeystone") || allCareerChoices.Contains("EverlingsSecretKeystone")) && !this._doubleUse;
			if (flag2)
			{
				this._currentCharge = (float)this._maxCharge;
				this._doubleUse = true;
			}
			this.usageCounter++;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000D4EEC File Offset: 0x000D30EC
		public override bool IsDisabled(Agent casterAgent, out TextObject disabledReason)
		{
			bool flag = !this.IsCharged;
			bool flag2;
			if (flag)
			{
				disabledReason = TORTextHelper.GetTextObject("tor_career_ability_not_charged", "Ability not charged", false);
				flag2 = true;
			}
			else
			{
				bool flag3 = casterAgent.HasMount && CareerAbility.IsNotUsableMounted(base.Template.StringID);
				if (flag3)
				{
					disabledReason = TORTextHelper.GetTextObject("tor_career_ability_not_usable_mounted", "Not usable mounted", false);
					flag2 = true;
				}
				else
				{
					bool flag4 = casterAgent.WieldedWeapon.IsEmpty && CareerAbility.IsNotUsableWithoutWeapon(base.Template.StringID);
					if (flag4)
					{
						disabledReason = TORTextHelper.GetTextObject("tor_career_ability_not_usable_without_weapon", "Not usable without weapon", false);
						flag2 = true;
					}
					else
					{
						bool flag5 = this.IsSummoningCareerAbility() && !TORSummonHelper.CanSummon();
						if (flag5)
						{
							disabledReason = TORTextHelper.GetTextObject("tor_ability_mission_agent_limit", "Too many agents on battlefield", false);
							flag2 = true;
						}
						else
						{
							flag2 = base.IsDisabled(casterAgent, out disabledReason);
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000D4FD4 File Offset: 0x000D31D4
		private bool IsSummoningCareerAbility()
		{
			return this._career == TORCareers.Necromancer || this._career == TORCareers.Spellsinger;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000D5004 File Offset: 0x000D3204
		private static bool IsNotUsableMounted(string templateID)
		{
			return templateID.Contains("ShadowStep") || templateID.Contains("AxeOfUlric") || templateID.Contains("ArmedToDaTeef");
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x000D5040 File Offset: 0x000D3240
		private static bool IsNotUsableWithoutWeapon(string templateID)
		{
			return templateID.Contains("AxeOfUlric") || templateID.Contains("ArmedToDaTeef") || templateID.Contains("Accusation") || templateID.Contains("KnightlyStrike") || templateID.Contains("KnightlyCharge") || templateID.Contains("ArrowOfKurnous");
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000D50A4 File Offset: 0x000D32A4
		public override bool CanCast(Agent casterAgent, out TextObject failureReason)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.ImperialMagister);
			if (flag)
			{
				bool flag2 = (float)this.usageCounter >= base.Template.ScaleVariable1;
				if (flag2)
				{
					failureReason = TORTextHelper.GetTextObject("tor_ability_not_enough_usages_text", "Not enough Usages (maximum {MAXIMUM})", false);
					failureReason.SetTextVariable("MAXIMUM", (int)base.Template.ScaleVariable1);
					return false;
				}
			}
			bool flag3 = Hero.MainHero.HasCareer(TORCareers.Waywatcher);
			if (flag3)
			{
				MissionWeapon wieldedWeapon = casterAgent.WieldedWeapon;
				bool flag4 = wieldedWeapon.IsEmpty || wieldedWeapon.CurrentUsageItem == null || !wieldedWeapon.CurrentUsageItem.IsRangedWeapon || wieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.Crossbow;
				if (flag4)
				{
					failureReason = new TextObject("{=tor_ability_requires_bow}You must wield a bow to use this ability", null);
					return false;
				}
			}
			bool flag5 = base.IsSingleTarget && !((SingleTargetCrosshair)base.Crosshair).IsTargetLocked;
			bool flag6;
			if (flag5)
			{
				failureReason = TORTextHelper.GetTextObject("tor_ability_no_target_locked_text", "No target locked", false);
				flag6 = false;
			}
			else
			{
				bool flag7 = !casterAgent.IsPlayerControlled;
				if (flag7)
				{
					failureReason = TORTextHelper.GetTextObject("tor_ability_not_player_controlled_text", "Caster is not player controlled", false);
					flag6 = false;
				}
				else
				{
					flag6 = base.CanCast(casterAgent, out failureReason);
				}
			}
			return flag6;
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000D51EC File Offset: 0x000D33EC
		public void AddCharge(float amount)
		{
			bool flag = amount >= 0f && this._currentCharge >= (float)this._maxCharge;
			if (!flag)
			{
				bool flag2 = !base.IsActive;
				if (flag2)
				{
					this._currentCharge += amount;
					this._currentCharge = Mathf.Clamp(this._currentCharge, 0f, (float)this._maxCharge);
				}
				bool doubleUse = this._doubleUse;
				if (doubleUse)
				{
					this._doubleUse = false;
				}
			}
		}

		// Token: 0x04000D74 RID: 3444
		private int usageCounter;

		// Token: 0x04000D75 RID: 3445
		private readonly CareerObject _career;

		// Token: 0x04000D76 RID: 3446
		private float _currentCharge;

		// Token: 0x04000D77 RID: 3447
		private readonly int _maxCharge = 1000;

		// Token: 0x04000D78 RID: 3448
		private readonly Hero _ownerHero;

		// Token: 0x04000D79 RID: 3449
		private bool _doubleUse;

		// Token: 0x04000D7A RID: 3450
		private bool _requiresDisabledCrosshair = false;
	}
}
