using System;
using TaleWorlds.Engine;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000318 RID: 792
	public class RedFuryScript : CareerAbilityScript
	{
		// Token: 0x06001A43 RID: 6723 RVA: 0x000DAEB3 File Offset: 0x000D90B3
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x000DAEBF File Offset: 0x000D90BF
		protected override void OnBeforeRemoved(int removeReason)
		{
		}
	}
}
