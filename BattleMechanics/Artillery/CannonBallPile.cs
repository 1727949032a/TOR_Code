using System;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Usables;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029F RID: 671
	public class CannonBallPile : SiegeMachineStonePile
	{
		// Token: 0x06001651 RID: 5713 RVA: 0x000C4B78 File Offset: 0x000C2D78
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			return TORTextHelper.GetTextObject("tor_cannonball_pile", "Cannonball Pile", false);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x000C4B9C File Offset: 0x000C2D9C
		public override TextObject GetDescriptionText(WeakGameEntity weakGameEntity)
		{
			return TORTextHelper.GetTextObject("tor_cannonball_pile", "Cannonball Pile", false);
		}
	}
}
