using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000311 RID: 785
	public class ImpenetrableScript : CareerAbilityScript
	{
		// Token: 0x06001A24 RID: 6692 RVA: 0x000D9C34 File Offset: 0x000D7E34
		protected override void OnBeforeRemoved(int removeReason)
		{
			CareerPerkMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<CareerPerkMissionBehavior>();
			float num = missionBehavior.CareerMissionVariables[0];
			missionBehavior.CareerMissionVariables[0] = 0f;
			bool flag = Hero.MainHero.HasCareerChoice("GromrilArmorKeystone") && Agent.Main != null && num > 0f;
			if (flag)
			{
				int num2 = 0;
				while ((float)num2 < num)
				{
					Agent.Main.ApplyStatusEffect("impenetrable_res_buff", Agent.Main, 10f, false, false, true, -1);
					num2++;
				}
			}
			bool flag2 = Hero.MainHero.HasCareerChoice("RuneWeaponsKeystone") && Agent.Main != null && num > 0f;
			if (flag2)
			{
				int num3 = 0;
				while ((float)num3 < num)
				{
					Agent.Main.ApplyStatusEffect("impenetrable_dmg_buff", Agent.Main, 10f, false, false, true, -1);
					num3++;
				}
			}
		}
	}
}
