using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Utilities
{
	// Token: 0x02000051 RID: 81
	public static class TORSpellBlowHelper
	{
		// Token: 0x060001BE RID: 446 RVA: 0x00008B84 File Offset: 0x00006D84
		public static bool IsSpellAttack(in AttackCollisionData collisionData)
		{
			AttackCollisionData attackCollisionData = collisionData;
			return attackCollisionData.AffectorWeaponSlotOrMissileIndex == -999;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00008BAC File Offset: 0x00006DAC
		public static bool IsSpellBlow(Blow b)
		{
			return (b.StrikeType == StrikeType.Thrust && b.AttackType == AgentAttackType.Kick && b.DamageCalculated && b.BlowFlag.HasFlag(BlowFlags.NoSound) && b.VictimBodyPart == BoneBodyPartType.Chest) || (b.IsMissile && b.WeaponRecord.WeaponClass == WeaponClass.Undefined);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00008C18 File Offset: 0x00006E18
		public static bool IsSpellBlow(KillingBlow b)
		{
			return b.AttackType == AgentAttackType.Kick && b.WeaponItemKind == -1 && b.VictimBodyPart == BoneBodyPartType.Chest;
		}

		// Token: 0x04000097 RID: 151
		public const int SpellBlowSentinel = -999;

		// Token: 0x04000098 RID: 152
		public static bool IsProcessingSpellHit;
	}
}
