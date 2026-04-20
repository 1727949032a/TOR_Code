using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010B RID: 267
	[HarmonyPatch(typeof(CampaignInformationManager), "NewLogEntryAdded")]
	public static class LogEntryNotificationPatch
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x0003661C File Offset: 0x0003481C
		public static bool Prefix(LogEntry log)
		{
			IChatNotification chatNotification = log as IChatNotification;
			bool flag = chatNotification == null || !chatNotification.IsVisibleNotification;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				TakePrisonerLogEntry takePrisonerLogEntry = log as TakePrisonerLogEntry;
				if (takePrisonerLogEntry == null)
				{
					EndCaptivityLogEntry endCaptivityLogEntry = log as EndCaptivityLogEntry;
					if (endCaptivityLogEntry == null)
					{
						CharacterKilledLogEntry characterKilledLogEntry = log as CharacterKilledLogEntry;
						if (characterKilledLogEntry == null)
						{
							MakePeaceLogEntry makePeaceLogEntry = log as MakePeaceLogEntry;
							if (makePeaceLogEntry == null)
							{
								DeclareWarLogEntry declareWarLogEntry = log as DeclareWarLogEntry;
								if (declareWarLogEntry == null)
								{
									ChangeSettlementOwnerLogEntry changeSettlementOwnerLogEntry = log as ChangeSettlementOwnerLogEntry;
									if (changeSettlementOwnerLogEntry == null)
									{
										BattleStartedLogEntry battleStartedLogEntry = log as BattleStartedLogEntry;
										if (battleStartedLogEntry == null)
										{
											MercenaryClanChangedKingdomLogEntry mercenaryClanChangedKingdomLogEntry = log as MercenaryClanChangedKingdomLogEntry;
											if (mercenaryClanChangedKingdomLogEntry == null)
											{
												ClanChangeKingdomLogEntry clanChangeKingdomLogEntry = log as ClanChangeKingdomLogEntry;
												if (clanChangeKingdomLogEntry == null)
												{
													KingdomDecisionConcludedLogEntry kingdomDecisionConcludedLogEntry = log as KingdomDecisionConcludedLogEntry;
													flag2 = kingdomDecisionConcludedLogEntry == null || LogEntryNotificationPatch.IsRelevantKingdomDecisionLog(kingdomDecisionConcludedLogEntry);
												}
												else
												{
													flag2 = LogEntryNotificationPatch.IsRelevantClanChangeLog(clanChangeKingdomLogEntry);
												}
											}
											else
											{
												flag2 = LogEntryNotificationPatch.IsRelevantMercenaryLog(mercenaryClanChangedKingdomLogEntry);
											}
										}
										else
										{
											flag2 = LogEntryNotificationPatch.IsRelevantBattleLog(battleStartedLogEntry);
										}
									}
									else
									{
										flag2 = LogEntryNotificationPatch.IsRelevantSettlementOwnerLog(changeSettlementOwnerLogEntry);
									}
								}
								else
								{
									flag2 = LogEntryNotificationPatch.IsRelevantWarLog(declareWarLogEntry);
								}
							}
							else
							{
								flag2 = LogEntryNotificationPatch.IsRelevantPeaceLog(makePeaceLogEntry);
							}
						}
						else
						{
							flag2 = LogEntryNotificationPatch.IsRelevantKilledLog(characterKilledLogEntry);
						}
					}
					else
					{
						flag2 = LogEntryNotificationPatch.IsRelevantEndCaptivityLog(endCaptivityLogEntry);
					}
				}
				else
				{
					flag2 = LogEntryNotificationPatch.IsRelevantPrisonerLog(takePrisonerLogEntry);
				}
			}
			return flag2;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00036750 File Offset: 0x00034950
		private static bool IsRelevantPrisonerLog(TakePrisonerLogEntry log)
		{
			bool flag = TORNotificationHelper.IsHeroRelevantToPlayer(log.Prisoner);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = TORNotificationHelper.IsHeroRelevantToPlayer(log.CapturerHero);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = TORNotificationHelper.IsFactionRelevantToPlayer(log.CapturerPartyMapFaction);
					flag2 = flag4;
				}
			}
			return flag2;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0003679C File Offset: 0x0003499C
		private static bool IsRelevantEndCaptivityLog(EndCaptivityLogEntry log)
		{
			return TORNotificationHelper.IsHeroRelevantToPlayer(log.Prisoner);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000367C4 File Offset: 0x000349C4
		private static bool IsRelevantKilledLog(CharacterKilledLogEntry log)
		{
			bool flag = TORNotificationHelper.IsHeroRelevantToPlayer(log.Victim);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = log.Killer != null && TORNotificationHelper.IsHeroRelevantToPlayer(log.Killer);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00036808 File Offset: 0x00034A08
		private static bool IsRelevantPeaceLog(MakePeaceLogEntry log)
		{
			Kingdom kingdom = log.Faction1 as Kingdom;
			bool flag = kingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(kingdom);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Kingdom kingdom2 = log.Faction2 as Kingdom;
				bool flag3 = kingdom2 != null && TORNotificationHelper.IsKingdomRelevantToPlayer(kingdom2);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = TORNotificationHelper.IsFactionRelevantToPlayer(log.Faction1);
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = TORNotificationHelper.IsFactionRelevantToPlayer(log.Faction2);
						flag2 = flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00036888 File Offset: 0x00034A88
		private static bool IsRelevantWarLog(DeclareWarLogEntry log)
		{
			Kingdom kingdom = log.Faction1 as Kingdom;
			bool flag = kingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(kingdom);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Kingdom kingdom2 = log.Faction2 as Kingdom;
				bool flag3 = kingdom2 != null && TORNotificationHelper.IsKingdomRelevantToPlayer(kingdom2);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = TORNotificationHelper.IsFactionRelevantToPlayer(log.Faction1);
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = TORNotificationHelper.IsFactionRelevantToPlayer(log.Faction2);
						flag2 = flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00036908 File Offset: 0x00034B08
		private static bool IsRelevantSettlementOwnerLog(ChangeSettlementOwnerLogEntry log)
		{
			bool flag = log.Settlement != null && log.Settlement.OwnerClan == Clan.PlayerClan;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Settlement settlement = log.Settlement;
				bool flag3;
				if (settlement == null)
				{
					flag3 = null != null;
				}
				else
				{
					Clan ownerClan = settlement.OwnerClan;
					flag3 = ((ownerClan != null) ? ownerClan.Kingdom : null) != null;
				}
				bool flag4 = flag3 && TORNotificationHelper.IsKingdomRelevantToPlayer(log.Settlement.OwnerClan.Kingdom);
				flag2 = flag4;
			}
			return flag2;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00036980 File Offset: 0x00034B80
		private static bool IsRelevantBattleLog(BattleStartedLogEntry log)
		{
			FieldInfo attackerFactionField = LogEntryNotificationPatch.AttackerFactionField;
			IFaction faction = ((attackerFactionField != null) ? attackerFactionField.GetValue(log) : null) as IFaction;
			FieldInfo settlementField = LogEntryNotificationPatch.SettlementField;
			Settlement settlement = ((settlementField != null) ? settlementField.GetValue(log) : null) as Settlement;
			bool flag = faction != null && TORNotificationHelper.IsFactionRelevantToPlayer(faction);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3;
				if (settlement == null)
				{
					flag3 = null != null;
				}
				else
				{
					Clan ownerClan = settlement.OwnerClan;
					flag3 = ((ownerClan != null) ? ownerClan.Kingdom : null) != null;
				}
				bool flag4 = flag3 && TORNotificationHelper.IsKingdomRelevantToPlayer(settlement.OwnerClan.Kingdom);
				if (flag4)
				{
					flag2 = true;
				}
				else
				{
					bool flag5 = ((settlement != null) ? settlement.MapFaction : null) != null && TORNotificationHelper.IsFactionRelevantToPlayer(settlement.MapFaction);
					flag2 = flag5;
				}
			}
			return flag2;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00036A34 File Offset: 0x00034C34
		private static bool IsRelevantMercenaryLog(MercenaryClanChangedKingdomLogEntry log)
		{
			bool flag = log.Clan == Clan.PlayerClan;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = log.OldKingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(log.OldKingdom);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = log.NewKingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(log.NewKingdom);
					flag2 = flag4;
				}
			}
			return flag2;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00036A98 File Offset: 0x00034C98
		private static bool IsRelevantClanChangeLog(ClanChangeKingdomLogEntry log)
		{
			bool flag = log.Clan == Clan.PlayerClan;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = log.OldKingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(log.OldKingdom);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = log.NewKingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(log.NewKingdom);
					flag2 = flag4;
				}
			}
			return flag2;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00036AFC File Offset: 0x00034CFC
		private static bool IsRelevantKingdomDecisionLog(KingdomDecisionConcludedLogEntry log)
		{
			bool debugkingdomDecisions = LogEntryNotificationPatch.DebugkingdomDecisions;
			bool flag;
			if (debugkingdomDecisions)
			{
				flag = true;
			}
			else
			{
				bool flag2 = log.Kingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(log.Kingdom);
				flag = flag2;
			}
			return flag;
		}

		// Token: 0x040002C0 RID: 704
		private static readonly bool DebugkingdomDecisions = false;

		// Token: 0x040002C1 RID: 705
		private static readonly FieldInfo AttackerFactionField = typeof(BattleStartedLogEntry).GetField("_attackerFaction", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x040002C2 RID: 706
		private static readonly FieldInfo SettlementField = typeof(BattleStartedLogEntry).GetField("_settlement", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
