using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002AF RID: 687
	public static class CommonAIFunctions
	{
		// Token: 0x060016C2 RID: 5826 RVA: 0x000C9518 File Offset: 0x000C7718
		public static Agent GetRandomAgent(Formation targetFormation)
		{
			Agent agent = ((targetFormation != null) ? targetFormation.GetMedianAgent(true, false, targetFormation.GetAveragePositionOfUnits(true, false)) : null);
			bool flag = agent == null;
			Agent agent2;
			if (flag)
			{
				agent2 = null;
			}
			else
			{
				Vec3 vec = agent.Position;
				Vec2 estimatedDirection = targetFormation.QuerySystem.EstimatedDirection;
				Vec2 vec2 = estimatedDirection.RightVec();
				vec += estimatedDirection.ToVec3(0f) * (float)(CommonAIFunctions._random.NextDouble() * (double)targetFormation.Depth - (double)(targetFormation.Depth / 2f));
				float num = targetFormation.Width * 0.9f;
				agent2 = targetFormation.GetMedianAgent(true, false, (vec + vec2.ToVec3(0f) * (float)(CommonAIFunctions._random.NextDouble() * (double)num - (double)(num / 2f))).AsVec2);
			}
			return agent2;
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000C95F8 File Offset: 0x000C77F8
		public static bool HasLineOfSight(Vec3 from, Vec3 to, float atLeast = 70f)
		{
			float num = from.Distance(to);
			float num2;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				Vec3 vec;
				WeakGameEntity weakGameEntity;
				Mission.Current.Scene.RayCastForClosestEntityOrTerrain(from, to, out num2, out vec, out weakGameEntity, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags);
			}
			bool flag = float.IsNaN(num2);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				float num3 = Math.Min(atLeast, Math.Max(0f, num - 0.3f));
				bool flag3 = Math.Abs(num2 - num) <= 0.3f;
				flag2 = flag3 && num2 >= num3;
			}
			return flag2;
		}

		// Token: 0x04000C67 RID: 3175
		private static readonly Random _random = new Random();
	}
}
