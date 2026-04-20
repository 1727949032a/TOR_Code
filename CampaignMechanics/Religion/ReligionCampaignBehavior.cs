using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D1 RID: 465
	public class ReligionCampaignBehavior : CampaignBehaviorBase, IDisposable
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0008A474 File Offset: 0x00088674
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.AfterNewGameStart));
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, new Action(this.PlayerCreationFinished));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			CampaignEvents.OnItemsDiscardedByPlayerEvent.AddNonSerializedListener(this, new Action<ItemRoster>(this.OnItemsDiscarded));
			CampaignEvents.HourlyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.SettlementHourlyReligionTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.PlayerBattleEnded));
			TORCampaignEvents.Instance.DevotionLevelChanged += this.OnDevotionLevelChanged;
			TORCampaignEvents.Instance.HeroExtendedInfoCreated += this.OnHeroExtendedInfoCreated;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0008A558 File Offset: 0x00088758
		private void PlayerCreationFinished()
		{
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0008A55C File Offset: 0x0008875C
		private void PlayerBattleEnded(MapEvent mapEvent)
		{
			bool flag = mapEvent.IsPlayerMapEvent && mapEvent.PlayerSide == mapEvent.WinningSide && Hero.MainHero.PartyBelongedTo.HasBlessing("cult_of_anath_raema");
			if (flag)
			{
				ItemRoster rosterToReceiveLootItems = PlayerEncounter.Current.RosterToReceiveLootItems;
				bool flag2 = rosterToReceiveLootItems != null && rosterToReceiveLootItems.Count > 0;
				if (flag2)
				{
					int num = MBRandom.RandomInt(0, rosterToReceiveLootItems.Count - 1);
					EquipmentElement equipmentElement = rosterToReceiveLootItems[num].EquipmentElement;
					bool flag3 = !equipmentElement.IsEmpty;
					if (flag3)
					{
						rosterToReceiveLootItems.AddToCounts(equipmentElement, 7);
					}
				}
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0008A5FC File Offset: 0x000887FC
		private void MapEventEnded(MapEvent mapEvent)
		{
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(BattleSideEnum.Attacker);
			MBReadOnlyList<MapEventParty> mbreadOnlyList2 = mapEvent.PartiesOnSide(BattleSideEnum.Defender);
			mbreadOnlyList.ForEach(delegate(MapEventParty x)
			{
				this.DistributeXpForKilledUnits(x);
			});
			mbreadOnlyList2.ForEach(delegate(MapEventParty x)
			{
				this.DistributeXpForKilledUnits(x);
			});
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0008A640 File Offset: 0x00088840
		private void DistributeXpForKilledUnits(MapEventParty party)
		{
			Hero hero;
			if (party == null)
			{
				hero = null;
			}
			else
			{
				PartyBase party2 = party.Party;
				hero = ((party2 != null) ? party2.LeaderHero : null);
			}
			Hero hero2 = hero;
			bool flag = hero2 == null;
			if (!flag)
			{
				MobileParty mobileParty = party.Party.MobileParty;
				bool flag2 = mobileParty == null || !mobileParty.IsLordParty;
				if (!flag2)
				{
					bool perkValue = hero2.GetPerkValue(TORPerks.Faith.Spirit);
					if (perkValue)
					{
						int num = 0;
						IEnumerable<FlattenedTroopRosterElement> enumerable = party.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
						foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
						{
							bool flag3 = flattenedTroopRosterElement.Troop.Tier >= 6;
							if (flag3)
							{
								num = (int)(1.3329999446868896 * Math.Pow((double)(flattenedTroopRosterElement.Troop.Level + 4), 2.0));
							}
						}
						bool flag4 = num > 0;
						if (flag4)
						{
							MobilePartyHelper.PartyAddSharedXp(mobileParty, (float)num);
						}
					}
				}
			}
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0008A77C File Offset: 0x0008897C
		private void SettlementHourlyReligionTick(Settlement settlement)
		{
			bool flag = !settlement.IsTown;
			if (!flag)
			{
				bool flag2 = settlement.NumberOfLordPartiesAt < 1;
				if (!flag2)
				{
					foreach (MobileParty mobileParty in settlement.Parties.WhereQ((MobileParty x) => x.IsLordParty && x.LeaderHero != null && x.IsActive && !x.IsDisbanding))
					{
						bool perkValue = mobileParty.LeaderHero.GetPerkValue(TORPerks.Faith.Imperturbable);
						if (perkValue)
						{
							mobileParty.LeaderHero.AddSkillXp(TORSkills.Faith, TORPerks.Faith.Imperturbable.PrimaryBonus / 24f);
						}
					}
				}
			}
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0008A848 File Offset: 0x00088A48
		private void OnItemsDiscarded(ItemRoster itemRoster)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			bool flag = ((currentSettlement != null) ? currentSettlement.SettlementComponent : null) is ShrineComponent && Hero.MainHero.GetPerkValue(TORPerks.Faith.Offering) && itemRoster.Count > 0;
			if (flag)
			{
				Hero.MainHero.AddSkillXp(TORSkills.Faith, (float)Math.Max(1, itemRoster.TotalValue / 100));
			}
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0008A8B4 File Offset: 0x00088AB4
		public void OnHeroExtendedInfoCreated(object sender, HeroExtendedInfoCreatedEventArgs heroArgs)
		{
			Hero hero = heroArgs.Hero;
			bool flag = hero.IsSpecial || hero.IsWanderer || hero.IsLord;
			if (flag)
			{
				this.DetermineReligionForHero(hero);
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x0008A8F0 File Offset: 0x00088AF0
		private void OnDevotionLevelChanged(object sender, DevotionLevelChangedEventArgs e)
		{
			bool flag = e.NewDevotionLevel > e.OldDevotionLevel && e.Hero == Hero.MainHero;
			if (flag)
			{
				TextObject textObject = GameTexts.FindText("tor_religion_devotionlevel", e.NewDevotionLevel.ToString());
				TextObject textObject2 = GameTexts.FindText("tor_religion_name_of_god", e.Religion.StringId);
				MBTextManager.SetTextVariable("TOR_DEVOTION_LEVEL", textObject, false);
				MBTextManager.SetTextVariable("TOR_RELIGION", textObject2, false);
				MBTextManager.SetTextVariable("PLAYER.NAME", Hero.MainHero.Name, false);
				MBInformationManager.AddQuickInformation(GameTexts.FindText("tor_religion_change_notification_frame", null), 0, null, null, "");
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0008A9A4 File Offset: 0x00088BA4
		private void AfterNewGameStart(CampaignGameStarter starter, int index)
		{
			bool flag = index == 99;
			if (flag)
			{
				foreach (ReligionObject religionObject in ReligionObject.All)
				{
					using (List<string>.Enumerator enumerator2 = religionObject.InitialClans.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string id = enumerator2.Current;
							Clan clan = Clan.FindFirst((Clan x) => x.StringId == id);
							bool flag2 = clan != null;
							if (flag2)
							{
								foreach (Hero hero in clan.Heroes)
								{
									hero.AddReligiousInfluence(religionObject, MBRandom.RandomInt(50, 90), false);
								}
							}
						}
					}
				}
				this.SetIntialReligionBasedRelationDriftForAi();
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0008AAD8 File Offset: 0x00088CD8
		private void OnSessionStart(CampaignGameStarter starter)
		{
			foreach (ReligionObject religionObject in ReligionObject.All)
			{
				foreach (ReligionObject religionObject2 in religionObject.HostileReligions)
				{
					bool flag = !religionObject2.HostileReligions.Contains(religionObject);
					if (flag)
					{
						religionObject2.HostileReligions.Add(religionObject);
					}
				}
			}
			foreach (ReligionObject religionObject3 in ReligionObject.All)
			{
				foreach (CharacterObject characterObject in religionObject3.ReligiousTroops.ToList<CharacterObject>())
				{
					this.AddReligiousUnitToReligionRecursive(religionObject3, characterObject);
				}
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0008AC1C File Offset: 0x00088E1C
		private void AddReligiousUnitToReligionRecursive(ReligionObject religion, CharacterObject troop)
		{
			bool flag = !religion.ReligiousTroops.Contains(troop);
			if (flag)
			{
				religion.ReligiousTroops.Add(troop);
			}
			bool flag2 = troop.UpgradeTargets.Count<CharacterObject>() > 0;
			if (flag2)
			{
				foreach (CharacterObject characterObject in troop.UpgradeTargets)
				{
					this.AddReligiousUnitToReligionRecursive(religion, characterObject);
				}
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0008AC84 File Offset: 0x00088E84
		private void DetermineReligionForHero(Hero hero)
		{
			ReligionObject religionObject = null;
			bool isWanderer = hero.IsWanderer;
			if (isWanderer)
			{
				ReligionObject religionFromAttribute = hero.GetReligionFromAttribute();
				bool flag = religionFromAttribute != null;
				if (flag)
				{
					hero.AddReligiousInfluence(religionFromAttribute, 30, false);
					return;
				}
				bool flag2 = hero.IsPriest();
				if (flag2)
				{
					TORCommon.Log("ReligionCampaignBehavior : null religion found for " + hero.Template.StringId, LogLevel.Warn);
				}
			}
			bool flag3 = hero.Father != null && hero.Father.HasAnyReligion();
			if (flag3)
			{
				religionObject = hero.Father.GetDominantReligion();
			}
			else
			{
				bool flag4 = hero.Clan != null && hero.Clan.Leader != null && hero.Clan.Leader.HasAnyReligion();
				if (flag4)
				{
					religionObject = hero.Clan.Leader.GetDominantReligion();
				}
				else
				{
					bool flag5 = hero.Culture != null && ReligionObject.All.Any((ReligionObject x) => x.Culture == hero.Culture);
					if (flag5)
					{
						religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.Culture == hero.Culture);
					}
				}
			}
			bool flag6 = religionObject != null;
			if (flag6)
			{
				hero.AddReligiousInfluence(religionObject, 30, false);
			}
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0008AE0E File Offset: 0x0008900E
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0008AE11 File Offset: 0x00089011
		public void Dispose()
		{
			TORCampaignEvents.Instance.DevotionLevelChanged -= this.OnDevotionLevelChanged;
			TORCampaignEvents.Instance.HeroExtendedInfoCreated -= this.OnHeroExtendedInfoCreated;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0008AE44 File Offset: 0x00089044
		private void SetIntialReligionBasedRelationDriftForAi()
		{
			List<Hero> list = new List<Hero>();
			foreach (Hero hero4 in Campaign.Current.AliveHeroes)
			{
				bool isNotable = hero4.IsNotable;
				if (!isNotable)
				{
					bool flag = hero4.Clan != null && hero4 != Hero.MainHero;
					if (flag)
					{
						bool flag2 = hero4.GetDominantReligion() == null;
						if (flag2)
						{
							this.DetermineReligionForHero(hero4);
						}
						list.Add(hero4);
					}
				}
			}
			int i = 0;
			Func<Hero, int, bool> <>9__0;
			foreach (Hero hero2 in list)
			{
				IEnumerable<Hero> enumerable = list;
				Func<Hero, int, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (Hero hero, int index) => index > i);
				}
				foreach (Hero hero3 in enumerable.Where(func))
				{
					this.ChangeRelationBasedOnReligion(hero2, hero3);
				}
				int j = i;
				i = j + 1;
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0008AFB4 File Offset: 0x000891B4
		private void ChangeRelationBasedOnReligion(Hero hero, Hero otherHero)
		{
			ReligionObject dominantReligion = hero.GetDominantReligion();
			bool flag = hero.GetDominantReligion() == null;
			if (!flag)
			{
				ReligionObject dominantReligion2 = otherHero.GetDominantReligion();
				bool flag2 = otherHero.GetDominantReligion() == null;
				if (!flag2)
				{
					int relation = hero.GetRelation(otherHero);
					bool flag3 = dominantReligion == dominantReligion2;
					if (flag3)
					{
						int num = MBRandom.RandomInt(25, 50);
						hero.SetPersonalRelation(otherHero, relation + num);
					}
					else
					{
						float pantheonCompatibility = ReligionObjectHelper.GetPantheonCompatibility(dominantReligion.Pantheon, dominantReligion2.Pantheon);
						bool flag4 = pantheonCompatibility > 0f;
						if (flag4)
						{
							int num2 = MBRandom.RandomInt(0, (int)(25f * pantheonCompatibility));
							hero.SetPersonalRelation(otherHero, relation + num2);
						}
						else
						{
							bool flag5 = pantheonCompatibility < 0f;
							if (flag5)
							{
								int num3 = MBRandom.RandomInt(0, (int)(75f * -pantheonCompatibility));
								hero.SetPersonalRelation(otherHero, relation - num3);
							}
						}
					}
				}
			}
		}

		// Token: 0x04000932 RID: 2354
		private const int SameReligionBonusMin = 25;

		// Token: 0x04000933 RID: 2355
		private const int SameReligionBonusMax = 50;

		// Token: 0x04000934 RID: 2356
		private const int CompatiblePantheonBonusMax = 25;

		// Token: 0x04000935 RID: 2357
		private const int HostilePantheonMalusMax = 75;
	}
}
