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
	// Token: 0x020001C4 RID: 452
	public class HerdStoneComponent : BaseRaiderSpawnerComponent
	{
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0007F2F8 File Offset: 0x0007D4F8
		public override int BattlePartySize
		{
			get
			{
				return 400;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0007F2FF File Offset: 0x0007D4FF
		public override string BattleSceneName
		{
			get
			{
				return "TOR_beastmen_herdstone_001";
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0007F308 File Offset: 0x0007D508
		public override List<string> RewardItemIds
		{
			get
			{
				return new List<string>
				{
					"tor_vc_blood_keep_grandmaster_helm", "tor_empire_weapon_mace_holy_hammer", "tor_vc_shoulder_pauldron_vlad", "tor_vc_shoulder_pauldron_red_duke", "tor_vc_shoulder_pauldron_blood_dragon_knight_001", "tor_vc_arm_gauntlet_vlad", "tor_vc_arm_gauntlet_red_duke", "tor_vc_arm_gauntlet_blood_dragon_knight_001", "tor_empire_weapon_scythe_morr_001", "tor_vc_body_armor_red_duke",
					"tor_vc_body_armor_vlad", "tor_vc_body_armor_blood_dragon_knight_001", "tor_vc_leg_boots_vlad", "tor_vc_leg_boots_blood_dragon_knight_001", "tor_vc_leg_boots_red_duke", "tor_he_weapon_2h_sword_001", "tor_vc_weapon_thaxe_black_axe_of_krell", "tor_empire_weapon_sword_runefang_001", "tor_vc_weapon_sword_khopesh_001", "tor_empire_staff_cw_001_combined",
					"tor_empire_staff_cw_002_combined", "tor_empire_staff_cw_003_combined", "tor_empire_staff_bw_001_combined", "tor_empire_staff_bw_002_combined", "tor_empire_staff_lw_001_combined", "tor_empire_staff_lw_002_combined", "tor_empire_staff_lw_003_combined", "tor_learn_dw_master_rune_flight", "tor_learn_dw_master_rune_gromril"
				};
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0007F476 File Offset: 0x0007D676
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0007F488 File Offset: 0x0007D688
		public override void SpawnNewParty(out MobileParty party, Settlement initialTarget)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("ungor_party");
			Clan clan = Clan.FindFirst((Clan x) => x.StringId == "beastmen_clan_1");
			Settlement randomElementInefficiently = TORCommon.FindSettlementsAroundPosition(base.Settlement.Position.ToVec2(), 60f, (Settlement x) => !x.IsRaided && !x.IsUnderRaid && x.IsVillage).GetRandomElementInefficiently<Settlement>();
			MobileParty mobileParty = RaidingPartyComponent.CreateRaidingParty("beastmen_clan_1_party_" + base.RaidingPartyCount.ToString() + 1.ToString(), base.Settlement, TORTextHelper.GetText("tor_beastmen_raiders", "Beastmen Raiders", false), @object, clan, MBRandom.RandomInt(75, 99));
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
