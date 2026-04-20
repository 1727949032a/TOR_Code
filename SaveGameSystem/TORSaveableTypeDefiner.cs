using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.CustomArenaModes;
using TOR_Core.CampaignMechanics;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.CampaignMechanics.RaiseDead;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items.InventoryUseScripts;
using TOR_Core.Quests;
using TOR_Core.Quests.Careers;

namespace TOR_Core.SaveGameSystem
{
	// Token: 0x02000055 RID: 85
	public class TORSaveableTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00009414 File Offset: 0x00007614
		public TORSaveableTypeDefiner()
			: base(771000)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00009424 File Offset: 0x00007624
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(HeroExtendedInfo), 0, null);
			base.AddClassDefinition(typeof(MobilePartyExtendedInfo), 1, null);
			base.AddClassDefinition(typeof(TORBaseSettlementComponent), 2, null);
			base.AddClassDefinition(typeof(BaseRaiderSpawnerComponent), 3, null);
			base.AddClassDefinition(typeof(CursedSiteComponent), 4, null);
			base.AddClassDefinition(typeof(ShrineComponent), 5, null);
			base.AddClassDefinition(typeof(HerdStoneComponent), 6, null);
			base.AddClassDefinition(typeof(ChaosPortalComponent), 7, null);
			base.AddClassDefinition(typeof(GraveyardNightWatchPartyComponent), 8, null);
			base.AddClassDefinition(typeof(QuestPartyComponent), 9, null);
			base.AddClassDefinition(typeof(RaidingPartyComponent), 10, null);
			base.AddClassDefinition(typeof(JoustTournamentGame), 11, null);
			base.AddClassDefinition(typeof(SlaverCampComponent), 12, null);
			base.AddClassDefinition(typeof(OakOfAgesComponent), 13, null);
			base.AddClassDefinition(typeof(WorldRootsComponent), 14, null);
			base.AddClassDefinition(typeof(ArcheryContestTournamentGame), 15, null);
			base.AddClassDefinition(typeof(TorItemDuplicationData), 16, null);
			base.AddInterfaceDefinition(typeof(IInventoryUseScript), 17);
			base.AddClassDefinition(typeof(BaseInventoryUseScript), 18, null);
			base.AddClassDefinition(typeof(SkillBookScript), 19, null);
			base.AddClassDefinition(typeof(HeroTrainingData), 20, null);
			base.AddClassDefinition(typeof(TrollCaveComponent), 21, null);
			base.AddClassDefinition(typeof(TrollCaveDefenderPartyComponent), 22, null);
			base.AddClassDefinition(typeof(HuntCultistsQuestCampaignBehavior.HuntCultistsIssue), 200, null);
			base.AddClassDefinition(typeof(HuntCultistsQuestCampaignBehavior.HuntCultistsQuest), 201, null);
			base.AddClassDefinition(typeof(PlaguedVillageQuestCampaignBehavior.PlaguedVillageIssue), 202, null);
			base.AddClassDefinition(typeof(PlaguedVillageQuestCampaignBehavior.PlaguedVillageQuest), 203, null);
			base.AddClassDefinition(typeof(EngineerQuest), 204, null);
			base.AddClassDefinition(typeof(SpecializeLoreQuest), 205, null);
			base.AddClassDefinition(typeof(RunesmithQuest), 206, null);
			base.AddClassDefinition(typeof(RunelordQuest), 207, null);
			base.AddClassDefinition(typeof(OrcBossQuest1), 208, null);
			base.AddClassDefinition(typeof(OrcBossQuest2), 209, null);
			base.AddClassDefinition(typeof(OrcShamanQuest1), 210, null);
			base.AddClassDefinition(typeof(OrcShamanQuest2), 211, null);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00009708 File Offset: 0x00007908
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(EngineerQuestStates), 100, null);
			base.AddEnumDefinition(typeof(SpellCastingLevel), 101, null);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00009734 File Offset: 0x00007934
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<Settlement, Dictionary<CharacterObject, int>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Settlement, CultureObject>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, int>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, bool>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, HeroExtendedInfo>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, MobilePartyExtendedInfo>));
			base.ConstructContainerDefinition(typeof(List<RaidingPartyComponent>));
			base.ConstructContainerDefinition(typeof(List<KingdomDecision>));
			base.ConstructContainerDefinition(typeof(Dictionary<Settlement, Dictionary<CharacterObject, int>>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, double>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, float>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, string>));
			base.ConstructContainerDefinition(typeof(Dictionary<ItemObject, TorItemDuplicationData>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, List<string>>));
			base.ConstructContainerDefinition(typeof(List<BaseInventoryUseScript>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, List<BaseInventoryUseScript>>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, HeroTrainingData>));
		}
	}
}
