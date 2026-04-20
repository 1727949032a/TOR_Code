using System;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000189 RID: 393
	public struct AgentPropertyContainer
	{
		// Token: 0x06000B48 RID: 2888 RVA: 0x0006CCBC File Offset: 0x0006AEBC
		public AgentPropertyContainer(float[] damageProportions, float[] damagePercentages, float[] resistancePercentages, float[] additionalDamagePercentages)
		{
			this.DamageProportions = damageProportions;
			this.DamagePercentages = damagePercentages;
			this.ResistancePercentages = resistancePercentages;
			this.AdditionalDamagePercentages = additionalDamagePercentages;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0006CCDC File Offset: 0x0006AEDC
		public static AgentPropertyContainer InitNew()
		{
			float[] array = new float[8];
			array[1] = 1f;
			float[] array2 = new float[8];
			float[] array3 = new float[8];
			float[] array4 = new float[8];
			return new AgentPropertyContainer(array, array2, array3, array4);
		}

		// Token: 0x0400080A RID: 2058
		public readonly float[] DamageProportions;

		// Token: 0x0400080B RID: 2059
		public readonly float[] DamagePercentages;

		// Token: 0x0400080C RID: 2060
		public readonly float[] ResistancePercentages;

		// Token: 0x0400080D RID: 2061
		public readonly float[] AdditionalDamagePercentages;
	}
}
