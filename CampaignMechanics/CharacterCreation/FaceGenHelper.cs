using System;
using System.IO;
using System.Xml;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022C RID: 556
	public static class FaceGenHelper
	{
		// Token: 0x060012E5 RID: 4837 RVA: 0x000ABCA4 File Offset: 0x000A9EA4
		public static string GetBeardName(int index, int race, int gender)
		{
			bool flag = FaceGenHelper.SkinDocument == null;
			if (flag)
			{
				FaceGenHelper.LoadSkinsXML();
			}
			bool flag2 = FaceGenHelper.SkinDocument != null;
			if (flag2)
			{
				XmlNodeList elementsByTagName = FaceGenHelper.SkinDocument.GetElementsByTagName("race");
				XmlNode xmlNode = elementsByTagName[race];
				XmlNode xmlNode2 = xmlNode.ChildNodes.Item(gender);
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("beard_meshes/beard_mesh");
				bool flag3 = xmlNodeList.Count > 0 && index < xmlNodeList.Count;
				if (flag3)
				{
					bool flag4 = xmlNodeList[index].Attributes.GetNamedItem("name") != null;
					if (flag4)
					{
						return xmlNodeList[index].Attributes["name"].Value;
					}
					return string.Empty;
				}
			}
			return null;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000ABD78 File Offset: 0x000A9F78
		public static string GetHairName(int index, int race, int gender)
		{
			bool flag = FaceGenHelper.SkinDocument == null;
			if (flag)
			{
				FaceGenHelper.LoadSkinsXML();
			}
			bool flag2 = FaceGenHelper.SkinDocument != null;
			if (flag2)
			{
				XmlNodeList elementsByTagName = FaceGenHelper.SkinDocument.GetElementsByTagName("race");
				XmlNode xmlNode = elementsByTagName[race];
				XmlNode xmlNode2 = xmlNode.ChildNodes[gender];
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("hair_meshes/hair_mesh");
				bool flag3 = xmlNodeList.Count > 0 && index < xmlNodeList.Count;
				if (flag3)
				{
					bool flag4 = xmlNodeList[index].Attributes.GetNamedItem("name") != null;
					if (flag4)
					{
						return xmlNodeList[index].Attributes["name"].Value;
					}
				}
			}
			return null;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x000ABE44 File Offset: 0x000AA044
		public static string GetTattooName(int index, int race, int gender)
		{
			bool flag = FaceGenHelper.SkinDocument == null;
			if (flag)
			{
				FaceGenHelper.LoadSkinsXML();
			}
			bool flag2 = FaceGenHelper.SkinDocument != null;
			if (flag2)
			{
				XmlNodeList elementsByTagName = FaceGenHelper.SkinDocument.GetElementsByTagName("race");
				XmlNode xmlNode = elementsByTagName[race];
				XmlNode xmlNode2 = xmlNode.ChildNodes.Item(gender);
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("tattoo_materials/tattoo_material");
				bool flag3 = xmlNodeList.Count > 0 && index < xmlNodeList.Count;
				if (flag3)
				{
					bool flag4 = xmlNodeList[index].Attributes.GetNamedItem("name") != null;
					if (flag4)
					{
						return xmlNodeList[index].Attributes["name"].Value;
					}
				}
			}
			return null;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x000ABF10 File Offset: 0x000AA110
		private static void LoadSkinsXML()
		{
			bool flag = File.Exists(FaceGenHelper.SkinFilePath);
			if (flag)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.IgnoreComments = true;
				XmlReader xmlReader = XmlReader.Create(FaceGenHelper.SkinFilePath, xmlReaderSettings);
				FaceGenHelper.SkinDocument = new XmlDocument();
				FaceGenHelper.SkinDocument.Load(xmlReader);
			}
		}

		// Token: 0x04000A90 RID: 2704
		private static readonly string SkinFilePath = TORPaths.TORArmoryModuleDataPath + "tor_skins.xml";

		// Token: 0x04000A91 RID: 2705
		private static XmlDocument SkinDocument;
	}
}
