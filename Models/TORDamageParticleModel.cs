using System;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200007B RID: 123
	public class TORDamageParticleModel : DefaultDamageParticleModel
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00018528 File Offset: 0x00016728
		public override void GetMeleeAttackBloodParticles(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData, out HitParticleResultData particleResultData)
		{
			bool flag = victim.IsUndead() || victim.ShouldNotBleed();
			if (flag)
			{
				particleResultData.ContinueHitParticleIndex = -1;
				particleResultData.StartHitParticleIndex = -1;
				particleResultData.EndHitParticleIndex = -1;
			}
			else
			{
				base.GetMeleeAttackBloodParticles(attacker, victim, in blow, in collisionData, out particleResultData);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00018578 File Offset: 0x00016778
		public override void GetMeleeAttackSweatParticles(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData, out HitParticleResultData particleResultData)
		{
			bool flag = victim.IsUndead();
			if (flag)
			{
				particleResultData.ContinueHitParticleIndex = -1;
				particleResultData.StartHitParticleIndex = -1;
				particleResultData.EndHitParticleIndex = -1;
			}
			else
			{
				base.GetMeleeAttackSweatParticles(attacker, victim, in blow, in collisionData, out particleResultData);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000185BC File Offset: 0x000167BC
		public override int GetMissileAttackParticle(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData)
		{
			bool flag = victim.IsUndead();
			int num;
			if (flag)
			{
				num = -1;
			}
			else
			{
				bool flag2 = victim.ShouldNotBleed();
				if (flag2)
				{
					this.HideMissleIfExists(blow.WeaponRecord.AffectorWeaponSlotOrMissileIndex);
					num = -1;
				}
				else
				{
					num = base.GetMissileAttackParticle(attacker, victim, in blow, in collisionData);
				}
			}
			return num;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001860C File Offset: 0x0001680C
		private void HideMissleIfExists(int index)
		{
			Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == index);
			bool flag = missile != null;
			if (flag)
			{
				missile.Entity.SetAlpha(0f);
			}
		}
	}
}
