using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200009C RID: 156
	public class TORTroopSupplierModel : DefaultTroopSupplierProbabilityModel
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00022DD0 File Offset: 0x00020FD0
		public override void EnqueueTroopSpawnProbabilitiesAccordingToUnitSpawnPrioritization(MapEventParty battleParty, FlattenedTroopRoster priorityTroops, bool includePlayer, int sizeOfSide, bool forcePriorityTroops, List<ValueTuple<FlattenedTroopRosterElement, MapEventParty, float>> priorityList)
		{
			bool flag = battleParty.Party != null && battleParty.Party.MobileParty != null && battleParty.Party.MobileParty.IsLordParty;
			bool flag2 = battleParty.Party != null && battleParty.Party.MapEvent != null && battleParty.Party.MapEvent.IsPlayerMapEvent;
			bool flag3 = forcePriorityTroops || (priorityTroops != null && priorityTroops.Count<FlattenedTroopRosterElement>() > 0) || !flag || !flag2;
			if (flag3)
			{
				base.EnqueueTroopSpawnProbabilitiesAccordingToUnitSpawnPrioritization(battleParty, priorityTroops, includePlayer, sizeOfSide, forcePriorityTroops, priorityList);
			}
			else
			{
				MapEvent battle = PlayerEncounter.Battle;
				bool flag4 = battle != null && battle.IsSiegeAmbush && battleParty.Party == PartyBase.MainParty;
				if (flag4)
				{
					UnitSpawnPrioritizations unitSpawnPrioritization = Game.Current.UnitSpawnPrioritization;
				}
				List<FlattenedTroopRosterElement> list = battleParty.Troops.ToList<FlattenedTroopRosterElement>();
				bool flag5 = list.AnyQ((FlattenedTroopRosterElement x) => x.Troop.HasAttribute("ArtilleryCrew"));
				int num = 0;
				list.Shuffle<FlattenedTroopRosterElement>();
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in list)
				{
					bool flag6 = this.CanTroopJoinBattle(flattenedTroopRosterElement, includePlayer);
					if (flag6)
					{
						bool isHero = flattenedTroopRosterElement.Troop.IsHero;
						if (isHero)
						{
							float num2 = 1000f;
							bool isHumanPlayerCharacter = flattenedTroopRosterElement.Troop.HeroObject.IsHumanPlayerCharacter;
							if (isHumanPlayerCharacter)
							{
								num2 *= 5f;
							}
							priorityList.Add(new ValueTuple<FlattenedTroopRosterElement, MapEventParty, float>(flattenedTroopRosterElement, battleParty, num2));
						}
						else
						{
							float num2 = 10f;
							bool flag7 = flag5 && num <= 6;
							if (!flag7)
							{
								goto IL_01D1;
							}
							bool flag8 = flattenedTroopRosterElement.Troop.HasAttribute("ArtilleryCrew");
							if (!flag8)
							{
								goto IL_01D1;
							}
							num2 *= 15f;
							num++;
							IL_02AD:
							num2 *= MBRandom.RandomFloatRanged(0.9f, 1.1f);
							priorityList.Add(new ValueTuple<FlattenedTroopRosterElement, MapEventParty, float>(flattenedTroopRosterElement, battleParty, num2));
							continue;
							IL_01D1:
							bool flag9 = flattenedTroopRosterElement.Troop.DefaultFormationClass == FormationClass.Infantry && this.CalculateRatioOfFormationClass(FormationClass.Infantry, priorityList) < this.DesiredInfantryRatio;
							if (flag9)
							{
								num2 *= 10f;
								goto IL_02AD;
							}
							bool flag10 = flattenedTroopRosterElement.Troop.DefaultFormationClass == FormationClass.Ranged && this.CalculateRatioOfFormationClass(FormationClass.Ranged, priorityList) < this.DesiredRangedRatio;
							if (flag10)
							{
								num2 *= 10f;
								goto IL_02AD;
							}
							bool flag11 = flattenedTroopRosterElement.Troop.DefaultFormationClass == FormationClass.Cavalry && this.CalculateRatioOfFormationClass(FormationClass.Cavalry, priorityList) < this.DesiredCavalryRatio;
							if (flag11)
							{
								num2 *= 10f;
								goto IL_02AD;
							}
							bool flag12 = flattenedTroopRosterElement.Troop.DefaultFormationClass == FormationClass.HorseArcher && this.CalculateRatioOfFormationClass(FormationClass.HorseArcher, priorityList) < this.DesiredRangedCavalryRatio;
							if (flag12)
							{
								num2 *= 10f;
								goto IL_02AD;
							}
							goto IL_02AD;
						}
					}
				}
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000230F0 File Offset: 0x000212F0
		private bool CanTroopJoinBattle(FlattenedTroopRosterElement troopRoster, bool includePlayer)
		{
			return !troopRoster.IsWounded && !troopRoster.IsRouted && !troopRoster.IsKilled && (includePlayer || !troopRoster.Troop.IsPlayerCharacter);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00023138 File Offset: 0x00021338
		private float CalculateRatioOfFormationClass(FormationClass formationClass, List<ValueTuple<FlattenedTroopRosterElement, MapEventParty, float>> priorityList)
		{
			bool flag = priorityList.Count == 0;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = (float)(priorityList.WhereQ((ValueTuple<FlattenedTroopRosterElement, MapEventParty, float> x) => x.Item1.Troop.DefaultFormationClass == formationClass).Count<ValueTuple<FlattenedTroopRosterElement, MapEventParty, float>>() / priorityList.Count);
			}
			return num;
		}

		// Token: 0x040001C6 RID: 454
		private readonly float DesiredCavalryRatio = 0.15f;

		// Token: 0x040001C7 RID: 455
		private readonly float DesiredInfantryRatio = 0.5f;

		// Token: 0x040001C8 RID: 456
		private readonly float DesiredRangedRatio = 0.25f;

		// Token: 0x040001C9 RID: 457
		private readonly float DesiredRangedCavalryRatio = 0.1f;
	}
}
