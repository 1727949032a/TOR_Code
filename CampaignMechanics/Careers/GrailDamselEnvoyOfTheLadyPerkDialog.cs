using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Careers
{
	// Token: 0x02000240 RID: 576
	public class GrailDamselEnvoyOfTheLadyPerkDialog
	{
		// Token: 0x060013BD RID: 5053 RVA: 0x000B2D1C File Offset: 0x000B0F1C
		public GrailDamselEnvoyOfTheLadyPerkDialog(CampaignGameStarter campaignGameStarter)
		{
			this.EnvoyOfTheLadyDialogOptions(campaignGameStarter);
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x000B2D30 File Offset: 0x000B0F30
		private void EnvoyOfTheLadyDialogOptions(CampaignGameStarter campaignGameStarter)
		{
			GrailDamselEnvoyOfTheLadyPerkDialog.<>c__DisplayClass5_0 CS$<>8__locals1 = new GrailDamselEnvoyOfTheLadyPerkDialog.<>c__DisplayClass5_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.icon = "";
			CustomResource resourceObject = CustomResourceManager.GetResourceObject("Chivalry");
			bool flag = resourceObject != null;
			if (flag)
			{
				CS$<>8__locals1.icon = resourceObject.GetCustomResourceIconAsText(false);
			}
			campaignGameStarter.AddPlayerLine("convincelord0", "lord_talk_speak_diplomacy_2", "convincelord1", TORTextHelper.GetText("tor_grail_envoy_peace_demand", "The Lady demands that you stop slaughtering your fellow Bretonnians! ({PEACE_COST}{CHIVALRY_ICON})", false), new ConversationSentence.OnConditionDelegate(CS$<>8__locals1.<EnvoyOfTheLadyDialogOptions>g__PeaceDialogCondition|0), null, 100, null, null);
			campaignGameStarter.AddDialogLine("convincelord1", "convincelord1", "convincelord2", TORTextHelper.GetText("tor_grail_envoy_demand_response1", "Mylady, how dare you demand me... oh she does?", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("convincelord2", "convincelord2", "convincelordplayerchoice", TORTextHelper.GetText("tor_grail_envoy_demand_response2", "I guess, I can't deny your biding. If the lady demands, I will obey.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("convincelordwar0", "lord_talk_speak_diplomacy_2", "convincelordWar1", TORTextHelper.GetText("tor_grail_envoy_war_demand", "Our fair and noble land has been invaded! The lady demands that you strike her enemies!({WAR_COST}{CHIVALRY_ICON})", false), new ConversationSentence.OnConditionDelegate(CS$<>8__locals1.<EnvoyOfTheLadyDialogOptions>g__WarDialogCondition|1), null, 200, null, null);
			campaignGameStarter.AddDialogLine("convincelordWar1", "convincelordWar1", "convincelordWar2", TORTextHelper.GetText("tor_grail_envoy_war_response1", "Ah yeah so you know better, which thread bothers us most?", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("convincelordWar2", "convincelordWar2", "convincelordplayerchoicewar", TORTextHelper.GetText("tor_grail_envoy_war_response2", "I guess, I can't deny you your biding. If the lady demands, I will obey.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoice1", "convincelordplayerchoice", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_stop_war_faction1", "Stop war with {FACTION_NAME_1}.", false), new ConversationSentence.OnConditionDelegate(this.condition_faction_war1), new ConversationSentence.OnConsequenceDelegate(this.consequence_stop_war_faction1), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoice2", "convincelordplayerchoice", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_stop_war_faction2", "Stop war with {FACTION_NAME_2}.", false), new ConversationSentence.OnConditionDelegate(this.condition_faction_war2), new ConversationSentence.OnConsequenceDelegate(this.consequence_stop_war_faction2), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoice3", "convincelordplayerchoice", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_stop_war_faction3", "Stop war with {FACTION_NAME_3}.", false), new ConversationSentence.OnConditionDelegate(this.condition_faction_war3), new ConversationSentence.OnConsequenceDelegate(this.consequence_stop_war_faction3), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoice4", "convincelordplayerchoice", "lord_pretalk", TORTextHelper.GetText("tor_grail_envoy_nevermind", "Actually never mind", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoicewar1", "convincelordplayerchoicewar", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_unite_against_faction1", "We need to unite against {FACTION_NAME_1}.", false), new ConversationSentence.OnConditionDelegate(this.condition_enemy1), new ConversationSentence.OnConsequenceDelegate(this.consequence_declareWar1), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoicewar2", "convincelordplayerchoicewar", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_unite_against_faction2", "We need to unite against {FACTION_NAME_2}.", false), new ConversationSentence.OnConditionDelegate(this.condition_enemy2), new ConversationSentence.OnConsequenceDelegate(this.consequence_declareWar2), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoicewar3", "convincelordplayerchoicewar", "convincelord_end", TORTextHelper.GetText("tor_grail_envoy_unite_against_faction3", "We need to unite against {FACTION_NAME_3}.", false), new ConversationSentence.OnConditionDelegate(this.condition_enemy3), new ConversationSentence.OnConsequenceDelegate(this.consequence_declareWar3), 200, null, null);
			campaignGameStarter.AddPlayerLine("convincelordplayerchoicewar4", "convincelordplayerchoicewar", "lord_pretalk", TORTextHelper.GetText("tor_grail_envoy_nevermind", "Actually never mind", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("convincelord_end", "convincelord_end", "lord_pretalk", TORTextHelper.GetText("tor_grail_envoy_as_you_wish", "As you wish Mylady.", false), null, null, 200, null);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000B30D0 File Offset: 0x000B12D0
		private bool foreignForceRulesSettlementinbretonnia()
		{
			MBReadOnlyList<Settlement> settlements = Campaign.Current.Settlements;
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			bool flag = !heroObject.IsKingdomLeader;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				this._factionsRuleBretonnianSettlement = new List<Kingdom>();
				foreach (Settlement settlement in settlements)
				{
					bool flag3 = settlement.IsBretonnianMajorSettlement() && settlement.Owner.Culture.StringId != "vlandia";
					if (flag3)
					{
						bool flag4 = settlement.Owner.Clan != null || settlement.Owner.Clan.Kingdom != null;
						if (flag4)
						{
							bool flag5 = heroObject.Clan.Kingdom.IsAtWarWith(settlement.Owner.Clan.Kingdom);
							if (!flag5)
							{
								bool flag6 = !this._factionsRuleBretonnianSettlement.Contains(settlement.Owner.Clan.Kingdom);
								if (flag6)
								{
									this._factionsRuleBretonnianSettlement.Add(settlement.Owner.Clan.Kingdom);
								}
							}
						}
					}
				}
				bool flag7 = !this._factionsRuleBretonnianSettlement.IsEmpty<Kingdom>();
				flag2 = flag7;
			}
			return flag2;
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000B3250 File Offset: 0x000B1450
		private bool condition_enemy1()
		{
			bool flag = this._factionsRuleBretonnianSettlement.Count >= 1;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_1", this._factionsRuleBretonnianSettlement[0].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x000B329C File Offset: 0x000B149C
		private bool condition_enemy2()
		{
			bool flag = this._factionsRuleBretonnianSettlement.Count >= 2;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_2", this._factionsRuleBretonnianSettlement[1].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x000B32E8 File Offset: 0x000B14E8
		private bool condition_enemy3()
		{
			bool flag = this._factionsRuleBretonnianSettlement.Count >= 2;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_3", this._factionsRuleBretonnianSettlement[2].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x000B3334 File Offset: 0x000B1534
		public void consequence_declareWar1()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			DeclareWarAction.ApplyByKingdomDecision(heroObject.Clan.Kingdom, this._factionsRuleBretonnianSettlement[0]);
			Hero.MainHero.AddCustomResource("Chivalry", -300f);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x000B338C File Offset: 0x000B158C
		public void consequence_declareWar2()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			DeclareWarAction.ApplyByKingdomDecision(heroObject.Clan.Kingdom, this._factionsRuleBretonnianSettlement[1]);
			Hero.MainHero.AddCustomResource("Chivalry", -300f);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x000B33E4 File Offset: 0x000B15E4
		public void consequence_declareWar3()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			DeclareWarAction.ApplyByKingdomDecision(heroObject.Clan.Kingdom, this._factionsRuleBretonnianSettlement[2]);
			Hero.MainHero.AddCustomResource("Chivalry", -300f);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x000B343C File Offset: 0x000B163C
		private void consequence_stop_war_faction1()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			MakePeaceAction.Apply(heroObject.Clan.Kingdom, this._factionsAtWarWith[0]);
			Hero.MainHero.AddCustomResource("Chivalry", -150f);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x000B3494 File Offset: 0x000B1694
		private void consequence_stop_war_faction2()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			MakePeaceAction.Apply(heroObject.Clan.Kingdom, this._factionsAtWarWith[1]);
			Hero.MainHero.AddCustomResource("Chivalry", -150f);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000B34EC File Offset: 0x000B16EC
		private void consequence_stop_war_faction3()
		{
			Hero heroObject = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			MakePeaceAction.Apply(heroObject.Clan.Kingdom, this._factionsAtWarWith[2]);
			Hero.MainHero.AddCustomResource("Chivalry", -150f);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000B3544 File Offset: 0x000B1744
		private bool condition_faction_war1()
		{
			bool flag = this._factionsAtWarWith.Count >= 1;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_1", this._factionsAtWarWith[0].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x000B3590 File Offset: 0x000B1790
		private bool condition_faction_war2()
		{
			bool flag = this._factionsAtWarWith.Count >= 2;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_2", this._factionsAtWarWith[2].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000B35DC File Offset: 0x000B17DC
		private bool condition_faction_war3()
		{
			bool flag = this._factionsAtWarWith.Count >= 3;
			bool flag2;
			if (flag)
			{
				GameTexts.SetVariable("FACTION_NAME_3", this._factionsAtWarWith[3].Name);
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x000B3628 File Offset: 0x000B1828
		private bool CivilWarCondition()
		{
			Hero character = Campaign.Current.ConversationManager.OneToOneConversationCharacter.HeroObject;
			bool flag = !character.IsKingdomLeader;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				this._factionsAtWarWith = new List<Kingdom>();
				IEnumerable<Kingdom> kingdoms = Campaign.Current.Kingdoms;
				Func<Kingdom, bool> <>9__0;
				Func<Kingdom, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (Kingdom faction) => faction.IsAtWarWith(character.Clan.Kingdom) && faction.Culture == character.Culture);
				}
				foreach (Kingdom kingdom in kingdoms.Where(func))
				{
					this._factionsAtWarWith.Add(kingdom);
				}
				flag2 = this._factionsAtWarWith.Any<Kingdom>();
			}
			return flag2;
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x000B36FC File Offset: 0x000B18FC
		private bool FullfillsEnvoyOfTheLadyCondition()
		{
			List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
			return allCareerChoices.Contains("EnvoyOfTheLadyPassive4");
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x000B3724 File Offset: 0x000B1924
		private bool PriceCondition(int Price)
		{
			float cultureSpecificCustomResourceValue = Hero.MainHero.GetCultureSpecificCustomResourceValue();
			return cultureSpecificCustomResourceValue > (float)Price;
		}

		// Token: 0x04000AEA RID: 2794
		private const int CostForPeace = 150;

		// Token: 0x04000AEB RID: 2795
		private const int CostForWar = 300;

		// Token: 0x04000AEC RID: 2796
		private List<Kingdom> _factionsAtWarWith;

		// Token: 0x04000AED RID: 2797
		private List<Kingdom> _factionsRuleBretonnianSettlement;
	}
}
