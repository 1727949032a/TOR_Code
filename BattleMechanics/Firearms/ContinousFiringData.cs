using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Firearms
{
	// Token: 0x0200028C RID: 652
	public class ContinousFiringData
	{
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x000C0D3C File Offset: 0x000BEF3C
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x000C0D54 File Offset: 0x000BEF54
		public bool IsParticleEnabled
		{
			get
			{
				return this._isParticleEnabled;
			}
			set
			{
				bool flag = this._isParticleEnabled != value;
				if (flag)
				{
					this._isParticleEnabled = value;
					bool flag2 = this._isParticleEnabled && this.OwnerAgent != null;
					if (flag2)
					{
						bool flag3 = this.FireStreamPS == null;
						if (flag3)
						{
							GameEntity gameEntity;
							this.FireStreamPS = TORParticleSystem.ApplyParticleToAgentBone(this.OwnerAgent, "drakegun_fire", Game.Current.DefaultMonster.MainHandItemBoneIndex, out gameEntity, 0f, new Vec3(90f, 0f, 0f, -1f));
						}
						this.FireStreamPS.SetEnable(true);
					}
					else
					{
						ParticleSystem fireStreamPS = this.FireStreamPS;
						if (fireStreamPS != null)
						{
							fireStreamPS.SetEnable(false);
						}
					}
				}
			}
		}

		// Token: 0x04000BAF RID: 2991
		public float RemainingTime;

		// Token: 0x04000BB0 RID: 2992
		public double LastFiredTime;

		// Token: 0x04000BB1 RID: 2993
		public ParticleSystem FireStreamPS;

		// Token: 0x04000BB2 RID: 2994
		public Agent OwnerAgent;

		// Token: 0x04000BB3 RID: 2995
		public string FireAmmoId;

		// Token: 0x04000BB4 RID: 2996
		private bool _isParticleEnabled;
	}
}
