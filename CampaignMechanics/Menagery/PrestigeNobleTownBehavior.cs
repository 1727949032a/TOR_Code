using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Menagery
{
	// Token: 0x020001F9 RID: 505
	public class PrestigeNobleTownBehavior : CampaignBehaviorBase
	{
		// Token: 0x060010EB RID: 4331 RVA: 0x0009C97B File Offset: 0x0009AB7B
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0009C9AE File Offset: 0x0009ABAE
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
			PrestigeNobleTownBehavior.<OnSessionLaunched>g__InitializeVariables|11_0();
			this.<OnSessionLaunched>g__AddPrestigeNobleDialogLines|11_1(obj);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0009C9C4 File Offset: 0x0009ABC4
		private bool IsEmpireCulture()
		{
			return Hero.MainHero.Culture.StringId == "empire";
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0009C9F0 File Offset: 0x0009ABF0
		private bool ClanLevel2()
		{
			return Clan.PlayerClan.Tier >= 2;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0009CA14 File Offset: 0x0009AC14
		private void SelectDemiGryphen()
		{
			IEnumerable<ItemObject> enumerable = from x in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
				where x.IsMountable && x.StringId.Contains("tor_empire_mount_demigryph")
				select x;
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (ItemObject itemObject in enumerable)
			{
				list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ItemImageIdentifier(itemObject, "")));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_empire_prestigenoble_demigryphinquirytitle", "Choose your demigryph!", false), TORTextHelper.GetText("tor_empire_prestigenoble_demigryphinquirydescription", "Choose one of the available demigryphens.", false), list, false, 1, 1, TORTextHelper.GetText("tor_confirm", "Confirm", false), null, new Action<List<InquiryElement>>(this.OnGryphRewardClaimed), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0009CB0C File Offset: 0x0009AD0C
		private void OnGryphRewardClaimed(List<InquiryElement> obj)
		{
			Hero.MainHero.AddCustomResource("Prestige", -1000f);
			ItemObject itemObject = obj[0].Identifier as ItemObject;
			Hero.MainHero.PartyBelongedTo.Party.ItemRoster.AddToCounts(itemObject, 1);
			this._receivedDemiGryphen = true;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0009CB64 File Offset: 0x0009AD64
		private void OnNewGameStarted(CampaignGameStarter obj)
		{
			foreach (Town town in Town.AllTowns)
			{
				bool flag = town.StringId == "town_comp_RL1";
				if (flag)
				{
					this._altdorf = town.Settlement;
					this.<OnNewGameStarted>g__CreateNobleOfTheEmpire|16_0();
					break;
				}
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0009CBE0 File Offset: 0x0009ADE0
		private void OnBeforeMissionStart()
		{
			this.EnforcePrestigeNobleLocation();
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0009CBEA File Offset: 0x0009ADEA
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.EnforcePrestigeNobleLocation();
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0009CBF4 File Offset: 0x0009ADF4
		private void EnforcePrestigeNobleLocation()
		{
			bool flag = Settlement.CurrentSettlement == null || Settlement.CurrentSettlement != this._altdorf;
			if (!flag)
			{
				LocationCharacter locationCharacterOfHero = this._altdorf.LocationComplex.GetLocationCharacterOfHero(this._empireNoble);
				Location locationWithId = this._altdorf.LocationComplex.GetLocationWithId("lordshall");
				Location locationOfCharacter = this._altdorf.LocationComplex.GetLocationOfCharacter(locationCharacterOfHero);
				bool flag2 = locationCharacterOfHero == null || locationWithId == null || locationOfCharacter == null;
				if (!flag2)
				{
					bool flag3 = locationOfCharacter != locationWithId;
					if (flag3)
					{
						this._altdorf.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
					}
				}
			}
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0009CC98 File Offset: 0x0009AE98
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_knowsPlayer", ref this._knowsPlayer);
			dataStore.SyncData<bool>("_receivedDemiGryphen", ref this._receivedDemiGryphen);
			dataStore.SyncData<List<string>>("_constructedBuildings", ref this._constructedBuildings);
			dataStore.SyncData<List<string>>("_politicalPowerProjects", ref this._constructedBuildings);
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0009CD10 File Offset: 0x0009AF10
		[CompilerGenerated]
		internal static void <OnSessionLaunched>g__InitializeVariables|11_0()
		{
			MBTextManager.SetTextVariable("PRESTIGE_ICON", CustomResourceManager.GetResourceObject("Prestige").GetCustomResourceIconAsText(false), false);
			MBTextManager.SetTextVariable("DEMIGRYPH_COST", 1000.ToString(), false);
			MBTextManager.SetTextVariable("INFLUENCE_ICON", "{=!}<img src=\"General\\Icons\\Influence@2x\" extend=\"7\">", false);
			MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"7\">", false);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0009CD78 File Offset: 0x0009AF78
		[CompilerGenerated]
		private void <OnSessionLaunched>g__AddPrestigeNobleDialogLines|11_1(CampaignGameStarter cgs)
		{
			PrestigeNobleTownBehavior.<>c__DisplayClass11_0 CS$<>8__locals1;
			CS$<>8__locals1.cgs = cgs;
			CS$<>8__locals1.cgs.AddDialogLine("noble_foreign", "start", "close_window", TORTextHelper.GetText("tor_empire_prestigenoble_wrongculture", "You do not serve the Empire, stranger, begone.", false), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13() && !this.IsEmpireCulture(), null, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_missRank", "start", "close_window", TORTextHelper.GetText("tor_empire_prestigenoble_lowclanlevel", "I do not do business with nobodies, stranger, and I do not know you. Now begone. (Low Clan Tier).", false), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13() && !this.ClanLevel2(), null, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_introduction_1", "start", "noble_introduction_2", TORTextHelper.GetTextObject("tor_empire_prestigenoble_nobleintroduction1", "It is a pleasure to make your acquaintance, I am {SHORTTITLE}{FIRSTNAME} {LASTNAME}{TITLE}. You have been making quite a name for yourself it would seem, many amongst the Imperial courts know of your exploits.", false).SetTextVariable("SHORTTITLE", TORTextHelper.GetTextObject("tor_empire_prestigenoble_shorttitle", "Esteemed", false)).SetTextVariable("FIRSTNAME", TORTextHelper.GetTextObject("tor_empire_prestigenoble_firstname", "Berthold", false))
				.SetTextVariable("LASTNAME", TORTextHelper.GetTextObject("tor_empire_prestigenoble_lastname", "Wendehals", false))
				.SetTextVariable("TITLE", TORTextHelper.GetTextObject("tor_empire_prestigenoble_title", " of Altdorf Nobles", false))
				.ToString(), () => !this._knowsPlayer && PrestigeNobleTownBehavior.<OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13(), null, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_introduction_2", "noble_introduction_2", "noble_introduction_3", TORTextHelper.GetText("tor_empire_prestigenoble_nobleintroduction2", "I make it my business to know important, and useful, people. Connections are my trade you see, I do believe a relationship between us could prove to be very lucrative.", false), () => !this._knowsPlayer, null, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_introduction_3", "noble_introduction_3", "prestige_noble_main_hub", TORTextHelper.GetText("tor_empire_prestigenoble_nobleintroduction3", "I can help you further your power and influence within the courts of the Empire and all I ask in return is that you return the favour when needed.", false), () => !this._knowsPlayer, delegate
			{
				this._knowsPlayer = true;
			}, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_hub_intro", "start", "prestige_noble_main_hub", TORTextHelper.GetText("tor_empire_prestigenoble_hubintro", "There are a number of projects that could be of interest to you. What should we consider?", false), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13() && this._knowsPlayer, null, 200, null);
			CS$<>8__locals1.cgs.AddDialogLine("noble_hub_intro_repeat", "noble_hub_intro_repeat", "prestige_noble_main_hub", TORTextHelper.GetText("tor_empire_prestigenoble_hubintrorepeat", "Is there something else what I can do for you?", false), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13() && this._knowsPlayer, null, 200, null);
			CS$<>8__locals1.cgs.AddPlayerLine("prestige_items", "prestige_noble_main_hub", "noble_prestige_items_intro", TORTextHelper.GetText("tor_empire_prestigenoble_itemsask_p", "Are there any items of interest you might have for me?", false), null, null, 200, null, null);
			this.<OnSessionLaunched>g__InitPrestigeItemDialog|11_10(ref CS$<>8__locals1);
			CS$<>8__locals1.cgs.AddPlayerLine("infrastructure_projects", "prestige_noble_main_hub", "noble_prestige_infrastructure_hub", TORTextHelper.GetText("tor_empire_prestigenoble_buildingask_p", "I would like to invest in infrastructure, what are my options?", false), null, null, 200, null, null);
			this.<OnSessionLaunched>g__InitInfrastructureProjectsDialog|11_11(ref CS$<>8__locals1);
			CS$<>8__locals1.cgs.AddPlayerLine("influence_projects_ask", "prestige_noble_main_hub", "noble_prestige_political_power_hub", TORTextHelper.GetText("tor_empire_prestigenoble_influenceask_p", "I have an interest in the many organisations of the Empire, are there any who I could aid?", false), null, null, 200, null, null);
			this.<OnSessionLaunched>g__InitPoliticalPowerProjects|11_12(ref CS$<>8__locals1);
			CS$<>8__locals1.cgs.AddPlayerLine("noble_hub_exit", "prestige_noble_main_hub", "close_window", TORTextHelper.GetText("tor_empire_prestigenoble_exitconvo_p", "Thanks, I will come back to you.", false), null, null, 200, null, null);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0009D128 File Offset: 0x0009B328
		[CompilerGenerated]
		private void <OnSessionLaunched>g__InitPrestigeItemDialog|11_10(ref PrestigeNobleTownBehavior.<>c__DisplayClass11_0 A_1)
		{
			A_1.cgs.AddDialogLine("noble_prestige_items_intro", "noble_prestige_items_intro", "noble_prestige_item_hub", TORTextHelper.GetText("tor_empire_prestigenoble_itemsintro", "Hmm.. currently there is only one thing I have on hand, but it is very unique. A beast from the Imperial Menagerie, should you be interested? - If he only has one thing on hand, why are you prompted to select among demigryphs?", false), null, null, 200, null);
			A_1.cgs.AddPlayerLine("noble_prestige_item_selection_mount", "noble_prestige_item_hub", "noble_prestige_item_explain_mount", TORTextHelper.GetText("tor_empire_prestigenoble_mountinquiry_p", "What sort of beast?", false), null, null, 200, null, null);
			A_1.cgs.AddPlayerLine("prestige_item_noble_hub_selection_back", "noble_prestige_item_hub", "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_nointerestitems_p", "Maybe something different.(back)", false), null, null, 200, null, null);
			this.<OnSessionLaunched>g__InitSelectionMount|11_15(ref A_1);
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0009D1DC File Offset: 0x0009B3DC
		[CompilerGenerated]
		private void <OnSessionLaunched>g__InitSelectionMount|11_15(ref PrestigeNobleTownBehavior.<>c__DisplayClass11_0 A_1)
		{
			A_1.cgs.AddDialogLine("noble_prestige_item_explain_mount", "noble_prestige_item_explain_mount", "noble_prestige_item_choice", TORTextHelper.GetText("tor_empire_prestigenoble_demigryphexplain", "Due to some rather unfortunate circumstances, we have a monstrous steed without a rider. A Demigryph, to be precise. While the rider will be missed, the keeper of the Imperial Menagerie doesn't know what to do with it. Luckily, I have contacts within the Order of the fallen Knight and they may be willing to entrust the mount to you… ({DEMIGRYPH_COST}{PRESTIGE_ICON})", false), null, null, 200, null);
			A_1.cgs.AddPlayerLine("noble_prestige_item_choice_agree", "noble_prestige_item_choice", "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_demigryphbuy_p", "Price is no issue, such a mighty steed would be worth it. ({DEMIGRYPH_COST}{PRESTIGE_ICON})", false), new ConversationSentence.OnConditionDelegate(PrestigeNobleTownBehavior.<OnSessionLaunched>g__HasEnoughPrestigeForMount|11_16), new ConversationSentence.OnConsequenceDelegate(this.SelectDemiGryphen), 200, null, null);
			A_1.cgs.AddPlayerLine("noble_prestige_item_choice_decline", "noble_prestige_item_choice", "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_demigryphrefuse_p", "Not at this time, perhaps later.", false), null, null, 200, null, null);
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0009D29C File Offset: 0x0009B49C
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__HasEnoughPrestigeForMount|11_16()
		{
			float customResourceValue = Hero.MainHero.GetCustomResourceValue("Prestige");
			return customResourceValue >= 1000f;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0009D2CC File Offset: 0x0009B4CC
		[CompilerGenerated]
		private void <OnSessionLaunched>g__InitInfrastructureProjectsDialog|11_11(ref PrestigeNobleTownBehavior.<>c__DisplayClass11_0 A_1)
		{
			A_1.cgs.AddDialogLine("noble_prestige_infrastructure_hub", "noble_prestige_infrastructure_hub", "noble_prestige_infrastructure_hub_selection", TORTextHelper.GetText("tor_empire_prestigenoble_buildingprojecthub", "An interesting choice, there are a number of projects slated for the future… but with the right amount of coin I can ensure you are known as the magnimonous benefactor behind their expedited construction.", false), null, null, 200, null);
			string text = "noble_prestige_building_selection_";
			string text2 = "noble_prestige_building_explain_";
			int[] buildingCosts = new int[] { 200000, 400000, 500000, 250000, 500000 };
			for (int i = 0; i < buildingCosts.Length; i++)
			{
				int index = i;
				Func<string, bool> <>9__22;
				A_1.cgs.AddPlayerLine(text + index.ToString(), "noble_prestige_infrastructure_hub_selection", text2 + index.ToString(), TORTextHelper.GetText("tor_empire_prestigenoble_buildingoption", index.ToString(), "Building Option", true), delegate
				{
					IEnumerable<string> constructedBuildings = this._constructedBuildings;
					Func<string, bool> func;
					if ((func = <>9__22) == null)
					{
						func = (<>9__22 = (string x) => x.Contains("building" + index.ToString()));
					}
					return !constructedBuildings.Any(func);
				}, null, 200, null, null);
				A_1.cgs.AddDialogLine(text2 + index.ToString(), text2 + index.ToString(), string.Format("buildingPrestigeSelection{0}_choice", index), TORTextHelper.GetTextObject("tor_empire_prestigenoble_buildingexplain", index.ToString(), "Building Explanation", true).SetTextVariable("BUILDING_COST", buildingCosts[index]).ToString(), null, null, 200, null);
				A_1.cgs.AddPlayerLine(string.Format("noble_prestige_item_selection_building_{0}_agree", index), string.Format("buildingPrestigeSelection{0}_choice", index), "noble_hub_intro_repeat", TORTextHelper.GetTextObject("tor_empire_prestigenoble_buildingpay_p", "That sounds good, I will send you the funding. ({BUILDING_COST} {GOLD_ICON}) This can be reformated to seem less awkward with restating the cost - the player should see the npc's previous description on the left with this confirmation option on the right.", false).SetTextVariable("BUILDING_COST", buildingCosts[index]).ToString(), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__HasEnoughGold|11_17(buildingCosts[index]), delegate
				{
					this.<OnSessionLaunched>g__StartTransaction|11_18(buildingCosts[index], index);
				}, 200, null, null);
				A_1.cgs.AddPlayerLine(string.Format("noble_prestige_item_selection_building_{0}_decline", index), string.Format("buildingPrestigeSelection{0}_choice", index), "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_buildingrefuse_p", "Not at this time, perhaps later.", false), null, null, 200, null, null);
			}
			A_1.cgs.AddPlayerLine("noble_prestige_infrastructure_hub_back", "noble_prestige_infrastructure_hub_selection", "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_nointerestbuildings_p", "Maybe something different.(back)", false), null, null, 200, null, null);
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0009D588 File Offset: 0x0009B788
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__HasEnoughGold|11_17(int price)
		{
			int gold = Hero.MainHero.Gold;
			return gold >= price;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0009D5AC File Offset: 0x0009B7AC
		[CompilerGenerated]
		private void <OnSessionLaunched>g__StartTransaction|11_18(int price, int id)
		{
			Hero.MainHero.ChangeHeroGold(-price);
			Hero.MainHero.AddCustomResource("Prestige", (float)(price / 500));
			this._constructedBuildings.Add("building" + id.ToString());
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0009D5FC File Offset: 0x0009B7FC
		[CompilerGenerated]
		private void <OnSessionLaunched>g__InitPoliticalPowerProjects|11_12(ref PrestigeNobleTownBehavior.<>c__DisplayClass11_0 A_1)
		{
			string text = "noble_prestige_power_projects_selection_";
			string text2 = "noble_prestige_explain_selection_";
			int num = 4;
			int[] costs = new int[] { 200, 400, 200, 400 };
			A_1.cgs.AddDialogLine("noble_prestige_political_power_hub", "noble_prestige_political_power_hub", "noble_prestige_political_power_hub_selection", TORTextHelper.GetText("tor_empire_prestigenoble_influenceprojecthub", "Many parties and organisations throught the empire need your support. Are you willing to provide them the power they need? - power is awkward here, the player is providing political support. They are swaying attention towards the various possibilities so that additional resources are diverted to them - power isn't an object to give.", false), null, null, 200, null);
			for (int i = 0; i < num; i++)
			{
				int index = i;
				Func<string, bool> <>9__30;
				A_1.cgs.AddPlayerLine(text + index.ToString(), "noble_prestige_political_power_hub_selection", text2 + index.ToString(), TORTextHelper.GetText("tor_empire_prestigenoble_influenceoption", index.ToString(), "Influence Option", true), delegate
				{
					IEnumerable<string> politicalPowerProjects = this._politicalPowerProjects;
					Func<string, bool> func;
					if ((func = <>9__30) == null)
					{
						func = (<>9__30 = (string x) => x.Contains("powerProject" + index.ToString()));
					}
					return !politicalPowerProjects.Any(func);
				}, null, 200, null, null);
				A_1.cgs.AddDialogLine(text2 + index.ToString(), text2 + index.ToString(), string.Format("powerSelection{0}_choice", index), TORTextHelper.GetTextObject("tor_empire_prestigenoble_influenceexplain", index.ToString(), "Influence Explanation", true).SetTextVariable("INFLUENCE_COST", costs[index]).ToString(), null, null, 200, null);
				A_1.cgs.AddPlayerLine(string.Format("powerSelection_choice{0}_agree", index), string.Format("powerSelection{0}_choice", index), "noble_hub_intro_repeat", TORTextHelper.GetTextObject("tor_empire_prestigenoble_influencepay_p", "This sounds good, I will support this. ({INFLUENCE_COST} {INFLUENCE_ICON})", false).SetTextVariable("INFLUENCE_COST", costs[index]).ToString(), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__HasEnoughInfluence|11_25(costs[index]), delegate
				{
					PrestigeNobleTownBehavior.<OnSessionLaunched>g__ExchangeInfluenceForPrestige|11_26(costs[index], costs[index]);
					this._politicalPowerProjects.Add("powerProject" + index.ToString());
				}, 200, null, null);
				A_1.cgs.AddPlayerLine(string.Format("powerSelection_choice{0}_decline", index), string.Format("powerSelection{0}_choice", index), "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_influencerefuse_p", "Not at this time, perhaps later.", false), null, null, 200, null, null);
			}
			A_1.cgs.AddPlayerLine(text + "repeatable", "noble_prestige_political_power_hub_selection", "noble_prestige_political_power_hub", TORTextHelper.GetText("tor_empire_prestigenoble_influenceoptionrepeatable", "[Enlarge your Influence throughout the Empire (Repeatable)]", false), () => PrestigeNobleTownBehavior.<OnSessionLaunched>g__HasEnoughInfluence|11_25(25), delegate
			{
				PrestigeNobleTownBehavior.<OnSessionLaunched>g__ExchangeInfluenceForPrestige|11_26(25, 15);
			}, 200, null, null);
			A_1.cgs.AddPlayerLine("noble_prestige_politicalpower_hub_back", "noble_prestige_political_power_hub_selection", "noble_hub_intro_repeat", TORTextHelper.GetText("tor_empire_prestigenoble_nointerestinfluence_p", "Maybe something different.(back)", false), null, null, 200, null, null);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0009D92C File Offset: 0x0009BB2C
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__HasEnoughInfluence|11_25(int cost)
		{
			return Hero.MainHero.Clan.Influence >= (float)cost;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0009D954 File Offset: 0x0009BB54
		[CompilerGenerated]
		internal static void <OnSessionLaunched>g__ExchangeInfluenceForPrestige|11_26(int cost, int exchange)
		{
			Hero.MainHero.AddInfluenceWithKingdom((float)(-(float)cost));
			Hero.MainHero.AddCultureSpecificCustomResource((float)exchange);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0009D974 File Offset: 0x0009BB74
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__EmpirePrestigeNobleStartCondition|11_13()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null;
			return flag && oneToOneConversationCharacter.IsHero && PrestigeNobleTownBehavior.<OnSessionLaunched>g__IsPrestigeNoble|11_14(oneToOneConversationCharacter.HeroObject);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0009D9B0 File Offset: 0x0009BBB0
		[CompilerGenerated]
		internal static bool <OnSessionLaunched>g__IsPrestigeNoble|11_14(Hero hero)
		{
			bool flag = hero != null;
			return flag && hero.Occupation == Occupation.Special && hero.HasAttribute("PrestigeNoble");
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0009D9E8 File Offset: 0x0009BBE8
		[CompilerGenerated]
		private void <OnNewGameStarted>g__CreateNobleOfTheEmpire|16_0()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_prestige_noble_empire");
			bool flag = @object != null;
			if (flag)
			{
				this._empireNoble = HeroCreator.CreateSpecialHero(@object, this._altdorf, null, null, 50);
				this._empireNoble.SupporterOf = this._altdorf.OwnerClan;
				TextObject name = this._empireNoble.Template.Name;
				name.SetTextVariable("SHORTTITLE", TORTextHelper.GetTextObject("tor_empire_prestigenoble_shorttitle", "Esteemed", false));
				name.SetTextVariable("FIRSTNAME", TORTextHelper.GetTextObject("tor_empire_prestigenoble_firstname", "Berthold", false));
				name.SetTextVariable("LASTNAME", TORTextHelper.GetTextObject("tor_empire_prestigenoble_lastname", "Wendehals", false));
				name.SetTextVariable("TITLE", TORTextHelper.GetTextObject("tor_empire_prestigenoble_title", " of Altdorf Nobles", false));
				this._empireNoble.SetName(this._empireNoble.Template.Name, this._empireNoble.Template.Name);
				this._empireNoble.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._empireNoble, this._altdorf);
			}
		}

		// Token: 0x040009FA RID: 2554
		private const string _nobleID = "tor_prestige_noble_empire";

		// Token: 0x040009FB RID: 2555
		private const int DemigryphCost = 1000;

		// Token: 0x040009FC RID: 2556
		private const int RepeatableInfluenceCosts = 25;

		// Token: 0x040009FD RID: 2557
		private const int RepeatablePrestigeGain = 15;

		// Token: 0x040009FE RID: 2558
		private Settlement _altdorf;

		// Token: 0x040009FF RID: 2559
		private Hero _empireNoble;

		// Token: 0x04000A00 RID: 2560
		private bool _knowsPlayer;

		// Token: 0x04000A01 RID: 2561
		private bool _receivedDemiGryphen;

		// Token: 0x04000A02 RID: 2562
		private List<string> _constructedBuildings = new List<string>();

		// Token: 0x04000A03 RID: 2563
		private readonly List<string> _politicalPowerProjects = new List<string>();
	}
}
