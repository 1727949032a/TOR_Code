using System;
using System.Xml;
using System.Xml.Xsl;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics;
using TOR_Core.CharacterDevelopment;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000116 RID: 278
	[HarmonyPatch]
	public static class ObjectManagerPatches
	{
		// Token: 0x06000716 RID: 1814 RVA: 0x0003805C File Offset: 0x0003625C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MBObjectManager), "GetMergedXmlForManaged")]
		public static bool SkipValidation(string id, ref bool skipValidation)
		{
			bool flag = id == "Settlements" || id == "Religions";
			if (flag)
			{
				skipValidation = true;
			}
			return true;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00038094 File Offset: 0x00036294
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MBObjectManager), "ApplyXslt")]
		public static bool EnableTrustedXslt(ref XmlDocument __result, string xsltPath, XmlDocument baseDocument)
		{
			XmlReader xmlReader = new XmlNodeReader(baseDocument);
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xsltPath, XsltSettings.TrustedXslt, null);
			XmlDocument xmlDocument = new XmlDocument(baseDocument.CreateNavigator().NameTable);
			bool flag;
			using (XmlWriter xmlWriter = xmlDocument.CreateNavigator().AppendChild())
			{
				xslCompiledTransform.Transform(xmlReader, xmlWriter);
				xmlWriter.Close();
				__result = xmlDocument;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00038110 File Offset: 0x00036310
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Game), "InitializeDefaultGameObjects")]
		public static void LoadAdditionalSkillsAndAttributes()
		{
			new TORAttributes();
			new TORSkills();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0003811F File Offset: 0x0003631F
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Campaign), "InitializeDefaultCampaignObjects")]
		public static void LoadAdditionalCampaignObjects()
		{
			new TORSkillEffects();
			new TORCharacterTraits();
			new TORPerks();
			new TORVillageTypes();
		}
	}
}
