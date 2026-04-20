using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.BattleMechanics.SFX
{
	// Token: 0x02000281 RID: 641
	public class TORLightDampener : ScriptComponentBehavior
	{
		// Token: 0x06001581 RID: 5505 RVA: 0x000BE479 File Offset: 0x000BC679
		protected override void OnInit()
		{
			base.OnInit();
			this.Init();
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x000BE48A File Offset: 0x000BC68A
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this.Init();
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000BE49C File Offset: 0x000BC69C
		private void Init()
		{
			this._fadeOutBegin = this.Duration - this.FadeOutDuration;
			this._light = base.GameEntity.GetLight();
			this._light.Intensity = this.BeginIntensity;
			this._init = true;
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x000BE4F7 File Offset: 0x000BC6F7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x000BE504 File Offset: 0x000BC704
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			bool flag = !this._init;
			if (!flag)
			{
				this._timer += dt;
				bool flag2 = this._timer <= this.FadeInDuration;
				if (flag2)
				{
					this._currentIntensity += this.FadeInIntenisityChange * dt;
				}
				bool flag3 = this._timer >= this._fadeOutBegin;
				if (flag3)
				{
					this._currentIntensity -= this.FadeOutIntensityChange * dt;
				}
				bool flag4 = this._timer >= this.Duration;
				if (flag4)
				{
					this._timer = 0f;
					this._currentIntensity = this.BeginIntensity;
					this._passedFadeIn = false;
				}
				MathF.Clamp(this._currentIntensity, 0f, this.MaximumIntensity);
				this._light.Intensity = this._currentIntensity;
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000BE5F0 File Offset: 0x000BC7F0
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			bool flag = !this._init;
			if (!flag)
			{
				this._timer += dt;
				bool flag2 = this._timer <= this.FadeInDuration && !this._passedFadeIn;
				if (flag2)
				{
					this._currentIntensity += this.FadeInIntenisityChange * dt;
				}
				else
				{
					this._passedFadeIn = true;
				}
				bool flag3 = this._timer >= this._fadeOutBegin;
				if (flag3)
				{
					this._currentIntensity -= this.FadeOutIntensityChange * dt;
				}
				bool flag4 = this._timer >= this.Duration;
				if (flag4)
				{
					this._timer = 0f;
					this._currentIntensity = this.BeginIntensity;
					this._passedFadeIn = false;
				}
				MathF.Clamp(this._currentIntensity, 0f, this.MaximumIntensity);
				this._light.Intensity = this._currentIntensity;
			}
		}

		// Token: 0x04000B77 RID: 2935
		public float Duration = 9f;

		// Token: 0x04000B78 RID: 2936
		public float FadeInDuration = 3f;

		// Token: 0x04000B79 RID: 2937
		public float FadeOutDuration = 2f;

		// Token: 0x04000B7A RID: 2938
		public float FadeInIntenisityChange = 500f;

		// Token: 0x04000B7B RID: 2939
		public float FadeOutIntensityChange = 1200f;

		// Token: 0x04000B7C RID: 2940
		public float BeginIntensity = 0f;

		// Token: 0x04000B7D RID: 2941
		public float MaximumIntensity = 2000f;

		// Token: 0x04000B7E RID: 2942
		private bool _init;

		// Token: 0x04000B7F RID: 2943
		private bool _passedFadeIn;

		// Token: 0x04000B80 RID: 2944
		private float _timer;

		// Token: 0x04000B81 RID: 2945
		private float _currentIntensity;

		// Token: 0x04000B82 RID: 2946
		private float _fadeOutBegin;

		// Token: 0x04000B83 RID: 2947
		private Light _light;
	}
}
