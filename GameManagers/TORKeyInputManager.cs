using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.GameManagers
{
	// Token: 0x02000126 RID: 294
	public static class TORKeyInputManager
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0003B1C0 File Offset: 0x000393C0
		public static void Initialize()
		{
			TORKeyInputManager.InitializeHotKeyManager();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0003B1CC File Offset: 0x000393CC
		private static void InitializeHotKeyManager()
		{
			Dictionary<string, GameKeyContext>.ValueCollection allCategories = HotKeyManager.GetAllCategories();
			List<GameKeyContext> list = new List<GameKeyContext>();
			foreach (GameKeyContext gameKeyContext in allCategories)
			{
				list.Add(gameKeyContext);
			}
			bool flag = !list.Any((GameKeyContext x) => x is TORGameKeyContext);
			if (flag)
			{
				list.Add(new TORGameKeyContext());
			}
			HotKeyManager.RegisterInitialContexts(list, true);
			string text = "TORGameKeyContext";
			GameText gameText = Module.CurrentModule.GlobalTextManager.GetGameText("str_key_category_name");
			gameText.AddVariationWithId(text, new TextObject("{=tor_key_category_name}The Old Realms", null), new List<GameTextManager.ChoiceTag>());
			GameText gameText2 = Module.CurrentModule.GlobalTextManager.GetGameText("str_key_name");
			string text2 = text + "_" + 111.ToString();
			gameText2.AddVariationWithId(text2, new TextObject("{=tor_spellcasting_mode_key}Quick Cast Selection Menu", null), new List<GameTextManager.ChoiceTag>());
			string text3 = text + "_" + 112.ToString();
			gameText2.AddVariationWithId(text3, new TextObject("{=tor_quick_cast_key}Quick Cast", null), new List<GameTextManager.ChoiceTag>());
			string text4 = text + "_" + 113.ToString();
			gameText2.AddVariationWithId(text4, new TextObject("{=tor_career_ability_key}Career Ability", null), new List<GameTextManager.ChoiceTag>());
			TextObject textObject = new TextObject("{=tor_spellcasting_mode_description}1) During battle pressing Q puts you into aiming mode, a reticule will appear and you will be able to target your spells. Aiming mode is accompanied by a visual animation on your character.\n2) Using the mouse wheel will switch between your spells (if you have learned multiple)\n3) New UI elements will appear on the bottom left of your screen, with an image representing your selected spell and a cooldown times \n4) Spells are reliant on the user's Winds of Magic (mana), this is fairly self-explanatory. It is regained over time on the campaign map.", null);
			GameText gameText3 = Module.CurrentModule.GlobalTextManager.GetGameText("str_key_description");
			gameText3.AddVariationWithId(text2, textObject, new List<GameTextManager.ChoiceTag>());
			gameText3.AddVariationWithId(text3, new TextObject("{=tor_quick_cast_description}Cast spells or prayers without needing to switch to spell cast mode. Warning: There is no target indication and the Spells follow predefined casting order. For targeted casting, always use the Spellcaster mode", null), new List<GameTextManager.ChoiceTag>());
			gameText3.AddVariationWithId(text4, new TextObject("{=tor_career_ability_description}Starting Career ability, like the mistform for the Vampire Counts, or Knightly strike of the Grailknight", null), new List<GameTextManager.ChoiceTag>());
		}
	}
}
