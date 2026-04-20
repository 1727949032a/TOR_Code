using System;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029D RID: 669
	public static class Ballistics
	{
		// Token: 0x0600163C RID: 5692 RVA: 0x000C4540 File Offset: 0x000C2740
		public static int GetLaunchVectorForProjectileToHitTarget(Vec3 startPosition, float speed, Vec3 targetPosition, out Vec3 lowSolution, out Vec3 highSolution)
		{
			lowSolution = Vec3.Zero;
			highSolution = Vec3.Zero;
			Vec3 vec = targetPosition - startPosition;
			Vec3 vec2 = new Vec3(vec.X, vec.Y, 0f, -1f);
			float length = vec2.Length;
			float num = speed * speed;
			float num2 = speed * speed * speed * speed;
			float z = vec.z;
			float num3 = 9.806f;
			float num4 = num2 - num3 * (num3 * length * length + 2f * z * num);
			bool flag = num4 < 0f;
			int num5;
			if (flag)
			{
				num5 = 0;
			}
			else
			{
				num4 = Mathf.Sqrt(num4);
				float num6 = Mathf.Atan2(num - num4, num3 * length);
				float num7 = Mathf.Atan2(num + num4, num3 * length);
				int num8 = ((num6 != num7) ? 2 : 1);
				Vec3 vec3 = vec2.NormalizedCopy();
				lowSolution = vec3 * Mathf.Cos(num6) * speed + Vec3.Up * Mathf.Sin(num6) * speed;
				bool flag2 = num8 > 1;
				if (flag2)
				{
					highSolution = vec3 * Mathf.Cos(num7) * speed + Vec3.Up * Mathf.Sin(num7) * speed;
				}
				num5 = num8;
			}
			return num5;
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x000C46A0 File Offset: 0x000C28A0
		public static float GetMaximumRange(float speed, float height_diff)
		{
			float num = 0.7853982f;
			float num2 = Mathf.Cos(num);
			float num3 = Mathf.Sin(num);
			float num4 = 9.806f;
			return speed * num2 / num4 * (speed * num3 + Mathf.Sqrt(speed * speed * num3 * num3 + 2f * num4 * height_diff));
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000C46F4 File Offset: 0x000C28F4
		public static float GetTimeOfProjectileFlight(float velocity, float angle, float distance)
		{
			return distance / (velocity * Mathf.Cos(angle));
		}
	}
}
