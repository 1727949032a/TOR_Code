using System;
using System.Xml.Serialization;

namespace TOR_Core.Items
{
	// Token: 0x020000B5 RID: 181
	[Serializable]
	public class WeaponParticlePreset : IEquatable<WeaponParticlePreset>
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0002A2FC File Offset: 0x000284FC
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0002A304 File Offset: 0x00028504
		[XmlAttribute]
		public string ParticlePrefab { get; set; } = "invalid";

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0002A30D File Offset: 0x0002850D
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0002A315 File Offset: 0x00028515
		[XmlAttribute]
		public bool IsUniqueSingleCopy { get; set; } = false;

		// Token: 0x06000521 RID: 1313 RVA: 0x0002A33C File Offset: 0x0002853C
		public bool Equals(WeaponParticlePreset other)
		{
			bool flag = other == null;
			return !flag && this.ParticlePrefab == other.ParticlePrefab && this.IsUniqueSingleCopy == other.IsUniqueSingleCopy;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0002A384 File Offset: 0x00028584
		public override bool Equals(object obj)
		{
			return this.Equals(obj as WeaponParticlePreset);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0002A3A4 File Offset: 0x000285A4
		public override int GetHashCode()
		{
			return new ValueTuple<string, bool>(this.ParticlePrefab, this.IsUniqueSingleCopy).GetHashCode();
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002A3D8 File Offset: 0x000285D8
		public static bool operator ==(WeaponParticlePreset left, WeaponParticlePreset right)
		{
			bool flag = left == right;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = left == null || right == null;
				flag2 = !flag3 && left.Equals(right);
			}
			return flag2;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0002A410 File Offset: 0x00028610
		public static bool operator !=(WeaponParticlePreset left, WeaponParticlePreset right)
		{
			return !(left == right);
		}
	}
}
