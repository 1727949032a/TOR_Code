using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000097 RID: 151
	public class TORSiegeEngineCalculationModel : DefaultSiegeEngineCalculationModel
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x000219B8 File Offset: 0x0001FBB8
		public virtual float BaseCannonReloadSpeed
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000219BF File Offset: 0x0001FBBF
		public static TORSiegeEngineCalculationModel Current
		{
			get
			{
				Campaign campaign = Campaign.Current;
				TORSiegeEngineCalculationModel torsiegeEngineCalculationModel;
				if (campaign == null)
				{
					torsiegeEngineCalculationModel = null;
				}
				else
				{
					GameModels models = campaign.Models;
					torsiegeEngineCalculationModel = ((models != null) ? models.GetSiegeEngineCalculationModel() : null);
				}
				return torsiegeEngineCalculationModel;
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000219E0 File Offset: 0x0001FBE0
		public float CalculateCannonReloadSpeed(float cannonReloadSpeed, Agent user, Agent reloader)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(cannonReloadSpeed, false, null);
			bool flag = user == null;
			float num;
			if (flag)
			{
				num = cannonReloadSpeed;
			}
			else
			{
				bool flag2 = user.HasAttribute("CrewII");
				if (flag2)
				{
					explainedNumber.AddFactor(-0.15f, null);
				}
				else
				{
					bool flag3 = user.HasAttribute("CrewIII");
					if (flag3)
					{
						explainedNumber.AddFactor(-0.3f, null);
					}
				}
				bool flag4 = reloader == null;
				if (flag4)
				{
					num = cannonReloadSpeed;
				}
				else
				{
					bool flag5 = reloader.HasAttribute("CrewII");
					if (flag5)
					{
						explainedNumber.AddFactor(-0.2f, null);
					}
					else
					{
						bool flag6 = reloader.HasAttribute("CrewIII");
						if (flag6)
						{
							explainedNumber.AddFactor(-0.35f, null);
						}
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}
	}
}
