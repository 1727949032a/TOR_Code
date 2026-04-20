using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;

namespace TOR_Core.CampaignMechanics.PostBattleLoot
{
	// Token: 0x020001E2 RID: 482
	public static class PendingLootedTroopManager
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x0008D6FC File Offset: 0x0008B8FC
		public static bool HasPendingModifications
		{
			get
			{
				return PendingLootedTroopManager._memberAdditions.TotalManCount > 0 || PendingLootedTroopManager._memberRemovals.TotalManCount > 0 || PendingLootedTroopManager._prisonerAdditions.TotalManCount > 0 || PendingLootedTroopManager._prisonerRemovals.TotalManCount > 0 || PendingLootedTroopManager._clearAllMembers || PendingLootedTroopManager._clearAllPrisoners;
			}
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0008D74C File Offset: 0x0008B94C
		public static void AddPendingMember(CharacterObject character, int count)
		{
			bool flag = count <= 0;
			if (!flag)
			{
				PendingLootedTroopManager._memberAdditions.AddToCounts(character, count, false, 0, 0, true, -1);
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0008D77C File Offset: 0x0008B97C
		public static void RemovePendingMember(CharacterObject character, int count)
		{
			bool flag = count <= 0;
			if (!flag)
			{
				PendingLootedTroopManager._memberRemovals.AddToCounts(character, count, false, 0, 0, true, -1);
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0008D7A9 File Offset: 0x0008B9A9
		public static void ClearPendingMembers()
		{
			PendingLootedTroopManager._clearAllMembers = true;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0008D7B4 File Offset: 0x0008B9B4
		public static void AddPendingPrisoner(CharacterObject character, int count)
		{
			bool flag = count <= 0;
			if (!flag)
			{
				PendingLootedTroopManager._prisonerAdditions.AddToCounts(character, count, false, 0, 0, true, -1);
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0008D7E4 File Offset: 0x0008B9E4
		public static void RemovePendingPrisoner(CharacterObject character, int count)
		{
			bool flag = count <= 0;
			if (!flag)
			{
				PendingLootedTroopManager._prisonerRemovals.AddToCounts(character, count, false, 0, 0, true, -1);
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0008D811 File Offset: 0x0008BA11
		public static void ClearPendingPrisoners()
		{
			PendingLootedTroopManager._clearAllPrisoners = true;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0008D81C File Offset: 0x0008BA1C
		public static void ApplyMemberModifications(TroopRoster roster)
		{
			bool membersApplied = PendingLootedTroopManager._membersApplied;
			if (!membersApplied)
			{
				bool clearAllMembers = PendingLootedTroopManager._clearAllMembers;
				if (clearAllMembers)
				{
					roster.Clear();
				}
				PendingLootedTroopManager.ApplyRemovals(roster, PendingLootedTroopManager._memberRemovals);
				PendingLootedTroopManager.ApplyAdditions(roster, PendingLootedTroopManager._memberAdditions);
				PendingLootedTroopManager._membersApplied = true;
				PendingLootedTroopManager.TryClearAfterBothApplied();
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0008D86C File Offset: 0x0008BA6C
		public static void ApplyPrisonerModifications(TroopRoster roster)
		{
			bool prisonersApplied = PendingLootedTroopManager._prisonersApplied;
			if (!prisonersApplied)
			{
				bool clearAllPrisoners = PendingLootedTroopManager._clearAllPrisoners;
				if (clearAllPrisoners)
				{
					roster.Clear();
				}
				PendingLootedTroopManager.ApplyRemovals(roster, PendingLootedTroopManager._prisonerRemovals);
				PendingLootedTroopManager.ApplyAdditions(roster, PendingLootedTroopManager._prisonerAdditions);
				PendingLootedTroopManager._prisonersApplied = true;
				PendingLootedTroopManager.TryClearAfterBothApplied();
			}
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0008D8B9 File Offset: 0x0008BAB9
		public static void ConsumeMemberModifications()
		{
			PendingLootedTroopManager._memberAdditions.Clear();
			PendingLootedTroopManager._memberRemovals.Clear();
			PendingLootedTroopManager._clearAllMembers = false;
			PendingLootedTroopManager._membersApplied = false;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0008D8DE File Offset: 0x0008BADE
		public static void ConsumePrisonerModifications()
		{
			PendingLootedTroopManager._prisonerAdditions.Clear();
			PendingLootedTroopManager._prisonerRemovals.Clear();
			PendingLootedTroopManager._clearAllPrisoners = false;
			PendingLootedTroopManager._prisonersApplied = false;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0008D904 File Offset: 0x0008BB04
		public static void ResetAllPendingState()
		{
			PendingLootedTroopManager._memberAdditions.Clear();
			PendingLootedTroopManager._memberRemovals.Clear();
			PendingLootedTroopManager._prisonerAdditions.Clear();
			PendingLootedTroopManager._prisonerRemovals.Clear();
			PendingLootedTroopManager._clearAllMembers = false;
			PendingLootedTroopManager._clearAllPrisoners = false;
			PendingLootedTroopManager._membersApplied = false;
			PendingLootedTroopManager._prisonersApplied = false;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0008D958 File Offset: 0x0008BB58
		private static void TryClearAfterBothApplied()
		{
			bool flag = PendingLootedTroopManager._membersApplied && PendingLootedTroopManager._prisonersApplied;
			if (flag)
			{
				PendingLootedTroopManager.ClearAll();
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0008D980 File Offset: 0x0008BB80
		private static void ClearAll()
		{
			PendingLootedTroopManager._memberAdditions.Clear();
			PendingLootedTroopManager._memberRemovals.Clear();
			PendingLootedTroopManager._prisonerAdditions.Clear();
			PendingLootedTroopManager._prisonerRemovals.Clear();
			PendingLootedTroopManager._clearAllMembers = false;
			PendingLootedTroopManager._clearAllPrisoners = false;
			PendingLootedTroopManager._membersApplied = false;
			PendingLootedTroopManager._prisonersApplied = false;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0008D9D4 File Offset: 0x0008BBD4
		private static void ApplyRemovals(TroopRoster roster, TroopRoster removals)
		{
			bool flag = removals == null || removals.TotalManCount == 0;
			if (!flag)
			{
				foreach (TroopRosterElement troopRosterElement in removals.GetTroopRoster())
				{
					bool flag2 = troopRosterElement.Number <= 0;
					if (!flag2)
					{
						int troopCount = roster.GetTroopCount(troopRosterElement.Character);
						int num = Math.Min(troopCount, troopRosterElement.Number);
						bool flag3 = num > 0;
						if (flag3)
						{
							roster.AddToCounts(troopRosterElement.Character, -num, false, 0, 0, true, -1);
						}
					}
				}
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0008DA90 File Offset: 0x0008BC90
		private static void ApplyAdditions(TroopRoster roster, TroopRoster additions)
		{
			bool flag = additions == null || additions.TotalManCount == 0;
			if (!flag)
			{
				foreach (TroopRosterElement troopRosterElement in additions.GetTroopRoster())
				{
					bool flag2 = troopRosterElement.Number > 0;
					if (flag2)
					{
						roster.AddToCounts(troopRosterElement.Character, troopRosterElement.Number, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x04000963 RID: 2403
		private static TroopRoster _memberAdditions = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x04000964 RID: 2404
		private static TroopRoster _memberRemovals = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x04000965 RID: 2405
		private static TroopRoster _prisonerAdditions = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x04000966 RID: 2406
		private static TroopRoster _prisonerRemovals = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x04000967 RID: 2407
		private static bool _clearAllMembers;

		// Token: 0x04000968 RID: 2408
		private static bool _clearAllPrisoners;

		// Token: 0x04000969 RID: 2409
		private static bool _membersApplied;

		// Token: 0x0400096A RID: 2410
		private static bool _prisonersApplied;
	}
}
