using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;

namespace TOR_Core.Items.WeaponHitScripts
{
	// Token: 0x020000D1 RID: 209
	public class KnightlyStrikeHitScript : BaseWeaponHitScript
	{
		// Token: 0x060005B4 RID: 1460 RVA: 0x0002E1F0 File Offset: 0x0002C3F0
		public override void OnHit(Agent attackingAgent, Agent attackedAgent, Blow blow, MissionWeapon missionWeapon, AttackCollisionData collisionData)
		{
			bool flag = blow.InflictedDamage <= 15;
			if (!flag)
			{
				StatusEffectComponent component = attackingAgent.GetComponent<StatusEffectComponent>();
				List<string> list = new List<string>();
				bool flag2 = component != null;
				if (flag2)
				{
					component.RemoveStatusEffect("knightly_strike", StatusEffectComponent.EffectFlag.Single);
					List<string> list2 = (from x in component.GetTemporaryAttributes(true)
						where x == "KnightlyStrike"
						select x).ToList<string>();
					list.AddRange(list2);
				}
				bool flag3 = list.Count > 0;
				if (!flag3)
				{
					ItemTraitAgentComponent component2 = attackingAgent.GetComponent<ItemTraitAgentComponent>();
					bool flag4 = component2 != null;
					if (flag4)
					{
						component2.RemoveTraitFromWieldedWeapon("ca_knightlystrike");
						component2.RemoveTraitFromWieldedWeapon("ca_knightlystrike_cleave");
						component2.RemoveTraitFromWieldedWeapon("ca_knightlystrike_extra_damage");
						component2.RemoveTraitFromWieldedWeapon("ca_knightlystrike_extra_armorpen");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_default");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_sigmar");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_ulric");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_taal");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_manaan");
						component2.RemoveTraitFromWieldedWeapon("ca_knight_religion_shallya");
					}
				}
			}
		}
	}
}
