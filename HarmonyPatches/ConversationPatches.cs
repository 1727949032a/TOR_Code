using System;
using System.Linq;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FA RID: 250
	[HarmonyPatch]
	public static class ConversationPatches
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x00032CF0 File Offset: 0x00030EF0
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SettlementMenuOverlayVM), "ExecuteOnSetAsActiveContextMenuItem")]
		public static void RemoveQuickTalk(SettlementMenuOverlayVM __instance)
		{
			StringItemWithEnabledAndHintVM stringItemWithEnabledAndHintVM = __instance.ContextList.FirstOrDefault((StringItemWithEnabledAndHintVM x) => x.ActionText == GameTexts.FindText("str_menu_overlay_context_list", "QuickConversation").ToString());
			bool flag = stringItemWithEnabledAndHintVM != null;
			if (flag)
			{
				__instance.ContextList.Remove(stringItemWithEnabledAndHintVM);
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00032D40 File Offset: 0x00030F40
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_set_oath_phrases_on_condition")]
		public static void OverrideOathText()
		{
			IFaction mapFaction = Hero.OneToOneConversationHero.MapFaction;
			bool flag = mapFaction is Kingdom;
			if (flag)
			{
				string text = TORTextHelper.GetText("tor_feudal_oath_line1", mapFaction.StringId, "", true);
				bool flag2 = !string.IsNullOrEmpty(text);
				if (flag2)
				{
					MBTextManager.SetTextVariable("OATH_LINE_1", text, false);
				}
				string text2 = TORTextHelper.GetText("tor_feudal_oath_line2", mapFaction.StringId, "", true);
				bool flag3 = !string.IsNullOrEmpty(text2);
				if (flag3)
				{
					MBTextManager.SetTextVariable("OATH_LINE_2", text2, false);
				}
				string text3 = TORTextHelper.GetText("tor_feudal_oath_line3", mapFaction.StringId, "", true);
				bool flag4 = !string.IsNullOrEmpty(text3);
				if (flag4)
				{
					MBTextManager.SetTextVariable("OATH_LINE_3", text3, false);
				}
				string text4 = TORTextHelper.GetText("tor_feudal_oath_line4", mapFaction.StringId, "", true);
				bool flag5 = !string.IsNullOrEmpty(text4);
				if (flag5)
				{
					MBTextManager.SetTextVariable("OATH_LINE_4", text4, false);
				}
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00032E40 File Offset: 0x00031040
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_liege_states_obligations_to_vassal_on_condition")]
		public static void OverridePlayerFactionJoinText()
		{
			CultureObject culture = Hero.OneToOneConversationHero.Culture;
			TextObject textObject = TORTextHelper.GetTextObject("tor_player_accept_vassalage", culture.StringId, "You have been accepted as a vassal.", true);
			MBTextManager.SetTextVariable("PLAYER_ACCEPTED_AS_VASSAL", textObject, false);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00032E80 File Offset: 0x00031080
		[HarmonyPrefix]
		[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversations_set_voiced_line")]
		public static bool OverrideVoicedLines()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero != null && oneToOneConversationHero.IsVampire() && !oneToOneConversationHero.IsFemale;
			bool flag2;
			if (flag)
			{
				StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
				MBTextManager.SetTextVariable("STR_SALUTATION", Campaign.Current.ConversationManager.FindMatchingTextOrNull("str_salutation", Hero.OneToOneConversationHero.CharacterObject), false);
				TextObject textObject = Campaign.Current.ConversationManager.FindMatchingTextOrNull("str_context_line_vampire", CharacterObject.OneToOneConversationCharacter);
				MBTextManager.SetTextVariable("VOICED_LINE", textObject ?? TextObject.GetEmpty(), false);
				flag2 = false;
			}
			else
			{
				bool flag3 = oneToOneConversationHero != null && oneToOneConversationHero.CharacterObject.IsElf() && !oneToOneConversationHero.IsFemale;
				if (flag3)
				{
					StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
					MBTextManager.SetTextVariable("STR_SALUTATION", Campaign.Current.ConversationManager.FindMatchingTextOrNull("str_salutation", Hero.OneToOneConversationHero.CharacterObject), false);
					TextObject textObject2 = Campaign.Current.ConversationManager.FindMatchingTextOrNull("str_context_line_elf", CharacterObject.OneToOneConversationCharacter);
					MBTextManager.SetTextVariable("VOICED_LINE", textObject2 ?? TextObject.GetEmpty(), false);
					flag2 = false;
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00032FC8 File Offset: 0x000311C8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(BanditInteractionsCampaignBehavior), "bandit_start_defender_condition")]
		public static void ChaosCultistBanditTextAndVoiceOverride()
		{
			CultureObject culture = CharacterObject.OneToOneConversationCharacter.Culture;
			bool flag = culture.StringId == "forest_bandits";
			if (flag)
			{
				TextObject textObject = TORTextHelper.GetTextObject("ccultist_robbery", "Your gold or your life!", false);
				MBTextManager.SetTextVariable("ROBBERY_THREAT", textObject, false);
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00033018 File Offset: 0x00031218
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_player_want_to_end_service_as_mercenary_on_condition")]
		public static void EndMercenaryContract(ref bool __result)
		{
			bool flag = Hero.MainHero.IsEnlisted();
			if (flag)
			{
				__result = false;
			}
		}
	}
}
