using System;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B3 RID: 435
	public class HonorAllianceDecisionTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000CF4 RID: 3316 RVA: 0x0007971F File Offset: 0x0007791F
		public HonorAllianceDecisionTypeDefiner()
			: base(789124)
		{
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0007972E File Offset: 0x0007792E
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(HonorAllianceDecision), 1, null);
			base.AddClassDefinition(typeof(HonorAllianceDecision.HonorAllianceOutcome), 2, null);
		}
	}
}
