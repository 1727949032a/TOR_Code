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
	// Token: 0x020001C3 RID: 451
	public class ChaosPortalComponent : BaseRaiderSpawnerComponent
	{
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0007EF34 File Offset: 0x0007D134
		public override int BattlePartySize
		{
			get
			{
				return 550;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0007EF3B File Offset: 0x0007D13B
		public override string BattleSceneName
		{
			get
			{
				return "TOR_chaos_portal_001_atmo_w_night";
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0007EF44 File Offset: 0x0007D144
		public override List<string> RewardItemIds
		{
			get
			{
				return new List<string>(49)
				{
					"tor_empire_weapon_sword_runefang_001", "tor_chaos_weapon_metal_ud_lance_001", "tor_chaos_arm_gauntlet_slaneesh_warrior_001", "tor_chaos_arm_gauntlet_khorne_warrior_001", "tor_chaos_arm_gauntlet_khorne_warrior_002", "tor_chaos_arm_gauntlet_tzeentch_warrior_001", "tor_chaos_arm_gauntlet_hallow", "tor_chaos_arm_bracers_marauder_001", "tor_chaos_leg_boots_slaneesh_warrior_001", "tor_chaos_leg_boots_nurgle_knight_001",
					"tor_chaos_leg_boots_khorne_warrior_001", "tor_chaos_leg_boots_khorne_warrior_002", "tor_chaos_leg_boots_tzeentch_warrior_001", "tor_chaos_leg_boots_hallow", "tor_chaos_leg_boots_marauder_001", "tor_chaos_leg_boots_chaos_warrior_001", "tor_chaos_body_armor_slaneesh_warrior_001", "tor_chaos_body_armor_khorne_warrior_001", "tor_chaos_body_armor_khorne_warrior_002", "tor_chaos_body_armor_tzeentch_warrior_001",
					"tor_chaos_body_armor_nurgle_knight_001", "tor_chaos_body_robe_cultist_001", "tor_chaos_body_armor_marauder_001", "tor_chaos_body_armor_marauder_002", "tor_chaos_body_armor_chaos_warrior_001", "tor_chaos_shoulder_pauldron_nurgle_001", "tor_chaos_shoulder_pauldron_nurgle_002", "tor_chaos_shoulder_pauldron_slaneesh_warrior_001", "tor_chaos_shoulder_pauldron_chosen_001", "tor_chaos_shoulder_pauldron_khorne_warrior_001",
					"tor_chaos_shoulder_pauldron_khorne_warrior_002", "tor_chaos_shoulder_pauldron_tzeentch_warrior_001", "tor_chaos_shoulder_cape_marauder_001", "tor_chaos_shoulder_fur_marauder_001", "tor_chaos_shoulder_cape_chaos_warrior_001", "tor_empire_staff_cw_001_combined", "tor_empire_staff_cw_002_combined", "tor_empire_staff_cw_003_combined", "tor_empire_staff_bw_001_combined", "tor_empire_staff_bw_002_combined",
					"tor_empire_staff_lw_001_combined", "tor_empire_staff_lw_002_combined", "tor_empire_staff_lw_003_combined", "tor_learn_dw_master_rune_swiftness", "tor_learn_dw_master_rune_preservation", "tor_learn_dw_master_rune_alaric", "tor_learn_dw_master_rune_skalf", "tor_learn_dw_master_rune_skaldour", "tor_learn_dw_master_rune_adamant"
				};
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0007F1A4 File Offset: 0x0007D3A4
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0007F1B8 File Offset: 0x0007D3B8
		public override void SpawnNewParty(out MobileParty party, Settlement initialTarget)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("chaos_lordparty_template");
			Clan clan = Clan.FindFirst((Clan x) => x.StringId == "chaos_clan_1");
			Settlement randomElementInefficiently = TORCommon.FindSettlementsAroundPosition(base.Settlement.Position.ToVec2(), 60f, (Settlement x) => !x.IsRaided && !x.IsUnderRaid && x.IsVillage).GetRandomElementInefficiently<Settlement>();
			int num = MBRandom.RandomInt(75, 99);
			bool flag = MBRandom.RandomInt(4) == 0;
			if (flag)
			{
				num *= 2;
			}
			MobileParty mobileParty = RaidingPartyComponent.CreateRaidingParty("chaos_clan_1_party_" + base.RaidingPartyCount.ToString() + 1.ToString(), base.Settlement, TORTextHelper.GetText("tor_chaos_raiders", "Chaos Raiders", false), @object, clan, num);
			bool flag2 = randomElementInefficiently != null;
			if (flag2)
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
