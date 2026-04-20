using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class TriggeredEffectTemplate : ITemplate
	{
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x000BAAE7 File Offset: 0x000B8CE7
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x000BAAEF File Offset: 0x000B8CEF
		[XmlAttribute]
		public string StringID { get; set; } = "";

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x000BAAF8 File Offset: 0x000B8CF8
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x000BAB00 File Offset: 0x000B8D00
		[XmlAttribute]
		public string BurstParticleEffectPrefab { get; set; } = "none";

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x000BAB09 File Offset: 0x000B8D09
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x000BAB11 File Offset: 0x000B8D11
		[XmlAttribute]
		public bool DoNotAlignParticleEffectPrefabOnImpact { get; set; } = false;

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x000BAB1A File Offset: 0x000B8D1A
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x000BAB22 File Offset: 0x000B8D22
		[XmlAttribute]
		public string SoundEffectId { get; set; } = "none";

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x000BAB2B File Offset: 0x000B8D2B
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x000BAB33 File Offset: 0x000B8D33
		[XmlAttribute]
		public float SoundEffectLength { get; set; } = 2.5f;

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000BAB3C File Offset: 0x000B8D3C
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x000BAB44 File Offset: 0x000B8D44
		[XmlAttribute]
		public DamageType DamageType { get; set; } = DamageType.Fire;

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000BAB4D File Offset: 0x000B8D4D
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x000BAB55 File Offset: 0x000B8D55
		[XmlAttribute]
		public int DamageAmount { get; set; } = 50;

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x000BAB5E File Offset: 0x000B8D5E
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x000BAB66 File Offset: 0x000B8D66
		[XmlAttribute]
		public float Radius { get; set; } = 5f;

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x000BAB6F File Offset: 0x000B8D6F
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x000BAB77 File Offset: 0x000B8D77
		[XmlAttribute]
		public bool HasShockWave { get; set; } = false;

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x000BAB80 File Offset: 0x000B8D80
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x000BAB88 File Offset: 0x000B8D88
		[XmlAttribute]
		public TargetType TargetType { get; set; } = TargetType.Enemy;

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x000BAB91 File Offset: 0x000B8D91
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x000BAB99 File Offset: 0x000B8D99
		[XmlAttribute]
		public float ImbuedStatusEffectDuration { get; set; } = 5f;

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x000BABA2 File Offset: 0x000B8DA2
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x000BABAA File Offset: 0x000B8DAA
		[XmlAttribute]
		public float DamageVariance { get; set; } = 0.2f;

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x000BABB3 File Offset: 0x000B8DB3
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x000BABBB File Offset: 0x000B8DBB
		[XmlAttribute]
		public string ScriptNameToTrigger { get; set; } = "none";

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x000BABC4 File Offset: 0x000B8DC4
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x000BABCC File Offset: 0x000B8DCC
		[XmlAttribute]
		public string SpawnPrefabName { get; set; } = "none";

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x000BABD5 File Offset: 0x000B8DD5
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x000BABDD File Offset: 0x000B8DDD
		[XmlAttribute]
		public string TroopIdToSummon { get; set; } = "none";

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x000BABE6 File Offset: 0x000B8DE6
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x000BABEE File Offset: 0x000B8DEE
		[XmlAttribute]
		public int NumberToSummon { get; set; } = 0;

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x000BABF7 File Offset: 0x000B8DF7
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x000BABFF File Offset: 0x000B8DFF
		[XmlElement("ImbuedStatusEffect")]
		public List<string> ImbuedStatusEffects { get; set; } = new List<string>();

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x000BAC08 File Offset: 0x000B8E08
		[XmlIgnore]
		public List<StatusEffectTemplate> AssociatedStatusEffects
		{
			get
			{
				return StatusEffectManager.GetStatusEffectTemplatesWithIds(this.ImbuedStatusEffects);
			}
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x000BAC18 File Offset: 0x000B8E18
		public ITemplate Clone(string newId)
		{
			return new TriggeredEffectTemplate
			{
				StringID = newId,
				BurstParticleEffectPrefab = this.BurstParticleEffectPrefab,
				SoundEffectId = this.SoundEffectId,
				SoundEffectLength = this.SoundEffectLength,
				DamageType = this.DamageType,
				DamageAmount = this.DamageAmount,
				Radius = this.Radius,
				HasShockWave = this.HasShockWave,
				TargetType = this.TargetType,
				ImbuedStatusEffects = this.ImbuedStatusEffects,
				ImbuedStatusEffectDuration = this.ImbuedStatusEffectDuration,
				DamageVariance = this.DamageVariance,
				ScriptNameToTrigger = this.ScriptNameToTrigger,
				SpawnPrefabName = this.SpawnPrefabName,
				TroopIdToSummon = this.TroopIdToSummon,
				NumberToSummon = this.NumberToSummon
			};
		}
	}
}
