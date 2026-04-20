using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TOR_Core.AbilitySystem.CrossHairs;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x02000326 RID: 806
	public abstract class AbilityCrosshair : IDisposable, ICrosshair
	{
		// Token: 0x06001A81 RID: 6785 RVA: 0x000DD0C8 File Offset: 0x000DB2C8
		public AbilityCrosshair(AbilityTemplate template)
		{
			this._template = template;
			this.CrosshairType = template.CrosshairType;
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x000DD1B2 File Offset: 0x000DB3B2
		public virtual void Tick()
		{
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x000DD1B5 File Offset: 0x000DB3B5
		public virtual void Show()
		{
			this.IsVisible = true;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000DD1C0 File Offset: 0x000DB3C0
		public virtual void Hide()
		{
			this.IsVisible = false;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x000DD1CB File Offset: 0x000DB3CB
		public virtual void Dispose()
		{
			this._crosshair.FadeOut(3f, true);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000DD1E0 File Offset: 0x000DB3E0
		protected virtual void AddLight(int amount = 1)
		{
			bool flag = amount > 0;
			if (flag)
			{
				for (int i = 0; i < amount; i++)
				{
					Light light = Light.CreatePointLight(this._template.TargetCapturingRadius);
					light.Intensity = 1000f;
					light.Radius = this._template.TargetCapturingRadius * 2f;
					light.SetShadowType(Light.ShadowType.DynamicShadow);
					light.SetVisibility(true);
					GameEntity gameEntity = GameEntity.CreateEmpty(this._mission.Scene, true, true, true);
					bool flag2 = i == 0;
					MatrixFrame matrixFrame;
					if (flag2)
					{
						Mat3 mat = Mat3.Identity;
						Vec3 vec = new Vec3(0f, 0f, 2f, -1f);
						matrixFrame = new MatrixFrame(in mat, in vec);
					}
					else
					{
						Mat3 mat = Mat3.Identity;
						Vec3 vec = new Vec3(0f, (float)(i + 2), 2f, -1f);
						matrixFrame = new MatrixFrame(in mat, in vec);
					}
					gameEntity.SetFrame(ref matrixFrame, true);
					gameEntity.AddLight(light);
					this._crosshair.AddChild(gameEntity, false);
				}
			}
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000DD2F8 File Offset: 0x000DB4F8
		protected void InitializeColors()
		{
			this.colors = new List<Color>();
			float num = 0.255f;
			float num2 = 0f;
			float num3;
			for (num3 = 0f; num3 < 0.254f; num3 += 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
			for (num = 0.254f; num > 0.001f; num -= 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
			for (num2 = 0f; num2 < 0.254f; num2 += 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
			for (num3 = 0.254f; num3 > 0.001f; num3 -= 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
			for (num = 0f; num < 0.254f; num += 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
			for (num2 = 0.254f; num2 > 0.001f; num2 -= 0.001f)
			{
				this.colors.Add(new Color(num, num3, num2, 1f));
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000DD478 File Offset: 0x000DB678
		protected void ChangeColor()
		{
			bool flag = this._currentIndex < this.colors.Count - 1;
			if (flag)
			{
				this._currentIndex++;
			}
			else
			{
				this._currentIndex = 0;
			}
			this._crosshair.SetFactorColor(this.colors[this._currentIndex].ToUnsignedInteger());
			foreach (GameEntity gameEntity in this._crosshair.GetChildren())
			{
				bool flag2 = gameEntity != null && gameEntity.GetLight() != null;
				if (flag2)
				{
					gameEntity.GetLight().LightColor = this.colors[this._currentIndex].ToVec3();
				}
			}
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000DD568 File Offset: 0x000DB768
		protected void Rotate()
		{
			this._currentFrame = this._crosshair.GetFrame();
			this._currentFrame.rotation.RotateAboutUp(-0.001f);
			this._crosshair.SetFrame(ref this._currentFrame, true);
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x000DD5A8 File Offset: 0x000DB7A8
		// (set) Token: 0x06001A8B RID: 6795 RVA: 0x000DD5C8 File Offset: 0x000DB7C8
		public virtual bool IsVisible
		{
			get
			{
				return this._crosshair.IsVisibleIncludeParents();
			}
			protected set
			{
				this._crosshair.SetVisibilityExcludeParents(value);
				foreach (GameEntity gameEntity in this._crosshair.GetChildren())
				{
					gameEntity.SetVisibilityExcludeParents(value);
				}
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x000DD630 File Offset: 0x000DB830
		// (set) Token: 0x06001A8D RID: 6797 RVA: 0x000DD650 File Offset: 0x000DB850
		public Vec3 Position
		{
			get
			{
				return this._crosshair.GlobalPosition;
			}
			protected set
			{
				MatrixFrame frame = this._crosshair.GetFrame();
				frame.origin = value;
				this._crosshair.SetFrame(ref frame, true);
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x000DD681 File Offset: 0x000DB881
		// (set) Token: 0x06001A8F RID: 6799 RVA: 0x000DD694 File Offset: 0x000DB894
		public Mat3 Rotation
		{
			get
			{
				return this._crosshair.GetFrame().rotation;
			}
			protected set
			{
				MatrixFrame frame = this._crosshair.GetFrame();
				frame.rotation = value;
				Vec3 vec = new Vec3(this._template.TargetCapturingRadius * 2f, this._template.TargetCapturingRadius * 2f, 1f, -1f);
				frame.Scale(in vec);
				this._crosshair.SetFrame(ref frame, true);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x000DD701 File Offset: 0x000DB901
		// (set) Token: 0x06001A91 RID: 6801 RVA: 0x000DD70E File Offset: 0x000DB90E
		public MatrixFrame Frame
		{
			get
			{
				return this._crosshair.GetFrame();
			}
			protected set
			{
				this._crosshair.SetFrame(ref value, true);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x000DD720 File Offset: 0x000DB920
		public CrosshairType CrosshairType { get; }

		// Token: 0x04000E47 RID: 3655
		protected int _currentIndex;

		// Token: 0x04000E48 RID: 3656
		protected uint? friendColor = new uint?(new Color(0f, 0.255f, 0f, 1f).ToUnsignedInteger());

		// Token: 0x04000E49 RID: 3657
		protected uint? enemyColor = new uint?(new Color(0.255f, 0f, 0f, 1f).ToUnsignedInteger());

		// Token: 0x04000E4A RID: 3658
		protected uint? colorLess = new uint?(new Color(0f, 0f, 0f, 0f).ToUnsignedInteger());

		// Token: 0x04000E4B RID: 3659
		protected List<Color> colors;

		// Token: 0x04000E4C RID: 3660
		protected List<uint> _colors;

		// Token: 0x04000E4D RID: 3661
		protected MatrixFrame _currentFrame;

		// Token: 0x04000E4E RID: 3662
		protected AbilityTemplate _template;

		// Token: 0x04000E4F RID: 3663
		protected GameEntity _crosshair = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);

		// Token: 0x04000E50 RID: 3664
		protected Mission _mission = Mission.Current;

		// Token: 0x04000E51 RID: 3665
		protected MissionScreen _missionScreen = ScreenManager.TopScreen as MissionScreen;

		// Token: 0x04000E52 RID: 3666
		protected Agent _caster = Agent.Main;
	}
}
