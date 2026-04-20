using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace TOR_Core.Quests
{
	// Token: 0x0200005C RID: 92
	public class QuestPartyComponent : WarPartyComponent, ITrackableCampaignObject, ITrackableBase
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000AEFA File Offset: 0x000090FA
		public override Hero Leader
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000AF02 File Offset: 0x00009102
		public override Hero PartyOwner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000AF0A File Offset: 0x0000910A
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000AF12 File Offset: 0x00009112
		public override Settlement HomeSettlement
		{
			get
			{
				return this._homeSettlement;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000AF1A File Offset: 0x0000911A
		public bool IsReady
		{
			get
			{
				return this._initialized;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000AF22 File Offset: 0x00009122
		public QuestPartyComponent(Hero owner, TextObject name, Settlement homeSettlement, PartyTemplateObject partyTemplate)
		{
			this._owner = owner;
			this._name = name;
			this._homeSettlement = homeSettlement;
			this._partyTemplate = partyTemplate;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000AF49 File Offset: 0x00009149
		protected override void OnMobilePartySetOnCreation()
		{
			this.InitializeQuestPartyProperties();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000AF54 File Offset: 0x00009154
		public static MobileParty CreateParty(Settlement settlement, Hero leader, Clan clan, string partyTemplateOverride = null)
		{
			TextObject textObject = new TextObject("{TOR_QUEST_PARTYLEADER_NAME}'s party", null);
			textObject.SetTextVariable("TOR_QUEST_PARTYLEADER_NAME", leader.FirstName);
			PartyTemplateObject partyTemplateObject = null;
			bool flag = partyTemplateOverride != null;
			if (flag)
			{
				partyTemplateObject = MBObjectManager.Instance.GetObject<PartyTemplateObject>(partyTemplateOverride);
			}
			return MobileParty.CreateParty(leader.StringId + "_torquestparty_1", new QuestPartyComponent(leader, textObject, settlement, partyTemplateObject));
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000AFBC File Offset: 0x000091BC
		private void InitializeQuestPartyProperties()
		{
			QuestPartyComponent questPartyComponent = base.MobileParty.PartyComponent as QuestPartyComponent;
			base.MobileParty.ActualClan = this.PartyOwner.Clan;
			base.MobileParty.Aggressiveness = 0.5f;
			base.MobileParty.AddElementToMemberRoster(this.Leader.CharacterObject, 1, true);
			bool flag = this._partyTemplate == null;
			if (flag)
			{
				this._partyTemplate = base.Clan.DefaultPartyTemplate;
			}
			base.MobileParty.InitializeMobilePartyAroundPosition(this._partyTemplate, this.HomeSettlement.Position, 30f, 0f);
			base.MobileParty.ItemRoster.Add(new ItemRosterElement(DefaultItems.Grain, 50, null));
			SetPartyAiAction.GetActionForPatrollingAroundSettlement(base.MobileParty, this.HomeSettlement, MobileParty.NavigationType.Default, false, false);
			base.MobileParty.Ai.SetDoNotMakeNewDecisions(true);
			base.MobileParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			this._initialized = true;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000B0C0 File Offset: 0x000092C0
		public TextObject GetName()
		{
			return new TextObject(base.MobileParty.Name.ToString(), null);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000B0E8 File Offset: 0x000092E8
		public Vec3 GetPosition()
		{
			return base.MobileParty.GetPositionAsVec3();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000B108 File Offset: 0x00009308
		public bool CheckTracked(BasicCharacterObject basicCharacter)
		{
			return base.MobileParty.IsCurrentlyUsedByAQuest;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000B128 File Offset: 0x00009328
		public Banner GetBanner()
		{
			Clan clan = this._owner.Clan;
			return (clan != null) ? clan.Banner : null;
		}

		// Token: 0x040000CA RID: 202
		[SaveableField(10)]
		private TextObject _name;

		// Token: 0x040000CB RID: 203
		[SaveableField(20)]
		private Settlement _homeSettlement;

		// Token: 0x040000CC RID: 204
		[SaveableField(30)]
		private Hero _owner;

		// Token: 0x040000CD RID: 205
		[SaveableField(40)]
		private bool _initialized;

		// Token: 0x040000CE RID: 206
		[SaveableField(50)]
		private PartyTemplateObject _partyTemplate;
	}
}
