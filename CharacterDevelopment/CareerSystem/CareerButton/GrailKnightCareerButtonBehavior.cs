using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015D RID: 349
	public class GrailKnightCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x0005E5DC File Offset: 0x0005C7DC
		public GrailKnightCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			bool flag = career != TORCareers.GrailKnight;
			if (!flag)
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0005E61B File Offset: 0x0005C81B
		public override string CareerButtonIcon
		{
			get
			{
				return "CareerSystem\\grail";
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0005E622 File Offset: 0x0005C822
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0005E628 File Offset: 0x0005C828
		private void InitiateDialog(string troopID)
		{
			this.isDialogStart = true;
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(troopID);
			Game.Current.GameStateManager.PopState(0);
			bool flag = @object == null;
			if (!flag)
			{
				this._currentCharacterTemplate = @object;
				ConversationCharacterData conversationCharacterData = new ConversationCharacterData(@object, null, false, false, false, false, false, false);
				ConversationCharacterData conversationCharacterData2 = new ConversationCharacterData(Hero.MainHero.CharacterObject, Hero.MainHero.PartyBelongedTo.Party, false, false, false, false, false, false);
				Campaign.Current.CurrentConversationContext = ConversationContext.Default;
				Campaign.Current.ConversationManager.OpenMapConversation(conversationCharacterData2, conversationCharacterData);
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0005E6C0 File Offset: 0x0005C8C0
		public void MakeGrailKnightCompanion()
		{
			Hero.MainHero.AddCultureSpecificCustomResource(-100f);
			Hero hero = HeroCreator.CreateSpecialHero(this._currentCharacterTemplate, Campaign.Current.MainParty.CurrentSettlement, null, null, 40);
			hero.SetNewOccupation(Occupation.Special);
			AddCompanionAction.Apply(MobileParty.MainParty.ActualClan, hero);
			AddHeroToPartyAction.Apply(hero, MobileParty.MainParty, true);
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(MobileParty.MainParty.MemberRoster.FindIndexOfTroop(this._currentCharacterTemplate), -1, 0, 0, true);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0005E74D File Offset: 0x0005C94D
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			this.InitiateDialog(characterObject.StringId);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0005E760 File Offset: 0x0005C960
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = characterObject.IsHero;
				if (isHero)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = characterObject.StringId != "tor_br_grail_knight";
					if (flag3)
					{
						flag2 = false;
					}
					else
					{
						List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
						bool flag4 = allCareerChoices.Contains("HolyCrusaderPassive3") && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 100f;
						flag2 = flag4;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0005E7EC File Offset: 0x0005C9EC
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			string customResourceIconAsText = Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false);
			TextObject textObject = TORTextHelper.GetTextObject("tor_grail_knight_promote_companion_text", "Promotes your Grail Knight to a companion (Cost 100{RESOURCE_ICON})", false);
			textObject.SetTextVariable("RESOURCE_ICON", customResourceIconAsText);
			displayText = textObject;
			return true;
		}

		// Token: 0x0400079E RID: 1950
		private CharacterObject _currentCharacterTemplate;
	}
}
