using System;
using TaleWorlds.Engine;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.Extensions
{
	// Token: 0x02000176 RID: 374
	public static class DebugMethods
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x00067CF4 File Offset: 0x00065EF4
		public static void DebugRender(this Target target, float time = 30f, float size = 2f)
		{
			bool flag = target.TacticalPosition != null;
			if (flag)
			{
				MBDebug.RenderDebugText3D(target.TacticalPosition.Position.GetGroundVec3MT(), target.UtilityValue.ToString(), uint.MaxValue, 0, 0, time);
				MBDebug.RenderDebugSphere(target.TacticalPosition.Position.GetGroundVec3MT(), size, uint.MaxValue, false, time);
				MBDebug.RenderDebugDirectionArrow(target.TacticalPosition.Position.GetGroundVec3MT(), target.TacticalPosition.Direction.ToVec3(0f), uint.MaxValue, false);
			}
		}
	}
}
