using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000275 RID: 629
	public class SpellbreakerRuneScript : ITriggeredScript
	{
		// Token: 0x0600151A RID: 5402 RVA: 0x000BC070 File Offset: 0x000BA270
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			TriggeredEffectTemplate templateWithId = TriggeredEffectManager.GetTemplateWithId("rune_of_spellbreaking");
			bool flag = templateWithId == null;
			if (!flag)
			{
				int damageAmount = templateWithId.DamageAmount;
				foreach (Agent agent in triggeredAgents)
				{
					bool isPlayerAlly = agent.Team.IsPlayerAlly;
					if (isPlayerAlly)
					{
						StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
						component.RemoveStatusEffect("", StatusEffectComponent.EffectFlag.Enemy);
					}
					bool flag2 = !agent.IsSpellCaster();
					if (!flag2)
					{
						agent.GetHero().AddWindsOfMagic((float)(-(float)damageAmount));
					}
				}
				bool flag3 = Agent.Main == triggeredByAgent && Agent.Main.HasAttribute("WisdomThungni");
				if (flag3)
				{
					IEnumerable<Agent> enumerable = Mission.Current.AllAgents.WhereQ((Agent x) => x.IsSpellCaster() && !x.GetHero().CharacterObject.IsRunesmith());
					foreach (Agent agent2 in enumerable)
					{
						AbilityComponent component2 = agent2.GetComponent<AbilityComponent>();
						bool flag4 = component2 == null;
						if (flag4)
						{
							break;
						}
						foreach (Ability ability in component2.KnownAbilitySystem)
						{
							ability.SetCoolDown(ability.Template.CoolDown);
						}
					}
				}
			}
		}
	}
}
