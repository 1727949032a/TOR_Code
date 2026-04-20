using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002E7 RID: 743
	public class ItemBoundAbility : Ability
	{
		// Token: 0x060018FA RID: 6394 RVA: 0x000D536F File Offset: 0x000D356F
		public ItemBoundAbility(AbilityTemplate template)
			: base(template)
		{
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x000D5381 File Offset: 0x000D3581
		public void SetChargeNum(int amount)
		{
			this._chargeNum = amount;
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000D538C File Offset: 0x000D358C
		public override bool IsDisabled(Agent casterAgent, out TextObject disabledReason)
		{
			bool flag = this._chargeNum <= 0;
			bool flag2;
			if (flag)
			{
				disabledReason = TORTextHelper.GetTextObject("tor_no_artillery_inventory", "No more artillery pieces in inventory", false);
				flag2 = true;
			}
			else
			{
				bool flag3 = base.Template.StringID != "AnvilOfDoomSpawner" && Mission.Current.GetArtillerySlotsLeftForTeam(casterAgent.Team) <= 0;
				if (flag3)
				{
					disabledReason = TORTextHelper.GetTextObject("tor_no_artillery_slots", "Party cannot field more artillery pieces", false);
					flag2 = true;
				}
				else
				{
					flag2 = base.IsDisabled(casterAgent, out disabledReason);
				}
			}
			return flag2;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000D5418 File Offset: 0x000D3618
		protected override void DoCast(Agent casterAgent)
		{
			base.DoCast(casterAgent);
			this._chargeNum--;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000D5434 File Offset: 0x000D3634
		public int GetRemainingCharges()
		{
			return this._chargeNum;
		}

		// Token: 0x04000D86 RID: 3462
		private int _chargeNum = 0;
	}
}
