using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x0200025B RID: 603
	public class TriggeredEffectManager
	{
		// Token: 0x060014B8 RID: 5304 RVA: 0x000BA948 File Offset: 0x000B8B48
		internal static TriggeredEffect CreateNew(string id)
		{
			TriggeredEffect triggeredEffect = null;
			bool flag = TriggeredEffectManager._dictionary.ContainsKey(id);
			if (flag)
			{
				triggeredEffect = new TriggeredEffect(TriggeredEffectManager._dictionary[id], false);
			}
			return triggeredEffect;
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x000BA980 File Offset: 0x000B8B80
		public static void LoadTemplates()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<TriggeredEffectTemplate>), new XmlRootAttribute("TriggeredEffectTemplates"));
			string text = TORPaths.TORCoreModuleExtendedDataPath + TriggeredEffectManager._filename;
			bool flag = File.Exists(text);
			if (flag)
			{
				List<TriggeredEffectTemplate> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<TriggeredEffectTemplate>;
				foreach (TriggeredEffectTemplate triggeredEffectTemplate in list)
				{
					TriggeredEffectManager._dictionary.Add(triggeredEffectTemplate.StringID, triggeredEffectTemplate);
				}
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x000BAA2C File Offset: 0x000B8C2C
		internal static TriggeredEffectTemplate GetTemplateWithId(string id)
		{
			TriggeredEffectTemplate triggeredEffectTemplate = null;
			TriggeredEffectManager._dictionary.TryGetValue(id, out triggeredEffectTemplate);
			return triggeredEffectTemplate;
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x000BAA50 File Offset: 0x000B8C50
		public static List<TriggeredEffectTemplate> GetTemplatesWithIds(List<string> ids)
		{
			List<TriggeredEffectTemplate> list = new List<TriggeredEffectTemplate>();
			foreach (string text in ids)
			{
				TriggeredEffectTemplate triggeredEffectTemplate = null;
				bool flag = TriggeredEffectManager._dictionary.TryGetValue(text, out triggeredEffectTemplate);
				if (flag)
				{
					list.Add(triggeredEffectTemplate);
				}
			}
			return list;
		}

		// Token: 0x04000B36 RID: 2870
		private static Dictionary<string, TriggeredEffectTemplate> _dictionary = new Dictionary<string, TriggeredEffectTemplate>();

		// Token: 0x04000B37 RID: 2871
		private static string _filename = "tor_triggeredeffects.xml";
	}
}
