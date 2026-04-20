using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001C2 RID: 450
	public class TrollCaveComponent : BaseRaiderSpawnerComponent
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0007ED61 File Offset: 0x0007CF61
		public override int BattlePartySize
		{
			get
			{
				return 200;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0007ED68 File Offset: 0x0007CF68
		public override string BattleSceneName
		{
			get
			{
				return string.IsNullOrEmpty(this._battleSceneName) ? "TOR_troll_hideout_01" : this._battleSceneName;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0007ED84 File Offset: 0x0007CF84
		public override List<string> RewardItemIds
		{
			get
			{
				return new List<string>(4) { "tor_orc_weapon_2h_axe_001", "tor_orc_weapon_2h_axe_002", "tor_orc_weapon_1h_axe_001", "tor_orc_weapon_1h_axe_002" };
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0007EDBC File Offset: 0x0007CFBC
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0007EDD0 File Offset: 0x0007CFD0
		public override void Deserialize(MBObjectManager objectManager, XmlNode node)
		{
			base.Deserialize(objectManager, node);
			bool flag = node.Attributes["battle_scene"] != null;
			if (flag)
			{
				this._battleSceneName = node.Attributes["battle_scene"].Value;
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0007EE1C File Offset: 0x0007D01C
		public override void SpawnNewParty(out MobileParty party, Settlement initialTarget)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("troll_party_template");
			Clan clan = Clan.FindFirst((Clan x) => x.StringId == "troll_clan_1");
			Settlement randomElementInefficiently = TORCommon.FindSettlementsAroundPosition(base.Settlement.Position.ToVec2(), 60f, (Settlement x) => !x.IsRaided && !x.IsUnderRaid && x.IsVillage).GetRandomElementInefficiently<Settlement>();
			MobileParty mobileParty = RaidingPartyComponent.CreateRaidingParty("troll_clan_1_party_" + base.RaidingPartyCount.ToString() + 1.ToString(), base.Settlement, "Troll Raiders", @object, clan, MBRandom.RandomInt(7, 15));
			bool flag = randomElementInefficiently != null;
			if (flag)
			{
				SetPartyAiAction.GetActionForRaidingSettlement(mobileParty, initialTarget ?? randomElementInefficiently, MobileParty.NavigationType.Default, false);
				((RaidingPartyComponent)mobileParty.PartyComponent).Target = initialTarget ?? randomElementInefficiently;
			}
			else
			{
				((RaidingPartyComponent)mobileParty.PartyComponent).Target = null;
			}
			party = mobileParty;
		}

		// Token: 0x040008E8 RID: 2280
		private string _battleSceneName;
	}
}
