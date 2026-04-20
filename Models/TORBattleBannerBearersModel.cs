using System;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x0200006B RID: 107
	public class TORBattleBannerBearersModel : SandboxBattleBannerBearersModel
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x000145A0 File Offset: 0x000127A0
		public override bool CanAgentBecomeBannerBearer(Agent agent)
		{
			CharacterObject characterObject;
			return agent.IsHuman && !agent.IsMainAgent && agent.IsAIControlled && (characterObject = agent.Character as CharacterObject) != null && !characterObject.IsHero;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000145E8 File Offset: 0x000127E8
		public override int GetDesiredNumberOfBannerBearersForFormation(Formation formation)
		{
			bool flag = !this.CanFormationDeployBannerBearers(formation);
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				num = TORConfig.NumberOfTroopsPerFormationWithStandard;
			}
			return num;
		}
	}
}
