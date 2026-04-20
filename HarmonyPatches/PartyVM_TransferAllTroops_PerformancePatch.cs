using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Library;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000117 RID: 279
	[HarmonyPatch(typeof(PartyVM), "TransferAllTroops")]
	internal static class PartyVM_TransferAllTroops_PerformancePatch
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x0003813C File Offset: 0x0003633C
		private static bool Prefix(PartyVM __instance, PartyScreenLogic.PartyCommand command)
		{
			__instance.PartyScreenLogic.RemoveZeroCounts();
			MBBindingList<PartyCharacterVM> mbbindingList = ((command.Type == PartyScreenLogic.TroopType.Member) ? __instance.OtherPartyTroops : __instance.OtherPartyPrisoners);
			MBBindingList<PartyCharacterVM> mbbindingList2 = ((command.Type == PartyScreenLogic.TroopType.Member) ? __instance.MainPartyTroops : __instance.MainPartyPrisoners);
			TroopRoster roster = __instance.PartyScreenLogic.GetRoster(PartyScreenLogic.PartyRosterSide.Left, command.Type);
			TroopRoster roster2 = __instance.PartyScreenLogic.GetRoster(PartyScreenLogic.PartyRosterSide.Right, command.Type);
			PartyVM_TransferAllTroops_PerformancePatch.SyncList(__instance, mbbindingList, roster, command.Type, PartyScreenLogic.PartyRosterSide.Left);
			PartyVM_TransferAllTroops_PerformancePatch.SyncList(__instance, mbbindingList2, roster2, command.Type, PartyScreenLogic.PartyRosterSide.Right);
			__instance.OtherPartyComposition.RefreshCounts(__instance.OtherPartyTroops);
			__instance.MainPartyComposition.RefreshCounts(__instance.MainPartyTroops);
			MethodInfo refreshTopInformationMethod = PartyVM_TransferAllTroops_PerformancePatch.RefreshTopInformationMethod;
			if (refreshTopInformationMethod != null)
			{
				refreshTopInformationMethod.Invoke(__instance, null);
			}
			MethodInfo refreshPartyInformationMethod = PartyVM_TransferAllTroops_PerformancePatch.RefreshPartyInformationMethod;
			if (refreshPartyInformationMethod != null)
			{
				refreshPartyInformationMethod.Invoke(__instance, null);
			}
			return false;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00038220 File Offset: 0x00036420
		private static void SyncList(PartyVM partyVm, MBBindingList<PartyCharacterVM> list, TroopRoster roster, PartyScreenLogic.TroopType troopType, PartyScreenLogic.PartyRosterSide rosterSide)
		{
			Dictionary<object, PartyCharacterVM> dictionary = new Dictionary<object, PartyCharacterVM>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				PartyCharacterVM partyCharacterVM = list[i];
				bool flag = ((partyCharacterVM != null) ? partyCharacterVM.Character : null) != null;
				if (flag)
				{
					dictionary[partyCharacterVM.Character] = partyCharacterVM;
				}
			}
			List<PartyCharacterVM> list2 = new List<PartyCharacterVM>(roster.Count);
			for (int j = 0; j < roster.Count; j++)
			{
				CharacterObject characterAtIndex = roster.GetCharacterAtIndex(j);
				PartyCharacterVM partyCharacterVM2;
				bool flag2 = !dictionary.TryGetValue(characterAtIndex, out partyCharacterVM2);
				if (flag2)
				{
					bool flag3 = partyVm.PartyScreenLogic.IsTroopTransferable(troopType, characterAtIndex, (int)rosterSide);
					partyCharacterVM2 = new PartyCharacterVM(partyVm.PartyScreenLogic, partyVm, roster, j, troopType, rosterSide, flag3);
				}
				else
				{
					partyCharacterVM2.Index = j;
					partyCharacterVM2.Troop = roster.GetElementCopyAtIndex(j);
					partyCharacterVM2.ThrowOnPropertyChanged();
				}
				list2.Add(partyCharacterVM2);
			}
			PartyVM_TransferAllTroops_PerformancePatch.ApplyDesiredOrder(list, list2);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00038334 File Offset: 0x00036534
		private static void ApplyDesiredOrder(MBBindingList<PartyCharacterVM> list, List<PartyCharacterVM> desired)
		{
			HashSet<PartyCharacterVM> hashSet = new HashSet<PartyCharacterVM>(desired);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				bool flag = !hashSet.Contains(list[i]);
				if (flag)
				{
					PartyCharacterVM partyCharacterVM = list[i];
					partyCharacterVM.OnFinalize();
					list.RemoveAt(i);
				}
			}
			for (int j = 0; j < desired.Count; j++)
			{
				PartyCharacterVM partyCharacterVM2 = desired[j];
				bool flag2 = j < list.Count && list[j] == partyCharacterVM2;
				if (!flag2)
				{
					int num = -1;
					for (int k = j + 1; k < list.Count; k++)
					{
						bool flag3 = list[k] == partyCharacterVM2;
						if (flag3)
						{
							num = k;
							break;
						}
					}
					bool flag4 = num >= 0;
					if (flag4)
					{
						list.RemoveAt(num);
						list.Insert(j, partyCharacterVM2);
					}
					else
					{
						list.Insert(j, partyCharacterVM2);
					}
				}
			}
			while (list.Count > desired.Count)
			{
				PartyCharacterVM partyCharacterVM3 = list[list.Count - 1];
				partyCharacterVM3.OnFinalize();
				list.RemoveAt(list.Count - 1);
			}
		}

		// Token: 0x040002D3 RID: 723
		private static readonly MethodInfo RefreshPartyInformationMethod = AccessTools.DeclaredMethod(typeof(PartyVM), "RefreshPartyInformation", null, null);

		// Token: 0x040002D4 RID: 724
		private static readonly MethodInfo RefreshTopInformationMethod = AccessTools.DeclaredMethod(typeof(PartyVM), "RefreshTopInformation", null, null);
	}
}
