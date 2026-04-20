using System;
using System.IO;
using System.Xml;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FE RID: 254
	[HarmonyPatch]
	public static class CustomWorldMapPatch
	{
		// Token: 0x06000696 RID: 1686 RVA: 0x00034324 File Offset: 0x00032524
		[HarmonyPrefix]
		[HarmonyPatch(typeof(GameSceneDataManager), "LoadSPBattleScenes", new Type[] { typeof(XmlDocument) })]
		public static void LoadSinglePlayerBattleScenes(GameSceneDataManager __instance, ref XmlDocument doc)
		{
			string text = TORPaths.TOREnvironmentModuleDataPath + "tor_singleplayerbattlescenes.xml";
			bool flag = File.Exists(text);
			if (flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(text);
				doc = xmlDocument;
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00034360 File Offset: 0x00032560
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SettlementPositionScript), "SettlementsXmlPath", MethodType.Getter)]
		public static bool ChangeSettlementPathToTOR(ref string __result)
		{
			__result = TORPaths.TORCoreModuleDataPath + "tor_settlements.xml";
			return false;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00034384 File Offset: 0x00032584
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SettlementPositionScript), "GetSettlementsDistanceCacheFileForCapability")]
		public static bool ChangeCachePathToTOR(ref bool __result, string moduleId, MobileParty.NavigationType navigationType, ref string filePath)
		{
			bool flag = moduleId == "TOR_Core";
			bool flag2;
			if (flag)
			{
				filePath = TORPaths.TORCoreModuleDataPath + "settlements_distance_cache_Default.bin";
				__result = true;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}
	}
}
