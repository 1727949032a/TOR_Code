using System;
using NLog;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002B3 RID: 691
	public class Target : Threat
	{
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x000C9758 File Offset: 0x000C7958
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x000C9760 File Offset: 0x000C7960
		public float UtilityValue
		{
			get
			{
				return this.ThreatValue;
			}
			set
			{
				this.ThreatValue = value;
			}
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000C976C File Offset: 0x000C796C
		public Vec3 GetPosition()
		{
			Vec3 vec;
			try
			{
				bool flag = this.TargetableObject != null;
				if (flag)
				{
					vec = (this.TargetableObject.GetTargetEntity().GlobalBoxMax + this.TargetableObject.GetTargetEntity().GlobalBoxMin) * 0.5f;
				}
				else
				{
					bool flag2 = this.Agent != null;
					if (flag2)
					{
						vec = this.Agent.CollisionCapsuleCenter;
					}
					else
					{
						bool flag3 = this.Formation != null;
						if (flag3)
						{
							Agent medianAgent = this.Formation.GetMedianAgent(false, false, this.Formation.GetAveragePositionOfUnits(false, false));
							bool flag4 = medianAgent != null;
							if (flag4)
							{
								return medianAgent.Position;
							}
							bool flag5 = medianAgent == null;
							if (flag5)
							{
								TORCommon.Log("Null agent in TOR_Core.BattleMechanics.AI.Decision.Target.GetPosition(). ", LogLevel.Warn);
								return Vec3.Invalid;
							}
						}
						bool flag6 = this.SelectedWorldPosition != Vec3.Zero;
						if (flag6)
						{
							vec = this.SelectedWorldPosition;
						}
						else
						{
							bool flag7 = this.TacticalPosition != null;
							if (flag7)
							{
								vec = this.TacticalPosition.Position.GetGroundVec3MT();
							}
							else
							{
								vec = Vec3.Invalid;
							}
						}
					}
				}
			}
			catch (NullReferenceException)
			{
				TORCommon.Log("Null error in TOR_Core.BattleMechanics.AI.Decision.Target.GetPosition(). Suppressed.", LogLevel.Error);
				vec = Vec3.Invalid;
			}
			return vec;
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x000C98D0 File Offset: 0x000C7AD0
		public new Vec3 GetGlobalVelocity()
		{
			bool flag = this.Formation != null;
			Vec3 vec;
			if (flag)
			{
				vec = this.Formation.CachedCurrentVelocity.ToVec3(0f);
			}
			else
			{
				vec = base.GetGlobalVelocity();
			}
			return vec;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x000C9914 File Offset: 0x000C7B14
		public Vec3 GetPositionPrioritizeCalculated()
		{
			bool flag = this.SelectedWorldPosition != Vec3.Zero;
			Vec3 vec;
			if (flag)
			{
				vec = this.SelectedWorldPosition;
			}
			else
			{
				bool flag2 = this.TacticalPosition != null;
				if (flag2)
				{
					vec = this.TacticalPosition.Position.GetGroundVec3MT();
				}
				else
				{
					try
					{
						vec = this.Position;
					}
					catch (NullReferenceException)
					{
						TORCommon.Log("Null error in TOR_Core.BattleMechanics.AI.Decision.Target.GetPositionPrioritizeCalculated(). Suppressed.", LogLevel.Error);
						vec = Vec3.Invalid;
					}
				}
			}
			return vec;
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x000C9998 File Offset: 0x000C7B98
		// (set) Token: 0x060016D1 RID: 5841 RVA: 0x000C9A03 File Offset: 0x000C7C03
		public new Agent Agent
		{
			get
			{
				bool flag = this.Agent == null && this.Formation != null;
				Agent agent;
				if (flag)
				{
					agent = this.Formation.GetMedianAgent(false, false, (this.SelectedWorldPosition == Vec3.Zero) ? this.Formation.CurrentPosition : this.SelectedWorldPosition.AsVec2);
				}
				else
				{
					agent = this.Agent;
				}
				return agent;
			}
			set
			{
				this.Agent = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x000C9A0C File Offset: 0x000C7C0C
		public Vec3 Position
		{
			get
			{
				return this.GetPosition();
			}
		}

		// Token: 0x04000C68 RID: 3176
		public Vec3 SelectedWorldPosition = Vec3.Zero;

		// Token: 0x04000C69 RID: 3177
		public TacticalPosition TacticalPosition;
	}
}
