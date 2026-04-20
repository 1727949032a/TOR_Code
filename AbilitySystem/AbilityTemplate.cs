using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002DD RID: 733
	[Serializable]
	public class AbilityTemplate : ITemplate
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x000D3E53 File Offset: 0x000D2053
		// (set) Token: 0x06001882 RID: 6274 RVA: 0x000D3E5B File Offset: 0x000D205B
		[XmlAttribute]
		public string StringID { get; set; } = "";

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x000D3E64 File Offset: 0x000D2064
		// (set) Token: 0x06001884 RID: 6276 RVA: 0x000D3E6C File Offset: 0x000D206C
		[XmlAttribute]
		public string Name { get; set; } = "";

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x000D3E75 File Offset: 0x000D2075
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x000D3E7D File Offset: 0x000D207D
		[XmlAttribute]
		public string SpriteName { get; set; } = "";

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000D3E86 File Offset: 0x000D2086
		// (set) Token: 0x06001888 RID: 6280 RVA: 0x000D3E8E File Offset: 0x000D208E
		[XmlAttribute]
		public int CoolDown { get; set; } = 10;

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x000D3E97 File Offset: 0x000D2097
		// (set) Token: 0x0600188A RID: 6282 RVA: 0x000D3E9F File Offset: 0x000D209F
		[XmlAttribute]
		public int WindsOfMagicCost { get; set; } = 0;

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x000D3EA8 File Offset: 0x000D20A8
		// (set) Token: 0x0600188C RID: 6284 RVA: 0x000D3EB0 File Offset: 0x000D20B0
		[XmlAttribute]
		public float BaseMisCastChance { get; set; } = 0.3f;

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x000D3EB9 File Offset: 0x000D20B9
		// (set) Token: 0x0600188E RID: 6286 RVA: 0x000D3EC1 File Offset: 0x000D20C1
		[XmlAttribute]
		public float Duration { get; set; } = 3f;

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x000D3ECA File Offset: 0x000D20CA
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x000D3ED2 File Offset: 0x000D20D2
		[XmlAttribute]
		public float Radius { get; set; } = 0.8f;

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x000D3EDB File Offset: 0x000D20DB
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x000D3EE3 File Offset: 0x000D20E3
		[XmlAttribute]
		public AbilityType AbilityType { get; set; } = AbilityType.Spell;

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x000D3EEC File Offset: 0x000D20EC
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x000D3EF4 File Offset: 0x000D20F4
		[XmlAttribute]
		public AbilityEffectType AbilityEffectType { get; set; } = AbilityEffectType.Missile;

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x000D3EFD File Offset: 0x000D20FD
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x000D3F05 File Offset: 0x000D2105
		[XmlAttribute]
		public float BaseMovementSpeed { get; set; } = 35f;

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x000D3F0E File Offset: 0x000D210E
		// (set) Token: 0x06001898 RID: 6296 RVA: 0x000D3F16 File Offset: 0x000D2116
		[XmlAttribute]
		public float TickInterval { get; set; } = 1f;

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x000D3F1F File Offset: 0x000D211F
		// (set) Token: 0x0600189A RID: 6298 RVA: 0x000D3F27 File Offset: 0x000D2127
		[XmlAttribute]
		public TriggerType TriggerType { get; set; } = TriggerType.OnCollision;

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x000D3F30 File Offset: 0x000D2130
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x000D3F38 File Offset: 0x000D2138
		[XmlElement("TriggeredEffect")]
		public List<string> TriggeredEffects { get; set; } = new List<string>();

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x000D3F41 File Offset: 0x000D2141
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x000D3F49 File Offset: 0x000D2149
		[XmlAttribute]
		public bool HasLight { get; set; } = true;

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x000D3F52 File Offset: 0x000D2152
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x000D3F5A File Offset: 0x000D215A
		[XmlAttribute]
		public float LightIntensity { get; set; } = 5f;

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000D3F63 File Offset: 0x000D2163
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x000D3F6B File Offset: 0x000D216B
		[XmlAttribute]
		public float LightRadius { get; set; } = 5f;

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000D3F74 File Offset: 0x000D2174
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x000D3F7C File Offset: 0x000D217C
		[XmlElement]
		public Vec3 LightColorRGB { get; set; } = new Vec3(255f, 170f, 0f, -1f);

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000D3F85 File Offset: 0x000D2185
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x000D3F8D File Offset: 0x000D218D
		[XmlAttribute]
		public float LightFlickeringMagnitude { get; set; } = 1f;

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x000D3F96 File Offset: 0x000D2196
		// (set) Token: 0x060018A8 RID: 6312 RVA: 0x000D3F9E File Offset: 0x000D219E
		[XmlAttribute]
		public float LightFlickeringInterval { get; set; } = 0.2f;

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x000D3FA7 File Offset: 0x000D21A7
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x000D3FAF File Offset: 0x000D21AF
		[XmlAttribute]
		public bool ShadowCastEnabled { get; set; } = true;

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x000D3FB8 File Offset: 0x000D21B8
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x000D3FC0 File Offset: 0x000D21C0
		[XmlAttribute]
		public string ParticleEffectPrefab { get; set; } = "";

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x000D3FC9 File Offset: 0x000D21C9
		// (set) Token: 0x060018AE RID: 6318 RVA: 0x000D3FD1 File Offset: 0x000D21D1
		[XmlAttribute]
		public float ParticleEffectSizeModifier { get; set; } = 1f;

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x000D3FDA File Offset: 0x000D21DA
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x000D3FE2 File Offset: 0x000D21E2
		[XmlAttribute]
		public string SoundEffectToPlay { get; set; } = "";

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x000D3FEB File Offset: 0x000D21EB
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x000D3FF3 File Offset: 0x000D21F3
		[XmlAttribute]
		public bool ShouldSoundLoopOverDuration { get; set; } = true;

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x000D3FFC File Offset: 0x000D21FC
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x000D4004 File Offset: 0x000D2204
		[XmlAttribute]
		public CastType CastType { get; set; } = CastType.Instant;

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x000D400D File Offset: 0x000D220D
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x000D4015 File Offset: 0x000D2215
		[XmlAttribute]
		public float CastTime { get; set; } = 0f;

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x000D401E File Offset: 0x000D221E
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x000D4026 File Offset: 0x000D2226
		[XmlAttribute]
		public string AnimationActionName { get; set; } = "";

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000D402F File Offset: 0x000D222F
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x000D4037 File Offset: 0x000D2237
		[XmlAttribute]
		public AbilityTargetType AbilityTargetType { get; set; } = AbilityTargetType.EnemiesInAOE;

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x000D4040 File Offset: 0x000D2240
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x000D4048 File Offset: 0x000D2248
		[XmlAttribute]
		public float Offset { get; set; } = 1f;

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x000D4051 File Offset: 0x000D2251
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x000D4059 File Offset: 0x000D2259
		[XmlAttribute]
		public CrosshairType CrosshairType { get; set; } = CrosshairType.Self;

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x000D4062 File Offset: 0x000D2262
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x000D406A File Offset: 0x000D226A
		[XmlAttribute]
		public float MinDistance { get; set; } = 1f;

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000D4073 File Offset: 0x000D2273
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x000D4099 File Offset: 0x000D2299
		[XmlAttribute]
		public float MaxDistance
		{
			get
			{
				return this.MaxDistanceSpecified ? this._maxDistance : (this.IsShortDefaultMaxDistance() ? 1f : 25f);
			}
			set
			{
				this._maxDistance = value;
				this.MaxDistanceSpecified = true;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x000D40AB File Offset: 0x000D22AB
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x000D40B3 File Offset: 0x000D22B3
		[XmlIgnore]
		public bool MaxDistanceSpecified { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x000D40BC File Offset: 0x000D22BC
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x000D40C4 File Offset: 0x000D22C4
		[XmlAttribute]
		public float TargetCapturingRadius { get; set; } = 0f;

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x000D40CD File Offset: 0x000D22CD
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x000D40D5 File Offset: 0x000D22D5
		[XmlAttribute]
		public int SpellTier { get; set; } = 0;

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x000D40DE File Offset: 0x000D22DE
		// (set) Token: 0x060018CA RID: 6346 RVA: 0x000D40E6 File Offset: 0x000D22E6
		[XmlAttribute]
		public string BelongsToLoreID { get; set; } = "";

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x000D40EF File Offset: 0x000D22EF
		// (set) Token: 0x060018CC RID: 6348 RVA: 0x000D40F7 File Offset: 0x000D22F7
		[XmlAttribute]
		public string TooltipDescription { get; set; } = "default";

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000D4100 File Offset: 0x000D2300
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x000D4108 File Offset: 0x000D2308
		[XmlAttribute]
		public float MaxRandomDeviation { get; set; } = 0f;

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x000D4111 File Offset: 0x000D2311
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x000D4119 File Offset: 0x000D2319
		[XmlAttribute]
		public bool ShouldRotateVisuals { get; set; } = false;

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000D4122 File Offset: 0x000D2322
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x000D412A File Offset: 0x000D232A
		[XmlAttribute]
		public bool DoNotAlignParticleEffectPrefab { get; set; } = false;

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x000D4133 File Offset: 0x000D2333
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x000D413B File Offset: 0x000D233B
		[XmlAttribute]
		public bool UseGravity { get; set; } = false;

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000D4144 File Offset: 0x000D2344
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x000D414C File Offset: 0x000D234C
		[XmlElement]
		public SeekerParameters SeekerParameters { get; set; } = null;

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000D4155 File Offset: 0x000D2355
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x000D415D File Offset: 0x000D235D
		[XmlIgnore]
		public float ScaleVariable1 { get; set; } = 0f;

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x000D4166 File Offset: 0x000D2366
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x000D416E File Offset: 0x000D236E
		public float VisualsRotationVelocity { get; set; } = 0f;

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x000D4177 File Offset: 0x000D2377
		[XmlIgnore]
		public bool IsSpell
		{
			get
			{
				return this.AbilityType == AbilityType.Spell;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000D4182 File Offset: 0x000D2382
		[XmlIgnore]
		public List<TriggeredEffectTemplate> AssociatedTriggeredEffectTemplates
		{
			get
			{
				return TriggeredEffectManager.GetTemplatesWithIds(this.TriggeredEffects);
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x000D418F File Offset: 0x000D238F
		[XmlIgnore]
		public bool DoesDamage
		{
			get
			{
				return this.AssociatedTriggeredEffectTemplates.Any((TriggeredEffectTemplate x) => x.DamageType != DamageType.Invalid && x.DamageAmount > 0);
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x000D41BB File Offset: 0x000D23BB
		[XmlIgnore]
		public bool DoesHeal
		{
			get
			{
				return this.AssociatedTriggeredEffectTemplates.Any((TriggeredEffectTemplate x) => x.DamageAmount < 0);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x000D41E8 File Offset: 0x000D23E8
		[XmlIgnore]
		public int GoldCost
		{
			get
			{
				int spellTier = this.SpellTier;
				if (!true)
				{
				}
				int num;
				switch (spellTier)
				{
				case 1:
					num = 5000;
					break;
				case 2:
					num = 10000;
					break;
				case 3:
					num = 25000;
					break;
				case 4:
					num = 50000;
					break;
				default:
					num = 0;
					break;
				}
				if (!true)
				{
				}
				return num;
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000D4248 File Offset: 0x000D2448
		private bool IsShortDefaultMaxDistance()
		{
			return this.AbilityEffectType == AbilityEffectType.Wind || this.AbilityEffectType == AbilityEffectType.Summoning || this.AbilityEffectType == AbilityEffectType.ArtilleryPlacement || this.AbilityEffectType == AbilityEffectType.TimeWarpEffect || this.AbilityEffectType == AbilityEffectType.CareerAbilityEffect || this.AbilityEffectType == AbilityEffectType.TacticalReposition;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x000D4298 File Offset: 0x000D2498
		public AbilityTemplate()
		{
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000D4468 File Offset: 0x000D2668
		public AbilityTemplate(string id)
		{
			this.StringID = id;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x000D4640 File Offset: 0x000D2840
		public MBBindingList<StatItemVM> GetStats(Hero hero, AbilityTemplate spellTemplate)
		{
			MBBindingList<StatItemVM> mbbindingList = new MBBindingList<StatItemVM>();
			bool isSpell = this.IsSpell;
			if (isSpell)
			{
				mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_spell_stat_name", "Spell Name: ", false), new TextObject(this.Name, null).ToString()));
				mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_spell_stat_wom_cost", "Winds of Magic cost: ", false), hero.GetEffectiveWindsCostForSpell(spellTemplate).ToString() + CustomResourceManager.GetResourceObject("WindsOfMagic").GetCustomResourceIconAsText(false)));
				TextObject textObject = GameTexts.FindText("tor_spellcasting_level", ((SpellCastingLevel)this.SpellTier).ToString());
				mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_spell_stat_tier", "Spell Tier: ", false), textObject.ToString()));
				TextObject textObject2 = GameTexts.FindText("tor_ability_effect_type", this.AbilityEffectType.ToString());
				mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_spell_stat_type", "Spell Type: ", false), textObject2.ToString()));
				TextObject textObject3;
				bool flag = GameTexts.TryGetText("tor_cooldown_seconds", out textObject3, null);
				if (flag)
				{
					textObject3.SetTextVariable("COOLDOWN", this.CoolDown);
				}
				else
				{
					textObject3 = new TextObject(this.CoolDown.ToString() + " seconds", null);
				}
				mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_spell_stat_cooldown", "Cooldown: ", false), textObject3.ToString()));
			}
			else
			{
				bool flag2 = this.AbilityType == AbilityType.Prayer;
				if (flag2)
				{
					mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_prayer_stat_name", "Prayer Name: ", false), new TextObject(this.Name, null).ToString()));
					TextObject textObject4 = GameTexts.FindText("tor_prayer_level", ((PrayerLevel)this.SpellTier).ToString());
					mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_prayer_stat_tier", "Prayer Tier: ", false), textObject4.ToString()));
					TextObject textObject5 = GameTexts.FindText("tor_ability_effect_type", this.AbilityEffectType.ToString());
					mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_prayer_stat_type", "Prayer Type: ", false), textObject5.ToString()));
					TextObject textObject6;
					bool flag3 = GameTexts.TryGetText("tor_cooldown_seconds", out textObject6, null);
					if (flag3)
					{
						textObject6.SetTextVariable("COOLDOWN", this.CoolDown);
					}
					else
					{
						textObject6 = new TextObject(this.CoolDown.ToString() + " seconds", null);
					}
					mbbindingList.Add(new StatItemVM(TORTextHelper.GetText("tor_prayer_stat_cooldown", "Cooldown: ", false), textObject6.ToString()));
				}
			}
			return mbbindingList;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x000D490C File Offset: 0x000D2B0C
		public ITemplate Clone(string newId)
		{
			return new AbilityTemplate(newId)
			{
				Name = this.Name,
				SpriteName = this.SpriteName,
				CoolDown = this.CoolDown,
				WindsOfMagicCost = this.WindsOfMagicCost,
				BaseMisCastChance = this.BaseMisCastChance,
				Duration = this.Duration,
				Radius = this.Radius,
				AbilityType = this.AbilityType,
				AbilityEffectType = this.AbilityEffectType,
				BaseMovementSpeed = this.BaseMovementSpeed,
				TickInterval = this.TickInterval,
				TriggerType = this.TriggerType,
				TriggeredEffects = this.TriggeredEffects,
				HasLight = this.HasLight,
				LightIntensity = this.LightIntensity,
				LightRadius = this.LightRadius,
				LightColorRGB = this.LightColorRGB,
				LightFlickeringMagnitude = this.LightFlickeringMagnitude,
				LightFlickeringInterval = this.LightFlickeringInterval,
				ShadowCastEnabled = this.ShadowCastEnabled,
				ParticleEffectPrefab = this.ParticleEffectPrefab,
				ParticleEffectSizeModifier = this.ParticleEffectSizeModifier,
				SoundEffectToPlay = this.SoundEffectToPlay,
				ShouldSoundLoopOverDuration = this.ShouldSoundLoopOverDuration,
				CastType = this.CastType,
				CastTime = this.CastTime,
				AnimationActionName = this.AnimationActionName,
				AbilityTargetType = this.AbilityTargetType,
				Offset = this.Offset,
				CrosshairType = this.CrosshairType,
				MinDistance = this.MinDistance,
				_maxDistance = this._maxDistance,
				MaxDistanceSpecified = this.MaxDistanceSpecified,
				TargetCapturingRadius = this.TargetCapturingRadius,
				SpellTier = this.SpellTier,
				BelongsToLoreID = this.BelongsToLoreID,
				TooltipDescription = this.TooltipDescription,
				MaxRandomDeviation = this.MaxRandomDeviation,
				ShouldRotateVisuals = this.ShouldRotateVisuals,
				VisualsRotationVelocity = this.VisualsRotationVelocity,
				ScaleVariable1 = this.ScaleVariable1,
				UseGravity = this.UseGravity
			};
		}

		// Token: 0x04000D38 RID: 3384
		private float _maxDistance = 25f;
	}
}
