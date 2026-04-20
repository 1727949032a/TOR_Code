using System;
using System.Collections.Generic;
using HarmonyLib;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FC RID: 252
	[HarmonyPatch]
	public static class CustomBattlePatches
	{
		// Token: 0x06000687 RID: 1671 RVA: 0x000332A8 File Offset: 0x000314A8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CustomBattleData), "Characters", MethodType.Getter)]
		public static bool GetCustomBattleCommanders(ref IEnumerable<BasicCharacterObject> __result)
		{
			List<BasicCharacterObject> list = new List<BasicCharacterObject>();
			try
			{
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_emp_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_vc_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_bw_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_lw_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_cw_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_mw_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_necromancer_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_prophetess_lw"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_prophetess_bw"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_glade_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_hm_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_dw_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_bret_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_dwarf_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_slayer_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_shaman_lord"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_warboss_lord"));
			}
			catch (Exception ex)
			{
				TORCommon.Log(ex.Message, LogLevel.Error);
				return true;
			}
			bool flag = list.Count > 1;
			bool flag2;
			if (flag)
			{
				__result = list;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000334DC File Offset: 0x000316DC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomBattleData), "Factions", MethodType.Getter)]
		public static void Postfix3(ref IEnumerable<BasicCultureObject> __result)
		{
			List<BasicCultureObject> list = new List<BasicCultureObject>();
			try
			{
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("empire"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("khuzait"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("vlandia"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("battania"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("sturgia"));
				list.Add(Game.Current.ObjectManager.GetObject<BasicCultureObject>("aserai"));
			}
			catch (Exception ex)
			{
				TORCommon.Log(ex.Message, LogLevel.Error);
			}
			bool flag = list.Count > 1;
			if (flag)
			{
				__result = list;
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000335CC File Offset: 0x000317CC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomBattleHelper), "GetDefaultTroopOfFormationForFaction")]
		public static void Postfix(ref BasicCharacterObject __result, BasicCultureObject culture)
		{
			string text = culture.StringId.ToLower();
			if (!true)
			{
			}
			BasicCharacterObject basicCharacterObject;
			if (!(text == "empire"))
			{
				if (!(text == "khuzait"))
				{
					if (!(text == "vlandia"))
					{
						if (!(text == "battania"))
						{
							if (!(text == "sturgia"))
							{
								if (!(text == "aserai"))
								{
									basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_empire_recruit");
								}
								else
								{
									basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_gs_orc_boy");
								}
							}
							else
							{
								basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_dw_dawi_recruit");
							}
						}
						else
						{
							basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_we_eternal_guard");
						}
					}
					else
					{
						basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_br_peasant_levy");
					}
				}
				else
				{
					basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_vc_skeleton_recruit");
				}
			}
			else
			{
				basicCharacterObject = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("tor_empire_recruit");
			}
			if (!true)
			{
			}
			__result = basicCharacterObject;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000336E8 File Offset: 0x000318E8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ArmyCompositionItemVM), "IsValidUnitItem")]
		public static bool Prefix(BasicCharacterObject o, ref bool __result, BasicCultureObject ____culture, ArmyCompositionItemVM.CompositionType ____type)
		{
			bool flag = o != null && o.StringId.StartsWith("tor_") && o.Culture.StringId == ____culture.StringId && o.DefaultFormationClass == CustomBattlePatches.GetFormationFor(____type);
			if (flag)
			{
				__result = true;
			}
			else
			{
				__result = false;
			}
			return false;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00033748 File Offset: 0x00031948
		private static FormationClass GetFormationFor(ArmyCompositionItemVM.CompositionType type)
		{
			if (!true)
			{
			}
			FormationClass formationClass;
			switch (type)
			{
			case 0:
				formationClass = FormationClass.Infantry;
				break;
			case 1:
				formationClass = FormationClass.Ranged;
				break;
			case 2:
				formationClass = FormationClass.Cavalry;
				break;
			case 3:
				formationClass = FormationClass.HorseArcher;
				break;
			default:
				formationClass = FormationClass.Infantry;
				break;
			}
			if (!true)
			{
			}
			return formationClass;
		}
	}
}
