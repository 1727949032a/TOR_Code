using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BD RID: 445
	public class TrollCaveDefenderPartyComponent : PartyComponent
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0007E8B4 File Offset: 0x0007CAB4
		private static Clan TrollClan
		{
			get
			{
				return Clan.FindFirst((Clan x) => x.StringId == "troll_clan_1");
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0007E8DA File Offset: 0x0007CADA
		public override Hero PartyOwner
		{
			get
			{
				Clan trollClan = TrollCaveDefenderPartyComponent.TrollClan;
				return (trollClan != null) ? trollClan.Leader : null;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0007E8ED File Offset: 0x0007CAED
		public override TextObject Name
		{
			get
			{
				return new TextObject(this._name, null);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0007E8FB File Offset: 0x0007CAFB
		public override Settlement HomeSettlement
		{
			get
			{
				return this._home;
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0007E903 File Offset: 0x0007CB03
		private TrollCaveDefenderPartyComponent(Settlement home, string name, int trollCount)
		{
			this._home = home;
			this._name = name;
			this._trollCount = trollCount;
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0007E924 File Offset: 0x0007CB24
		public override Banner GetDefaultComponentBanner()
		{
			Clan trollClan = TrollCaveDefenderPartyComponent.TrollClan;
			return (trollClan != null) ? trollClan.Banner : null;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0007E947 File Offset: 0x0007CB47
		protected override void OnMobilePartySetOnCreation()
		{
			this.InitializeTrollParty();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0007E954 File Offset: 0x0007CB54
		private void InitializeTrollParty()
		{
			Clan trollClan = TrollCaveDefenderPartyComponent.TrollClan;
			base.MobileParty.ActualClan = trollClan;
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_trolls");
			bool flag = @object != null && this._trollCount > 0;
			if (flag)
			{
				base.MobileParty.MemberRoster.AddToCounts(@object, this._trollCount, false, 0, 0, true, -1);
			}
			base.MobileParty.Aggressiveness = 0f;
			base.MobileParty.Party.SetVisualAsDirty();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0007E9DC File Offset: 0x0007CBDC
		public static MobileParty CreateTrollDefenderParty(Settlement trollCave, int trollCount)
		{
			TrollCaveDefenderPartyComponent trollCaveDefenderPartyComponent = new TrollCaveDefenderPartyComponent(trollCave, "Troll Defenders", trollCount);
			return MobileParty.CreateParty(trollCave.StringId + "_troll_defenders", trollCaveDefenderPartyComponent);
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0007EA14 File Offset: 0x0007CC14
		public static void DestroyDefenderParty(MobileParty party)
		{
			bool flag = party != null && party.IsActive;
			if (flag)
			{
				DestroyPartyAction.Apply(null, party);
			}
		}

		// Token: 0x040008DF RID: 2271
		private const string TrollTroopId = "tor_gs_trolls";

		// Token: 0x040008E0 RID: 2272
		private const string TrollClanId = "troll_clan_1";

		// Token: 0x040008E1 RID: 2273
		[SaveableField(1)]
		private Settlement _home;

		// Token: 0x040008E2 RID: 2274
		[SaveableField(2)]
		private string _name;

		// Token: 0x040008E3 RID: 2275
		[SaveableField(3)]
		private int _trollCount;
	}
}
