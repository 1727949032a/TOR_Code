using System;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.SFX
{
	// Token: 0x02000282 RID: 642
	public class TORSimpleObjectAnimator : ScriptComponentBehavior
	{
		// Token: 0x06001588 RID: 5512 RVA: 0x000BE751 File Offset: 0x000BC951
		protected override void OnInit()
		{
			base.OnInit();
			this.Init();
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x000BE764 File Offset: 0x000BC964
		protected override void OnEditorInit()
		{
			base.OnInit();
			bool flag = this.AnimationName == null;
			if (flag)
			{
				this.AnimationName = "";
			}
			this.Init();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x000BE798 File Offset: 0x000BC998
		private void Init()
		{
			bool flag = this.AnimationName != "";
			if (flag)
			{
				this._entityBody = base.GameEntity;
				bool flag2 = this._entityBody == null;
				if (flag2)
				{
					TORCommon.Say("no body");
				}
				else
				{
					this._skeleton = this._entityBody.Skeleton;
					bool flag3 = this._skeleton == null;
					if (flag3)
					{
						TORCommon.Say("no skeleton");
					}
					else
					{
						this._skeleton.SetAnimationAtChannel(this.AnimationName, 0, 1f, 0f, 0f);
						this._skeleton.SetAgentActionChannel(0, in ActionIndexCache.act_none, 0f, 0f, false, 0f);
						this._init = true;
					}
				}
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x000BE864 File Offset: 0x000BCA64
		protected override void OnEditorTick(float dt)
		{
			bool flag = !this._init;
			if (flag)
			{
				this.Init();
			}
			bool flag2 = this._skeleton == null;
			if (!flag2)
			{
				bool flag3 = this.AnimationName != this._skeleton.GetAnimationAtChannel(0);
				if (flag3)
				{
					this.Init();
				}
			}
		}

		// Token: 0x04000B84 RID: 2948
		public string AnimationName = "";

		// Token: 0x04000B85 RID: 2949
		private WeakGameEntity _entityBody;

		// Token: 0x04000B86 RID: 2950
		private Skeleton _skeleton;

		// Token: 0x04000B87 RID: 2951
		private bool _init;
	}
}
