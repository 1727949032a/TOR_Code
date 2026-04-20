using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.Careers
{
	// Token: 0x0200023F RID: 575
	public class CareerDialogOptionsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x000B2CD9 File Offset: 0x000B0ED9
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.RegisterDialogs));
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x000B2CF4 File Offset: 0x000B0EF4
		public void RegisterDialogs(CampaignGameStarter obj)
		{
			GrailDamselEnvoyOfTheLadyPerkDialog grailDamselEnvoyOfTheLadyPerkDialog = new GrailDamselEnvoyOfTheLadyPerkDialog(obj);
			CareerButtonDialogs.OnSessionLaunched(obj);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x000B2D10 File Offset: 0x000B0F10
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
