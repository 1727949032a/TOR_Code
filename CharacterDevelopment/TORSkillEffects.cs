using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x02000131 RID: 305
	public class TORSkillEffects
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00041FD2 File Offset: 0x000401D2
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00041FD9 File Offset: 0x000401D9
		public static TORSkillEffects Instance { get; private set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00041FE1 File Offset: 0x000401E1
		public static SkillEffect GunReloadSpeed
		{
			get
			{
				return TORSkillEffects.Instance._gunReloadSpeed;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00041FED File Offset: 0x000401ED
		public static SkillEffect GunAccuracy
		{
			get
			{
				return TORSkillEffects.Instance._gunAccuracy;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00041FF9 File Offset: 0x000401F9
		public static SkillEffect SpellEffectiveness
		{
			get
			{
				return TORSkillEffects.Instance._spellEffectiveness;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00042005 File Offset: 0x00040205
		public static SkillEffect PrayerEffectiveness
		{
			get
			{
				return TORSkillEffects.Instance._prayerEffectiveness;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00042011 File Offset: 0x00040211
		public static SkillEffect SpellDuration
		{
			get
			{
				return TORSkillEffects.Instance._spellDuration;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0004201D File Offset: 0x0004021D
		public static SkillEffect PrayerDuration
		{
			get
			{
				return TORSkillEffects.Instance._prayerDuration;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00042029 File Offset: 0x00040229
		public static SkillEffect WindsRechargeRate
		{
			get
			{
				return TORSkillEffects.Instance._windsRechargeRate;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00042035 File Offset: 0x00040235
		public static SkillEffect MaxWinds
		{
			get
			{
				return TORSkillEffects.Instance._maxWinds;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00042041 File Offset: 0x00040241
		public static SkillEffect FaithWardSave
		{
			get
			{
				return TORSkillEffects.Instance._faithWardSave;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0004204D File Offset: 0x0004024D
		public static SkillEffect BlessingDuration
		{
			get
			{
				return TORSkillEffects.Instance._blessingDuration;
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0004205C File Offset: 0x0004025C
		public TORSkillEffects()
		{
			TORSkillEffects.Instance = this;
			this._gunReloadSpeed = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("GunReloadSpeed"));
			this._gunAccuracy = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("GunAccuracy"));
			this._spellEffectiveness = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("SpellEffectiveness"));
			this._spellDuration = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("SpellDuration"));
			this._windsRechargeRate = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("WindsRechargeRate"));
			this._maxWinds = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("MaxWinds"));
			this._faithWardSave = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("FaithWardSave"));
			this._blessingDuration = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("BlessingDuration"));
			this._prayerEffectiveness = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("PrayerEffectiveness"));
			this._prayerDuration = Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect("PrayerDuration"));
			this._gunReloadSpeed.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_gun_reload_speed", "Gunpowder firearms reload speed: +{a0} %", false), TORSkills.GunPowder, PartyRole.Personal, 0.0007f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._gunAccuracy.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_gun_accuracy", "Gunpowder firearms accuracy: +{a0} %", false), TORSkills.GunPowder, PartyRole.Personal, 0.0005f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._spellEffectiveness.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_spell_effectiveness", "Spell effectiveness: +{a0} %", false), TORSkills.Spellcraft, PartyRole.Personal, 0.0005f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._spellDuration.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_spell_duration", "Spell duration: +{a0} %", false), TORSkills.Spellcraft, PartyRole.Personal, 0.0005f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._windsRechargeRate.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_winds_recharge_rate", "Winds of magic recharge rate: +{a0} / hour", false), TORSkills.Spellcraft, PartyRole.Personal, 0.0075f, EffectIncrementType.Add, 0f, 0f, float.MaxValue);
			this._maxWinds.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_max_winds", "Maximum winds of magic: +{a0}", false), TORSkills.Spellcraft, PartyRole.Personal, 0.3f, EffectIncrementType.Add, 0f, 0f, float.MaxValue);
			this._faithWardSave.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_ward_save", "Ward save: +{a0} %", false), TORSkills.Faith, PartyRole.Personal, 0.0008f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._blessingDuration.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_blessing_duration", "Blessing duration increase: +{a0} %", false), TORSkills.Faith, PartyRole.PartyLeader, 0.01f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._prayerEffectiveness.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_prayer_effectiveness", "Prayer effectiveness(Only Priests): +{a0} %", false), TORSkills.Faith, PartyRole.Personal, 0.00025f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
			this._prayerDuration.Initialize(TORTextHelper.GetTextObject("tor_skill_effect_prayer_duration", "Prayer duration increase(Only Priests): +{a0} %", false), TORSkills.Faith, PartyRole.Personal, 0.00025f, EffectIncrementType.AddFactor, 0f, 0f, float.MaxValue);
		}

		// Token: 0x040003F7 RID: 1015
		private SkillEffect _gunReloadSpeed;

		// Token: 0x040003F8 RID: 1016
		private SkillEffect _gunAccuracy;

		// Token: 0x040003F9 RID: 1017
		private SkillEffect _spellEffectiveness;

		// Token: 0x040003FA RID: 1018
		private SkillEffect _prayerEffectiveness;

		// Token: 0x040003FB RID: 1019
		private SkillEffect _spellDuration;

		// Token: 0x040003FC RID: 1020
		private SkillEffect _windsRechargeRate;

		// Token: 0x040003FD RID: 1021
		private SkillEffect _maxWinds;

		// Token: 0x040003FE RID: 1022
		private SkillEffect _faithWardSave;

		// Token: 0x040003FF RID: 1023
		private SkillEffect _blessingDuration;

		// Token: 0x04000400 RID: 1024
		private SkillEffect _prayerDuration;
	}
}
