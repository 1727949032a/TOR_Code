using System;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002AA RID: 682
	public class Axis
	{
		// Token: 0x060016A7 RID: 5799 RVA: 0x000C8DE0 File Offset: 0x000C6FE0
		public Axis(float minInput, float maxInput, Func<float, float> outputFunction, Func<Target, float> parameterFunction, Func<Target, bool> activationFunction = null)
		{
			this._min = minInput;
			this._max = maxInput;
			this._range = maxInput - minInput;
			this._outputFunction = outputFunction;
			this._parameterFunction = parameterFunction;
			this._activationFunction = activationFunction;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x000C8E18 File Offset: 0x000C7018
		public float Evaluate(Target target)
		{
			float num = this._parameterFunction(target);
			this._input = num;
			float num2 = Math.Max(this._min, Math.Min(this._max, num));
			float num3 = ((this._range > 0f) ? ((num2 - this._min) / this._range) : 0f);
			float num4 = this._outputFunction(num3);
			float num5 = Math.Max(0f, Math.Min(1f, num4));
			this._result = num5;
			return num5;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000C8EAC File Offset: 0x000C70AC
		public bool IsActive(Target target)
		{
			bool flag = this._activationFunction == null;
			return flag || this._activationFunction(target);
		}

		// Token: 0x04000C5C RID: 3164
		private float _min;

		// Token: 0x04000C5D RID: 3165
		private float _max;

		// Token: 0x04000C5E RID: 3166
		private float _result;

		// Token: 0x04000C5F RID: 3167
		private float _input;

		// Token: 0x04000C60 RID: 3168
		private readonly Func<float, float> _outputFunction;

		// Token: 0x04000C61 RID: 3169
		private readonly Func<Target, float> _parameterFunction;

		// Token: 0x04000C62 RID: 3170
		private readonly float _range;

		// Token: 0x04000C63 RID: 3171
		private readonly Func<Target, bool> _activationFunction;
	}
}
