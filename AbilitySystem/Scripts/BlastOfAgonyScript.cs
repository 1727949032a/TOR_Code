using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000308 RID: 776
	public class BlastOfAgonyScript : CareerAbilityMissleScript
	{
		// Token: 0x06001A0D RID: 6669 RVA: 0x000D97D8 File Offset: 0x000D79D8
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

		// Token: 0x06001A0E RID: 6670 RVA: 0x000D9858 File Offset: 0x000D7A58
		protected override void HandleCollision(Vec3 position, Vec3 normal)
		{
			bool flag = Agent.Main == null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("WitchSightKeystone");
				if (flag2)
				{
					MBList<Agent> nearbyEnemyAgents = Mission.Current.GetNearbyEnemyAgents(position.AsVec2, this._radius, base.CasterAgent.Team, new MBList<Agent>());
					float maxWindsOfMagic = Hero.MainHero.GetExtendedInfo().MaxWindsOfMagic;
					float num = maxWindsOfMagic * 0.025f;
					Hero.MainHero.AddCustomResource("WindsOfMagic", num);
				}
				base.HandleCollision(position, normal);
			}
		}

		// Token: 0x04000E13 RID: 3603
		private float _radius;
	}
}
