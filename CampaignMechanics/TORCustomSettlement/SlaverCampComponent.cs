using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001C5 RID: 453
	public class SlaverCampComponent : BaseRaiderSpawnerComponent
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0007F5AC File Offset: 0x0007D7AC
		public override int BattlePartySize
		{
			get
			{
				return 400;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0007F5B3 File Offset: 0x0007D7B3
		public override string BattleSceneName
		{
			get
			{
				return "TOR_slaver_bay_001";
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0007F5BC File Offset: 0x0007D7BC
		public override List<string> RewardItemIds
		{
			get
			{
				return new List<string>(23)
				{
					"tor_he_head_helm_phoenix_001", "tor_he_head_helm_whitelion_001", "tor_he_shoulder_cape_phoenix_001", "tor_he_shoulder_cape_whitelion_001", "tor_he_body_armour_phoenix_001", "tor_he_body_armour_whitelion_001", "tor_he_arm_bracers_phoenix_001", "tor_he_leg_boots_phoenix_001", "tor_he_leg_boots_whitelion_001", "tor_he_arm_bracers_whitelion_001",
					"tor_he_weapon_2h_axe_whitelion_001", "tor_he_weapon_halberd_phoenix_001", "tor_vc_weapon_sword_khopesh_001", "tor_empire_staff_cw_001_combined", "tor_empire_staff_cw_002_combined", "tor_empire_staff_cw_003_combined", "tor_empire_staff_bw_001_combined", "tor_empire_staff_bw_002_combined", "tor_empire_staff_lw_001_combined", "tor_empire_staff_lw_002_combined",
					"tor_empire_staff_lw_003_combined", "tor_learn_dw_master_rune_breaking", "tor_learn_dw_master_rune_steel"
				};
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0007F6E4 File Offset: 0x0007D8E4
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0007F6F8 File Offset: 0x0007D8F8
		public override void SpawnNewParty(out MobileParty party, Settlement initialTarget)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("druchii_slaver_party");
			Clan clan = Clan.FindFirst((Clan x) => x.StringId == "druchii_clan_1");
			Settlement randomElementInefficiently = TORCommon.FindSettlementsAroundPosition(base.Settlement.Position.ToVec2(), 60f, (Settlement x) => !x.IsRaided && !x.IsUnderRaid && x.IsVillage).GetRandomElementInefficiently<Settlement>();
			MobileParty mobileParty = RaidingPartyComponent.CreateRaidingParty("druchii_clan_1_party_" + base.RaidingPartyCount.ToString() + 1.ToString(), base.Settlement, TORTextHelper.GetText("tor_dark_elf_slavers", "Druchii Slavers", false), @object, clan, MBRandom.RandomInt(75, 99));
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
	}
}
