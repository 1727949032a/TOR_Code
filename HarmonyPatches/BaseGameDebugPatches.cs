using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using SandBox.ViewModelCollection.Nameplate;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.GameManagers;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F6 RID: 246
	[HarmonyPatch]
	public static class BaseGameDebugPatches
	{
		// Token: 0x06000669 RID: 1641 RVA: 0x00032450 File Offset: 0x00030650
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CraftingCampaignBehavior), "CreateTownOrder")]
		public static bool PreventCreateCraftingOrder(Hero orderOwner, int orderSlot)
		{
			return orderOwner != null && orderOwner.CurrentSettlement != null && orderOwner.Occupation != Occupation.Special && !orderOwner.IsAICompanion();
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00032484 File Offset: 0x00030684
		[HarmonyPrefix]
		[HarmonyPatch(typeof(TroopRoster), "EnsureLength")]
		public static bool EnsureLengthProper(int length, ref TroopRosterElement[] ___data, int ____count)
		{
			bool flag = length > 0 && (___data == null || length > ___data.Length);
			if (flag)
			{
				TroopRosterElement[] array = new TroopRosterElement[length];
				for (int i = 0; i < ____count; i++)
				{
					array[i] = ___data[i];
				}
				___data = array;
			}
			return false;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000324E0 File Offset: 0x000306E0
		[HarmonyFinalizer]
		[HarmonyPatch(typeof(MobilePartyAi), "GetBehaviors")]
		public static Exception GetBehaviorsFinalizer(Exception __exception, MobileParty ____mobileParty, ref AiBehavior bestAiBehavior, ref IInteractablePoint behaviorObject, ref CampaignVec2 bestTargetPoint)
		{
			bool flag = __exception != null;
			if (flag)
			{
				bestAiBehavior = AiBehavior.Hold;
				behaviorObject = null;
				bestTargetPoint = ____mobileParty.Position;
			}
			return null;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00032510 File Offset: 0x00030710
		[HarmonyPrefix]
		[HarmonyPatch(typeof(TavernEmployeesCampaignBehavior), "conversation_talk_bard_on_condition")]
		public static bool PreventCrash2(TavernEmployeesCampaignBehavior __instance, ref bool __result)
		{
			bool flag = CharacterObject.OneToOneConversationCharacter.Occupation == Occupation.Musician;
			if (flag)
			{
				List<string> list = new List<string>();
				List<Settlement> list2 = Settlement.All.Where((Settlement x) => x.IsTown && x != Settlement.CurrentSettlement).ToList<Settlement>();
				Settlement settlement = list2.TakeRandom(1).FirstOrDefault<Settlement>();
				bool flag2 = settlement != null;
				if (flag2)
				{
					MBTextManager.SetTextVariable("RANDOM_TOWN", settlement.Name, false);
				}
				list.Add("{=3n1KRLpZ}'My love is far \n I know not where \n Perhaps the winds shall tell me'");
				list.Add("{=NQOQb0C9}'And many thousand bodies lay a-rotting in the sun \n But things like that must be you know for kingdoms to be won'");
				list.Add("{=bs8ayCGX}'A warrior brave you might surely be \n With your blade and your helm and your bold fiery steed \n But I'll give you a warning you'd be wise to heed \n Don't toy with the fishwives of {RANDOM_TOWN}'");
				list.Add("{=3n1KRLpZ}'My love is far \n I know not where \n Perhaps the winds shall tell me'");
				list.Add("{=YequZz6U}'Oh the maidens of {RANDOM_TOWN} are merry and fair \n Plotting their mischief with flowers in their hair \n Were I still a young man I sure would be there \n But now I'll take warmth over trouble'");
				list.Add("{=CM8Tr3lL}'Oh my pocket's been picked \n And my shirt's drenched with sick \n And my head feels like it's come a fit to bursting'");
				list.Add("{=2fbLBXtT}'O'er the whale-road she sped \n She were manned by the dead  \n And the clouds followed black in her wake'");
				string text = list.TakeRandom(1).FirstOrDefault<string>();
				MBTextManager.SetTextVariable("LYRIC_SCRAP", new TextObject(text, null), false);
				__result = true;
			}
			else
			{
				__result = false;
			}
			return false;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00032618 File Offset: 0x00030818
		[HarmonyPrefix]
		[HarmonyPatch(typeof(HotKeyManager), "RegisterInitialContexts")]
		public static bool AddTorContext(ref IEnumerable<GameKeyContext> contexts)
		{
			List<GameKeyContext> list = contexts.ToList<GameKeyContext>();
			bool flag = !list.Any((GameKeyContext x) => x is TORGameKeyContext);
			if (flag)
			{
				list.Add(new TORGameKeyContext());
			}
			contexts = list;
			return true;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00032670 File Offset: 0x00030870
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SettlementNameplatesVM), "OnPartyBaseVisibilityChange")]
		public static bool PreventSettlementNameplateCrash(SettlementNameplatesVM __instance, PartyBase party, IEnumerable<Tuple<Settlement, GameEntity>> ____allHideouts, IEnumerable<Tuple<Settlement, GameEntity>> ____allRetreats, IEnumerable<Tuple<Settlement, GameEntity>> ____allRegularSettlements)
		{
			bool flag = ____allHideouts == null || ____allRetreats == null || ____allRegularSettlements == null;
			return !flag;
		}
	}
}
