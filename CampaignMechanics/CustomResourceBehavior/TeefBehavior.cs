using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CustomResourceBehavior
{
	// Token: 0x020001F5 RID: 501
	public class TeefBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x0009282C File Offset: 0x00090A2C
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.ValidateKwartaMasters));
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x000928B4 File Offset: 0x00090AB4
		private void ValidateKwartaMasters()
		{
			foreach (Town town in Town.AllFiefs)
			{
				Settlement settlement = town.Settlement;
				Clan ownerClan = town.OwnerClan;
				string text;
				if (ownerClan == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = ownerClan.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag = text == "aserai";
				List<Hero> allKwartamastasForSettlement = this.GetAllKwartamastasForSettlement(settlement);
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = allKwartamastasForSettlement.Count == 0;
					if (flag3)
					{
						this.CreateKwartamasta(settlement);
					}
					else
					{
						bool flag4 = allKwartamastasForSettlement.Count > 1;
						if (flag4)
						{
							for (int i = 1; i < allKwartamastasForSettlement.Count; i++)
							{
								DisableHeroAction.Apply(allKwartamastasForSettlement[i]);
							}
						}
					}
				}
				else
				{
					foreach (Hero hero in allKwartamastasForSettlement)
					{
						DisableHeroAction.Apply(hero);
					}
				}
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x000929EC File Offset: 0x00090BEC
		private List<Hero> GetAllKwartamastasForSettlement(Settlement settlement)
		{
			return settlement.HeroesWithoutParty.Where(delegate(Hero h)
			{
				CharacterObject template = h.Template;
				return ((template != null) ? template.StringId : null) == "tor_kwartamasta_greenskins_0";
			}).ToList<Hero>();
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00092A2D File Offset: 0x00090C2D
		private void OnGameMenuOpened(MenuCallbackArgs menu)
		{
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00092A30 File Offset: 0x00090C30
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogues(campaignGameStarter);
			this.EnsureKwartamastasExist();
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x00092A44 File Offset: 0x00090C44
		private void EnsureKwartamastasExist()
		{
			foreach (Town town in Town.AllFiefs)
			{
				Clan ownerClan = town.OwnerClan;
				string text;
				if (ownerClan == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = ownerClan.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag = text == "aserai";
				if (flag)
				{
					bool flag2 = this.GetKwartamastaForSettlement(town.Settlement) == null;
					if (flag2)
					{
						this.CreateKwartamasta(town.Settlement);
					}
				}
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00092AE0 File Offset: 0x00090CE0
		private void OnNewGameStarted(CampaignGameStarter campaignGameStarter)
		{
			foreach (Town town in Town.AllFiefs)
			{
				Clan ownerClan = town.OwnerClan;
				string text;
				if (ownerClan == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = ownerClan.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag = text == "aserai";
				if (flag)
				{
					this.CreateKwartamasta(town.Settlement);
				}
			}
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00092B68 File Offset: 0x00090D68
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = !settlement.IsTown && !settlement.IsCastle;
			if (!flag)
			{
				string text;
				if (newOwner == null)
				{
					text = null;
				}
				else
				{
					IFaction mapFaction = newOwner.MapFaction;
					if (mapFaction == null)
					{
						text = null;
					}
					else
					{
						CultureObject culture = mapFaction.Culture;
						text = ((culture != null) ? culture.StringId : null);
					}
				}
				string text2 = text;
				Hero kwartamastaForSettlement = this.GetKwartamastaForSettlement(settlement);
				bool flag2 = text2 == "aserai";
				if (flag2)
				{
					bool flag3 = kwartamastaForSettlement != null;
					if (flag3)
					{
						kwartamastaForSettlement.SupporterOf = settlement.OwnerClan;
					}
					else
					{
						this.CreateKwartamasta(settlement);
					}
				}
				else
				{
					bool flag4 = kwartamastaForSettlement != null;
					if (flag4)
					{
						DisableHeroAction.Apply(kwartamastaForSettlement);
					}
				}
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00092C0C File Offset: 0x00090E0C
		private Hero GetKwartamastaForSettlement(Settlement settlement)
		{
			return settlement.HeroesWithoutParty.FirstOrDefault(delegate(Hero h)
			{
				CharacterObject template = h.Template;
				return ((template != null) ? template.StringId : null) == "tor_kwartamasta_greenskins_0";
			});
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00092C48 File Offset: 0x00090E48
		private void CreateKwartamasta(Settlement settlement)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_kwartamasta_greenskins_0");
			bool flag = @object != null;
			if (flag)
			{
				Hero hero = HeroCreator.CreateSpecialHero(@object, settlement, null, null, 50);
				hero.SupporterOf = settlement.OwnerClan;
				hero.CharacterObject.HiddenInEncyclopedia = true;
				TextObject name = @object.GetName();
				name.SetTextVariable("FIRSTNAME", hero.FirstName);
				hero.SetName(name, hero.Name);
				HeroHelper.SpawnHeroForTheFirstTime(hero, settlement);
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00092CC8 File Offset: 0x00090EC8
		private void AddDialogues(CampaignGameStarter starter)
		{
			starter.AddDialogLine("gw_quartermaster_regular", "start", "gw_quartermaster_hub", TORTextHelper.GetText("tor_gs_quartermaster_intro_text", "Yoo dere, youz got sumfing fer da Boss?", false), () => TeefBehavior.<AddDialogues>g__IsQuarterMaster|13_7() && !TeefBehavior.<AddDialogues>g__PlayerOwnsTown|13_8(), null, 200, null);
			starter.AddDialogLine("gw_quartermaster_regular_reintro", "gw_quartermaster_regular_reintro", "gw_quartermaster_hub", TORTextHelper.GetText("tor_gs_quartermaster_anything_else_text", "Wot, youz got more?", false), null, null, 200, null);
			starter.AddPlayerLine("gw_quartermaster_hub_regular_shinies_p", "gw_quartermaster_hub", "gw_quartermaster_regular_reintro", TORTextHelper.GetText("tor_gs_quartermaster_shinies_option_text", "Shinies", false), () => Hero.MainHero.Gold >= 5000, delegate
			{
				this.SpendGold(false);
			}, 100, null, null);
			starter.AddPlayerLine("gw_quartermaster_hub_regular_loot_p", "gw_quartermaster_hub", "gw_quartermaster_regular_reintro", TORTextHelper.GetText("tor_gs_quartermaster_loot_option_text", "Loot", false), null, new ConversationSentence.OnConsequenceDelegate(this.<AddDialogues>g__OpenForSpending|13_10), 100, null, null);
			starter.AddPlayerLine("gw_quartermaster_hub_regular_leave_p", "gw_quartermaster_hub", "close_window", TORTextHelper.GetText("tor_gs_quartermaster_leave_option_text", "Iz outta 'ere!", false), null, null, 100, null, null);
			starter.AddDialogLine("gw_quartermaster_playertown", "start", "gw_quartermaster_owner_hub", TORTextHelper.GetText("tor_gs_quartermaster_owner_intro_text", "Oi, Boss, youz got sum loot fer da pile?", false), () => TeefBehavior.<AddDialogues>g__IsQuarterMaster|13_7() && TeefBehavior.<AddDialogues>g__PlayerOwnsTown|13_8(), null, 200, null);
			starter.AddDialogLine("gw_quartermaster_playertown_reintro", "gw_quartermaster_playertown_reintro", "gw_quartermaster_owner_hub", TORTextHelper.GetText("tor_gs_quartermaster_owner_anything_else_text", "Iz dere more, Boss?", false), null, null, 200, null);
			starter.AddPlayerLine("gw_quartermaster_hub_playertown_shinies_p", "gw_quartermaster_owner_hub", "gw_quartermaster_playertown_reintro", TORTextHelper.GetText("tor_gs_quartermaster_shinies_option_text", "Shinies", false), () => Hero.MainHero.Gold >= 5000, delegate
			{
				this.SpendGold(true);
			}, 100, null, null);
			starter.AddPlayerLine("gw_quartermaster_hub_playertown_teef_p", "gw_quartermaster_owner_hub", "gw_quartermaster_playertown_reintro", TORTextHelper.GetText("tor_gs_quartermaster_make_teefbags_option_text", "Make Teefbags", false), () => Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 1000f, new ConversationSentence.OnConsequenceDelegate(TeefBehavior.<AddDialogues>g__MakeTeefBags|13_9), 100, null, null);
			starter.AddPlayerLine("gw_quartermaster_hub_playertown_loot_p", "gw_quartermaster_owner_hub", "gw_quartermaster_playertown_reintro", TORTextHelper.GetText("tor_gs_quartermaster_loot_option_text", "Loot", false), null, new ConversationSentence.OnConsequenceDelegate(TeefBehavior.<AddDialogues>g__OpenForCreatingLootPiles|13_11), 100, null, null);
			starter.AddPlayerLine("gw_quartermaster_hub_playertown_leave_p", "gw_quartermaster_owner_hub", "close_window", TORTextHelper.GetText("tor_gs_quartermaster_leave_option_text", "Iz outta 'ere!", false), null, null, 100, null, null);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00092F94 File Offset: 0x00091194
		private void SpendGold(bool forPiles)
		{
			List<InquiryElement> list = new List<InquiryElement>();
			int gold = Hero.MainHero.Gold;
			TextObject textObject = TORTextHelper.GetTextObject("tor_gs_spend_gold_title_text", "Spend Gold", false);
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_gs_spend_gold_description_text", "The Big Boss takes your shinies. How much would you like to spend to obtain some Teef?", false);
			bool flag = gold < 5000;
			if (!flag)
			{
				bool flag2 = gold >= 5000;
				if (flag2)
				{
					int num = 5000;
					TextObject textObject3 = new TextObject("{GOLD_COST}{GOLD_ICON}", null);
					textObject3.SetTextVariable("GOLD_COST", num);
					TextObject textObject4 = TORTextHelper.GetTextObject("tor_gs_spend_gold_hint_text", "Spend {GOLD_COST} Gold", false);
					textObject4.SetTextVariable("GOLD_COST", num);
					list.Add(new InquiryElement(num, textObject3.ToString(), null, true, textObject4.ToString()));
				}
				bool flag3 = gold >= 50000;
				if (flag3)
				{
					int num = 50000;
					TextObject textObject5 = new TextObject("{GOLD_COST}{GOLD_ICON}", null);
					textObject5.SetTextVariable("GOLD_COST", num);
					GameTexts.SetVariable("GOLD_COST", num);
					TextObject textObject6 = TORTextHelper.GetTextObject("tor_gs_spend_gold_hint_text", "Spend {GOLD_COST} Gold", false);
					textObject6.SetTextVariable("GOLD_COST", num);
					list.Add(new InquiryElement(num, textObject5.ToString(), null, true, textObject6.ToString()));
				}
				bool flag4 = gold >= 100000;
				if (flag4)
				{
					int num = 100000;
					TextObject textObject7 = new TextObject("{GOLD_COST}{GOLD_ICON}", null);
					textObject7.SetTextVariable("GOLD_COST", num);
					textObject7.SetTextVariable("OATHGOLD_SYMBOL", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
					GameTexts.SetVariable("GOLD_COST", num);
					TextObject textObject8 = TORTextHelper.GetTextObject("tor_gs_spend_gold_hint_text", "Spend {GOLD_COST} Gold", false);
					textObject8.SetTextVariable("GOLD_COST", num);
					list.Add(new InquiryElement(num, textObject7.ToString(), null, true, textObject8.ToString()));
				}
				bool flag5 = gold >= 250000;
				if (flag5)
				{
					int num = 250000;
					TextObject textObject9 = new TextObject("{GOLD_COST}{GOLD_ICON}", null);
					textObject9.SetTextVariable("GOLD_COST", num);
					GameTexts.SetVariable("GOLD_COST", num);
					TextObject textObject10 = TORTextHelper.GetTextObject("tor_gs_spend_gold_hint_text", "Spend {GOLD_COST} Gold", false);
					textObject10.SetTextVariable("GOLD_COST", num);
					list.Add(new InquiryElement(num, textObject9.ToString(), null, true, textObject10.ToString()));
				}
				Action<List<InquiryElement>> action = (forPiles ? new Action<List<InquiryElement>>(this.CreateShinyPiles) : new Action<List<InquiryElement>>(this.AddGoldForTeef));
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject.ToString(), textObject2.ToString(), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), action, null, "", false);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00093284 File Offset: 0x00091484
		private void CreateShinyPiles(List<InquiryElement> inquiryElements)
		{
			int num = (int)inquiryElements[0].Identifier;
			int num2 = num / 5000;
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_gs_gold_pile");
			Hero.MainHero.CurrentSettlement.Stash.AddToCounts(@object, num2);
			Hero.MainHero.ChangeHeroGold(-num);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x000932E0 File Offset: 0x000914E0
		private void AddGoldForTeef(List<InquiryElement> inquiryElements)
		{
			int num = (int)inquiryElements[0].Identifier;
			int num2 = 100;
			int num3 = num / num2;
			bool flag = Hero.MainHero.HasCareer(TORCareers.OrcBoss) && Hero.MainHero.HasCareerChoice("MeanestanDaBaddestPassive3");
			if (flag)
			{
				num3 *= 2;
			}
			Hero.MainHero.AddCultureSpecificCustomResource((float)num3);
			Hero.MainHero.Gold -= num;
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00093354 File Offset: 0x00091554
		private void OnItemsDiscarded(ItemRoster itemRoster)
		{
			long num = 0L;
			foreach (ItemRosterElement itemRosterElement in itemRoster)
			{
				ItemObject item = itemRosterElement.EquipmentElement.Item;
				bool flag = item == null;
				if (!flag)
				{
					int num2 = Math.Max(0, itemRosterElement.EquipmentElement.ItemValue);
					num += (long)num2 * (long)itemRosterElement.Amount;
				}
			}
			int num3 = (int)(num / 400L);
			bool flag2 = num3 <= 0;
			if (!flag2)
			{
				Hero.MainHero.AddCultureSpecificCustomResource((float)num3);
				TORCampaignEvents.Instance.OnTeefTransferred(Hero.MainHero, (int)num);
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0009341C File Offset: 0x0009161C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0009343C File Offset: 0x0009163C
		[CompilerGenerated]
		internal static bool <AddDialogues>g__IsQuarterMaster|13_7()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			Hero hero = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
			bool flag = hero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject template = hero.Template;
				flag2 = ((template != null) ? template.StringId : null) == "tor_kwartamasta_greenskins_0";
			}
			return flag2;
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00093488 File Offset: 0x00091688
		[CompilerGenerated]
		internal static bool <AddDialogues>g__PlayerOwnsTown|13_8()
		{
			return Hero.MainHero.CurrentSettlement.Owner == Hero.MainHero;
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x000934B0 File Offset: 0x000916B0
		[CompilerGenerated]
		internal static void <AddDialogues>g__MakeTeefBags|13_9()
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_gs_make_teefbags_title_text", "Make Teef bags", false);
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_gs_make_teefbags_description_text", "Teef are a little 'ard to carry. put them on your pile instead.", false);
			List<InquiryElement> list = new List<InquiryElement>();
			int num = (int)Hero.MainHero.GetCultureSpecificCustomResourceValue();
			GameTexts.SetVariable("TEEF_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			bool flag = num >= 1000;
			if (flag)
			{
				int num2 = 1000;
				TextObject textObject3 = new TextObject("{TEEF_VALUE}{TEEF_ICON}", null);
				textObject3.SetTextVariable("TEEF_VALUE", num2);
				TextObject textObject4 = TORTextHelper.GetTextObject("tor_gs_store_teef_hint_text", "Store {TEEF_VALUE} Teef", false);
				textObject4.SetTextVariable("TEEF_VALUE", num2);
				list.Add(new InquiryElement(num2, textObject3.ToString(), null, true, textObject4.ToString()));
			}
			bool flag2 = num >= 3000;
			if (flag2)
			{
				int num2 = 3000;
				TextObject textObject5 = new TextObject("{TEEF_VALUE}{TEEF_ICON}", null);
				textObject5.SetTextVariable("TEEF_VALUE", num2);
				TextObject textObject6 = TORTextHelper.GetTextObject("tor_gs_store_teef_hint_text", "Store {TEEF_VALUE} Teef", false);
				textObject6.SetTextVariable("TEEF_VALUE", num2);
				list.Add(new InquiryElement(num2, textObject5.ToString(), null, true, textObject6.ToString()));
			}
			bool flag3 = num >= 5000;
			if (flag3)
			{
				int num2 = 5000;
				TextObject textObject7 = new TextObject("{TEEF_VALUE}{TEEF_ICON}", null);
				textObject7.SetTextVariable("TEEF_VALUE", num2);
				TextObject textObject8 = TORTextHelper.GetTextObject("tor_gs_store_teef_hint_text", "Store {TEEF_VALUE} Teef", false);
				textObject8.SetTextVariable("TEEF_VALUE", num2);
				list.Add(new InquiryElement(num2, textObject7.ToString(), null, true, textObject8.ToString()));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject.ToString(), textObject2.ToString(), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(TeefBehavior.<AddDialogues>g__CreateTeefContainer|13_12), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x000936D8 File Offset: 0x000918D8
		[CompilerGenerated]
		internal static void <AddDialogues>g__CreateTeefContainer|13_12(List<InquiryElement> inquiryElements)
		{
			int num = (int)inquiryElements[0].Identifier;
			int num2 = num / 1000;
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_gs_teef_bag");
			Hero.MainHero.CurrentSettlement.Stash.AddToCounts(@object, num2);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num));
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00093738 File Offset: 0x00091938
		[CompilerGenerated]
		private void <AddDialogues>g__OpenForSpending|13_10()
		{
			ItemRoster donatedItems = new ItemRoster();
			InventoryScreenHelper.OpenScreenAsReceiveItems(donatedItems, TORTextHelper.GetTextObject("tor_gs_give_items_to_boss_text", "Give Items to the Big boss", false), delegate
			{
				this.OnItemsDiscarded(donatedItems);
			});
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00093788 File Offset: 0x00091988
		[CompilerGenerated]
		internal static void <AddDialogues>g__OpenForCreatingLootPiles|13_11()
		{
			ItemRoster itemRoster = new ItemRoster(Hero.MainHero.PartyBelongedTo.ItemRoster);
			ItemRoster currentRosterWithEquipment = new ItemRoster();
			List<ItemObject> heroEquipment = Hero.MainHero.GetHeroEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot, true);
			foreach (ItemRosterElement itemRosterElement in itemRoster)
			{
				bool flag = itemRosterElement.EquipmentElement.Item == null;
				if (!flag)
				{
					currentRosterWithEquipment.AddToCounts(itemRosterElement.EquipmentElement.Item, itemRosterElement.Amount);
				}
			}
			foreach (ItemObject itemObject in heroEquipment)
			{
				bool flag2 = itemObject == null;
				if (!flag2)
				{
					currentRosterWithEquipment.AddToCounts(itemObject, 1);
				}
			}
			ItemRoster itemRoster2 = new ItemRoster();
			InventoryScreenHelper.OpenScreenAsReceiveItems(itemRoster2, TORTextHelper.GetTextObject("tor_gs_create_loot_piles_text", "Create Loot piles for the big pile of loot", false), delegate
			{
				TeefBehavior.<AddDialogues>g__CreateLootPiles|13_15(currentRosterWithEquipment);
			});
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000938CC File Offset: 0x00091ACC
		[CompilerGenerated]
		internal static void <AddDialogues>g__CreateLootPiles|13_15(ItemRoster beforeTransferRoster)
		{
			ItemRoster itemRoster = new ItemRoster();
			foreach (ItemRosterElement itemRosterElement in Hero.MainHero.PartyBelongedTo.ItemRoster)
			{
				itemRoster.Add(itemRosterElement);
			}
			List<ItemObject> heroEquipment = Hero.MainHero.GetHeroEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot, true);
			foreach (ItemObject itemObject in heroEquipment)
			{
				bool flag = itemObject == null;
				if (!flag)
				{
					itemRoster.AddToCounts(itemObject, 1);
				}
			}
			ItemRoster itemRoster2 = new ItemRoster();
			foreach (ItemRosterElement itemRosterElement2 in beforeTransferRoster)
			{
				bool flag2 = itemRoster.FindIndexOfElement(itemRosterElement2.EquipmentElement) != -1;
				if (!flag2)
				{
					itemRoster2.Add(itemRosterElement2);
				}
			}
			long num = 0L;
			foreach (ItemRosterElement itemRosterElement3 in itemRoster2)
			{
				ItemObject item = itemRosterElement3.EquipmentElement.Item;
				bool flag3 = item == null;
				if (!flag3)
				{
					int num2 = Math.Max(0, itemRosterElement3.EquipmentElement.ItemValue);
					num += (long)num2 * (long)itemRosterElement3.Amount;
				}
			}
			int num3 = (int)(num / 1000L);
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_gs_loot_pile");
			Hero.MainHero.CurrentSettlement.Stash.AddToCounts(@object, num3);
			bool flag4 = num > 0L;
			if (flag4)
			{
				TORCampaignEvents.Instance.OnTeefTransferred(Hero.MainHero, (int)num);
			}
		}

		// Token: 0x040009BE RID: 2494
		private const int ItemExchange = 400;

		// Token: 0x040009BF RID: 2495
		private const int GoldExchange = 100;

		// Token: 0x040009C0 RID: 2496
		private const string QuartermasterId = "tor_kwartamasta_greenskins_0";
	}
}
