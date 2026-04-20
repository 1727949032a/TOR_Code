using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x0200018C RID: 396
	public class ExtendedInfoManager : CampaignBehaviorBase
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0006CD1D File Offset: 0x0006AF1D
		public static ExtendedInfoManager Instance
		{
			get
			{
				return ExtendedInfoManager._instance;
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0006CD24 File Offset: 0x0006AF24
		public ExtendedInfoManager()
		{
			ExtendedInfoManager._instance = this;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0006CD4C File Offset: 0x0006AF4C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUpEnd));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.CheckToAddPartyInfo));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnPartyDestroyed));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			IMbEvent<MobileParty> onQuarterDailyPartyTick = CampaignEvents.OnQuarterDailyPartyTick;
			Action<MobileParty> action;
			if ((action = ExtendedInfoManager.<>O.<0>__QuarterDailyTick) == null)
			{
				action = (ExtendedInfoManager.<>O.<0>__QuarterDailyTick = new Action<MobileParty>(ExtendedInfoManager.QuarterDailyTick));
			}
			onQuarterDailyPartyTick.AddNonSerializedListener(this, action);
			CampaignEvents.PlayerUpgradedTroopsEvent.AddNonSerializedListener(this, new Action<CharacterObject, CharacterObject, int>(this.PlayerTroopUpgraded));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.PlayerBattleEnd));
			CampaignEvents.OnUnitRecruitedEvent.AddNonSerializedListener(this, new Action<CharacterObject, int>(this.PlayerTroopRecruitment));
			CustomResourceManager.RegisterEvents();
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0006CEA8 File Offset: 0x0006B0A8
		private void PlayerTroopRecruitment(CharacterObject troop, int count)
		{
			MobilePartyExtendedInfo partyInfo = MobileParty.MainParty.GetPartyInfo();
			bool flag = partyInfo == null;
			if (!flag)
			{
				this.CheckToAddTroopToPartyInfo(partyInfo, troop);
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0006CED4 File Offset: 0x0006B0D4
		private void PlayerBattleEnd(MapEvent obj)
		{
			MBReadOnlyList<MapEventParty> mbreadOnlyList = obj.PartiesOnSide(obj.PlayerSide);
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				bool flag = mapEventParty.Party.MobileParty != MobileParty.MainParty;
				if (!flag)
				{
					bool flag2 = mapEventParty.Party.MobileParty == null;
					if (!flag2)
					{
						this.ValidatePartyInfos(mapEventParty.Party.MobileParty);
					}
				}
			}
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0006CF70 File Offset: 0x0006B170
		private void PlayerTroopUpgraded(CharacterObject from, CharacterObject to, int count)
		{
			this.ValidatePartyInfos(MobileParty.MainParty);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0006CF80 File Offset: 0x0006B180
		private static void QuarterDailyTick(MobileParty mobileParty)
		{
			bool flag = mobileParty != MobileParty.MainParty;
			if (!flag)
			{
				ExtendedInfoManager.PunishmentForMissingResource(mobileParty);
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0006CFA8 File Offset: 0x0006B1A8
		private static void PunishmentForMissingResource(MobileParty mobileParty)
		{
			Hero leaderHero = mobileParty.LeaderHero;
			bool flag = leaderHero == null;
			if (!flag)
			{
				bool flag2 = leaderHero.GetCultureSpecificCustomResourceValue() <= 0f;
				if (flag2)
				{
					bool flag3 = leaderHero.IsNecromancer() || leaderHero.IsVampire();
					if (flag3)
					{
						float calculatedCustomResourceUpkeep = leaderHero.GetCalculatedCustomResourceUpkeep("DarkEnergy");
						leaderHero.AddWindsOfMagic(calculatedCustomResourceUpkeep * 3f);
					}
				}
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0006D010 File Offset: 0x0006B210
		private void DailyTick()
		{
			Hero mainHero = Hero.MainHero;
			CustomResource cultureSpecificCustomResource = mainHero.GetCultureSpecificCustomResource();
			HeroExtendedInfo heroExtendedInfo;
			bool flag = cultureSpecificCustomResource != null && this._heroInfos.TryGetValue(mainHero.StringId, out heroExtendedInfo);
			if (flag)
			{
				string stringId = cultureSpecificCustomResource.StringId;
				float cultureSpecificCustomResourceChange = mainHero.GetCultureSpecificCustomResourceChange(stringId);
				heroExtendedInfo.AddCustomResource(stringId, cultureSpecificCustomResourceChange);
			}
			this.ValidatePartyInfos(MobileParty.MainParty);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0006D074 File Offset: 0x0006B274
		public void ValidatePartyInfos(MobileParty party)
		{
			MobilePartyExtendedInfo mobilePartyExtendedInfo;
			bool flag = !this._partyInfos.TryGetValue(party.StringId, out mobilePartyExtendedInfo);
			if (!flag)
			{
				bool flag2 = mobilePartyExtendedInfo.TroopAttributes == null;
				if (flag2)
				{
					mobilePartyExtendedInfo.TroopAttributes = new Dictionary<string, List<string>>();
				}
				MBList<TroopRosterElement> troopRoster = party.MemberRoster.GetTroopRoster();
				using (IEnumerator<string> enumerator = mobilePartyExtendedInfo.TroopAttributes.Keys.Reverse<string>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string troopAttribute = enumerator.Current;
						bool flag3 = troopRoster.All((TroopRosterElement x) => x.Character.StringId != troopAttribute);
						if (flag3)
						{
							CareerHelper.RemoveCareerRelatedTroopAttributes(party, troopAttribute, mobilePartyExtendedInfo);
							mobilePartyExtendedInfo.TroopAttributes.Remove(troopAttribute);
						}
					}
				}
				foreach (TroopRosterElement troopRosterElement in troopRoster)
				{
					this.CheckToAddTroopToPartyInfo(mobilePartyExtendedInfo, troopRosterElement.Character);
				}
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0006D1A8 File Offset: 0x0006B3A8
		public void CheckToAddTroopToPartyInfo(MobilePartyExtendedInfo partyInfo, CharacterObject troop)
		{
			List<string> list;
			bool flag = !partyInfo.TroopAttributes.TryGetValue(troop.StringId, out list);
			if (flag)
			{
				partyInfo.TroopAttributes.Add(troop.StringId, new List<string>());
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0006D1EC File Offset: 0x0006B3EC
		public static CharacterExtendedInfo GetCharacterInfoFor(string characterId)
		{
			CharacterExtendedInfo characterExtendedInfo;
			bool flag = ExtendedInfoManager._characterInfos.TryGetValue(characterId, out characterExtendedInfo);
			CharacterExtendedInfo characterExtendedInfo2;
			if (flag)
			{
				characterExtendedInfo2 = characterExtendedInfo;
			}
			else
			{
				characterExtendedInfo2 = null;
			}
			return characterExtendedInfo2;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0006D218 File Offset: 0x0006B418
		public HeroExtendedInfo GetHeroInfoFor(string heroId)
		{
			HeroExtendedInfo heroExtendedInfo;
			bool flag = this._heroInfos.TryGetValue(heroId, out heroExtendedInfo);
			HeroExtendedInfo heroExtendedInfo2;
			if (flag)
			{
				heroExtendedInfo2 = heroExtendedInfo;
			}
			else
			{
				heroExtendedInfo2 = null;
			}
			return heroExtendedInfo2;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0006D244 File Offset: 0x0006B444
		public MobilePartyExtendedInfo GetPartyInfoFor(string partyId)
		{
			MobilePartyExtendedInfo mobilePartyExtendedInfo;
			bool flag = this._partyInfos.TryGetValue(partyId, out mobilePartyExtendedInfo);
			MobilePartyExtendedInfo mobilePartyExtendedInfo2;
			if (flag)
			{
				mobilePartyExtendedInfo2 = mobilePartyExtendedInfo;
			}
			else
			{
				mobilePartyExtendedInfo2 = null;
			}
			return mobilePartyExtendedInfo2;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0006D270 File Offset: 0x0006B470
		public void ClearInfo(Hero hero)
		{
			bool flag = this._heroInfos.ContainsKey(hero.GetInfoKey());
			if (flag)
			{
				this._heroInfos[hero.GetInfoKey()] = new HeroExtendedInfo(hero.CharacterObject);
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0006D2B4 File Offset: 0x0006B4B4
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			bool flag = ExtendedInfoManager._characterInfos.Count > 0;
			if (flag)
			{
				ExtendedInfoManager._characterInfos.Clear();
			}
			ExtendedInfoManager.TryLoadCharacters(out ExtendedInfoManager._characterInfos);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0006D2EC File Offset: 0x0006B4EC
		private void OnSessionStart(CampaignGameStarter obj)
		{
			bool flag = ExtendedInfoManager._characterInfos.Count > 0;
			if (flag)
			{
				ExtendedInfoManager._characterInfos.Clear();
			}
			ExtendedInfoManager.TryLoadCharacters(out ExtendedInfoManager._characterInfos);
			bool flag2 = ExtendedInfoManager._characterInfos.Any((KeyValuePair<string, CharacterExtendedInfo> x) => x.Value.ResourceCost != null);
			this.EnsurePartyInfos();
			this.HideVanillaUnitsInEncyclopedia();
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0006D359 File Offset: 0x0006B559
		private void HideVanillaUnitsInEncyclopedia()
		{
			MBObjectManager.Instance.GetObjectTypeList<CharacterObject>().ForEach(delegate(CharacterObject x)
			{
				bool flag = !x.IsTORTemplate() && x.Occupation == Occupation.Soldier;
				if (flag)
				{
					x.HiddenInEncyclopedia = true;
				}
			});
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0006D38C File Offset: 0x0006B58C
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter campaignGameStarter, int index)
		{
			bool flag = index == 98;
			if (flag)
			{
				this.InitializeHeroes();
				this.EnsurePartyInfos();
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0006D3B4 File Offset: 0x0006B5B4
		private void HourlyTick()
		{
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				bool isNotable = hero.IsNotable;
				if (!isNotable)
				{
					HeroExtendedInfo heroExtendedInfo;
					bool flag = !this._heroInfos.TryGetValue(hero.GetInfoKey(), out heroExtendedInfo);
					if (!flag)
					{
						bool flag2 = !heroExtendedInfo.AllAttributes.Contains("SpellCaster");
						if (!flag2)
						{
							float num = 1f;
							bool flag3 = hero.GetPerkValue(TORPerks.Spellcraft.Catalyst) && hero.CurrentSettlement != null && hero.CurrentSettlement.IsTown;
							if (flag3)
							{
								num += TORPerks.Spellcraft.Catalyst.SecondaryBonus;
							}
							heroExtendedInfo.AddCustomResource("WindsOfMagic", heroExtendedInfo.WindsOfMagicRechargeRate * num);
						}
					}
				}
			}
			foreach (KeyValuePair<string, MobilePartyExtendedInfo> keyValuePair in this._partyInfos)
			{
				bool flag4 = !string.IsNullOrWhiteSpace(keyValuePair.Value.CurrentBlessingStringId) && keyValuePair.Value.CurrentBlessingRemainingDuration > 0;
				if (flag4)
				{
					keyValuePair.Value.CurrentBlessingRemainingDuration--;
				}
				else
				{
					keyValuePair.Value.CurrentBlessingRemainingDuration = -1;
					keyValuePair.Value.CurrentBlessingStringId = null;
				}
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0006D548 File Offset: 0x0006B748
		private void OnHeroCreated(Hero hero, bool bornNaturally)
		{
			bool isNotable = hero.IsNotable;
			if (!isNotable)
			{
				bool flag = !this._heroInfos.ContainsKey(hero.GetInfoKey());
				if (flag)
				{
					HeroExtendedInfo heroExtendedInfo = new HeroExtendedInfo(hero.CharacterObject);
					this._heroInfos.Add(hero.GetInfoKey(), heroExtendedInfo);
					TORCampaignEvents.Instance.OnHeroExtendedInfoCreated(hero);
					bool flag2 = hero.Template != null;
					if (flag2)
					{
						ExtendedInfoManager.InitializeTemplatedHeroStats(hero);
					}
					hero.AddCultureSpecificCustomResource(0f);
				}
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0006D5C8 File Offset: 0x0006B7C8
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail actionDetail, bool showNotification)
		{
			bool isNotable = victim.IsNotable;
			if (!isNotable)
			{
				bool flag = this._heroInfos.ContainsKey(victim.GetInfoKey());
				if (flag)
				{
					this._heroInfos.Remove(victim.GetInfoKey());
				}
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0006D60C File Offset: 0x0006B80C
		public static void CreateDefaultInstanceAndLoad()
		{
			new ExtendedInfoManager();
			bool flag = ExtendedInfoManager._characterInfos.Count > 0;
			if (flag)
			{
				ExtendedInfoManager._characterInfos.Clear();
			}
			ExtendedInfoManager.TryLoadCharacters(out ExtendedInfoManager._characterInfos);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0006D648 File Offset: 0x0006B848
		private static void TryLoadCharacters(out Dictionary<string, CharacterExtendedInfo> infos)
		{
			Dictionary<string, CharacterExtendedInfo> dictionary = new Dictionary<string, CharacterExtendedInfo>();
			infos = dictionary;
			try
			{
				string text = TORPaths.TORCoreModuleExtendedDataPath + "tor_extendedunitproperties.xml";
				bool flag = File.Exists(text);
				if (flag)
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<CharacterExtendedInfo>));
					List<CharacterExtendedInfo> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<CharacterExtendedInfo>;
					foreach (CharacterExtendedInfo characterExtendedInfo in list)
					{
						CharacterExtendedInfo characterExtendedInfo2;
						bool flag2 = !infos.TryGetValue((characterExtendedInfo != null) ? characterExtendedInfo.CharacterStringId : null, out characterExtendedInfo2);
						if (flag2)
						{
							infos.Add(characterExtendedInfo.CharacterStringId, characterExtendedInfo);
						}
						else
						{
							TORCommon.Log("ExtendedInfo : TryLoadCharacters item already in dictionary or null. \n" + ((characterExtendedInfo != null && characterExtendedInfo.CharacterStringId != null) ? ("Character : " + characterExtendedInfo.CharacterStringId) : "Item or stringID null"), LogLevel.Debug);
						}
					}
				}
			}
			catch (Exception ex)
			{
				TORCommon.Log(ex.ToString(), LogLevel.Error);
				throw ex;
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0006D780 File Offset: 0x0006B980
		private void InitializeHeroes()
		{
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				bool isNotable = hero.IsNotable;
				if (!isNotable)
				{
					HeroExtendedInfo heroExtendedInfo;
					bool flag = !this._heroInfos.TryGetValue(hero.GetInfoKey(), out heroExtendedInfo);
					if (flag)
					{
						HeroExtendedInfo heroExtendedInfo2 = new HeroExtendedInfo(hero.CharacterObject);
						this._heroInfos.Add(hero.GetInfoKey(), heroExtendedInfo2);
						hero.AddCultureSpecificCustomResource(0f);
					}
				}
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0006D828 File Offset: 0x0006BA28
		private static void InitializeTemplatedHeroStats(Hero hero)
		{
			CharacterObject template = hero.Template;
			int num = 0;
			bool flag = template.IsTORTemplate() && template.Occupation == Occupation.Wanderer;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo == null;
				if (!flag2)
				{
					foreach (string text in template.GetAttributes())
					{
						hero.AddAttribute(text);
					}
					foreach (string text2 in template.GetAbilities())
					{
						hero.AddAbility(text2);
						AbilityTemplate template2 = AbilityFactory.GetTemplate(text2);
						bool isSpell = template2.IsSpell;
						if (isSpell)
						{
							bool flag3 = !extendedInfo.KnownLores.Contains(LoreObject.GetLore(template2.BelongsToLoreID));
							if (flag3)
							{
								hero.AddKnownLore(template2.BelongsToLoreID);
							}
							num = Math.Max(num, template2.SpellTier);
						}
					}
					bool flag4 = hero.IsSpellCaster();
					if (flag4)
					{
						bool flag5 = !extendedInfo.KnownLores.Contains(LoreObject.GetLore("MinorMagic"));
						if (flag5)
						{
							hero.AddKnownLore("MinorMagic");
						}
						bool perkValue = hero.GetPerkValue(TORPerks.Spellcraft.MasterSpells);
						if (perkValue)
						{
							num = 4;
						}
						else
						{
							bool perkValue2 = hero.GetPerkValue(TORPerks.Spellcraft.AdeptSpells);
							if (perkValue2)
							{
								num = 3;
							}
							else
							{
								bool perkValue3 = hero.GetPerkValue(TORPerks.Spellcraft.EntrySpells);
								if (perkValue3)
								{
									num = 2;
								}
								else
								{
									bool flag6 = num < 1;
									if (flag6)
									{
										num = 1;
									}
								}
							}
						}
					}
					bool flag7 = hero.IsPriest();
					if (flag7)
					{
						int num2 = 0;
						bool perkValue4 = hero.GetPerkValue(TORPerks.Faith.GrandPrayers);
						if (perkValue4)
						{
							num2 = 4;
						}
						else
						{
							bool perkValue5 = hero.GetPerkValue(TORPerks.Faith.AdeptPrayers);
							if (perkValue5)
							{
								num2 = 3;
							}
							else
							{
								bool perkValue6 = hero.GetPerkValue(TORPerks.Faith.NovicePrayers);
								if (perkValue6)
								{
									num2 = 2;
								}
							}
						}
						List<ValueTuple<string, int>> priestPrayerList = CareerHelper.GetPriestPrayerList(hero);
						foreach (ValueTuple<string, int> valueTuple in priestPrayerList)
						{
							bool flag8 = valueTuple.Item2 <= num2;
							if (flag8)
							{
								hero.AddAbility(valueTuple.Item1);
							}
						}
					}
					hero.SetSpellCastingLevel((SpellCastingLevel)num);
				}
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0006DAAC File Offset: 0x0006BCAC
		private void CheckToAddPartyInfo(MobileParty party)
		{
			MobilePartyExtendedInfo mobilePartyExtendedInfo;
			bool flag = party.IsLordParty && !this._partyInfos.TryGetValue(party.StringId, out mobilePartyExtendedInfo);
			if (flag)
			{
				this._partyInfos.Add(party.StringId, new MobilePartyExtendedInfo());
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0006DAF8 File Offset: 0x0006BCF8
		private void OnPartyDestroyed(MobileParty destroyedParty, PartyBase destroyerParty)
		{
			MobilePartyExtendedInfo mobilePartyExtendedInfo;
			bool flag = destroyedParty.IsLordParty && this._partyInfos.TryGetValue(destroyedParty.StringId, out mobilePartyExtendedInfo);
			if (flag)
			{
				this._partyInfos.Remove(destroyedParty.StringId);
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0006DB3C File Offset: 0x0006BD3C
		private void EnsurePartyInfos()
		{
			foreach (MobileParty mobileParty in MobileParty.AllLordParties)
			{
				this.CheckToAddPartyInfo(mobileParty);
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0006DB94 File Offset: 0x0006BD94
		public void AddBlessingToParty(MobileParty party, string blessingId, int duration)
		{
			this.CheckToAddPartyInfo(party);
			string stringId = party.StringId;
			this._partyInfos[stringId].CurrentBlessingStringId = blessingId;
			this._partyInfos[stringId].CurrentBlessingRemainingDuration = duration;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0006DBD8 File Offset: 0x0006BDD8
		public static string GetBannerImageResource(Banner banner)
		{
			string text = banner.Serialize();
			string text2;
			bool flag = ExtendedInfoManager._bannerResources.TryGetValue(text, out text2);
			string text3;
			if (flag)
			{
				text3 = text2;
			}
			else
			{
				text3 = null;
			}
			return text3;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0006DC08 File Offset: 0x0006BE08
		public static void AddBannerImageResource(string bannerCode, string imageResource)
		{
			ExtendedInfoManager._bannerResources.AddOrReplace(bannerCode, imageResource);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0006DC18 File Offset: 0x0006BE18
		public static void AddSettlementInfo(Settlement settlement, string tag)
		{
			List<string> list;
			bool flag = ExtendedInfoManager._settlementInfos.TryGetValue(settlement.StringId, out list);
			if (flag)
			{
				bool flag2 = !list.Contains(tag);
				if (flag2)
				{
					list.Add(tag);
				}
			}
			else
			{
				ExtendedInfoManager._settlementInfos.Add(settlement.StringId, new List<string>(1) { tag });
			}
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0006DC78 File Offset: 0x0006BE78
		public static List<string> GetSettlementInfo(Settlement settlement)
		{
			List<string> list;
			bool flag = ExtendedInfoManager._settlementInfos.TryGetValue(settlement.StringId, out list);
			List<string> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				list2 = new List<string>();
			}
			return list2;
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0006DCA9 File Offset: 0x0006BEA9
		public void AddAttributeToCharacterOfParty(string partyId, CharacterObject characterObject, string attribute)
		{
			this._partyInfos[partyId].AddTroopAttribute(characterObject, attribute);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0006DCC0 File Offset: 0x0006BEC0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, HeroExtendedInfo>>("_heroInfos", ref this._heroInfos);
			dataStore.SyncData<Dictionary<string, MobilePartyExtendedInfo>>("_partyInfos", ref this._partyInfos);
			dataStore.SyncData<Dictionary<string, string>>("_bannerResources", ref ExtendedInfoManager._bannerResources);
		}

		// Token: 0x04000817 RID: 2071
		private static Dictionary<string, CharacterExtendedInfo> _characterInfos = new Dictionary<string, CharacterExtendedInfo>();

		// Token: 0x04000818 RID: 2072
		private Dictionary<string, HeroExtendedInfo> _heroInfos = new Dictionary<string, HeroExtendedInfo>();

		// Token: 0x04000819 RID: 2073
		private Dictionary<string, MobilePartyExtendedInfo> _partyInfos = new Dictionary<string, MobilePartyExtendedInfo>();

		// Token: 0x0400081A RID: 2074
		private static Dictionary<string, string> _bannerResources = new Dictionary<string, string>();

		// Token: 0x0400081B RID: 2075
		private static ExtendedInfoManager _instance;

		// Token: 0x0400081C RID: 2076
		private static readonly Dictionary<string, List<string>> _settlementInfos = new Dictionary<string, List<string>>();

		// Token: 0x0200046D RID: 1133
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040013C2 RID: 5058
			public static Action<MobileParty> <0>__QuarterDailyTick;
		}
	}
}
