using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000301 RID: 769
	public class ArcaneConduit : CareerAbilityScript
	{
		// Token: 0x060019FB RID: 6651 RVA: 0x000D8DEC File Offset: 0x000D6FEC
		protected override void OnAfterTick(float dt)
		{
			base.OnAfterTick(dt);
			bool flag = !this._init;
			if (flag)
			{
				this._init = true;
				this.Init();
			}
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x000D8E20 File Offset: 0x000D7020
		private void Init()
		{
			List<TriggeredEffect> effectsToTrigger = this.GetEffectsToTrigger();
			bool flag = Hero.MainHero.HasCareerChoice("CollegeOrdersKeystone");
			if (flag)
			{
				List<Agent> list = Mission.Current.Agents.Where((Agent x) => x.IsHero).ToList<Agent>();
				foreach (Agent agent in list)
				{
					bool flag2 = !agent.BelongsToMainParty() && !agent.IsSpellCaster();
					if (!flag2)
					{
						foreach (TriggeredEffect triggeredEffect in effectsToTrigger)
						{
							foreach (string text in triggeredEffect.StatusEffects)
							{
								agent.ApplyStatusEffect(text, Agent.Main, triggeredEffect.ImbuedStatusEffectDuration, true, false, false, -1);
							}
						}
					}
				}
			}
			bool flag3 = Hero.MainHero.HasCareerChoice("ArcaneKnowledgeKeystone");
			if (flag3)
			{
				AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
				bool flag4 = component != null;
				if (flag4)
				{
					List<Ability> knownAbilitySystem = component.KnownAbilitySystem;
					foreach (Ability ability in knownAbilitySystem)
					{
						bool flag5 = ability == base.Ability;
						if (!flag5)
						{
							ability.SetCoolDown(0);
						}
					}
				}
			}
		}

		// Token: 0x04000E08 RID: 3592
		private bool _init;
	}
}
