using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using NLog;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.StatusEffect
{
	// Token: 0x0200027B RID: 635
	public class StatusEffectManager
	{
		// Token: 0x06001545 RID: 5445 RVA: 0x000BD64C File Offset: 0x000BB84C
		public static void LoadStatusEffects()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<StatusEffectTemplate>), new XmlRootAttribute("StatusEffects"));
			string text = TORPaths.TORCoreModuleExtendedDataPath + StatusEffectManager.EffectsFileName;
			bool flag = File.Exists(text);
			if (flag)
			{
				List<StatusEffectTemplate> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<StatusEffectTemplate>;
				foreach (StatusEffectTemplate statusEffectTemplate in list)
				{
					StatusEffectManager._idToStatusEffect.Add(statusEffectTemplate.StringID, statusEffectTemplate);
				}
			}
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000BD6F8 File Offset: 0x000BB8F8
		public static List<StatusEffectTemplate> GetStatusEffectTemplatesWithIds(List<string> effectIds)
		{
			List<StatusEffectTemplate> list = new List<StatusEffectTemplate>();
			foreach (string text in effectIds)
			{
				StatusEffectTemplate statusEffectTemplate = null;
				bool flag = StatusEffectManager._idToStatusEffect.TryGetValue(text, out statusEffectTemplate);
				if (flag)
				{
					list.Add(statusEffectTemplate);
				}
			}
			return list;
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000BD770 File Offset: 0x000BB970
		public static StatusEffect CreateNewStatusEffect(string effectId, Agent applierAgent, bool requestClone, int castId = -1)
		{
			StatusEffectTemplate statusEffectTemplate = StatusEffectManager._idToStatusEffect[effectId];
			if (requestClone)
			{
				statusEffectTemplate = (StatusEffectTemplate)statusEffectTemplate.Clone(effectId + "*cloned*" + (((applierAgent != null) ? applierAgent.Index.ToString() : null) ?? "nullAgent") + StatusEffectManager._randomCount.ToString());
			}
			bool flag = applierAgent == null;
			if (flag)
			{
				TORCommon.Log("StatusEffectManager : null agent when concatenating the id while cloning the effect template", LogLevel.Info);
				bool flag2 = effectId != null;
				if (flag2)
				{
					TORCommon.Log("Effect id : " + effectId, LogLevel.Info);
				}
				TORCommon.Log("Template : " + statusEffectTemplate.ToString(), LogLevel.Info);
			}
			StatusEffectManager._randomCount++;
			return new StatusEffect(statusEffectTemplate, applierAgent, castId);
		}

		// Token: 0x04000B5B RID: 2907
		private static readonly string EffectsFileName = "tor_statuseffects.xml";

		// Token: 0x04000B5C RID: 2908
		private static Dictionary<string, StatusEffectTemplate> _idToStatusEffect = new Dictionary<string, StatusEffectTemplate>();

		// Token: 0x04000B5D RID: 2909
		private static int _randomCount = 0;
	}
}
