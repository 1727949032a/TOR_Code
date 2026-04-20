using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.RaiseDead
{
	// Token: 0x020001DE RID: 478
	public class GraveyardNightWatchPartyComponent : PartyComponent
	{
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0008C050 File Offset: 0x0008A250
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x0008C058 File Offset: 0x0008A258
		[SaveableProperty(1)]
		public Settlement Settlement { get; private set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0008C061 File Offset: 0x0008A261
		public override Hero PartyOwner
		{
			get
			{
				return (this.Settlement.Owner != null) ? this.Settlement.Owner : this.Settlement.MapFaction.Leader;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0008C090 File Offset: 0x0008A290
		public override TextObject Name
		{
			get
			{
				bool flag = this._cachedName == null;
				if (flag)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_graveyard_nightwatch_name", "{SETTLEMENTNAME}'s Nightwatch", false);
					MBTextManager.SetTextVariable("SETTLEMENT_NAME", this.HomeSettlement.Name, false);
					this._cachedName = textObject;
				}
				return this._cachedName;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0008C0E9 File Offset: 0x0008A2E9
		public override Settlement HomeSettlement
		{
			get
			{
				return this.Settlement;
			}
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0008C0F1 File Offset: 0x0008A2F1
		private GraveyardNightWatchPartyComponent(Settlement settlement)
		{
			this.Settlement = settlement;
			this._cachedName = TORTextHelper.GetTextObject("tor_graveyard_nightwatch_name", "{SETTLEMENTNAME}'s Nightwatch", false);
			MBTextManager.SetTextVariable("SETTLEMENT_NAME", this.HomeSettlement.Name, false);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0008C130 File Offset: 0x0008A330
		public static MobileParty CreateParty(Settlement settlement)
		{
			return MobileParty.CreateParty(((settlement != null) ? settlement.ToString() : null) + "_nightwatchparty_1", new GraveyardNightWatchPartyComponent(settlement));
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0008C164 File Offset: 0x0008A364
		protected override void OnMobilePartySetOnCreation()
		{
			this.InitializeQuestPartyProperties();
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0008C170 File Offset: 0x0008A370
		private void InitializeQuestPartyProperties()
		{
			base.MobileParty.ActualClan = this.Settlement.OwnerClan;
			PartyTemplateObject militiaPartyTemplate = this.Settlement.Culture.MilitiaPartyTemplate;
			base.MobileParty.InitializeMobilePartyAtPosition(militiaPartyTemplate, this.Settlement.GatePosition);
			base.MobileParty.Party.SetVisualAsDirty();
			base.MobileParty.Ai.DisableAi();
			base.MobileParty.Aggressiveness = 0f;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0008C1F4 File Offset: 0x0008A3F4
		public override Banner GetDefaultComponentBanner()
		{
			return this.PartyOwner.ClanBanner;
		}

		// Token: 0x0400095A RID: 2394
		[CachedData]
		private TextObject _cachedName;
	}
}
