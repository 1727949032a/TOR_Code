using System;
using System.Collections.Generic;
using System.Linq;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002AB RID: 683
	public static class AxisExtensions
	{
		// Token: 0x060016AA RID: 5802 RVA: 0x000C8EDC File Offset: 0x000C70DC
		public static float GeometricMean(this List<Axis> axes, Target target)
		{
			List<Axis> list = axes.FindAll((Axis axis) => axis.IsActive(target));
			List<float> list2 = list.Select((Axis axis) => axis.Evaluate(target)).ToList<float>();
			Target target2 = target;
			float num;
			if (list2.Any<float>())
			{
				num = (float)Math.Pow((double)list2.Aggregate((float a, float x) => a * x), 1.0 / (double)list.Count);
			}
			else
			{
				num = 0f;
			}
			return target2.UtilityValue = num;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000C8F84 File Offset: 0x000C7184
		public static double ArithmeticMean(this List<Axis> axes, Target target)
		{
			List<Axis> list = axes.FindAll((Axis axis) => axis.IsActive(target));
			List<float> list2 = list.Select((Axis axis) => axis.Evaluate(target)).ToList<float>();
			bool flag = !list2.Any<float>();
			double num;
			if (flag)
			{
				num = 0.0;
			}
			else
			{
				num = (double)(list2.Aggregate((float a, float x) => a + x) / (float)list.Count);
			}
			return num;
		}
	}
}
