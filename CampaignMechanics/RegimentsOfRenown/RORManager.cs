using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.RegimentsOfRenown
{
	// Token: 0x020001DB RID: 475
	public static class RORManager
	{
		// Token: 0x06000F15 RID: 3861 RVA: 0x0008BE54 File Offset: 0x0008A054
		public static RORSettlementTemplate GetTemplateFor(string settlementId)
		{
			RORSettlementTemplate rorsettlementTemplate;
			bool flag = RORManager._rorSettlementTemplates.TryGetValue(settlementId, out rorsettlementTemplate);
			RORSettlementTemplate rorsettlementTemplate2;
			if (flag)
			{
				rorsettlementTemplate2 = rorsettlementTemplate;
			}
			else
			{
				rorsettlementTemplate2 = null;
			}
			return rorsettlementTemplate2;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0008BE7C File Offset: 0x0008A07C
		public static void LoadTemplates()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<RORSettlementTemplate>));
			string text = TORPaths.TORCoreModuleExtendedDataPath + RORManager._templateFileName;
			bool flag = File.Exists(text);
			if (flag)
			{
				List<RORSettlementTemplate> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<RORSettlementTemplate>;
				foreach (RORSettlementTemplate rorsettlementTemplate in list)
				{
					RORManager._rorSettlementTemplates.Add(rorsettlementTemplate.SettlementId, rorsettlementTemplate);
				}
			}
		}

		// Token: 0x0400094F RID: 2383
		private static readonly Dictionary<string, RORSettlementTemplate> _rorSettlementTemplates = new Dictionary<string, RORSettlementTemplate>();

		// Token: 0x04000950 RID: 2384
		private static readonly string _templateFileName = "tor_ror_settlement_templates.xml";
	}
}
