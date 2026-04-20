using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.GameManagers;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000110 RID: 272
	[HarmonyPatch]
	public class MainMenuOptionsPatches
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x000377D8 File Offset: 0x000359D8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Module), "GetInitialStateOptions")]
		public static void MainMenuSkipStoryMode(ref IEnumerable<InitialStateOption> __result)
		{
			List<InitialStateOption> list = new List<InitialStateOption>();
			list = __result.Where((InitialStateOption x) => x.Id != "StoryModeNewGame" && x.Id != "SandBoxNewGame").ToList<InitialStateOption>();
			string text = "TORNewgame";
			TextObject textObject = new TextObject("{=str_tor_menu_enter_game}Enter the Old World", null);
			int num = 3;
			Action action;
			if ((action = MainMenuOptionsPatches.<>O.<0>__OnCLick) == null)
			{
				action = (MainMenuOptionsPatches.<>O.<0>__OnCLick = new Action(MainMenuOptionsPatches.OnCLick));
			}
			Func<ValueTuple<bool, TextObject>> func;
			if ((func = MainMenuOptionsPatches.<>O.<1>__IsDisabledAndReason) == null)
			{
				func = (MainMenuOptionsPatches.<>O.<1>__IsDisabledAndReason = new Func<ValueTuple<bool, TextObject>>(MainMenuOptionsPatches.IsDisabledAndReason));
			}
			InitialStateOption initialStateOption = new InitialStateOption(text, textObject, num, action, func, null, null);
			string text2 = "TORForceLoad";
			TextObject textObject2 = new TextObject("{=str_tor_menu_shader_cache}Build Shader Cache", null);
			int num2 = 4;
			Action action2;
			if ((action2 = MainMenuOptionsPatches.<>O.<2>__OnForceClick) == null)
			{
				action2 = (MainMenuOptionsPatches.<>O.<2>__OnForceClick = new Action(MainMenuOptionsPatches.OnForceClick));
			}
			Func<ValueTuple<bool, TextObject>> func2;
			if ((func2 = MainMenuOptionsPatches.<>O.<1>__IsDisabledAndReason) == null)
			{
				func2 = (MainMenuOptionsPatches.<>O.<1>__IsDisabledAndReason = new Func<ValueTuple<bool, TextObject>>(MainMenuOptionsPatches.IsDisabledAndReason));
			}
			InitialStateOption initialStateOption2 = new InitialStateOption(text2, textObject2, num2, action2, func2, null, null);
			list.Add(initialStateOption);
			list.Add(initialStateOption2);
			list.Sort((InitialStateOption x, InitialStateOption y) => x.OrderIndex.CompareTo(y.OrderIndex));
			__result = list;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000378EF File Offset: 0x00035AEF
		private static void OnForceClick()
		{
			MainMenuOptionsPatches.DisplayWindow();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000378F8 File Offset: 0x00035AF8
		private static void DisplayWindow()
		{
			string text = new TextObject("{=tor_menu_shader_cache_popup_message}This will load a scene with all the unique troops and NPCs present in our mod. The purpose of this is to compile the local shader cache on your PC.\nWhen you see the deployment phase, the process is complete!\n \nTHIS WILL TAKE A LONG TIME!!!\nOur users report anything between 20 and 70 minutes.\n \nThis ensures that you won't need to compile the shaders individually during normal gameplay, as it can cause issues with stability.\nThis is meant to reduce the number of UI portrait generation crashes and also eliminate the long battle loading times during normal gameplay.", null).ToString();
			string text2 = new TextObject("{=tor_menu_shader_cache_popup_title}Important warning", null).ToString();
			string text3 = text;
			bool flag = true;
			bool flag2 = true;
			string text4 = new TextObject("{=tor_menu_shader_cache_popup_confirm}Do it", null).ToString();
			string text5 = new TextObject("{=tor_menu_shader_cache_popup_reject}Not now", null).ToString();
			Action action;
			if ((action = MainMenuOptionsPatches.<>O.<3>__BuildShaderCache) == null)
			{
				action = (MainMenuOptionsPatches.<>O.<3>__BuildShaderCache = new Action(MainMenuOptionsPatches.BuildShaderCache));
			}
			Action action2;
			if ((action2 = MainMenuOptionsPatches.<>O.<4>__HideWindow) == null)
			{
				action2 = (MainMenuOptionsPatches.<>O.<4>__HideWindow = new Action(MainMenuOptionsPatches.HideWindow));
			}
			InquiryData inquiryData = new InquiryData(text2, text3, flag, flag2, text4, text5, action, action2, "", 0f, null, null, null);
			InformationManager.ShowInquiry(inquiryData, false, false);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0003799C File Offset: 0x00035B9C
		private static void HideWindow()
		{
			InformationManager.HideInquiry();
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000379A5 File Offset: 0x00035BA5
		private static void BuildShaderCache()
		{
			MBGameManager.StartNewGame(new TORShaderGameManager());
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000379B3 File Offset: 0x00035BB3
		private static void OnCLick()
		{
			MBGameManager.StartNewGame(new TorCampaignGameManager(() => new Campaign(CampaignGameMode.Campaign)));
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x000379E0 File Offset: 0x00035BE0
		private static ValueTuple<bool, TextObject> IsDisabledAndReason()
		{
			TextObject textObject = new TextObject("{=tor_disabled_during_installation}Disabled during installation.", null);
			return new ValueTuple<bool, TextObject>(Module.CurrentModule.IsOnlyCoreContentEnabled, textObject);
		}

		// Token: 0x020003D7 RID: 983
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001071 RID: 4209
			public static Action <0>__OnCLick;

			// Token: 0x04001072 RID: 4210
			public static Func<ValueTuple<bool, TextObject>> <1>__IsDisabledAndReason;

			// Token: 0x04001073 RID: 4211
			public static Action <2>__OnForceClick;

			// Token: 0x04001074 RID: 4212
			public static Action <3>__BuildShaderCache;

			// Token: 0x04001075 RID: 4213
			public static Action <4>__HideWindow;
		}
	}
}
