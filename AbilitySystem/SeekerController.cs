using System;
using TaleWorlds.Library;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002E9 RID: 745
	public class SeekerController
	{
		// Token: 0x06001900 RID: 6400 RVA: 0x000D5458 File Offset: 0x000D3658
		public SeekerController(Target target, SeekerParameters parameters)
		{
			this._target = new Target
			{
				Agent = target.Agent,
				Formation = target.Formation
			};
			this._prevError = Vec3.Zero;
			this._parameters = parameters;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000D54AC File Offset: 0x000D36AC
		public MatrixFrame CalculateRotatedFrame(MatrixFrame globalFrame, float dt)
		{
			bool flag = this.enabled && this._target != null && (this._target.Agent != null || (this._target.Formation != null && this._target.Formation.CountOfUnits > 0));
			if (flag)
			{
				Vec3 vec = globalFrame.origin + globalFrame.rotation.f.NormalizedCopy();
				Vec3 vec2 = this._target.GetPosition() - vec;
				bool flag2 = vec2.Length < this._parameters.DisableDistance;
				if (flag2)
				{
					this.enabled = false;
					return globalFrame;
				}
				bool flag3 = vec2.Length < this._parameters.MaxDistance && vec2.Length > this._parameters.MinDistance;
				if (flag3)
				{
					Vec3 vec3 = vec2 * this._parameters.Proportional + (vec2 - this._prevError) * this._parameters.Derivative;
					Vec3 vec4 = vec + vec3 * dt;
					Vec3 vec5 = vec4 - globalFrame.origin;
					Mat3 mat = Mat3.CreateMat3WithForward(in vec5);
					globalFrame.rotation = mat;
				}
				this._prevError = vec2;
			}
			return globalFrame;
		}

		// Token: 0x04000D87 RID: 3463
		private Target _target;

		// Token: 0x04000D88 RID: 3464
		private Vec3 _prevError;

		// Token: 0x04000D89 RID: 3465
		private SeekerParameters _parameters;

		// Token: 0x04000D8A RID: 3466
		private bool enabled = true;
	}
}
