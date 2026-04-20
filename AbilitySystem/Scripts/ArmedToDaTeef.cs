using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000302 RID: 770
	public class ArmedToDaTeef : CareerAbilityScript
	{
		// Token: 0x060019FE RID: 6654 RVA: 0x000D901C File Offset: 0x000D721C
		protected override List<TriggeredEffect> GetEffectsToTrigger()
		{
			List<TriggeredEffect> effectsToTrigger = base.GetEffectsToTrigger();
			bool flag = base.CasterAgent == null || base.CasterAgent.GetHero() == null;
			List<TriggeredEffect> list;
			if (flag)
			{
				list = effectsToTrigger;
			}
			else
			{
				Hero hero = base.CasterAgent.GetHero();
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo == null || string.IsNullOrEmpty(extendedInfo.CareerID);
				if (flag2)
				{
					list = effectsToTrigger;
				}
				else
				{
					CareerObject career = hero.GetCareer();
					bool flag3 = career == null;
					if (flag3)
					{
						list = effectsToTrigger;
					}
					else
					{
						bool isEmpty = base.CasterAgent.WieldedWeapon.IsEmpty;
						if (isEmpty)
						{
							list = effectsToTrigger;
						}
						else
						{
							bool flag4 = base.CasterAgent.WieldedWeapon.CurrentUsageItem.RelevantSkill == DefaultSkills.Polearm;
							if (flag4)
							{
								TriggeredEffectTemplate triggeredEffectTemplate = (TriggeredEffectTemplate)TriggeredEffectManager.GetTemplateWithId("armed_to_da_teef_dismount").Clone("armed_to_da_teef_dismount*cloned*" + base.CasterAgent.Index.ToString());
								TriggeredEffect triggeredEffect = new TriggeredEffect(triggeredEffectTemplate, false);
								MBList<Agent> mblist = new MBList<Agent>();
								MBList<Agent> mblist2 = Mission.Current.GetNearbyEnemyAgents(base.CurrentGlobalPosition.AsVec2, 4f, base.CasterAgent.Team.GetEnemyTeams().FirstOrDefault<Team>(), mblist).WhereQ((Agent x) => x.HasMount).ToMBList<Agent>();
								triggeredEffect.Trigger(base.CurrentGlobalPosition, Vec3.Up, base.CasterAgent, null, mblist2, -1);
							}
							bool flag5 = Hero.MainHero.HasCareerChoice("GetToDaChoppasKeystone");
							if (flag5)
							{
								string text = "get_to_da_choppas_buff";
								TriggeredEffectTemplate triggeredEffectTemplate2 = (TriggeredEffectTemplate)TriggeredEffectManager.GetTemplateWithId(text).Clone(text + "*cloned*" + base.CasterAgent.Index.ToString());
								effectsToTrigger.Add(new TriggeredEffect(triggeredEffectTemplate2, false));
							}
							list = effectsToTrigger;
						}
					}
				}
			}
			return list;
		}
	}
}
