using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Companions
{
	// Token: 0x02000245 RID: 581
	public class TORCompanionsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x000B5408 File Offset: 0x000B3608
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTick));
			CampaignEvents.BeforeSettlementEnteredEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.VerifyWanderersOnEnter));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.SwapWandererWhenOwnerCultureChange));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			CampaignEvents.HeroOccupationChangedEvent.AddNonSerializedListener(this, new Action<Hero, Occupation>(this.OnHeroOccupationChanged));
			CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.CanHeroDie));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.AddDailySkillXpToCompanions));
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x000B54F0 File Offset: 0x000B36F0
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.CacheCompanionTemplates();
			this._cachedSkillObjects = MBObjectManager.Instance.GetObjectTypeList<SkillObject>().ToList<SkillObject>();
			this.BuildCachedSkillPools();
			bool flag = Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.SavedCampaign;
			if (flag)
			{
				foreach (Hero hero in Hero.AllAliveHeroes)
				{
					bool isWanderer = hero.IsWanderer;
					if (isWanderer)
					{
						this.AddToSpawnedCompanions(hero);
					}
				}
				foreach (Hero hero2 in Hero.DeadOrDisabledHeroes)
				{
					bool isWanderer2 = hero2.IsWanderer;
					if (isWanderer2)
					{
						this.AddToSpawnedCompanions(hero2);
					}
				}
			}
			bool flag2 = Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.NewCampaign;
			if (flag2)
			{
				foreach (Town town in Town.AllTowns)
				{
					Hero hero3;
					this.SpawnWanderer(town.Settlement, out hero3);
				}
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x000B564C File Offset: 0x000B384C
		private void WeeklyTick()
		{
			foreach (Kingdom kingdom in Campaign.Current.Kingdoms)
			{
				bool flag = kingdom.Fiefs.Count == 0;
				if (!flag)
				{
					List<Town> list = kingdom.Fiefs.WhereQ((Town x) => x.IsTown && !x.IsUnderSiege).ToList<Town>();
					list.Randomize<Town>();
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						Hero hero = list[i].Settlement.HeroesWithoutParty.WhereQ((Hero x) => x.IsWanderer && x.CompanionOf == null).FirstOrDefault<Hero>();
						bool flag2 = hero == null;
						if (flag2)
						{
							this.SpawnWanderer(list[i].Settlement, out hero);
						}
						bool flag3 = i == 0;
						if (flag3)
						{
							this.DisableWanderer(hero);
							bool flag4 = count == 1;
							if (flag4)
							{
								Hero hero2;
								this.SpawnWanderer(list[i].Settlement, out hero2);
							}
						}
						else
						{
							bool flag5 = i < count - 1;
							if (flag5)
							{
								LeaveSettlementAction.ApplyForCharacterOnly(hero);
								EnterSettlementAction.ApplyForCharacterOnly(hero, list[i - 1].Settlement);
							}
							else
							{
								LeaveSettlementAction.ApplyForCharacterOnly(hero);
								EnterSettlementAction.ApplyForCharacterOnly(hero, list[i - 1].Settlement);
								Hero hero2;
								this.SpawnWanderer(list[i].Settlement, out hero2);
							}
						}
					}
				}
			}
			foreach (Hero hero3 in this._spawnedCompanions.ToArray<Hero>())
			{
				bool flag6 = hero3.HeroState == Hero.CharacterStates.Disabled || hero3.HeroState == Hero.CharacterStates.Dead;
				if (flag6)
				{
					this.UnregisterWandererObject(hero3);
				}
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x000B587C File Offset: 0x000B3A7C
		private void VerifyWanderersOnEnter(MobileParty party, Settlement settlement, Hero hero)
		{
			bool flag = hero != Hero.MainHero || hero.IsPrisoner || party != MobileParty.MainParty;
			if (!flag)
			{
				bool flag2 = !settlement.IsTown;
				if (!flag2)
				{
					bool isUnderSiege = settlement.IsUnderSiege;
					if (!isUnderSiege)
					{
						List<Hero> list = settlement.HeroesWithoutParty.WhereQ((Hero x) => x.IsWanderer && x.CompanionOf == null).ToList<Hero>();
						bool flag3 = list.AnyQ<Hero>();
						if (flag3)
						{
							int num = list.Count<Hero>();
							List<Hero> list2 = list;
							Func<Hero, bool> <>9__1;
							Func<Hero, bool> func;
							if ((func = <>9__1) == null)
							{
								func = (<>9__1 = (Hero x) => x.Culture != settlement.Culture);
							}
							foreach (Hero hero2 in list2.WhereQ(func))
							{
								this.DisableWanderer(hero2);
								num--;
							}
							bool flag4 = num > 0;
							if (flag4)
							{
								return;
							}
						}
						Hero hero3;
						this.SpawnWanderer(settlement, out hero3);
					}
				}
			}
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x000B59C8 File Offset: 0x000B3BC8
		private void SwapWandererWhenOwnerCultureChange(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = settlement.Culture == newOwner.Culture;
			if (!flag)
			{
				bool flag2 = !settlement.IsTown;
				if (!flag2)
				{
					bool isUnderSiege = settlement.IsUnderSiege;
					if (!isUnderSiege)
					{
						List<Hero> list = settlement.HeroesWithoutParty.WhereQ((Hero x) => x.IsWanderer && x.CompanionOf == null).ToList<Hero>();
						bool flag3 = list.Any<Hero>();
						if (flag3)
						{
							foreach (Hero hero in list)
							{
								this.DisableWanderer(hero);
							}
						}
						Hero hero2;
						this.SpawnWanderer(settlement, out hero2);
					}
				}
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x000B5AA0 File Offset: 0x000B3CA0
		private void OnHeroCreated(Hero hero, bool showNotification)
		{
			bool flag = hero.IsAlive && hero.IsWanderer;
			if (flag)
			{
				this.AddToSpawnedCompanions(hero);
			}
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x000B5AD0 File Offset: 0x000B3CD0
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
		{
			bool isWanderer = victim.IsWanderer;
			if (isWanderer)
			{
				this.DisableWanderer(victim);
				bool flag = !victim.HasMet;
				if (flag)
				{
					this.UnregisterWandererObject(victim);
				}
			}
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x000B5B0C File Offset: 0x000B3D0C
		private void OnHeroOccupationChanged(Hero hero, Occupation oldOccupation)
		{
			bool flag = oldOccupation == Occupation.Wanderer;
			if (flag)
			{
				this.RemoveFromSpawnedCompanions(hero);
			}
			else
			{
				bool flag2 = hero.Occupation == Occupation.Wanderer;
				if (flag2)
				{
					this.AddToSpawnedCompanions(hero);
				}
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x000B5B48 File Offset: 0x000B3D48
		private void CanHeroDie(Hero dyingHero, KillCharacterAction.KillCharacterActionDetail causeOfDeath, ref bool result)
		{
			bool flag = !dyingHero.IsWanderer && !dyingHero.IsLord && !dyingHero.IsAICompanion();
			if (!flag)
			{
				bool flag2 = causeOfDeath != KillCharacterAction.KillCharacterActionDetail.Executed || causeOfDeath != KillCharacterAction.KillCharacterActionDetail.Lost;
				if (flag2)
				{
					result = false;
				}
			}
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x000B5B90 File Offset: 0x000B3D90
		private void BuildCachedSkillPools()
		{
			this._cachedSkillObjectsNoFaith = new List<SkillObject>(this._cachedSkillObjects.Count);
			this._cachedSkillObjectsNoSpellcraft = new List<SkillObject>(this._cachedSkillObjects.Count);
			this._cachedSkillObjectsNoFaithNoSpellcraft = new List<SkillObject>(this._cachedSkillObjects.Count);
			SkillObject faith = TORSkills.Faith;
			SkillObject spellcraft = TORSkills.Spellcraft;
			for (int i = 0; i < this._cachedSkillObjects.Count; i++)
			{
				SkillObject skillObject = this._cachedSkillObjects[i];
				bool flag = skillObject == null;
				if (!flag)
				{
					bool flag2 = skillObject != faith;
					if (flag2)
					{
						this._cachedSkillObjectsNoFaith.Add(skillObject);
					}
					bool flag3 = skillObject != spellcraft;
					if (flag3)
					{
						this._cachedSkillObjectsNoSpellcraft.Add(skillObject);
					}
					bool flag4 = skillObject != faith && skillObject != spellcraft;
					if (flag4)
					{
						this._cachedSkillObjectsNoFaithNoSpellcraft.Add(skillObject);
					}
				}
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x000B5C84 File Offset: 0x000B3E84
		private List<SkillObject> GetEligibleSkillPool(Hero companion)
		{
			bool flag = companion.IsVampire();
			bool flag2 = !companion.IsSpellCaster();
			bool flag3 = flag && flag2;
			List<SkillObject> list;
			if (flag3)
			{
				list = this._cachedSkillObjectsNoFaithNoSpellcraft;
			}
			else
			{
				bool flag4 = flag;
				if (flag4)
				{
					list = this._cachedSkillObjectsNoFaith;
				}
				else
				{
					bool flag5 = flag2;
					if (flag5)
					{
						list = this._cachedSkillObjectsNoSpellcraft;
					}
					else
					{
						list = this._cachedSkillObjects;
					}
				}
			}
			return list;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x000B5CE0 File Offset: 0x000B3EE0
		private void AddDailySkillXpToCompanions(Clan clan)
		{
			bool flag = this._cachedSkillObjects.Count == 0;
			if (!flag)
			{
				float primaryBonus = TORPerks.Spellcraft.StoryTeller.PrimaryBonus;
				int count = this._cachedSkillObjects.Count;
				foreach (Hero hero in clan.AliveLords)
				{
					bool flag2 = !hero.IsPartyLeader;
					if (!flag2)
					{
						bool flag3 = !hero.GetPerkValue(TORPerks.Spellcraft.StoryTeller);
						if (!flag3)
						{
							foreach (Hero hero2 in hero.CompanionsInParty)
							{
								List<SkillObject> eligibleSkillPool = this.GetEligibleSkillPool(hero2);
								int count2 = eligibleSkillPool.Count;
								bool flag4 = count2 == 0;
								if (!flag4)
								{
									int num = MBRandom.RandomInt(count2);
									SkillObject skillObject = eligibleSkillPool[num];
									hero2.AddSkillXp(skillObject, primaryBonus);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x000B5E18 File Offset: 0x000B4018
		private void CacheCompanionTemplates()
		{
			foreach (CharacterObject characterObject in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>())
			{
				bool flag = characterObject.IsTemplate && characterObject.Occupation == Occupation.Wanderer;
				if (flag)
				{
					string stringId = characterObject.Culture.StringId;
					bool flag2 = !this._companionTemplates.ContainsKey(stringId);
					if (flag2)
					{
						this._companionTemplates.Add(stringId, new List<CharacterObject>());
					}
					this._companionTemplates[stringId].Add(characterObject);
				}
			}
			foreach (BasicCultureObject basicCultureObject in MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>().WhereQ((BasicCultureObject x) => !x.IsBandit))
			{
				bool flag3 = !this._companionTemplates.ContainsKey(basicCultureObject.StringId);
				if (flag3)
				{
					this._companionTemplates.Add(basicCultureObject.StringId, new List<CharacterObject>());
				}
			}
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x000B5F6C File Offset: 0x000B416C
		private void SpawnWanderer(Settlement settlement, out Hero hero)
		{
			CultureObject culture = settlement.Owner.Culture;
			hero = null;
			bool flag = culture == null;
			if (flag)
			{
				TORCommon.Log("TORCompanionCampaignBehavior : null culture on " + settlement.StringId, LogLevel.Warn);
			}
			else
			{
				CharacterObject randomElementInefficiently = this._companionTemplates[culture.StringId].GetRandomElementInefficiently<CharacterObject>();
				bool flag2 = randomElementInefficiently == null;
				if (flag2)
				{
					TORCommon.Log("TORCompanionCampaignBehavior : no template found for " + culture.StringId, LogLevel.Warn);
				}
				else
				{
					hero = HeroCreator.CreateSpecialHero(randomElementInefficiently, settlement, null, null, Campaign.Current.Models.AgeModel.HeroComesOfAge + 5 + MBRandom.RandomInt(12));
					this.AdjustEquipment(hero);
					hero.ChangeState(Hero.CharacterStates.Active);
					EnterSettlementAction.ApplyForCharacterOnly(hero, settlement);
				}
			}
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x000B6033 File Offset: 0x000B4233
		private void DisableWanderer(Hero wanderer)
		{
			DisableHeroAction.Apply(wanderer);
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x000B6040 File Offset: 0x000B4240
		private void UnregisterWandererObject(Hero hero)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(CampaignObjectManager), "UnregisterDeadHero", null, null);
			methodInfo.Invoke(Campaign.Current.CampaignObjectManager, new object[] { hero });
			MBObjectManager.Instance.UnregisterObject(hero.CharacterObject);
			bool flag = MBObjectManager.Instance.GetObject<CharacterObject>((CharacterObject x) => x.StringId == hero.CharacterObject.StringId) == null;
			if (flag)
			{
				this._spawnedCompanions.Remove(hero);
			}
			else
			{
				string text = "TORCompanionCampaignBehavior : ";
				TextObject name = hero.Name;
				TORCommon.Log(text + ((name != null) ? name.ToString() : null) + " is still present in the object manager and was not removed from _spawnedCompanions.", LogLevel.Info);
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x000B610E File Offset: 0x000B430E
		private void AdjustEquipment(Hero hero)
		{
			this.SwapStealthEquipment(hero, hero.StealthEquipment);
			this.AddCompanionModifiers(hero.BattleEquipment);
			this.AddCompanionModifiers(hero.CivilianEquipment);
			this.AddCompanionModifiers(hero.StealthEquipment);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000B6148 File Offset: 0x000B4348
		private void SwapStealthEquipment(Hero hero, Equipment stealthEquipment)
		{
			Equipment battleEquipment = hero.BattleEquipment;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ArmorItemEndSlot; equipmentIndex++)
			{
				stealthEquipment[equipmentIndex] = new EquipmentElement(battleEquipment[equipmentIndex].Item, null, null, false);
			}
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000B6190 File Offset: 0x000B4390
		private void AddCompanionModifiers(Equipment equipment)
		{
			ItemModifier @object = MBObjectManager.Instance.GetObject<ItemModifier>("companion_armor");
			ItemModifier object2 = MBObjectManager.Instance.GetObject<ItemModifier>("companion_weapon");
			ItemModifier object3 = MBObjectManager.Instance.GetObject<ItemModifier>("companion_horse");
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
			{
				EquipmentElement equipmentElement = equipment[equipmentIndex];
				bool flag = equipmentElement.Item != null;
				if (flag)
				{
					bool flag2 = equipmentElement.Item.ArmorComponent != null;
					if (flag2)
					{
						equipment[equipmentIndex] = new EquipmentElement(equipmentElement.Item, @object, null, false);
					}
					else
					{
						bool flag3 = equipmentElement.Item.WeaponComponent != null;
						if (flag3)
						{
							equipment[equipmentIndex] = new EquipmentElement(equipmentElement.Item, object2, null, false);
						}
						else
						{
							bool flag4 = equipmentElement.Item.HorseComponent != null;
							if (flag4)
							{
								equipment[equipmentIndex] = new EquipmentElement(equipmentElement.Item, object3, null, false);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000B6295 File Offset: 0x000B4495
		private void AddToSpawnedCompanions(Hero hero)
		{
			this._spawnedCompanions.Add(hero);
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000B62A8 File Offset: 0x000B44A8
		private void RemoveFromSpawnedCompanions(Hero hero)
		{
			bool flag = !this._spawnedCompanions.Remove(hero);
			if (flag)
			{
				string text = "TORCompanionCampaignBehavior : ";
				TextObject name = hero.Name;
				TORCommon.Log(text + ((name != null) ? name.ToString() : null) + " was not present in the living companion cache and removal was attempted", LogLevel.Info);
			}
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x000B62F7 File Offset: 0x000B44F7
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000AF6 RID: 2806
		public Dictionary<string, List<CharacterObject>> _companionTemplates = new Dictionary<string, List<CharacterObject>>();

		// Token: 0x04000AF7 RID: 2807
		private HashSet<Hero> _spawnedCompanions = new HashSet<Hero>();

		// Token: 0x04000AF8 RID: 2808
		private List<SkillObject> _cachedSkillObjects = new List<SkillObject>();

		// Token: 0x04000AF9 RID: 2809
		private List<SkillObject> _cachedSkillObjectsNoFaith = new List<SkillObject>();

		// Token: 0x04000AFA RID: 2810
		private List<SkillObject> _cachedSkillObjectsNoSpellcraft = new List<SkillObject>();

		// Token: 0x04000AFB RID: 2811
		private List<SkillObject> _cachedSkillObjectsNoFaithNoSpellcraft = new List<SkillObject>();
	}
}
