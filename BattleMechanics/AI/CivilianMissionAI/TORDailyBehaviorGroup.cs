using System;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.CivilianMissionAI
{
	// Token: 0x020002B5 RID: 693
	public class TORDailyBehaviorGroup : AgentBehaviorGroup
	{
		// Token: 0x060016DE RID: 5854 RVA: 0x000CA020 File Offset: 0x000C8220
		public TORDailyBehaviorGroup(AgentNavigator navigator, Mission mission)
			: base(navigator, mission)
		{
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000CA02C File Offset: 0x000C822C
		public override void Tick(float dt, bool isSimulation)
		{
			bool flag = base.ScriptedBehavior != null;
			if (flag)
			{
				bool flag2 = !base.ScriptedBehavior.IsActive;
				if (flag2)
				{
					base.DisableAllBehaviors();
					base.ScriptedBehavior.IsActive = true;
				}
			}
			else
			{
				bool flag3 = this.CheckBehaviorTimer == null || this.CheckBehaviorTimer.Check(base.Mission.CurrentTime);
				if (flag3)
				{
					this.Think(isSimulation);
				}
			}
			this.TickActiveBehaviors(dt, isSimulation);
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000CA0AC File Offset: 0x000C82AC
		public override void ConversationTick()
		{
			foreach (AgentBehavior agentBehavior in this.Behaviors)
			{
				bool isActive = agentBehavior.IsActive;
				if (isActive)
				{
					agentBehavior.ConversationTick();
				}
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x000CA110 File Offset: 0x000C8310
		private void Think(bool isSimulation)
		{
			float num = 0f;
			float[] array = new float[this.Behaviors.Count];
			for (int i = 0; i < this.Behaviors.Count; i++)
			{
				array[i] = this.Behaviors[i].GetAvailability(isSimulation);
				num += array[i];
			}
			bool flag = num > 0f;
			if (flag)
			{
				float num2 = MBRandom.RandomFloat * num;
				int j = 0;
				while (j < array.Length)
				{
					float num3 = array[j];
					num2 -= num3;
					bool flag2 = num2 < 0f;
					if (flag2)
					{
						bool flag3 = !this.Behaviors[j].IsActive;
						if (flag3)
						{
							base.DisableAllBehaviors();
							this.Behaviors[j].IsActive = true;
							this.CheckBehaviorTime = this.Behaviors[j].CheckTime;
							this.SetCheckBehaviorTimer(this.CheckBehaviorTime);
							break;
						}
						break;
					}
					else
					{
						j++;
					}
				}
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000CA228 File Offset: 0x000C8428
		private void TickActiveBehaviors(float dt, bool isSimulation)
		{
			foreach (AgentBehavior agentBehavior in this.Behaviors)
			{
				bool isActive = agentBehavior.IsActive;
				if (isActive)
				{
					agentBehavior.Tick(dt, isSimulation);
				}
			}
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000CA290 File Offset: 0x000C8490
		private void SetCheckBehaviorTimer(float time)
		{
			bool flag = this.CheckBehaviorTimer == null;
			if (flag)
			{
				this.CheckBehaviorTimer = new Timer(base.Mission.CurrentTime, time, true);
			}
			else
			{
				this.CheckBehaviorTimer.Reset(base.Mission.CurrentTime, time);
			}
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000CA2E0 File Offset: 0x000C84E0
		public override float GetScore(bool isSimulation)
		{
			return 0.5f;
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000CA2F8 File Offset: 0x000C84F8
		public override void OnAgentRemoved(Agent agent)
		{
			foreach (AgentBehavior agentBehavior in this.Behaviors)
			{
				bool isActive = agentBehavior.IsActive;
				if (isActive)
				{
					agentBehavior.OnAgentRemoved(agent);
				}
			}
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000CA360 File Offset: 0x000C8560
		protected override void OnActivate()
		{
			this.Navigator.SetItemsVisibility(true);
			this.Navigator.SetSpecialItem();
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x000CA37C File Offset: 0x000C857C
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this.CheckBehaviorTimer = null;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000CA390 File Offset: 0x000C8590
		public override void ForceThink(float inSeconds)
		{
			bool flag = MathF.Abs(inSeconds) < float.Epsilon;
			if (flag)
			{
				this.Think(false);
			}
			else
			{
				this.SetCheckBehaviorTimer(inSeconds);
			}
		}
	}
}
