using System;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200030B RID: 779
	public class CareerAbilityMissleScript : CareerAbilityScript
	{
		// Token: 0x06001A14 RID: 6676 RVA: 0x000D998C File Offset: 0x000D7B8C
		protected override bool ShouldMove()
		{
			return true;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000D99A0 File Offset: 0x000D7BA0
		protected override MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			return oldFrame.Advance(base.Ability.Template.BaseMovementSpeed * dt);
		}
	}
}
