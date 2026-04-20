using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B1 RID: 433
	public class TORAllianceWarBehaviorTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000CDA RID: 3290 RVA: 0x00078DFC File Offset: 0x00076FFC
		public TORAllianceWarBehaviorTypeDefiner()
			: base(789123)
		{
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00078E0B File Offset: 0x0007700B
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<string, Dictionary<string, string>>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, string>));
		}
	}
}
