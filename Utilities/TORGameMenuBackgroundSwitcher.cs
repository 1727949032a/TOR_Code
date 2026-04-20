using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004A RID: 74
	public class TORGameMenuBackgroundSwitcher
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00007724 File Offset: 0x00005924
		[GameMenuInitializationHandler("village_looted")]
		[GameMenuInitializationHandler("village_raid_ended_leaded_by_someone_else")]
		[GameMenuInitializationHandler("raiding_village")]
		private static void game_menu_ui_village_hostile_raid_on_init_tow(MenuCallbackArgs args)
		{
			Settlement settlement;
			if ((settlement = Settlement.CurrentSettlement) == null)
			{
				settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, TORGameMenuBackgroundSwitcher.RAID_RADIUS, null) ?? null;
			}
			Settlement settlement2 = settlement;
			bool flag = settlement2 == null || settlement2.Culture == null;
			if (flag)
			{
				args.MenuContext.SetBackgroundMeshName("wait_raiding_village");
			}
			else
			{
				string stringId = settlement2.Culture.StringId;
				string text = stringId;
				if (!(text == "empire"))
				{
					if (!(text == "khuzait"))
					{
						if (!(text == "vlandia"))
						{
							if (!(text == "eonir") && !(text == "battania"))
							{
								args.MenuContext.SetBackgroundMeshName("wait_raiding_village");
							}
							else
							{
								args.MenuContext.SetBackgroundMeshName("we_village_burned");
							}
						}
						else
						{
							args.MenuContext.SetBackgroundMeshName("bretonnia_looted_village");
						}
					}
					else
					{
						args.MenuContext.SetBackgroundMeshName("vampire_looted_village");
					}
				}
				else
				{
					args.MenuContext.SetBackgroundMeshName("empire_looted_village");
				}
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000782C File Offset: 0x00005A2C
		[GameMenuInitializationHandler("town_arena")]
		private static void game_menu_town_menu_arena_on_init_tow(MenuCallbackArgs args)
		{
			Settlement settlement;
			if ((settlement = Settlement.CurrentSettlement) == null)
			{
				settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, TORGameMenuBackgroundSwitcher.RAID_RADIUS, null) ?? null;
			}
			Settlement settlement2 = settlement;
			bool flag = settlement2 != null;
			if (flag)
			{
				bool flag2 = settlement2.Culture.StringId == "mousillon";
				if (flag2)
				{
					args.MenuContext.SetBackgroundMeshName("bretonnia_arena");
					return;
				}
				bool flag3 = settlement2.Culture.StringId == "vlandia";
				if (flag3)
				{
					args.MenuContext.SetBackgroundMeshName("bretonnia_arena");
					return;
				}
				bool flag4 = settlement2.Culture.StringId == "khuzait";
				if (flag4)
				{
					args.MenuContext.SetBackgroundMeshName("vampire_arena");
					return;
				}
			}
			args.MenuContext.SetBackgroundMeshName("generic_arena");
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007900 File Offset: 0x00005B00
		[GameMenuInitializationHandler("prisoner_wait")]
		[GameMenuInitializationHandler("taken_prisoner")]
		[GameMenuInitializationHandler("menu_captivity_end_no_more_enemies")]
		[GameMenuInitializationHandler("menu_captivity_end_by_ally_party_saved")]
		[GameMenuInitializationHandler("menu_captivity_end_by_party_removed")]
		[GameMenuInitializationHandler("menu_captivity_end_wilderness_escape")]
		[GameMenuInitializationHandler("menu_escape_captivity_during_battle")]
		[GameMenuInitializationHandler("menu_released_after_battle")]
		[GameMenuInitializationHandler("menu_captivity_end_propose_ransom_wilderness")]
		private static void wait_menu_ui_prisoner_wait_on_init_tow(MenuCallbackArgs args)
		{
			CultureObject culture = Hero.MainHero.Culture;
			bool flag = culture == null;
			if (flag)
			{
				args.MenuContext.SetBackgroundMeshName("wait_captive_male");
			}
			else
			{
				string stringId = culture.StringId;
				string text = stringId;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 3015521580U)
				{
					if (num <= 1759932477U)
					{
						if (num != 744444005U)
						{
							if (num != 1759932477U)
							{
								goto IL_01EE;
							}
							if (!(text == "battania"))
							{
								goto IL_01EE;
							}
						}
						else
						{
							if (!(text == "empire"))
							{
								goto IL_01EE;
							}
							args.MenuContext.SetBackgroundMeshName("empire_captive");
							return;
						}
					}
					else if (num != 2848701557U)
					{
						if (num != 3015521580U)
						{
							goto IL_01EE;
						}
						if (!(text == "aserai"))
						{
							goto IL_01EE;
						}
						args.MenuContext.SetBackgroundMeshName("greenskin_captive");
						return;
					}
					else
					{
						if (!(text == "khuzait"))
						{
							goto IL_01EE;
						}
						args.MenuContext.SetBackgroundMeshName("vampire_captive");
						return;
					}
				}
				else if (num <= 3311783860U)
				{
					if (num != 3158024214U)
					{
						if (num != 3311783860U)
						{
							goto IL_01EE;
						}
						if (!(text == "sturgia"))
						{
							goto IL_01EE;
						}
						args.MenuContext.SetBackgroundMeshName("dwarf_prisoner");
						return;
					}
					else if (!(text == "eonir"))
					{
						goto IL_01EE;
					}
				}
				else if (num != 3619923809U)
				{
					if (num != 4214512470U)
					{
						goto IL_01EE;
					}
					if (!(text == "vlandia"))
					{
						goto IL_01EE;
					}
					args.MenuContext.SetBackgroundMeshName("bretonnia_captive");
					return;
				}
				else
				{
					if (!(text == "mousillon"))
					{
						goto IL_01EE;
					}
					args.MenuContext.SetBackgroundMeshName("bretonnia_captive");
					return;
				}
				args.MenuContext.SetBackgroundMeshName("wood_elves_captive");
				return;
				IL_01EE:
				args.MenuContext.SetBackgroundMeshName("wait_captive_male");
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007B10 File Offset: 0x00005D10
		[GameMenuInitializationHandler("town_backstreet")]
		private static void wait_menu_ui_town_backstreet_on_init_tor(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			bool flag = currentSettlement == null;
			if (!flag)
			{
				bool flag2 = currentSettlement.Culture == null;
				if (flag2)
				{
					args.MenuContext.SetBackgroundMeshName("vlandia_backstreet");
				}
				else
				{
					string stringId = currentSettlement.Culture.StringId;
					string text = stringId;
					if (!(text == "mousillon"))
					{
						if (!(text == "eonir"))
						{
							if (text == "battania")
							{
								args.MenuContext.SetBackgroundMeshName("we_tavern");
							}
						}
						else
						{
							args.MenuContext.SetBackgroundMeshName("we_tavern");
						}
					}
					else
					{
						args.MenuContext.SetBackgroundMeshName("vlandia_tavern");
					}
				}
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007BC4 File Offset: 0x00005DC4
		[GameMenuInitializationHandler("town_keep")]
		private static void wait_menu_ui_town_keep_on_init_tor(MenuCallbackArgs args)
		{
			CultureObject culture = Hero.MainHero.Culture;
			bool flag = culture == null;
			if (flag)
			{
				args.MenuContext.SetBackgroundMeshName("bretonnia_city");
			}
			else
			{
				string stringId = culture.StringId;
				string text = stringId;
				if (!(text == "mousillon"))
				{
					if (text == "eonir")
					{
						args.MenuContext.SetBackgroundMeshName("eonir_town_background");
					}
				}
				else
				{
					args.MenuContext.SetBackgroundMeshName("bretonnia_city_background");
				}
			}
		}

		// Token: 0x0400008F RID: 143
		private static readonly float RAID_RADIUS = 20f;
	}
}
