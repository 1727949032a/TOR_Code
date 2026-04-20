using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.CampaignMechanics.BountyMaster
{
	// Token: 0x02000241 RID: 577
	public class BountyMasterCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013CF RID: 5071 RVA: 0x000B3748 File Offset: 0x000B1948
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x000B37B8 File Offset: 0x000B19B8
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			foreach (Town town in Town.AllTowns)
			{
				bool isTown = town.Settlement.IsTown;
				if (isTown)
				{
					this.CreateBountyMaster(town.Settlement);
				}
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x000B3828 File Offset: 0x000B1A28
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = !settlement.IsTown;
			if (!flag)
			{
				Hero bountyMasterForTown = this.GetBountyMasterForTown(settlement);
				string stringId = newOwner.MapFaction.Culture.StringId;
				bool flag2 = stringId == "empire";
				if (flag2)
				{
					bool flag3 = bountyMasterForTown == null;
					if (flag3)
					{
						this.CreateBountyMaster(settlement);
					}
				}
				else
				{
					bool flag4 = bountyMasterForTown != null;
					if (flag4)
					{
						DisableHeroAction.Apply(bountyMasterForTown);
						this._settlementToBountyMasterMap.Remove(settlement.StringId);
					}
				}
			}
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x000B38AC File Offset: 0x000B1AAC
		private void CreateBountyMaster(Settlement settlement)
		{
			IEnumerable<CharacterObject> enumerable = from x in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>()
				where x.IsTemplate
				select x;
			CharacterObject characterObject = enumerable.FirstOrDefault((CharacterObject x) => x.Culture.StringId == settlement.Culture.StringId && x.StringId.Contains("tor_bountymaster") && x.StringId.Contains(settlement.Culture.StringId));
			bool flag = characterObject != null;
			if (flag)
			{
				Hero hero = HeroCreator.CreateSpecialHero(characterObject, settlement, null, null, 40);
				hero.SupporterOf = settlement.OwnerClan;
				hero.CharacterObject.HiddenInEncyclopedia = true;
				TextObject name = characterObject.GetName();
				name.SetTextVariable("FIRSTNAME", hero.FirstName);
				hero.SetName(name, hero.FirstName);
				HeroHelper.SpawnHeroForTheFirstTime(hero, settlement);
				this._settlementToBountyMasterMap.Add(settlement.StringId, hero.StringId);
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000B39A4 File Offset: 0x000B1BA4
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.SpawnBountyMasterIfNeeded();
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x000B39AD File Offset: 0x000B1BAD
		private void OnBeforeMissionStart()
		{
			this.SpawnBountyMasterIfNeeded();
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000B39B8 File Offset: 0x000B1BB8
		private void SpawnBountyMasterIfNeeded()
		{
			bool flag = Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && !this.IsBountyMasterInTavern(Settlement.CurrentSettlement);
			if (flag)
			{
				this.SpawnBountyMasterInTavern(Settlement.CurrentSettlement, true);
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000B3A00 File Offset: 0x000B1C00
		private void SpawnBountyMasterInTavern(Settlement settlement, bool forceSpawn)
		{
			Hero bountyMasterForTown = this.GetBountyMasterForTown(settlement);
			Location locationWithId = settlement.LocationComplex.GetLocationWithId("tavern");
			bool flag = bountyMasterForTown != null && locationWithId != null;
			if (flag)
			{
				if (forceSpawn)
				{
					LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(bountyMasterForTown.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(FaceGen.GetBaseMonsterFromRace(bountyMasterForTown.CharacterObject.Race)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, LocationCharacter.CharacterRelations.Neutral, null, true, false, null, false, false, true, null, false);
					locationWithId.AddCharacter(locationCharacter);
				}
				else
				{
					LocationCharacter locationCharacterOfHero = settlement.LocationComplex.GetLocationCharacterOfHero(bountyMasterForTown);
					Location locationOfCharacter = settlement.LocationComplex.GetLocationOfCharacter(bountyMasterForTown);
					bool flag2 = locationOfCharacter != locationWithId;
					if (flag2)
					{
						settlement.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
					}
				}
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000B3AE8 File Offset: 0x000B1CE8
		private bool IsBountyMasterInTavern(Settlement currentSettlement)
		{
			Settlement currentSettlement2 = Settlement.CurrentSettlement;
			Location locationWithId = currentSettlement2.LocationComplex.GetLocationWithId("tavern");
			Hero bountyMasterForTown = this.GetBountyMasterForTown(currentSettlement2);
			bool flag = bountyMasterForTown != null;
			return flag && locationWithId.GetLocationCharacter(bountyMasterForTown) != null;
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x000B3B34 File Offset: 0x000B1D34
		private Hero GetBountyMasterForTown(Settlement settlement)
		{
			Hero hero = null;
			string heroId = "";
			bool flag = this._settlementToBountyMasterMap.TryGetValue(settlement.StringId, out heroId);
			if (flag)
			{
				hero = Hero.FindFirst((Hero x) => x.StringId == heroId);
			}
			return hero;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x000B3B89 File Offset: 0x000B1D89
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, string>>("_settlementToBountyMasterMap", ref this._settlementToBountyMasterMap);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x000B3BA0 File Offset: 0x000B1DA0
		public bool IsBountyMaster(Hero hero)
		{
			return this._settlementToBountyMasterMap.ContainsValue(hero.StringId);
		}

		// Token: 0x04000AEE RID: 2798
		private const string BountyMasterStringId = "tor_bountymaster";

		// Token: 0x04000AEF RID: 2799
		private Dictionary<string, string> _settlementToBountyMasterMap = new Dictionary<string, string>();
	}
}
