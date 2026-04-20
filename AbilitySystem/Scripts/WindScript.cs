using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000321 RID: 801
	public class WindScript : AbilityScript
	{
		// Token: 0x06001A6B RID: 6763 RVA: 0x000DC0B4 File Offset: 0x000DA2B4
		protected override MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			MatrixFrame nextGlobalFrame = base.GetNextGlobalFrame(oldFrame, dt);
			float groundHeightAtPosition;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				groundHeightAtPosition = Mission.Current.Scene.GetGroundHeightAtPosition(nextGlobalFrame.origin, BodyFlags.CommonCollisionExcludeFlags);
			}
			nextGlobalFrame.origin.z = groundHeightAtPosition + base.Ability.Template.Radius / 2f;
			return nextGlobalFrame;
		}
	}
}
