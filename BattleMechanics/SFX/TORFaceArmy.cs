using System;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.SFX
{
	// Token: 0x02000280 RID: 640
	public class TORFaceArmy : ScriptComponentBehavior
	{
		// Token: 0x0600157C RID: 5500 RVA: 0x000BE324 File Offset: 0x000BC524
		private void Init()
		{
			Mission.TeamCollection teams = Mission.Current.Teams;
			Team team = teams.FirstOrDefault(delegate(Team x)
			{
				Agent leader = x.Leader;
				return ((leader != null) ? leader.Character.Culture.StringId.ToString() : null) == this.CultureId;
			});
			bool flag = team == null;
			if (!flag)
			{
				Team team2 = Mission.Current.GetEnemyTeamsOf(team).FirstOrDefault<Team>();
				bool flag2 = team2 == null;
				if (!flag2)
				{
					Vec3 groundVec3MT = team2.GetMedianPosition(team2.GetAveragePosition()).GetGroundVec3MT();
					Vec3 vec = groundVec3MT - base.GameEntity.GlobalPosition;
					Vec3 vec2 = vec.NormalizedCopy();
					Mat3 mat;
					if (!this.faceAllied)
					{
						vec = -vec2;
						mat = Mat3.CreateMat3WithForward(in vec);
					}
					else
					{
						mat = Mat3.CreateMat3WithForward(in vec2);
					}
					Mat3 mat2 = mat;
					Vec3 globalPosition = base.GameEntity.GlobalPosition;
					MatrixFrame matrixFrame = new MatrixFrame(in mat2, in globalPosition);
					base.GameEntity.SetGlobalFrame(in matrixFrame, true);
				}
			}
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x000BE408 File Offset: 0x000BC608
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			bool init = this._init;
			if (!init)
			{
				this.Init();
				this._init = true;
			}
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x000BE438 File Offset: 0x000BC638
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x04000B74 RID: 2932
		public bool faceAllied;

		// Token: 0x04000B75 RID: 2933
		public string CultureId;

		// Token: 0x04000B76 RID: 2934
		private bool _init;
	}
}
