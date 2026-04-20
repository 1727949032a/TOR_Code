using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Button
{
	// Token: 0x02000158 RID: 344
	public class MercenaryCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x0005D448 File Offset: 0x0005B648
		public MercenaryCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			bool flag = career != TORCareers.Mercenary;
			if (flag)
			{
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0005D47A File Offset: 0x0005B67A
		public override string CareerButtonIcon
		{
			get
			{
				return "CareerSystem\\ghal_maraz";
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0005D484 File Offset: 0x0005B684
		public bool PlayerHasMoney()
		{
			return Hero.MainHero.Gold > this._price;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0005D4A8 File Offset: 0x0005B6A8
		private void InitiateDialog(string troopID)
		{
			this.isDialogStart = true;
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(troopID);
			Game.Current.GameStateManager.PopState(0);
			bool flag = @object == null;
			if (!flag)
			{
				this._price = 1000 * @object.Level + 200 * @object.TroopWage;
				GameTexts.SetVariable("MERCCOMPANIONPRICE", this._price.ToString());
				this._currentTemplate = @object;
				ConversationCharacterData conversationCharacterData = new ConversationCharacterData(this._currentTemplate, null, false, false, false, false, false, false);
				ConversationCharacterData conversationCharacterData2 = new ConversationCharacterData(Hero.MainHero.CharacterObject, Hero.MainHero.PartyBelongedTo.Party, false, false, false, false, false, false);
				Campaign.Current.CurrentConversationContext = ConversationContext.Default;
				Campaign.Current.ConversationManager.OpenMapConversation(conversationCharacterData2, conversationCharacterData);
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0005D57C File Offset: 0x0005B77C
		public void MakeMercenaryCompanion()
		{
			Hero hero = HeroCreator.CreateSpecialHero(this._currentTemplate, Campaign.Current.MainParty.CurrentSettlement, null, null, 40);
			hero.SetNewOccupation(Occupation.Special);
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, this._price, false);
			AddCompanionAction.Apply(MobileParty.MainParty.ActualClan, hero);
			AddHeroToPartyAction.Apply(hero, MobileParty.MainParty, true);
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(MobileParty.MainParty.MemberRoster.FindIndexOfTroop(this._currentTemplate), -1, 0, 0, true);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0005D60C File Offset: 0x0005B80C
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			this.InitiateDialog(characterObject.StringId);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0005D61C File Offset: 0x0005B81C
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			return !flag && (Hero.MainHero.HasCareerChoice("PaymasterPassive4") && !characterObject.IsHero && !isPrisoner) && (!characterObject.IsEliteTroop() || (characterObject.IsEliteTroop() && characterObject.IsRanged));
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0005D680 File Offset: 0x0005B880
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_default", "Makes the selected troop a companion.", false);
			bool flag = Campaign.Current.Models.ClanTierModel.GetCompanionLimit(Hero.MainHero.Clan) <= Clan.PlayerClan.Companions.Count<Hero>();
			bool flag2;
			if (flag)
			{
				displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_companion_limit", "Clan companion limit has been reached.", false);
				flag2 = false;
			}
			else
			{
				bool flag3 = Hero.MainHero.Culture != characterObject.Culture;
				if (flag3)
				{
					displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_wrong_culture", "Troop must be of your culture.", false);
					flag2 = false;
				}
				else
				{
					bool flag4 = characterObject.IsKnightUnit() && !characterObject.IsRanged;
					if (flag4)
					{
						displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_no_knightly", "Only works for non-knightly units.", false);
						flag2 = false;
					}
					else
					{
						bool flag5 = characterObject.IsTreeSpirit() || characterObject.IsUndead();
						if (flag5)
						{
							displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_no_tree_undead", "Only works for humans or elves", false);
							flag2 = false;
						}
						else
						{
							bool flag6 = characterObject.Level < 26;
							if (flag6)
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_mercenary_not_tier5", "Troop needs to reach tier 5 or higher.", false);
								flag2 = false;
							}
							else
							{
								flag2 = true;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x04000796 RID: 1942
		private CharacterObject _currentTemplate;

		// Token: 0x04000797 RID: 1943
		private int _price = 50000;
	}
}
