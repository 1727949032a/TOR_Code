using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.StatusEffect
{
	// Token: 0x0200027D RID: 637
	public class StatusEffectTemplate : IEquatable<StatusEffectTemplate>, ITemplate
	{
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x000BDC08 File Offset: 0x000BBE08
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x000BDC10 File Offset: 0x000BBE10
		[XmlAttribute("id")]
		public string StringID { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x000BDC19 File Offset: 0x000BBE19
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x000BDC21 File Offset: 0x000BBE21
		[XmlAttribute("particle_id")]
		public string ParticleId { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x000BDC2A File Offset: 0x000BBE2A
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x000BDC32 File Offset: 0x000BBE32
		[XmlAttribute("particle_intensity")]
		public TORParticleSystem.ParticleIntensity ParticleIntensity { get; set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x000BDC3B File Offset: 0x000BBE3B
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x000BDC43 File Offset: 0x000BBE43
		[XmlAttribute("apply_particle_to_root_bone_only")]
		public bool ApplyToRootBoneOnly { get; set; } = false;

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x000BDC4C File Offset: 0x000BBE4C
		// (set) Token: 0x06001558 RID: 5464 RVA: 0x000BDC54 File Offset: 0x000BBE54
		[XmlAttribute("do_not_attach_to_agent_skeleton")]
		public bool DoNotAttachToAgentSkeleton { get; set; } = false;

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x000BDC5D File Offset: 0x000BBE5D
		// (set) Token: 0x0600155A RID: 5466 RVA: 0x000BDC65 File Offset: 0x000BBE65
		[XmlAttribute("base_effect_value")]
		public float BaseEffectValue { get; set; } = 0f;

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x000BDC6E File Offset: 0x000BBE6E
		// (set) Token: 0x0600155C RID: 5468 RVA: 0x000BDC76 File Offset: 0x000BBE76
		[XmlAttribute("type")]
		public StatusEffectTemplate.EffectType Type { get; set; } = StatusEffectTemplate.EffectType.Invalid;

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x000BDC7F File Offset: 0x000BBE7F
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x000BDC87 File Offset: 0x000BBE87
		[XmlAttribute("damage_type")]
		public DamageType DamageType { get; set; } = DamageType.Physical;

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x000BDC90 File Offset: 0x000BBE90
		// (set) Token: 0x06001560 RID: 5472 RVA: 0x000BDC98 File Offset: 0x000BBE98
		[XmlAttribute("applies_for_attack_type")]
		public AttackTypeMask AttackTypeMask { get; set; } = AttackTypeMask.All;

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x000BDCA1 File Offset: 0x000BBEA1
		// (set) Token: 0x06001562 RID: 5474 RVA: 0x000BDCA9 File Offset: 0x000BBEA9
		[XmlElement("temporary_attribute")]
		public List<string> TemporaryAttributes { get; set; } = new List<string>();

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x000BDCB2 File Offset: 0x000BBEB2
		// (set) Token: 0x06001564 RID: 5476 RVA: 0x000BDCBA File Offset: 0x000BBEBA
		[XmlAttribute("rotation")]
		public bool Rotation { get; set; } = false;

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x000BDCC3 File Offset: 0x000BBEC3
		// (set) Token: 0x06001566 RID: 5478 RVA: 0x000BDCCB File Offset: 0x000BBECB
		[XmlAttribute("rotation_speed")]
		public int RotationSpeed { get; set; } = 100;

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x000BDCD4 File Offset: 0x000BBED4
		public bool IsBuffEffect
		{
			get
			{
				return this.Type != StatusEffectTemplate.EffectType.Invalid && this.Type != StatusEffectTemplate.EffectType.DamageOverTime;
			}
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000BDCF0 File Offset: 0x000BBEF0
		public override int GetHashCode()
		{
			return this.StringID.GetHashCode();
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000BDD10 File Offset: 0x000BBF10
		public override bool Equals(object obj)
		{
			bool flag = obj.GetType() != typeof(StatusEffect);
			return !flag && this.GetHashCode() == ((StatusEffect)obj).GetHashCode();
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000BDD54 File Offset: 0x000BBF54
		public bool Equals(StatusEffectTemplate other)
		{
			return this.GetHashCode() == other.GetHashCode();
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000BDD74 File Offset: 0x000BBF74
		public ITemplate Clone(string newId)
		{
			return new StatusEffectTemplate
			{
				StringID = newId,
				ParticleId = this.ParticleId,
				ParticleIntensity = this.ParticleIntensity,
				ApplyToRootBoneOnly = this.ApplyToRootBoneOnly,
				DoNotAttachToAgentSkeleton = this.DoNotAttachToAgentSkeleton,
				BaseEffectValue = this.BaseEffectValue,
				Type = this.Type,
				AttackTypeMask = this.AttackTypeMask,
				DamageType = this.DamageType,
				TemporaryAttributes = this.TemporaryAttributes
			};
		}

		// Token: 0x0200055E RID: 1374
		public enum EffectType
		{
			// Token: 0x04001709 RID: 5897
			HealthOverTime,
			// Token: 0x0400170A RID: 5898
			WindsOverTime,
			// Token: 0x0400170B RID: 5899
			LanceSteadiness,
			// Token: 0x0400170C RID: 5900
			DamageOverTime,
			// Token: 0x0400170D RID: 5901
			DamageAmplification,
			// Token: 0x0400170E RID: 5902
			Resistance,
			// Token: 0x0400170F RID: 5903
			MovementManipulation,
			// Token: 0x04001710 RID: 5904
			AttackSpeedManipulation,
			// Token: 0x04001711 RID: 5905
			ReloadSpeedManipulation,
			// Token: 0x04001712 RID: 5906
			TemporaryAttributeOnly,
			// Token: 0x04001713 RID: 5907
			Invalid
		}
	}
}
