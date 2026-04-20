using System;
using TaleWorlds.Engine;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200030D RID: 781
	public class DoomSeekingScript : CareerAbilityScript
	{
		// Token: 0x06001A1D RID: 6685 RVA: 0x000D9BEC File Offset: 0x000D7DEC
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000D9BF8 File Offset: 0x000D7DF8
		protected override void OnBeforeRemoved(int removeReason)
		{
		}
	}
}
