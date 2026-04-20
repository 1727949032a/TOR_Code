using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.PostBattleLoot;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.RaiseDead
{
	// Token: 0x020001DF RID: 479
	public class PostBattleCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F28 RID: 3880 RVA: 0x0008C211 File Offset: 0x0008A411
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.InitializeRaiseableCharacters));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.PostBattleEvent));
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0008C244 File Offset: 0x0008A444
		private void PostBattleEvent(MapEvent mapEvent)
		{
			bool flag = Hero.MainHero.IsEnlisted();
			if (!flag)
			{
				bool flag2 = Hero.MainHero.Culture.StringId == "battania";
				if (flag2)
				{
					bool flag3 = !TreeSpiritHelpers.CanBindTreeSpirits();
					if (flag3)
					{
						return;
					}
					bool flag4 = !MobileParty.MainParty.InElfForest();
					if (flag4)
					{
						return;
					}
					List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
					Hero hero = memberHeroes.Where((Hero x) => x.IsSpellSinger()).MaxBy((Hero x) => x.GetSkillValue(TORSkills.Spellcraft));
					int treeSpiritCounts = this.GetTreeSpiritCounts(hero);
					bool flag5 = treeSpiritCounts > 0;
					if (flag5)
					{
						CharacterObject characterObject = this._treeSpiritUnits.FirstOrDefault<CharacterObject>();
						bool flag6 = characterObject != null;
						if (flag6)
						{
							PlayerEncounter.Current.RosterToReceiveLootMembers.AddToCounts(characterObject, treeSpiritCounts, false, 0, 0, true, -1);
						}
					}
				}
				bool flag7 = mapEvent.PlayerSide == mapEvent.WinningSide && Hero.MainHero.CanRaiseDead();
				if (flag7)
				{
					List<CharacterObject> list = new List<CharacterObject>();
					HashSet<int> hashSet = new HashSet<int>();
					bool flag8 = Hero.MainHero.HasAnyCareer() && Hero.MainHero.GetAllCareerChoices().Contains("DoomRiderPassive4");
					if (flag8)
					{
						List<CharacterObject> list2 = this.CalculateBloodKnightsCandidates(mapEvent, hashSet);
						list.AddRange(list2);
					}
					List<CharacterObject> list3 = this.CalculateRaiseDeadTroops(mapEvent, hashSet);
					list.AddRange(list3);
					for (int i = 0; i < list.Count; i++)
					{
						PlayerEncounter.Current.RosterToReceiveLootMembers.AddToCounts(list[i], 1, false, 0, 0, true, -1);
					}
				}
				bool flag9 = mapEvent.PlayerSide == mapEvent.WinningSide && Hero.MainHero.Culture.StringId == "aserai";
				if (flag9)
				{
					ValueTuple<TroopRoster, List<TroopRosterElement>> valueTuple = this.CalculateGreenskinRecruitment(mapEvent);
					foreach (TroopRosterElement troopRosterElement in valueTuple.Item1.GetTroopRoster())
					{
						bool flag10 = troopRosterElement.Number > 0;
						if (flag10)
						{
							PendingLootedTroopManager.AddPendingMember(troopRosterElement.Character, troopRosterElement.Number);
						}
					}
					foreach (TroopRosterElement troopRosterElement2 in valueTuple.Item2)
					{
						bool flag11 = troopRosterElement2.Number > 0;
						if (flag11)
						{
							PendingLootedTroopManager.RemovePendingPrisoner(troopRosterElement2.Character, troopRosterElement2.Number);
						}
					}
				}
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0008C534 File Offset: 0x0008A734
		private void InitializeRaiseableCharacters(CampaignGameStarter starter)
		{
			MBReadOnlyList<CharacterObject> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<CharacterObject>();
			this._raiseableCharacters = objectTypeList.Where((CharacterObject character) => character.IsBasicTroop && character.IsUndead() && character.Race == FaceGen.GetRaceOrDefault("skeleton") && !character.HasAttribute("NecromancerChampion")).ToList<CharacterObject>();
			this._treeSpiritUnits.Add(MBObjectManager.Instance.GetObject<CharacterObject>("tor_we_dryad"));
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0008C598 File Offset: 0x0008A798
		private List<CharacterObject> CalculateBloodKnightsCandidates(MapEvent mapEvent, HashSet<int> consumedTroopIndices)
		{
			List<CharacterObject> list = new List<CharacterObject>();
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_bd_blooddragon_initiate");
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
			int num = 0;
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				IEnumerable<FlattenedTroopRosterElement> enumerable = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
				{
					bool flag = flattenedTroopRosterElement.Troop.IsUndead() || flattenedTroopRosterElement.Troop.IsBeastman() || flattenedTroopRosterElement.Troop.IsGreenskin();
					if (flag)
					{
						num++;
					}
					else
					{
						float num2 = ((flattenedTroopRosterElement.Troop.Tier < 4) ? 0.05f : 0.1f);
						bool flag2 = MBRandom.RandomFloat < num2;
						if (flag2)
						{
							list.Add(@object);
							consumedTroopIndices.Add(num);
						}
						num++;
					}
				}
			}
			return list;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0008C700 File Offset: 0x0008A900
		private List<CharacterObject> CalculateRaiseDeadTroops(MapEvent mapEvent, HashSet<int> consumedTroopIndices)
		{
			List<CharacterObject> list = new List<CharacterObject>();
			double num = (double)(from hero in Hero.MainHero.PartyBelongedTo.GetMemberHeroes()
				select hero.GetRaiseDeadChance()).Max();
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
			int num2 = 0;
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				IEnumerable<FlattenedTroopRosterElement> enumerable = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
				{
					bool flag = flattenedTroopRosterElement.Troop.IsOrc() || flattenedTroopRosterElement.Troop.IsGoblin();
					if (flag)
					{
						num2++;
					}
					else
					{
						bool flag2 = consumedTroopIndices.Contains(num2);
						if (flag2)
						{
							num2++;
						}
						else
						{
							bool flag3 = (double)MBRandom.RandomFloat <= num;
							if (flag3)
							{
								list.Add(this._raiseableCharacters.GetRandomElement<CharacterObject>());
							}
							num2++;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0008C87C File Offset: 0x0008AA7C
		private int GetTreeSpiritCounts(Hero spellsinger)
		{
			List<CharacterObject> list = new List<CharacterObject>();
			int num = spellsinger.Level / 2;
			float successChance = TreeSpiritHelpers.GetSuccessChance(spellsinger);
			int num2 = 0;
			for (int i = 0; i <= num; i++)
			{
				bool flag = MBRandom.RandomFloat <= successChance;
				if (flag)
				{
					num2++;
				}
			}
			return num2;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0008C8DC File Offset: 0x0008AADC
		[return: TupleElementNames(new string[] { "received", "removed" })]
		private ValueTuple<TroopRoster, List<TroopRosterElement>> CalculateGreenskinRecruitment(MapEvent mapEvent)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			List<TroopRosterElement> list = new List<TroopRosterElement>();
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				PartyBase party = mapEventParty.Party;
				string text;
				if (party == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = party.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag = text == "aserai";
				PartyBase party2 = mapEventParty.Party;
				bool? flag2;
				if (party2 == null)
				{
					flag2 = null;
				}
				else
				{
					MobileParty mobileParty = party2.MobileParty;
					flag2 = ((mobileParty != null) ? new bool?(mobileParty.IsBandit) : null);
				}
				bool? flag3 = flag2;
				bool valueOrDefault = flag3.GetValueOrDefault();
				bool flag4 = !flag && !valueOrDefault;
				if (!flag4)
				{
					List<FlattenedTroopRosterElement> list2 = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => (x.IsWounded || x.IsRouted) && (x.Troop.IsGoblin() || x.Troop.IsOrc())).ToList<FlattenedTroopRosterElement>();
					foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in list2)
					{
						bool flag5 = valueOrDefault;
						if (flag5)
						{
							string text2 = (flattenedTroopRosterElement.Troop.IsOrc() ? "tor_gs_orc_boy" : "tor_gs_goblin");
							CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(text2);
							bool flag6 = @object == null;
							if (!flag6)
							{
								troopRoster.Add(new TroopRosterElement(@object)
								{
									Number = 1
								});
								TroopRosterElement troopRosterElement = new TroopRosterElement(flattenedTroopRosterElement.Troop);
								bool isWounded = flattenedTroopRosterElement.IsWounded;
								if (isWounded)
								{
									troopRosterElement.WoundedNumber = 1;
								}
								else
								{
									troopRosterElement.Number = 1;
								}
								list.Add(troopRosterElement);
							}
						}
						else
						{
							bool flag7 = MBRandom.RandomFloat <= 0.25f;
							if (flag7)
							{
								TroopRosterElement troopRosterElement2 = new TroopRosterElement(flattenedTroopRosterElement.Troop)
								{
									Number = 1
								};
								troopRoster.Add(troopRosterElement2);
								list.Add(troopRosterElement2);
							}
						}
					}
				}
			}
			List<TroopRosterElement> list3 = new List<TroopRosterElement>();
			using (List<TroopRosterElement>.Enumerator enumerator3 = list.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					TroopRosterElement element = enumerator3.Current;
					bool flag8 = list3.Any((TroopRosterElement x) => x.Character == element.Character);
					if (!flag8)
					{
						int num = list.WhereQ((TroopRosterElement x) => x.Character == element.Character).Count<TroopRosterElement>();
						list3.Add(new TroopRosterElement(element.Character)
						{
							Number = num
						});
					}
				}
			}
			return new ValueTuple<TroopRoster, List<TroopRosterElement>>(troopRoster, list3);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0008CC00 File Offset: 0x0008AE00
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0400095B RID: 2395
		private const float GreenskinRecruitChance = 0.25f;

		// Token: 0x0400095C RID: 2396
		private List<CharacterObject> _raiseableCharacters = new List<CharacterObject>();

		// Token: 0x0400095D RID: 2397
		private List<CharacterObject> _treeSpiritUnits = new List<CharacterObject>();
	}
}
