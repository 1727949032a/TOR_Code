using System;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002B2 RID: 690
	public static class ScoringFunctions
	{
		// Token: 0x060016CA RID: 5834 RVA: 0x000C9718 File Offset: 0x000C7918
		public static Func<float, float> Logistic(float mid = 0f, float L = 1f, float k = 10f, float m = 1f)
		{
			return (float x) => (float)((double)L / (1.0 + (double)m * Math.Pow(2.718281828459045, (double)(-(double)k * (x - mid)))));
		}
	}
}
