using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using NLog;
using TaleWorlds.CampaignSystem.Conversation;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x02000175 RID: 373
	public static class ConversationManagerExtensions
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x00067B6C File Offset: 0x00065D6C
		public static int RemoveDialogLineById(this ConversationManager manager, string dialogId)
		{
			bool flag = string.IsNullOrEmpty(dialogId);
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				List<ConversationSentence> allConversationSentences = ConversationManagerExtensions.GetAllConversationSentences(manager);
				bool flag2 = allConversationSentences == null;
				if (flag2)
				{
					num = 0;
				}
				else
				{
					List<ConversationSentence> list = allConversationSentences.Where((ConversationSentence s) => s.Id == dialogId).ToList<ConversationSentence>();
					foreach (ConversationSentence conversationSentence in list)
					{
						allConversationSentences.Remove(conversationSentence);
					}
					TORCommon.Log(string.Format("Removed {0} dialog line(s) with ID '{1}'", list.Count, dialogId), LogLevel.Debug);
					num = list.Count;
				}
			}
			return num;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00067C4C File Offset: 0x00065E4C
		private static List<ConversationSentence> GetAllConversationSentences(ConversationManager manager)
		{
			List<ConversationSentence> list;
			try
			{
				FieldInfo fieldInfo = AccessTools.Field(typeof(ConversationManager), "_sentences");
				bool flag = fieldInfo == null;
				if (flag)
				{
					TORCommon.Log("Field '_sentences' not found in ConversationManager", LogLevel.Error);
					list = null;
				}
				else
				{
					List<ConversationSentence> list2 = fieldInfo.GetValue(manager) as List<ConversationSentence>;
					bool flag2 = list2 == null;
					if (flag2)
					{
						TORCommon.Log("_sentences field is null or wrong type", LogLevel.Error);
					}
					list = list2;
				}
			}
			catch (Exception ex)
			{
				TORCommon.Log("Failed to get conversation sentences: " + ex.Message, LogLevel.Error);
				list = null;
			}
			return list;
		}
	}
}
