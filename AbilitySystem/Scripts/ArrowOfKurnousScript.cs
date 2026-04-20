using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000304 RID: 772
	public class ArrowOfKurnousScript : CareerAbilityMissleScript
	{
		// Token: 0x06001A06 RID: 6662 RVA: 0x000D95FC File Offset: 0x000D77FC
		protected override void OnInit()
		{
			base.OnInit();
			List<TriggeredEffect> effectsToTrigger = this.GetEffectsToTrigger();
			float num = 0f;
			foreach (TriggeredEffect triggeredEffect in effectsToTrigger)
			{
				bool flag = triggeredEffect.EffectRadius > num;
				if (flag)
				{
					num = triggeredEffect.EffectRadius;
				}
			}
			this._radius = num;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x000D967C File Offset: 0x000D787C
		protected override void HandleCollision(Vec3 position, Vec3 normal)
		{
			bool flag = Agent.Main == null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("HailOfArrowsKeystone");
				if (flag2)
				{
					MBList<Agent> nearbyEnemyAgents = Mission.Current.GetNearbyEnemyAgents(position.AsVec2, this._radius, base.CasterAgent.Team, new MBList<Agent>());
					int num = 4 * nearbyEnemyAgents.Count;
					Agent.Main.ApplyStatusEffect("arrow_of_kurnous_buff_rel", Agent.Main, (float)num, true, false, false, -1);
				}
				base.HandleCollision(position, normal);
			}
		}

		// Token: 0x04000E11 RID: 3601
		private float _radius;
	}
}
