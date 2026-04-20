using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Quests;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Menagery
{
	// Token: 0x020001F8 RID: 504
	public class OathGoldBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x000987BC File Offset: 0x000969BC
		public double LastVisitAtTown
		{
			get
			{
				return CampaignTime.Now.ToDays - this._lastTimeVistedTown;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x000987DD File Offset: 0x000969DD
		public int ExpeditionMaximum
		{
			get
			{
				return this._expeditionMaximum;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x000987E5 File Offset: 0x000969E5
		public int CurrentExpeditions
		{
			get
			{
				return this._guildActions.Keys.WhereQ((string x) => x.Contains("expedition")).Count<string>();
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0009881B File Offset: 0x00096A1B
		public int WarriorsGuildReputation
		{
			get
			{
				return this._guildValues[this._templateWarrior.Item2];
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x00098833 File Offset: 0x00096A33
		public int EngineerGuildReputation
		{
			get
			{
				return this._guildValues[this._templateEngineer.Item2];
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0009884B File Offset: 0x00096A4B
		public int BrewersGuildReputation
		{
			get
			{
				return this._guildValues[this._templateBrewer.Item2];
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x00098863 File Offset: 0x00096A63
		public int GemcuttersAndMinersReputation
		{
			get
			{
				return this._guildValues[this._templateGemcutters.Item2];
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0009887B File Offset: 0x00096A7B
		public int RuneSmithReputation
		{
			get
			{
				return this._guildValues[this._templateRuneSmith.Item2];
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x00098893 File Offset: 0x00096A93
		public int CraftingOrdersCompleted
		{
			get
			{
				return this._craftingOrdersCompleted;
			}
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x0009889C File Offset: 0x00096A9C
		public override void RegisterEvents()
		{
			this._templates.Add(this._templateRuneSmith);
			this._templates.Add(this._templateEngineer);
			this._templates.Add(this._templateGemcutters);
			this._templates.Add(this._templateBrewer);
			this._templates.Add(this._templateWarrior);
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
			CampaignEvents.OnCraftingOrderCompletedEvent.AddNonSerializedListener(this, new Action<Town, CraftingOrder, ItemObject, Hero>(this.CraftingOrderCompleted));
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x0009897C File Offset: 0x00096B7C
		private void CraftingOrderCompleted(Town town, CraftingOrder order, ItemObject craftedItem, Hero delivered)
		{
			this._craftingOrdersCompleted++;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00098990 File Offset: 0x00096B90
		private void AddResourcesToGuild(List<InquiryElement> inquiryElements)
		{
			int num = (int)inquiryElements[0].Identifier;
			int num2;
			this._guildValues.TryGetValue(this._currentGuild, out num2);
			int num3 = Math.Min(2000, num2 + num);
			int num4 = num3 - num2;
			this._guildValues[this._currentGuild] = num3;
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num4));
			this.AddGuildBenefits(this._templateGemcutters.Item2, "DwarfMinersI", "DwarfMinersII", "DwarfMinersIII");
			this.AddGuildBenefits(this._templateBrewer.Item2, "DwarfBrewersI", "DwarfBrewersII", "DwarfBrewersIII");
			this.AddGuildBenefits(this._templateEngineer.Item2, "DwarfEngineersI", "DwarfEngineersII", "DwarfEngineersIII");
			this.AddGuildBenefits(this._templateWarrior.Item2, "DwarfWarriorI", "DwarfWarriorII", "DwarfWarriorIII");
			this.AddGuildBenefits(this._templateRuneSmith.Item2, "RuneSmithI", "RuneSmithII", "RuneSmithIII");
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00098A9C File Offset: 0x00096C9C
		private void SettlementEntered(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			bool flag = leaderHero == null || leaderHero != Hero.MainHero;
			if (!flag)
			{
				bool flag2 = !settlement.IsDwarfKarak();
				if (!flag2)
				{
					double toDays = CampaignTime.Now.ToDays;
					bool flag3 = toDays <= this._lastTimeVistedTown + CampaignTime.Weeks(2f).ToDays;
					if (!flag3)
					{
						bool flag4 = party.Party.MemberRoster.Count > 50;
						if (flag4)
						{
							this.AddCarePackage();
						}
						this.AddMinersBenefits();
						this._lastTimeVistedTown = CampaignTime.Now.ToDays;
					}
				}
			}
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00098B48 File Offset: 0x00096D48
		private void AddMinersBenefits()
		{
			bool flag = !Hero.MainHero.HasAttribute("DwarfMinersI");
			if (!flag)
			{
				foreach (ItemObject itemObject in new List<ItemObject>
				{
					DefaultItems.Charcoal,
					TorEnchantingIngredients.GemStone,
					DefaultItems.IronOre
				})
				{
					int num = MBRandom.RandomInt(5, 10);
					bool flag2 = Hero.MainHero.HasAttribute("DwarfMinersIII");
					if (flag2)
					{
						num = MBRandom.RandomInt(10, 15);
					}
					else
					{
						bool flag3 = Hero.MainHero.HasAttribute("DwarfMinersII");
						if (flag3)
						{
							num = MBRandom.RandomInt(8, 12);
						}
					}
					bool flag4 = itemObject == TorEnchantingIngredients.GemStone;
					if (flag4)
					{
						num -= 2;
					}
					PartyBase.MainParty.ItemRoster.AddToCounts(itemObject, num);
				}
			}
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00098C58 File Offset: 0x00096E58
		private void AddCarePackage()
		{
			bool flag = !Hero.MainHero.HasAttribute("DwarfBrewersI");
			if (!flag)
			{
				List<ItemObject> list = Items.AllTradeGoods.WhereQ((ItemObject x) => x.ItemCategory == DefaultItemCategories.Beer || x.ItemCategory == DefaultItemCategories.Meat || x.ItemCategory == DefaultItemCategories.Cheese || x.ItemCategory == DefaultItemCategories.Grain).ToList<ItemObject>();
				foreach (ItemObject itemObject in list)
				{
					int num = MBRandom.RandomInt(5, 15);
					bool flag2 = Hero.MainHero.HasAttribute("DwarfBrewersII");
					if (flag2)
					{
						num = MBRandom.RandomInt(15, 25);
					}
					else
					{
						bool flag3 = Hero.MainHero.HasAttribute("DwarfBrewersIII");
						if (flag3)
						{
							num = MBRandom.RandomInt(25, 30);
						}
					}
					PartyBase.MainParty.ItemRoster.AddToCounts(itemObject, num);
				}
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00098D54 File Offset: 0x00096F54
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.SpawnGuildmastersIfNeeded();
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00098D60 File Offset: 0x00096F60
		private void SpawnGuildmastersIfNeeded()
		{
			Settlement settlement = Settlement.CurrentSettlement;
			bool flag = settlement == null;
			if (!flag)
			{
				bool flag2 = !settlement.IsDwarfKarak();
				if (!flag2)
				{
					IEnumerable<ValueTuple<string, string, string>> templates = this._templates;
					Func<ValueTuple<string, string, string>, bool> <>9__0;
					Func<ValueTuple<string, string, string>, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = ([TupleElementNames(new string[] { "template", "guild", "location" })] ValueTuple<string, string, string> template) => !this.IsGuildMasterInDesignatedLocation(settlement, template.Item3, template.Item1));
					}
					foreach (ValueTuple<string, string, string> valueTuple in templates.Where(func))
					{
						this.SpawnGuildMaster(settlement, true, valueTuple.Item3, valueTuple.Item1);
					}
				}
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00098E2C File Offset: 0x0009702C
		private void SpawnGuildMaster(Settlement settlement, bool forceSpawn, string locationId, string template)
		{
			List<string> list;
			bool flag = !this._settlementToGuildmasters.TryGetValue(settlement.StringId, out list);
			if (!flag)
			{
				Hero hero = null;
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string heroId = enumerator.Current;
						hero = Hero.FindFirst((Hero x) => x.StringId == heroId);
						bool flag2 = hero.Template.StringId == template;
						if (flag2)
						{
							break;
						}
					}
				}
				bool flag3 = hero == null;
				if (!flag3)
				{
					Location locationWithId = settlement.LocationComplex.GetLocationWithId(locationId);
					bool flag4 = locationWithId == null;
					if (!flag4)
					{
						Location locationOfCharacter = settlement.LocationComplex.GetLocationOfCharacter(hero);
						bool flag5 = locationOfCharacter == null;
						if (!flag5)
						{
							LocationCharacter locationCharacterOfHero = settlement.LocationComplex.GetLocationCharacterOfHero(hero);
							bool flag6 = locationOfCharacter != locationWithId;
							if (flag6)
							{
								settlement.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
							}
						}
					}
				}
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00098F44 File Offset: 0x00097144
		private bool IsGuildMasterInDesignatedLocation(Settlement settlement, string templateLocation, string templateTemplate)
		{
			Location locationWithId = settlement.LocationComplex.GetLocationWithId(templateLocation);
			bool flag = locationWithId == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				IEnumerable<CharacterObject> enumerable = from x in locationWithId.GetCharacterList().ToList<LocationCharacter>()
					select x.Character;
				flag2 = (from character in enumerable
					select character.HeroObject into hero
					where hero != null && hero.Template != null
					select hero).Any((Hero hero) => templateTemplate == hero.Template.StringId);
			}
			return flag2;
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00099010 File Offset: 0x00097210
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			MBTextManager.SetTextVariable("ENGINEERS_GUILD_ICON", "<img src=\"engineers_icon\" extend=\"8\">", false);
			MBTextManager.SetTextVariable("RUNESMITHS_GUILD_ICON", "<img src=\"runesmiths_icon\" extend=\"8\">", false);
			MBTextManager.SetTextVariable("MINERS_GUILD_ICON", "<img src=\"miners_icon\" extend=\"8\">", false);
			MBTextManager.SetTextVariable("BREWERS_GUILD_ICON", "<img src=\"brewers_icon\" extend=\"8\">", false);
			MBTextManager.SetTextVariable("WARRIORS_GUILD_ICON", "<img src=\"warriors_icon\" extend=\"8\">", false);
			this.AddRuneSmithDialogue(campaignGameStarter);
			this.AddEngineerDialogue(campaignGameStarter);
			this.AddGemCutterDialogue(campaignGameStarter);
			this.AddBrewerDialogue(campaignGameStarter);
			this.AddWarriorDialogue(campaignGameStarter);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_decline", "start", "close_window", TORTextHelper.GetText("tor_dw_guildmaster_reject_non_dwarf", "You dont belong here. begone", false), () => this.IsGuildMaster() && Hero.MainHero.Culture.StringId != "sturgia", null, 200, null);
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x000990D4 File Offset: 0x000972D4
		private bool IsGuildMaster()
		{
			OathGoldBehavior.<>c__DisplayClass59_0 CS$<>8__locals1 = new OathGoldBehavior.<>c__DisplayClass59_0();
			Settlement currentSettlement = Hero.MainHero.CurrentSettlement;
			bool flag = currentSettlement == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				OathGoldBehavior.<>c__DisplayClass59_0 CS$<>8__locals2 = CS$<>8__locals1;
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				CS$<>8__locals2.partner = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
				bool flag3 = CS$<>8__locals1.partner == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					List<string> list;
					bool flag4 = this._settlementToGuildmasters.TryGetValue(currentSettlement.StringId, out list);
					flag2 = flag4 && list.Any((string heroID) => heroID == CS$<>8__locals1.partner.StringId);
				}
			}
			return flag2;
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00099164 File Offset: 0x00097364
		private void AddRuneSmithDialogue(CampaignGameStarter campaignGameStarter)
		{
			string text;
			string text2;
			this.AddDialogStart(campaignGameStarter, "runesmith", new Func<bool>(this.<AddRuneSmithDialogue>g__IsRuneLord|60_17), out text, out text2);
			this.AddUnlockInfoDialogues(campaignGameStarter, "runesmith", text, text2);
			this.AddOathGoldDialog(campaignGameStarter, "runesmith", text2);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_learn_rune_magic_p", text, text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_learn_rune_magic_p", "I wish to learn more of Rune Magic and the Anvils of Doom.", false), delegate
			{
				bool flag;
				if (!Hero.MainHero.HasAttribute("PlayerRunesmith"))
				{
					flag = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.HasAttribute("Runesmith")) && Hero.MainHero.PartyBelongedTo.HasAnvilOfDoom();
				}
				else
				{
					flag = true;
				}
				return flag;
			}, new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddRuneSmithDialogue>g__openbookconsequence|60_6), 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_1_p", text, "tor_dw_guildmaster_rune_smith_hub_rune_lord_career", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_1_p", "Rhunrik, I wish to prove myself to the Burudin and raise my position within the guild.", false), () => !Hero.MainHero.HasAttribute("PlayerRunesmith") && Hero.MainHero.HasCareer(TORCareers.Runelord), delegate
			{
				OathGoldBehavior.<AddRuneSmithDialogue>g__FinalizeCareerQuest|60_7("runelord_quest_1", 3, "PlayerRunesmith");
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2_p", text, "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2_p", "Rhunrik, I wish to further raise my position within the guild.", false), () => Hero.MainHero.HasCareer(TORCareers.Runelord) && Hero.MainHero.HasAttribute("PlayerRunesmith") && !Hero.MainHero.HasAttribute("PlayerRunelord"), delegate
			{
				OathGoldBehavior.<AddRuneSmithDialogue>g__FinalizeCareerQuest|60_7("runelord_quest_2", 5, "PlayerRunelord");
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_buy_equipment_p", text, "tor_dw_guildmaster_rune_smith_buy_equipment", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_buy_equipment_p", "Can I order gear produced by your Guild?", false), () => Hero.MainHero.HasAttribute("RuneSmithI"), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_deliver_steel_p", text, "tor_dw_guildmaster_rune_smith_deliver_steel", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_deliver_steel_p", "Will you take these valuable metals?", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_hub_quit_p", text, "close_window", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_quit_p", "That will be all.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_0", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_0", "Such respect is not easily given, prove yourself under Grungni's stern gaze and we'll see if you are worthy.", false), () => !Hero.MainHero.HasAttribute("PlayerRunesmith") && Hero.MainHero.HasCareer(TORCareers.Runelord), delegate
			{
				bool flag2;
				RunesmithQuest currentQuest = TORQuestHelper.GetCurrentQuest<RunesmithQuest>("runelord_quest_1", true, new TORQuestHelper.HeroFunction(this.<AddRuneSmithDialogue>g__IsRunelordInFront|60_16), out flag2);
				bool flag3 = !flag2;
				if (flag3)
				{
					currentQuest.StartQuest();
				}
			}, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career", "By Grungni's beard! It has been a long time indeed since I have seen someone with such potential.", false), () => Hero.MainHero.HasAttribute("PlayerRunesmith") && Hero.MainHero.HasCareer(TORCareers.Runelord), null, 100, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_3", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_2", "In the name of the Burudin, I hereby declare you part of the Rhunki. Take pride in your achievements, lad. Although I fear the celebrations will need to be postponed as desperate times call for desperate measures. And dark clouds are hanging above the Karaz Ankor.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_3", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_3", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_4", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_3", "I am bound to the Grongaz, but you can travel and battle as you please. You have proven yourself worthy, and that is why I share with you my Anvil of Doom. But know this, there are binding oaths of secrecy cast upon it; one cannot simply abandon the Anvil. Protect it with your life.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_4", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_4", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_4", "You may use it in battle as you see fit and unleash the ancient runes inscribed upon its surface, but be wary, its runes are powerful, and only the most skilled Rhunki can ever hope to awaken them. The most straightforward combination is the Rune of Hearth and Home. Never forget where you belong and where you came from.", false), null, new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddRuneSmithDialogue>g__UnlockRuneLordCareerTier2|60_8), 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord_0", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord_0", "You get ahead of yourself, Rhunki. Not a long time ago we were still discussing the fundamentals, and now you think you derserve the title of a Runelord? Travel the Karaz Ankor, help our kin in need. Prove yourself worthy of this great honour.", false), () => !Hero.MainHero.HasAttribute("PlayerRunelord"), delegate
			{
				bool flag4;
				RunelordQuest currentQuest2 = TORQuestHelper.GetCurrentQuest<RunelordQuest>("runelord_quest_2", true, new TORQuestHelper.HeroFunction(this.<AddRuneSmithDialogue>g__IsRunelordInFront|60_16), out flag4);
				bool flag5 = !flag4;
				if (flag5)
				{
					currentQuest2.StartQuest();
				}
			}, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord2", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord", "Not since the times of Thorek or even Kragg has a Rhunki displayed such skill in the arts of the runes!", false), () => Hero.MainHero.HasAttribute("PlayerRunelord"), null, 100, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord2", "tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord2", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_hub_rune_lord_career_runelord2", "As Thungni is my witness, henceforth you shall be known as a Rhunriki; may you walk with pride amongst the forges of our Ancestors. Now, let us discuss the secrets of the Third Rune…", false), null, null, 100, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_buy_equipment", "tor_dw_guildmaster_rune_smith_buy_equipment", text2, TORTextHelper.GetText("tor_dw_shop_show_goods_text", "Very well, take a look at our inventions.", false), null, new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddRuneSmithDialogue>g__OpenRuneLordShop|60_18), 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_rune_smith_deliver_steel", "tor_dw_guildmaster_rune_smith_deliver_steel", "tor_dw_guildmaster_rune_smith_deliver_steel_p", TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_deliver_steel", "Those are always welcome, what do you wish to donate?", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_deliver_steel_accept_p", "tor_dw_guildmaster_rune_smith_deliver_steel_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_deliver_steel_accept_p", "Have a look.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddRuneSmithDialogue>g__HasAnyMetal|60_19), delegate
			{
				this.<AddRuneSmithDialogue>g__DeliverSteel|60_20();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_rune_smith_deliver_steel_decline_p", "tor_dw_guildmaster_rune_smith_deliver_steel_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_rune_smith_deliver_steel_decline_p", "That will be all.", false), null, null, 200, null, null);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00099634 File Offset: 0x00097834
		private string GetGuildIcon(string guild)
		{
			if (!true)
			{
			}
			string text;
			if (!(guild == "engineer"))
			{
				if (!(guild == "runesmith"))
				{
					if (!(guild == "miner"))
					{
						if (!(guild == "brewer"))
						{
							if (!(guild == "warrior"))
							{
								text = "";
							}
							else
							{
								text = "{WARRIORS_GUILD_ICON}";
							}
						}
						else
						{
							text = "{BREWERS_GUILD_ICON}";
						}
					}
					else
					{
						text = "{MINERS_GUILD_ICON}";
					}
				}
				else
				{
					text = "{RUNESMITHS_GUILD_ICON}";
				}
			}
			else
			{
				text = "{ENGINEERS_GUILD_ICON}";
			}
			if (!true)
			{
			}
			return text;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x000996C4 File Offset: 0x000978C4
		private void AddOathGoldSpendingOption(List<InquiryElement> options, int threshold, float currentAmount)
		{
			bool flag = currentAmount < (float)threshold;
			if (!flag)
			{
				TextObject textObject = new TextObject("{OATHGOLD_COST}{OATHGOLD_SYMBOL}", null);
				textObject.SetTextVariable("OATHGOLD_COST", threshold);
				TextObject textObject2 = TORTextHelper.GetTextObject("tor_dw_spend_oath_gold_hint_text", "Spend {OATHGOLD_COST} Oath Gold on this guild", false);
				textObject2.SetTextVariable("OATHGOLD_COST", threshold);
				options.Add(new InquiryElement(threshold, textObject.ToString(), null, true, textObject2.ToString()));
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00099734 File Offset: 0x00097934
		private void AddWheatDonationOption(List<InquiryElement> options, int threshold, int currentAmount, ItemObject grainItem)
		{
			bool flag = currentAmount < threshold;
			if (!flag)
			{
				int num = threshold / 2;
				string text = TORTextHelper.GetText("tor_dw_brewers_deliverWheat_item_title", "wheat", "Grain", true);
				TextObject textObject = TORTextHelper.GetTextObject("tor_dw_brewers_deliverWheat_item_hint", "wheat", "Deliver {WHEAT_COUNT} grain for {OATH_GOLD_GAIN_WHEAT} Oath Gold.", true);
				textObject.SetTextVariable("WHEAT_COUNT", threshold);
				textObject.SetTextVariable("OATH_GOLD_GAIN_WHEAT", num);
				options.Add(new InquiryElement(threshold.ToString(), text, new ItemImageIdentifier(grainItem, ""), true, textObject.ToString()));
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x000997C0 File Offset: 0x000979C0
		private void AddSteelDeliveryOption(List<InquiryElement> options, ItemObject steelItem, int currentAmount, int requiredAmount, int oathGoldGain, string variation)
		{
			bool flag = currentAmount < requiredAmount;
			if (!flag)
			{
				string text = TORTextHelper.GetText("tor_dw_rune_smith_deliver_steel_item_title", variation, steelItem.Name.ToString(), true);
				TextObject textObject = TORTextHelper.GetTextObject("tor_dw_rune_smith_deliver_steel_item_hint", variation, "Deliver {STEEL_COUNT} ingots for {OATH_GOLD_GAIN_STEEL} Oath Gold.", true);
				textObject.SetTextVariable("STEEL_COUNT", requiredAmount);
				textObject.SetTextVariable("OATH_GOLD_GAIN_STEEL", oathGoldGain);
				options.Add(new InquiryElement(steelItem, text, new ItemImageIdentifier(steelItem, ""), true, textObject.ToString()));
			}
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00099844 File Offset: 0x00097A44
		private void SpendOathGold(string guildmaster)
		{
			List<InquiryElement> list = new List<InquiryElement>();
			float cultureSpecificCustomResourceValue = Hero.MainHero.GetCultureSpecificCustomResourceValue();
			GameTexts.SetVariable("OATHGOLD_SYMBOL", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			string guildIcon = this.GetGuildIcon(guildmaster);
			TextObject textObject;
			bool flag = !GameTexts.TryGetText("oath_gold_spending_title", out textObject, guildmaster);
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_dw_oath_gold_spending_title_text", "Spend Oath Gold", false);
			}
			TextObject textObject2 = textObject;
			textObject = new TextObject(((textObject2 != null) ? textObject2.ToString() : null) + " " + guildIcon, null);
			TextObject textObject3;
			bool flag2 = !GameTexts.TryGetText("oath_gold_spending_description", out textObject3, guildmaster);
			if (flag2)
			{
				textObject3 = TORTextHelper.GetTextObject("tor_dw_oath_gold_spending_description_text", "Select how much Oath Gold you want to spend", false);
			}
			bool flag3 = cultureSpecificCustomResourceValue < 20f;
			if (!flag3)
			{
				this.AddOathGoldSpendingOption(list, 20, cultureSpecificCustomResourceValue);
				this.AddOathGoldSpendingOption(list, 50, cultureSpecificCustomResourceValue);
				this.AddOathGoldSpendingOption(list, 100, cultureSpecificCustomResourceValue);
				this.AddOathGoldSpendingOption(list, 250, cultureSpecificCustomResourceValue);
				this._currentGuild = guildmaster;
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject.ToString(), textObject3.ToString(), list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.AddResourcesToGuild), null, "", false);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00099998 File Offset: 0x00097B98
		private void AddGuildBenefits(string guild, string benefitI, string benefitII, string benefitIII)
		{
			int num = this._guildValues[guild];
			switch (OathGoldHelper.GetOathGoldForGuildRespect(num))
			{
			case OathRespectLevel.Trustworthy:
				Hero.MainHero.AddAttribute(benefitI);
				break;
			case OathRespectLevel.Reliable:
				Hero.MainHero.AddAttribute(benefitII);
				break;
			case OathRespectLevel.Respected:
				Hero.MainHero.AddAttribute(benefitIII);
				break;
			}
			TORCampaignEvents.Instance.OnGuildOathLevelChanged(this._guildValues[guild], guild);
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00099A1C File Offset: 0x00097C1C
		private void AddDialogStart(CampaignGameStarter campaignGameStarter, string guild, Func<bool> onCondition, out string hub, out string reintro)
		{
			hub = "tor_dw_guildmaster_" + guild + "_hub";
			reintro = "tor_dw_guildmaster_" + guild + "_start_reintro";
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_1_start", "start", hub, TORTextHelper.GetText("tor_dw_guildmaster_1_start", guild, "Greetings, fellow Dwarf.", true), () => this.IsGuildMaster() && onCondition() && Hero.MainHero.Culture.StringId == "sturgia", null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_2_start", "start", hub, TORTextHelper.GetText("tor_dw_guildmaster_2_start", guild, "Ah, a visitor. What brings you here?", true), () => this.IsGuildMaster() && onCondition() && Hero.MainHero.Culture.StringId == "sturgia", null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_3_start", "start", hub, TORTextHelper.GetText("tor_dw_guildmaster_3_start", guild, "The ancestors watch over us. How may I assist?", true), () => this.IsGuildMaster() && onCondition() && Hero.MainHero.Culture.StringId == "sturgia", null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_4_start", "start", hub, TORTextHelper.GetText("tor_dw_guildmaster_4_start", guild, "Welcome to the guild.", true), () => this.IsGuildMaster() && onCondition() && Hero.MainHero.Culture.StringId == "sturgia", null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_start_reintro", reintro, "tor_dw_guildmaster_" + guild + "_hub", TORTextHelper.GetText("tor_dw_guildmaster_reintro", guild, "Is there anything else you need?", true), () => this.IsGuildMaster() && onCondition() && Hero.MainHero.Culture.StringId == "sturgia", null, 200, null);
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x00099BC0 File Offset: 0x00097DC0
		private void AddOathGoldDialog(CampaignGameStarter campaignGameStarter, string guild, string reintro)
		{
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_hub_oath_gold_" + guild, "tor_dw_guildmaster_" + guild + "_hub", "tor_dw_guildmaster_" + guild + "_oath_gold", TORTextHelper.GetText("tor_dw_guildmaster_hub_oath_gold", guild, "I wish to contribute Oath Gold to the guild.", true), () => this._guildValues[guild] < 2000, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_oath_gold", "tor_dw_guildmaster_" + guild + "_oath_gold", "tor_dw_guildmaster_" + guild + "_oath_gold_p", TORTextHelper.GetText("tor_dw_guildmaster_oath_gold", guild, "Your contribution will be remembered in the Book of Grudges.", true), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_" + guild + "_oath_gold_accept_p", "tor_dw_guildmaster_" + guild + "_oath_gold_p", "tor_dw_guildmaster_" + guild + "_oath_gold_end", TORTextHelper.GetText("tor_dw_guildmaster_oath_gold_accept_p", guild, "Here is my contribution.", true), null, delegate
			{
				this.SpendOathGold(guild);
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_" + guild + "_oath_gold_decline_p", "tor_dw_guildmaster_" + guild + "_oath_gold_p", reintro, TORTextHelper.GetText("tor_dw_guildmaster_oath_gold_decline_p", guild, "Perhaps another time.", true), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_oath_gold_end", "tor_dw_guildmaster_" + guild + "_oath_gold_end", reintro, TORTextHelper.GetText("tor_dw_guildmaster_oath_gold_end", guild, "The guild thanks you. Your standing has improved.", true), null, null, 200, null);
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x00099DC4 File Offset: 0x00097FC4
		private void AddUnlockInfoDialogues(CampaignGameStarter campaignGameStarter, string guild, string hub, string reintro)
		{
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_" + guild + "_info_p", hub, "tor_dw_guildmaster_" + guild + "_unlock_info", TORTextHelper.GetText("tor_dw_guildmaster_info_p", guild, "Tell me about the guild benefits.", true), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_" + guild + "_unlock_info", "tor_dw_guildmaster_" + guild + "_unlock_info", "tor_dw_guildmaster_2" + guild + "_unlock_info", TORTextHelper.GetText("tor_dw_guildmaster_unlock_info", guild, "The guild offers various benefits as you gain standing.", true), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_2" + guild + "_unlock_info", "tor_dw_guildmaster_2" + guild + "_unlock_info", reintro, TORTextHelper.GetText("tor_dw_guildmaster_unlock_info_2", guild, "Contribute Oath Gold to increase your standing.", true), null, null, 200, null);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00099EA8 File Offset: 0x000980A8
		private void AddEngineerDialogue(CampaignGameStarter campaignGameStarter)
		{
			string item = this._templateEngineer.Item2;
			string text;
			string text2;
			this.AddDialogStart(campaignGameStarter, item, new Func<bool>(this.<AddEngineerDialogue>g__IsEngineer|70_2), out text, out text2);
			this.AddUnlockInfoDialogues(campaignGameStarter, item, text, text2);
			this.AddOathGoldDialog(campaignGameStarter, this._templateEngineer.Item2, text2);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_hub_buy_weapons_shop_p", text, "tor_dw_guildmaster_engineer_buy_weapons_shop", TORTextHelper.GetText("tor_dw_engineer_buy_weapons_text", "I need better gear, Master Engineer.", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_hub_recruit_crew_p", text, "tor_dw_guildmaster_engineer_recruit_crew", TORTextHelper.GetText("tor_dw_engineer_recruit_crew_text", "I require reliable crewmen to operate my artillery.", false), () => Hero.MainHero.HasAttribute("DwarfEngineersI"), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_hub_quit_p", text, "close_window", TORTextHelper.GetText("tor_dw_quit_text", "That will be all.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_engineer_buy_weapons_shop", "tor_dw_guildmaster_engineer_buy_weapons_shop", "tor_dw_guildmaster_engineer_start_reintro", TORTextHelper.GetText("tor_dw_shop_show_goods_text", "Very well, take a look at our inventions.", false), null, new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddEngineerDialogue>g__OpenEngineerShop|70_3), 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_engineer_recruit_crew", "tor_dw_guildmaster_engineer_recruit_crew", "tor_dw_guildmaster_engineer_recruit_crew_options", TORTextHelper.GetText("tor_dw_engineer_recruit_crew_offer_text", "Aye, a pair of our beardlings are eager to prove themselves. It'll cost ye {ENGINEER_GOLD_PRICE}{GOLD_ICON} and {ENGINEER_OATHGOLD_PRICE} Oathgold.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddEngineerDialogue>g__UpdateEngineerRecruitmentPrices|70_4), null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_recruit_crew_accept_p", "tor_dw_guildmaster_engineer_recruit_crew_options", "tor_dw_guildmaster_engineer_start_reintro", TORTextHelper.GetText("tor_dw_engineer_recruit_crew_accept_text", "They'll serve the hold well.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddEngineerDialogue>g__HasEnoughForEngineerRecruitment|70_5), new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddEngineerDialogue>g__RecruitEngineerCrew|70_6), 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_recruit_crew_decline_funds_p", "tor_dw_guildmaster_engineer_recruit_crew_options", "tor_dw_guildmaster_engineer_start_reintro", TORTextHelper.GetText("tor_dw_engineer_recruit_crew_no_funds_text", "I don't have enough coin or Oathgold right now.", false), () => !OathGoldBehavior.<AddEngineerDialogue>g__HasEnoughForEngineerRecruitment|70_5(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_engineer_recruit_crew_decline_p", "tor_dw_guildmaster_engineer_recruit_crew_options", "tor_dw_guildmaster_engineer_start_reintro", TORTextHelper.GetText("tor_dw_engineer_recruit_crew_decline_text", "Maybe another time.", false), null, null, 200, null, null);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0009A0D4 File Offset: 0x000982D4
		private void AddGemCutterDialogue(CampaignGameStarter campaignGameStarter)
		{
			string item = this._templateGemcutters.Item2;
			string text;
			string text2;
			this.AddDialogStart(campaignGameStarter, item, new Func<bool>(this.<AddGemCutterDialogue>g__IsGemCutter|71_15), out text, out text2);
			this.AddUnlockInfoDialogues(campaignGameStarter, item, text, text2);
			this.AddOathGoldDialog(campaignGameStarter, item, text2);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_hub_spend_troops_p", text, "tor_dw_guildmaster_gemcutter_spend_troops", TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_hub_spend_troops_p", "Can I provide you with troops to guard mining shafts?", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_expedition_hub_found_artefacts_p", text, "tor_dw_guildmaster_gemcutter_found_artefacts", TORTextHelper.GetText("tor_dw_guildmaster_expedition_hub_found_artefacts_p", "You find something of interest for me?", false), () => this.<AddGemCutterDialogue>g__ActiveExpeditions|71_6(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_expedition_hub_launch_expedition_p", text, "tor_dw_guildmaster_gemcutter_launch_expedition", TORTextHelper.GetText("tor_dw_guildmaster_expedition_hub_launch_expedition_p", "Can I launch an expedition?", false), () => this.<AddGemCutterDialogue>g__AbleToLaunchExpeditions|71_8(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_hub_quit_p", text, "close_window", TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_hub_quit_p", "That will be all, Master Boki.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_gemcutter_found_artefacts", "tor_dw_guildmaster_gemcutter_found_artefacts", text2, TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_found_artefacts", "Some of the explorer teams return with treasuers or artifacts. Naturally, a portion would be shared with you.", false), new ConversationSentence.OnConditionDelegate(this.<AddGemCutterDialogue>g__HasUnresolvedExpeditions|71_7), new ConversationSentence.OnConsequenceDelegate(this.<AddGemCutterDialogue>g__AddExpeditionsReward|71_10), 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_gemcutter_found_artefacts_no_result", "tor_dw_guildmaster_gemcutter_found_artefacts", text2, TORTextHelper.GetText("tor_dw_guildmaster_expedition_found_artefacts_no_expeditions", "The expeditions have not returned yet.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_expedition_launch_expedition_decline", "tor_dw_guildmaster_gemcutter_launch_expedition", text2, TORTextHelper.GetText("tor_dw_guildmaster_expedition_launch_expedition_decline", "We are spread too thin; all we can do is wait for our explorers to return.", false), () => !this.<AddGemCutterDialogue>g__CanLaunchExpedition|71_9(), null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_expedition_launch_expedition", "tor_dw_guildmaster_gemcutter_launch_expedition", "tor_dw_guildmaster_gemcutter_launch_expedition_p", TORTextHelper.GetText("tor_dw_guildmaster_expedition_launch_expedition", "Aye, with sufficient funding we can send teams to reclaim treasures from the deepest tunnels of the Underway.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_launch_expedition_accept_p", "tor_dw_guildmaster_gemcutter_launch_expedition_p", "tor_dw_guildmaster_gemcutter_launch_expedition_end", TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_launch_expedition_accept_p", "Let me fund an expeditions.", false), null, delegate
			{
				this.<AddGemCutterDialogue>g__LaunchExpedition|71_5();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_launch_expedition_decline_p", "tor_dw_guildmaster_gemcutter_launch_expedition_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_launch_expedition_decline_p", "Forgive me, I changed my mind.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_gemcutter_launch_expedition_end", "tor_dw_guildmaster_gemcutter_launch_expedition_end", text2, TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_launch_expedition_end", "Very well, our finest explorers and miners will depart after gathering supplies.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_gemcutter_spend_troops", "tor_dw_guildmaster_gemcutter_spend_troops", "tor_dw_guildmaster_gemcutter_spend_troops_p", TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_spend_troops", "Aye, the Guild will appreciate any help in this regard.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_spend_troops_accept_p", "tor_dw_guildmaster_gemcutter_spend_troops_p", "tor_dw_guildmaster_gemcutter_spend_troops_end", TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_spend_troops_accept_p", "Let me station these men.", false), null, delegate
			{
				OathGoldBehavior.<AddGemCutterDialogue>g__ProvideTroops|71_16();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_gemcutter_spend_troops_decline_p", "tor_dw_guildmaster_gemcutter_spend_troops_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_spend_troops_decline_p", "I changed my mind, forgive me.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_gemcutter_spend_troops_end", "tor_dw_guildmaster_gemcutter_spend_troops_end", text2, TORTextHelper.GetText("tor_dw_guildmaster_gemcutter_spend_troops_end", "This is greatly appreciated, Dawongr.", false), null, null, 200, null);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0009A418 File Offset: 0x00098618
		private void AddBrewerDialogue(CampaignGameStarter campaignGameStarter)
		{
			string item = this._templateBrewer.Item2;
			string text;
			string text2;
			this.AddDialogStart(campaignGameStarter, item, new Func<bool>(this.<AddBrewerDialogue>g__IsBrewer|72_3), out text, out text2);
			this.AddUnlockInfoDialogues(campaignGameStarter, item, text, text2);
			this.AddOathGoldDialog(campaignGameStarter, item, text2);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_hub_spend_food_p", text, "tor_dw_guildmaster_brewer_hub_spend_food", TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_spend_food_p", "Can I deliver you some wheat to help brew ale?", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_hub_recruit_rangers_p", text, "tor_dw_guildmaster_brewer_recruit_rangers", TORTextHelper.GetText("tor_dw_brewer_recruit_rangers_text", "I need some rangers for scouting.", false), () => Hero.MainHero.HasAttribute("DwarfBrewersI"), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_hub_quit_p", text, "close_window", TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_quit_p", "That will be all, Master Brewer.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_brewer_hub_spend_food", "tor_dw_guildmaster_brewer_hub_spend_food", "tor_dw_guildmaster_brewer_hub_spend_food_p", TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_spend_food", "It is how we brew our finest ale. An' we can always use more Gertun.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_hub_spend_food_accept_p", "tor_dw_guildmaster_brewer_hub_spend_food_p", "tor_dw_guildmaster_brewer_hub_spend_food_end", TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_spend_food_accept_p", "Have these sacks of grain then.", false), null, delegate
			{
				this.<AddBrewerDialogue>g__SpendFood|72_4();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_hub_spend_food_decline_p", "tor_dw_guildmaster_brewer_hub_spend_food_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_spend_food_decline_p", "Actually I changed my mind.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_brewer_hub_spend_food_end", "tor_dw_guildmaster_brewer_hub_spend_food_end", text2, TORTextHelper.GetText("tor_dw_guildmaster_brewer_hub_spend_food_end", "Thank ye for yer contribution.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_brewer_recruit_rangers", "tor_dw_guildmaster_brewer_recruit_rangers", "tor_dw_guildmaster_brewer_recruit_rangers_options", TORTextHelper.GetText("tor_dw_brewer_recruit_rangers_offer_text", "Aye, we have some skilled rangers eager to serve. It'll cost ye {RANGER_GOLD_PRICE}{GOLD_ICON} and {RANGER_OATHGOLD_PRICE} Oathgold.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddBrewerDialogue>g__UpdateRangerRecruitmentPrices|72_5), null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_recruit_rangers_accept_p", "tor_dw_guildmaster_brewer_recruit_rangers_options", text2, TORTextHelper.GetText("tor_dw_brewer_recruit_rangers_accept_text", "They'll serve the holds well.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddBrewerDialogue>g__HasEnoughForRangerRecruitment|72_6), new ConversationSentence.OnConsequenceDelegate(OathGoldBehavior.<AddBrewerDialogue>g__RecruitRangerCrew|72_7), 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_recruit_rangers_decline_funds_p", "tor_dw_guildmaster_brewer_recruit_rangers_options", text2, TORTextHelper.GetText("tor_dw_brewer_recruit_rangers_no_funds_text", "I don't have enough coin or Oathgold right now.", false), () => !OathGoldBehavior.<AddBrewerDialogue>g__HasEnoughForRangerRecruitment|72_6(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_brewer_recruit_rangers_decline_p", "tor_dw_guildmaster_brewer_recruit_rangers_options", text2, TORTextHelper.GetText("tor_dw_brewer_recruit_rangers_decline_text", "Maybe another time.", false), null, null, 200, null, null);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0009A6B0 File Offset: 0x000988B0
		private void AddWarriorDialogue(CampaignGameStarter campaignGameStarter)
		{
			string item = this._templateWarrior.Item2;
			string text;
			string text2;
			this.AddDialogStart(campaignGameStarter, item, new Func<bool>(this.<AddWarriorDialogue>g__IsWarrior|73_9), out text, out text2);
			this.AddUnlockInfoDialogues(campaignGameStarter, item, text, text2);
			this.AddOathGoldDialog(campaignGameStarter, item, text2);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_hub_spend_troops_p", text, "tor_dw_guildmaster_warrior_spend_troops", TORTextHelper.GetText("tor_dw_guildmaster_warrior_hub_spend_troops_p", "Can I leave some Dawi to help defend our Holds?", false), null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_hub_influence_for_oath_p", text, "tor_dw_guildmaster_warrior_influence_for_oath", TORTextHelper.GetText("tor_dw_guildmaster_warrior_influence_for_oath_p", "Can you help improve my standing within the Karaz Ankor?", false), () => Hero.MainHero.Clan.Kingdom != null && !Hero.MainHero.Clan.IsUnderMercenaryService, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_hub_quit_p", text, "close_window", TORTextHelper.GetText("tor_dw_quit_text", "That will be all", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_warrior_spend_troops", "tor_dw_guildmaster_warrior_spend_troops", "tor_dw_guildmaster_warrior_spend_troops_p", TORTextHelper.GetText("tor_dw_guildmaster_warrior_spend_troops", "Honoured warriors of sure grip and stern eye are always welcome.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_spend_troops_accept_p", "tor_dw_guildmaster_warrior_spend_troops_p", "tor_dw_guildmaster_warrior_spend_troops_end", TORTextHelper.GetText("tor_dw_guildmaster_warrior_spend_troops_accept_p", "In that case I will leave these Dawi with you.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddWarriorDialogue>g__HasTransferableTroops|73_7), delegate
			{
				OathGoldBehavior.<AddWarriorDialogue>g__ProvideTroops|73_5();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_spend_troops_decline_p", "tor_dw_guildmaster_warrior_spend_troops_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_warrior_spend_troops_decline_p", "Forgive me, I changed my mind.", false), null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_warrior_spend_troops_end", "tor_dw_guildmaster_warrior_spend_troops_end", text2, TORTextHelper.GetText("tor_dw_guildmaster_warrior_spend_troops_end", "We appreciate any warrior you can spare.", false), null, null, 200, null);
			campaignGameStarter.AddDialogLine("tor_dw_guildmaster_warrior_influence_for_oath", "tor_dw_guildmaster_warrior_influence_for_oath", "tor_dw_guildmaster_warrior_influence_for_oath_p", TORTextHelper.GetText("tor_dw_guildmaster_warrior_influence_for_oath", "With a donation of Oathgold our warriors will spread the Influence of your Clan across the Karaz Ankor.", false), null, null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_influence_for_oath_accept_p", "tor_dw_guildmaster_warrior_influence_for_oath_p", "tor_dw_guildmaster_warrior_influence_for_oath", TORTextHelper.GetText("tor_dw_guildmaster_warrior_influence_for_oath_accept_p", "We have a deal, that is a worthy trade.", false), new ConversationSentence.OnConditionDelegate(OathGoldBehavior.<AddWarriorDialogue>g__CanTransferOathGoldForInfluence|73_3), delegate
			{
				OathGoldBehavior.<AddWarriorDialogue>g__BuyInfluenceForOathGold|73_4();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("tor_dw_guildmaster_warrior_influence_for_oath_decline_p", "tor_dw_guildmaster_warrior_influence_for_oath_p", text2, TORTextHelper.GetText("tor_dw_guildmaster_warrior_influence_for_oath_decline_p", "Actually I changed my mind.", false), null, null, 200, null, null);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0009A92C File Offset: 0x00098B2C
		private void OnNewGameStarted(CampaignGameStarter campaignGameStarter)
		{
			this._guildValues = new Dictionary<string, int>();
			foreach (ValueTuple<string, string, string> valueTuple in this._templates)
			{
				this._guildValues.Add(valueTuple.Item2, 0);
			}
			foreach (Town town in Town.AllTowns)
			{
				Settlement settlement = town.Settlement;
				bool flag = settlement.Culture.StringId == "sturgia";
				if (flag)
				{
					this.CreateGuildMasters(settlement);
				}
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0009AA08 File Offset: 0x00098C08
		private void CreateGuildMasters(Settlement settlement)
		{
			List<string> list = new List<string>();
			foreach (ValueTuple<string, string, string> valueTuple in this._templates)
			{
				Hero hero = this.CreateGuildMaster(settlement, valueTuple.Item1);
				list.Add(hero.StringId);
			}
			this._settlementToGuildmasters.Add(settlement.StringId, list);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0009AA90 File Offset: 0x00098C90
		private Hero CreateGuildMaster(Settlement settlement, string templateId)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(templateId);
			bool flag = @object == null;
			Hero hero;
			if (flag)
			{
				hero = null;
			}
			else
			{
				Hero hero2 = HeroCreator.CreateSpecialHero(@object, settlement, null, null, 50);
				hero2.SupporterOf = settlement.OwnerClan;
				hero2.Culture = settlement.Culture;
				TextObject name = @object.GetName();
				name.SetTextVariable("FIRSTNAME", hero2.FirstName);
				hero2.SetName(name, hero2.FirstName);
				HeroHelper.SpawnHeroForTheFirstTime(hero2, settlement);
				hero2.CharacterObject.HiddenInEncyclopedia = true;
				hero = hero2;
			}
			return hero;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0009AB20 File Offset: 0x00098D20
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, int>>("_guildValues", ref this._guildValues);
			dataStore.SyncData<Dictionary<string, List<string>>>("_settlementToGuidmasters", ref this._settlementToGuildmasters);
			dataStore.SyncData<double>("_lastTimeVistedTown", ref this._lastTimeVistedTown);
			dataStore.SyncData<int>("_expeditionMaximum", ref this._expeditionMaximum);
			dataStore.SyncData<Dictionary<string, double>>("_guildActions", ref this._guildActions);
			dataStore.SyncData<int>("_craftingOrdersCompleted", ref this._craftingOrdersCompleted);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0009AC84 File Offset: 0x00098E84
		[CompilerGenerated]
		internal static void <AddRuneSmithDialogue>g__openbookconsequence|60_6()
		{
			SpellBookState spellBookState = Game.Current.GameStateManager.CreateState<SpellBookState>();
			spellBookState.IsTrainerMode = true;
			spellBookState.TrainerCulture = CharacterObject.OneToOneConversationCharacter.Culture.StringId;
			Game.Current.GameStateManager.PushState(spellBookState, 0);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0009ACD4 File Offset: 0x00098ED4
		[CompilerGenerated]
		internal static void <AddRuneSmithDialogue>g__FinalizeCareerQuest|60_7(string id, int finalCount, string attributeId)
		{
			QuestBase questBase = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase x) => x.StringId == id);
			bool flag = questBase == null;
			if (!flag)
			{
				bool flag2 = questBase.JournalEntries.Count > finalCount - 1;
				if (flag2)
				{
					questBase.JournalEntries[finalCount - 1].UpdateCurrentProgress(1);
					questBase.CompleteQuestWithSuccess();
					Hero.MainHero.AddAttribute(attributeId);
				}
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0009AD58 File Offset: 0x00098F58
		[CompilerGenerated]
		internal static void <AddRuneSmithDialogue>g__UnlockRuneLordCareerTier2|60_8()
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_anvil_of_doom");
			Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(@object, 1);
			Hero.MainHero.AddAttribute("SpellCaster");
			Hero.MainHero.AddAbility("HearthAndHome");
			Hero.MainHero.AddSkillXp(TORSkills.Spellcraft, 5000f);
			Hero.MainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
			Hero.MainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0009AE64 File Offset: 0x00099064
		[CompilerGenerated]
		private bool <AddRuneSmithDialogue>g__IsRunelordInFront|60_16(Hero hero)
		{
			return hero == Hero.OneToOneConversationHero && hero.Template.StringId == this._templateRuneSmith.Item1;
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0009AEA8 File Offset: 0x000990A8
		[CompilerGenerated]
		private bool <AddRuneSmithDialogue>g__IsRuneLord|60_17()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			Hero hero = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
			bool flag = hero == null;
			return !flag && hero.Template.StringId == this._templateRuneSmith.Item1;
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0009AEF4 File Offset: 0x000990F4
		[CompilerGenerated]
		internal static void <AddRuneSmithDialogue>g__OpenRuneLordShop|60_18()
		{
			List<string> excludedItems = new List<string>
			{
				"tor_dwarf_weapon_1h_axe_of_grimnir", "tor_dwarf_weapon_greataxe_001", "tor_dwarf_weapon_greataxe_ungrim_001", "tor_dwarf_1h_spanner_001", "dwarf_1h_engineer_hammer_001", "tor_dwarf_weapon_hammer_of_angrund", "tor_dwarf_2h_spanner_001", "dwarf_2h_engineer_hammer_001", "tor_dw_head_helm_ungrim_001", "tor_dw_head_helm_ranger_001",
				"tor_dw_head_helm_ranger_002", "tor_dw_head_helm_ranger_003", "tor_dw_head_helm_ranger_004", "tor_dw_head_apprentice_002", "tor_dw_head_apprentice_001", "tor_dw_head_journeyman_001", "tor_dw_head_engineer_001", "tor_dw_head_engineer_002", "tor_dw_shoulder_cape_ranger_001", "tor_dw_shoulder_cape_ranger_002",
				"tor_dw_shoulder_shoulderpads_apprentice_001", "tor_dw_shoulder_shoulderpads_journeyman_001", "tor_dw_shoulder_shoulderpads_engineer_001", "tor_dw_shoulder_shoulderpads_ungrim_001", "tor_dw_body_armour_apprentice_001", "tor_dw_body_armour_journeyman_001", "tor_dw_body_armour_engineer_001", "tor_dw_body_armour_ungrim_001", "tor_dw_body_armour_ranger_001", "tor_dw_arm_gloves_apprentice_001",
				"tor_dw_arm_gloves_journeyman_001", "tor_dw_arm_gloves_engineer_001", "tor_dw_arm_bracers_ranger_001", "tor_dw_leg_boots_apprentice_001", "tor_dw_leg_boots_journeyman_001", "tor_dw_leg_boots_engineer_001", "tor_dw_leg_boots_ranger_001"
			};
			ItemRoster roster = new ItemRoster();
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			bool flag = Hero.MainHero.HasAttribute("RuneSmithI");
			if (flag)
			{
				mblist.AppendList(MBObjectManager.Instance.GetObjectTypeList<ItemObject>().WhereQ(delegate(ItemObject x)
				{
					BasicCultureObject culture = x.Culture;
					return ((culture != null) ? culture.StringId : null) == "sturgia" && x.IsTorItem() && x.IsMeleeWeapon() && x.Tier < ItemObject.ItemTiers.Tier3;
				}).ToMBList<ItemObject>());
			}
			bool flag2 = Hero.MainHero.HasAttribute("RuneSmithII");
			if (flag2)
			{
				mblist.AppendList(MBObjectManager.Instance.GetObjectTypeList<ItemObject>().WhereQ(delegate(ItemObject x)
				{
					BasicCultureObject culture2 = x.Culture;
					return ((culture2 != null) ? culture2.StringId : null) == "sturgia" && x.IsTorItem() && (x.IsMeleeWeapon() || x.IsArmor()) && x.Tier < ItemObject.ItemTiers.Tier4;
				}).ToMBList<ItemObject>());
			}
			bool flag3 = Hero.MainHero.HasAttribute("RuneSmithIII");
			if (flag3)
			{
				mblist.AppendList(MBObjectManager.Instance.GetObjectTypeList<ItemObject>().WhereQ(delegate(ItemObject x)
				{
					BasicCultureObject culture3 = x.Culture;
					return ((culture3 != null) ? culture3.StringId : null) == "sturgia" && x.IsTorItem() && (x.IsMeleeWeapon() || (x.IsArmor() && x.Tier > ItemObject.ItemTiers.Tier4));
				}).ToMBList<ItemObject>());
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_anvil_of_doom");
				mblist.Add(@object);
			}
			mblist.WhereQ((ItemObject x) => (!x.IsCraftedByPlayer || x.HasAnyLootTraits()) && !excludedItems.Contains(x.StringId)).ToMBList<ItemObject>().ForEach(delegate(ItemObject x)
			{
				roster.Add(new ItemRosterElement(x, MBRandom.RandomInt(1, 2), null));
			});
			InventoryScreenHelper.OpenScreenAsTrade(roster, Settlement.CurrentSettlement.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0009B22C File Offset: 0x0009942C
		[CompilerGenerated]
		internal static bool <AddRuneSmithDialogue>g__HasAnyMetal|60_19()
		{
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.ItemRoster;
			return itemRoster.AnyQ((ItemRosterElement x) => (x.EquipmentElement.Item == DefaultItems.IronIngot4 && x.Amount >= 25) || (x.EquipmentElement.Item == DefaultItems.IronIngot5 && x.Amount >= 10) || (x.EquipmentElement.Item == DefaultItems.IronIngot6 && x.Amount >= 10));
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0009B274 File Offset: 0x00099474
		[CompilerGenerated]
		private void <AddRuneSmithDialogue>g__DeliverSteel|60_20()
		{
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.ItemRoster;
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (ItemRosterElement itemRosterElement in itemRoster)
			{
				ItemObject item = itemRosterElement.EquipmentElement.Item;
				bool flag = item == null;
				if (!flag)
				{
					bool flag2 = item == DefaultItems.IronIngot4;
					if (flag2)
					{
						this.AddSteelDeliveryOption(list, item, itemRosterElement.Amount, 25, 10, "lesserSteel");
					}
					else
					{
						bool flag3 = item == DefaultItems.IronIngot5;
						if (flag3)
						{
							this.AddSteelDeliveryOption(list, item, itemRosterElement.Amount, 10, 50, "regularSteel");
						}
						else
						{
							bool flag4 = item == DefaultItems.IronIngot6;
							if (flag4)
							{
								this.AddSteelDeliveryOption(list, item, itemRosterElement.Amount, 10, 150, "gromril");
							}
						}
					}
				}
			}
			string text = TORTextHelper.GetText("tor_dw_rune_smith_deliverSteel_prompt_title", "Deliver Metals", false);
			string text2 = TORTextHelper.GetText("tor_dw_rune_smith_deliverSteel_prompt_description", "Select which metals you wish to deliver to the guild.", false);
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(text, text2, list, true, 1, 3, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(OathGoldBehavior.<AddRuneSmithDialogue>g__AddOathGoldForSteel|60_21), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0009B3EC File Offset: 0x000995EC
		[CompilerGenerated]
		internal static void <AddRuneSmithDialogue>g__AddOathGoldForSteel|60_21(List<InquiryElement> inquiryElements)
		{
			int num = 0;
			foreach (InquiryElement inquiryElement in inquiryElements)
			{
				int num2 = 0;
				ItemObject itemObject = (ItemObject)inquiryElement.Identifier;
				bool flag = itemObject == DefaultItems.IronIngot4;
				if (flag)
				{
					num2 = -25;
					num += 10;
				}
				bool flag2 = itemObject == DefaultItems.IronIngot5;
				if (flag2)
				{
					num2 = -10;
					num += 50;
				}
				bool flag3 = itemObject == DefaultItems.IronIngot6;
				if (flag3)
				{
					num2 = -10;
					num += 150;
				}
				Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(itemObject, num2);
			}
			bool flag4 = Hero.MainHero.HasCareerChoice("LegacyOfGrungniPassive1");
			if (flag4)
			{
				CareerChoiceObject choice = TORCareerChoices.GetChoice("LegacyOfGrungniPassive1");
				num = (int)((float)num * (1f + choice.GetPassiveValue()));
			}
			Hero.MainHero.AddCultureSpecificCustomResource((float)num);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0009B4F4 File Offset: 0x000996F4
		[CompilerGenerated]
		private bool <AddEngineerDialogue>g__IsEngineer|70_2()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			Hero hero = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
			bool flag = hero == null;
			return !flag && hero.Template.StringId == this._templateEngineer.Item1;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0009B540 File Offset: 0x00099740
		[CompilerGenerated]
		internal static void <AddEngineerDialogue>g__OpenEngineerShop|70_3()
		{
			ItemRoster roster = new ItemRoster();
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			mblist.Add(MBObjectManager.Instance.GetObject<ItemObject>("tor_neutral_weapon_ammo_musket_ball"));
			mblist.Add(MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_ammo_musket_ball"));
			mblist.Add(MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_gun_beardling_handgun"));
			bool flag = Hero.MainHero.HasAttribute("DwarfEngineersI");
			if (flag)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_blasting_charges");
				bool flag2 = @object != null;
				if (flag2)
				{
					mblist.Add(@object);
				}
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dwarf_1h_spanner_001");
				bool flag3 = object2 != null;
				if (flag3)
				{
					mblist.Add(object2);
				}
				ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dwarf_2h_spanner_001");
				bool flag4 = object3 != null;
				if (flag4)
				{
					mblist.Add(object3);
				}
				List<string> list = new List<string>
				{
					"tor_dw_weapon_crossbow_001", "tor_dw_weapon_crossbow_002", "tor_dw_weapon_gun_handgun_001", "tor_dw_weapon_gun_handgun_002", "tor_dw_head_apprentice_002", "tor_dw_head_apprentice_001", "tor_dw_head_journeyman_001", "tor_dw_shoulder_shoulderpads_apprentice_001", "tor_dw_body_armour_apprentice_001", "tor_dw_body_armour_journeyman_001",
					"tor_dw_body_armour_engineer_001", "tor_dw_arm_gloves_apprentice_001", "tor_dw_arm_gloves_journeyman_001", "tor_dw_arm_gloves_engineer_001", "tor_dw_leg_boots_apprentice_001", "tor_dw_leg_boots_journeyman_001", "tor_dw_leg_boots_engineer_001"
				};
				foreach (string text in list)
				{
					ItemObject object4 = MBObjectManager.Instance.GetObject<ItemObject>(text);
					bool flag5 = object4 != null;
					if (flag5)
					{
						mblist.Add(object4);
					}
				}
			}
			bool flag6 = Hero.MainHero.HasAttribute("DwarfEngineersII");
			if (flag6)
			{
				mblist.AppendList(MBObjectManager.Instance.GetObjectTypeList<ItemObject>().WhereQ(delegate(ItemObject x)
				{
					BasicCultureObject culture = x.Culture;
					return ((culture != null) ? culture.StringId : null) == "sturgia" && x.IsTorItem() && x.IsGunPowderWeapon() && !x.IsFlameThrowerItem();
				}).ToMBList<ItemObject>());
				ItemObject object5 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_artillery_cannon_001");
				bool flag7 = object5 != null;
				if (flag7)
				{
					mblist.Add(object5);
				}
				ItemObject object6 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_drakegun_canister");
				bool flag8 = object6 != null;
				if (flag8)
				{
					mblist.Add(object6);
				}
				ItemObject object7 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_gun_drakefire_pistol");
				bool flag9 = object7 != null;
				if (flag9)
				{
					mblist.Add(object7);
				}
				ItemObject object8 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_grenade_hand_grenade");
				bool flag10 = object8 != null;
				if (flag10)
				{
					mblist.Add(object8);
				}
				ItemObject object9 = MBObjectManager.Instance.GetObject<ItemObject>("dwarf_1h_engineer_hammer_001");
				bool flag11 = object9 != null;
				if (flag11)
				{
					mblist.Add(object9);
				}
				ItemObject object10 = MBObjectManager.Instance.GetObject<ItemObject>("dwarf_2h_engineer_hammer_001");
				bool flag12 = object10 != null;
				if (flag12)
				{
					mblist.Add(object10);
				}
				ItemObject object11 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_gun_grudge_raker_001");
				bool flag13 = object11 != null;
				if (flag13)
				{
					mblist.Add(object11);
				}
				ItemObject object12 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_ammo_buckshot");
				bool flag14 = object12 != null;
				if (flag14)
				{
					mblist.Add(object12);
				}
				List<string> list2 = new List<string> { "tor_dw_weapon_crossbow_003", "tor_dw_weapon_crossbow_004", "tor_dw_weapon_gun_handgun_003", "tor_dw_head_engineer_002", "tor_dw_shoulder_shoulderpads_journeyman_001" };
				foreach (string text2 in list2)
				{
					ItemObject object13 = MBObjectManager.Instance.GetObject<ItemObject>(text2);
					bool flag15 = object13 != null;
					if (flag15)
					{
						mblist.Add(object13);
					}
				}
			}
			bool flag16 = Hero.MainHero.HasAttribute("DwarfEngineersIII");
			if (flag16)
			{
				ItemObject object14 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_gun_drakegun");
				bool flag17 = object14 != null;
				if (flag17)
				{
					mblist.Add(object14);
				}
				ItemObject object15 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_gun_dronazgrund");
				bool flag18 = object15 != null;
				if (flag18)
				{
					mblist.Add(object15);
				}
				ItemObject object16 = MBObjectManager.Instance.GetObject<ItemObject>("tor_dw_weapon_gun_handgun_004");
				bool flag19 = object16 != null;
				if (flag19)
				{
					mblist.Add(object16);
				}
				List<string> list3 = new List<string> { "tor_dw_weapon_gun_trollhammer", "tor_dw_iron_drake_trollhammer_torpedo", "tor_dw_head_engineer_001", "tor_dw_shoulder_shoulderpads_engineer_001" };
				foreach (string text3 in list3)
				{
					ItemObject object17 = MBObjectManager.Instance.GetObject<ItemObject>(text3);
					bool flag20 = object17 != null;
					if (flag20)
					{
						mblist.Add(object17);
					}
				}
			}
			mblist.ForEach(delegate(ItemObject x)
			{
				roster.Add(new ItemRosterElement(x, MBRandom.RandomInt(1, 2), null));
			});
			InventoryScreenHelper.OpenScreenAsTrade(roster, Settlement.CurrentSettlement.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0009BACC File Offset: 0x00099CCC
		[CompilerGenerated]
		internal static bool <AddEngineerDialogue>g__UpdateEngineerRecruitmentPrices|70_4()
		{
			MBTextManager.SetTextVariable("ENGINEER_GOLD_PRICE", 500.ToString(), false);
			MBTextManager.SetTextVariable("ENGINEER_OATHGOLD_PRICE", 50.ToString(), false);
			return true;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0009BB10 File Offset: 0x00099D10
		[CompilerGenerated]
		internal static bool <AddEngineerDialogue>g__HasEnoughForEngineerRecruitment|70_5()
		{
			return Hero.MainHero.Gold >= 500 && Hero.MainHero.GetCustomResourceValue("OathGold") >= 50f;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0009BB50 File Offset: 0x00099D50
		[CompilerGenerated]
		internal static void <AddEngineerDialogue>g__RecruitEngineerCrew|70_6()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_artillery_crew");
			bool flag = @object == null;
			if (!flag)
			{
				GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, 500, false);
				Hero.MainHero.AddCustomResource("OathGold", -50f);
				MobileParty.MainParty.MemberRoster.AddToCounts(@object, 2, false, 0, 0, true, -1);
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0009BBDC File Offset: 0x00099DDC
		[CompilerGenerated]
		private void <AddGemCutterDialogue>g__LaunchExpedition|71_5()
		{
			float num = MBRandom.RandomFloatRanged(3f, 10f);
			double toDays = CampaignTime.DaysFromNow(num * (float)CampaignTime.DaysInWeek).ToDays;
			this._guildActions.Add("expedition" + toDays.ToString(), toDays);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0009BC30 File Offset: 0x00099E30
		[CompilerGenerated]
		private bool <AddGemCutterDialogue>g__ActiveExpeditions|71_6()
		{
			IEnumerable<KeyValuePair<string, double>> enumerable = this._guildActions.Where((KeyValuePair<string, double> x) => x.Key.Contains("expedition"));
			return enumerable.Any<KeyValuePair<string, double>>();
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0009BC74 File Offset: 0x00099E74
		[CompilerGenerated]
		private bool <AddGemCutterDialogue>g__HasUnresolvedExpeditions|71_7()
		{
			IEnumerable<KeyValuePair<string, double>> enumerable = this._guildActions.Where((KeyValuePair<string, double> x) => x.Key.Contains("expedition"));
			return enumerable.Any((KeyValuePair<string, double> entry) => entry.Value < CampaignTime.Now.ToDays);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0009BCD8 File Offset: 0x00099ED8
		[CompilerGenerated]
		private bool <AddGemCutterDialogue>g__AbleToLaunchExpeditions|71_8()
		{
			this.<AddGemCutterDialogue>g__CalculateMaximumExpeditions|71_11();
			return this._expeditionMaximum > 0;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0009BCFC File Offset: 0x00099EFC
		[CompilerGenerated]
		private bool <AddGemCutterDialogue>g__CanLaunchExpedition|71_9()
		{
			this.<AddGemCutterDialogue>g__CalculateMaximumExpeditions|71_11();
			IEnumerable<KeyValuePair<string, double>> enumerable = this._guildActions.Where((KeyValuePair<string, double> x) => x.Key.Contains("expedition"));
			return enumerable.Count<KeyValuePair<string, double>>() < this._expeditionMaximum;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0009BD50 File Offset: 0x00099F50
		[CompilerGenerated]
		private void <AddGemCutterDialogue>g__AddExpeditionsReward|71_10()
		{
			this._currentItems.Clear();
			int num = 0;
			List<KeyValuePair<string, double>> list = this._guildActions.Where((KeyValuePair<string, double> x) => x.Key.Contains("expedition")).ToList<KeyValuePair<string, double>>();
			for (int i = list.Count<KeyValuePair<string, double>>() - 1; i >= 0; i--)
			{
				bool flag = list[i].Value > CampaignTime.Now.ToDays;
				if (!flag)
				{
					num++;
					this._guildActions.Remove(list[i].Key);
				}
			}
			for (int j = 0; j < num; j++)
			{
				OathGoldBehavior.ExpeditionReward expeditionReward = OathGoldBehavior.<AddGemCutterDialogue>g__GetReward|71_12();
				bool flag2 = expeditionReward.rewardItem != null;
				if (flag2)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_dw_expedition_reward_item_description_text", "Expedition reward item", false);
					this._currentItems.Add(new InquiryElement(expeditionReward, expeditionReward.rewardItem.ToString(), new ItemImageIdentifier(expeditionReward.rewardItem, ""), true, TORTextHelper.GetText("tor_dw_expedition_reward_item_hint_text", "Expedition reward item", false)));
				}
				else
				{
					TextObject textObject2 = new TextObject(expeditionReward.GoldAmount.ToString() + "{GOLD_ICON}", null);
					this._currentItems.Add(new InquiryElement(expeditionReward, new TextObject(expeditionReward.GoldAmount.ToString() + "{GOLD_ICON}", null).ToString(), null, true, textObject2.ToString()));
				}
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_dw_expedition_rewards_title_text", "Expedition Rewards", false), TORTextHelper.GetText("tor_dw_expedition_rewards_description_text", "Your expeditions have returned with rewards", false), this._currentItems, false, 0, 0, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), delegate(List<InquiryElement> affirmed)
			{
				this.<AddGemCutterDialogue>g__AddRewardsToInventory|71_13();
			}, null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0009BF60 File Offset: 0x0009A160
		[CompilerGenerated]
		private void <AddGemCutterDialogue>g__CalculateMaximumExpeditions|71_11()
		{
			bool flag = Hero.MainHero.HasAttribute("DwarfMinersIII");
			if (flag)
			{
				this._expeditionMaximum = 3;
			}
			else
			{
				bool flag2 = Hero.MainHero.HasAttribute("DwarfMinersII");
				if (flag2)
				{
					this._expeditionMaximum = 2;
				}
				else
				{
					bool flag3 = Hero.MainHero.HasAttribute("DwarfMinersI");
					if (flag3)
					{
						this._expeditionMaximum = 1;
					}
				}
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0009BFC8 File Offset: 0x0009A1C8
		[CompilerGenerated]
		internal static OathGoldBehavior.ExpeditionReward <AddGemCutterDialogue>g__GetReward|71_12()
		{
			OathGoldBehavior.ExpeditionReward expeditionReward = new OathGoldBehavior.ExpeditionReward();
			float num = MBRandom.RandomFloatRanged(0f, 1f);
			bool flag = num < 0.05f;
			if (flag)
			{
				expeditionReward.rewardItem = OathGoldBehavior.<AddGemCutterDialogue>g__GetRewardItem|71_14();
			}
			bool flag2 = num < 0.1f;
			OathGoldBehavior.ExpeditionReward expeditionReward2;
			if (flag2)
			{
				expeditionReward.GoldAmount += 50000;
				expeditionReward2 = expeditionReward;
			}
			else
			{
				bool flag3 = num < 0.5f;
				if (flag3)
				{
					expeditionReward.GoldAmount += 10000;
					expeditionReward2 = expeditionReward;
				}
				else
				{
					expeditionReward.GoldAmount += 2500;
					expeditionReward2 = expeditionReward;
				}
			}
			return expeditionReward2;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0009C068 File Offset: 0x0009A268
		[CompilerGenerated]
		private void <AddGemCutterDialogue>g__AddRewardsToInventory|71_13()
		{
			int num = 0;
			foreach (InquiryElement inquiryElement in this._currentItems)
			{
				OathGoldBehavior.ExpeditionReward expeditionReward = (OathGoldBehavior.ExpeditionReward)inquiryElement.Identifier;
				bool flag = expeditionReward == null;
				if (!flag)
				{
					bool flag2 = expeditionReward.GoldAmount > 0;
					if (flag2)
					{
						num += expeditionReward.GoldAmount;
					}
					bool flag3 = expeditionReward.rewardItem != null;
					if (flag3)
					{
						Hero.MainHero.PartyBelongedTo.ItemRoster.Add(new ItemRosterElement(expeditionReward.rewardItem, 1, null));
					}
				}
			}
			Hero.MainHero.ChangeHeroGold(num);
			this._currentItems.Clear();
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0009C138 File Offset: 0x0009A338
		[CompilerGenerated]
		internal static ItemObject <AddGemCutterDialogue>g__GetRewardItem|71_14()
		{
			IEnumerable<ItemObject> enumerable = MBObjectManager.Instance.GetObjectTypeList<ItemObject>().WhereQ((ItemObject X) => X.Culture != null && X.Culture.StringId == "sturgia" && (X.IsWeapon() || X.IsArmor()));
			ItemObject foundItem = enumerable.TakeRandom(1).FirstOrDefault<ItemObject>();
			bool flag = foundItem == null;
			ItemObject itemObject;
			if (flag)
			{
				itemObject = null;
			}
			else
			{
				TORBattleRewardModel torbattleRewardModel = (TORBattleRewardModel)Campaign.Current.Models.BattleRewardModel;
				int num = 0;
				bool flag2 = Hero.MainHero.HasAttribute("DwarfMinersIII");
				if (flag2)
				{
					num = 3;
				}
				else
				{
					bool flag3 = Hero.MainHero.HasAttribute("DwarfMinersII");
					if (flag3)
					{
						num = 2;
					}
					else
					{
						bool flag4 = Hero.MainHero.HasAttribute("DwarfMinersI");
						if (flag4)
						{
							num = 1;
						}
					}
				}
				int num2 = MBRandom.RandomInt(0, num);
				List<ItemTrait> list = ItemTrait.All.WhereQ((ItemTrait x) => x.ItemTraitStringId.Contains("dw_rune") && ItemTrait.IsValidFor(x, foundItem.ItemType)).TakeRandom(num2).ToList<ItemTrait>();
				List<string> list2 = list.Select((ItemTrait x) => x.ItemTraitStringId).ToList<string>();
				string nameModifierForTraits = torbattleRewardModel.GetNameModifierForTraits(num2);
				bool flag5 = num2 > 0;
				if (flag5)
				{
					ItemObject itemObject2 = EnchantmentHelper.CreateEnchantedItem(foundItem, list2, nameModifierForTraits, false, null);
					itemObject = itemObject2;
				}
				else
				{
					itemObject = foundItem;
				}
			}
			return itemObject;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0009C2A0 File Offset: 0x0009A4A0
		[CompilerGenerated]
		private bool <AddGemCutterDialogue>g__IsGemCutter|71_15()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			Hero hero = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
			bool flag = hero == null;
			return !flag && hero.Template.StringId == this._templateGemcutters.Item1;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0009C2EB File Offset: 0x0009A4EB
		[CompilerGenerated]
		internal static void <AddGemCutterDialogue>g__ProvideTroops|71_16()
		{
			PartyScreenHelper.OpenScreenAsQuest(TroopRoster.CreateDummyTroopRoster(), TORTextHelper.GetTextObject("tor_dw_donate_miners_to_guild_text", "Donate Miners to the Miners guild", false), 500, 0, null, new PartyScreenClosedDelegate(OathGoldBehavior.<AddGemCutterDialogue>g__TranferCompleted|71_17), new IsTroopTransferableDelegate(OathGoldBehavior.<AddGemCutterDialogue>g__IsTransferableMinerUnit|71_18), null);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0009C32C File Offset: 0x0009A52C
		[CompilerGenerated]
		internal static void <AddGemCutterDialogue>g__TranferCompleted|71_17(PartyBase leftownerparty, TroopRoster leftmemberroster, TroopRoster leftprisonroster, PartyBase rightownerparty, TroopRoster rightmemberroster, TroopRoster rightprisonroster, bool fromcancel)
		{
			if (!fromcancel)
			{
				int num = 0;
				foreach (TroopRosterElement troopRosterElement in leftmemberroster.GetTroopRoster())
				{
					num += (10 + troopRosterElement.Character.Tier) * troopRosterElement.Number;
				}
				Hero.MainHero.AddCultureSpecificCustomResource((float)num);
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0009C3B0 File Offset: 0x0009A5B0
		[CompilerGenerated]
		internal static bool <AddGemCutterDialogue>g__IsTransferableMinerUnit|71_18(CharacterObject character, PartyScreenLogic.TroopType type, PartyScreenLogic.PartyRosterSide side, PartyBase leftownerparty)
		{
			bool flag = type != PartyScreenLogic.TroopType.Member;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = character.IsHero;
				flag2 = !isHero && character.Culture.StringId == "sturgia" && character.HasAttribute("DwarfMiner");
			}
			return flag2;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0009C410 File Offset: 0x0009A610
		[CompilerGenerated]
		private bool <AddBrewerDialogue>g__IsBrewer|72_3()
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
				bool flag3 = hero.Template.StringId == this._templateBrewer.Item1;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0009C460 File Offset: 0x0009A660
		[CompilerGenerated]
		private void <AddBrewerDialogue>g__SpendFood|72_4()
		{
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.ItemRoster;
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (ItemRosterElement itemRosterElement in itemRoster)
			{
				ItemObject item = itemRosterElement.EquipmentElement.Item;
				bool flag = item == null;
				if (!flag)
				{
					bool flag2 = item == DefaultItems.Grain;
					if (flag2)
					{
						this.AddWheatDonationOption(list, 30, itemRosterElement.Amount, item);
						this.AddWheatDonationOption(list, 50, itemRosterElement.Amount, item);
						this.AddWheatDonationOption(list, 100, itemRosterElement.Amount, item);
					}
				}
			}
			string text = TORTextHelper.GetText("tor_dw_brewers_deliverWheat_prompt_title", "Deliver Grain", false);
			string text2 = TORTextHelper.GetText("tor_dw_brewers_deliverWheat_prompt_description", "Select how much grain you wish to deliver to the guild.", false);
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(text, text2, list, true, 1, 1, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(OathGoldBehavior.<AddBrewerDialogue>g__AddOathGoldForGrain|72_8), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0009C598 File Offset: 0x0009A798
		[CompilerGenerated]
		internal static void <AddBrewerDialogue>g__AddOathGoldForGrain|72_8(List<InquiryElement> inquiryElements)
		{
			int num = int.Parse(inquiryElements.FirstOrDefault<InquiryElement>().Identifier as string);
			ItemObject grain = DefaultItems.Grain;
			Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(grain, -num);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(num / 2));
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0009C5EC File Offset: 0x0009A7EC
		[CompilerGenerated]
		internal static bool <AddBrewerDialogue>g__UpdateRangerRecruitmentPrices|72_5()
		{
			MBTextManager.SetTextVariable("RANGER_GOLD_PRICE", 500.ToString(), false);
			MBTextManager.SetTextVariable("RANGER_OATHGOLD_PRICE", 20.ToString(), false);
			return true;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0009C630 File Offset: 0x0009A830
		[CompilerGenerated]
		internal static bool <AddBrewerDialogue>g__HasEnoughForRangerRecruitment|72_6()
		{
			return Hero.MainHero.Gold >= 500 && Hero.MainHero.GetCustomResourceValue("OathGold") >= 20f;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0009C670 File Offset: 0x0009A870
		[CompilerGenerated]
		internal static void <AddBrewerDialogue>g__RecruitRangerCrew|72_7()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_ranger");
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_ol_deadeye");
			bool flag = @object == null;
			if (!flag)
			{
				GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, 500, false);
				Hero.MainHero.AddCustomResource("OathGold", -20f);
				for (int i = 0; i < 4; i++)
				{
					bool flag2 = (Hero.MainHero.HasAttribute("DwarfBrewersII") || Hero.MainHero.HasAttribute("DwarfBrewersIII")) && object2 != null;
					if (flag2)
					{
						CharacterObject characterObject = ((MBRandom.RandomFloat < 0.3f) ? object2 : @object);
						MobileParty.MainParty.MemberRoster.AddToCounts(characterObject, 1, false, 0, 0, true, -1);
					}
					else
					{
						MobileParty.MainParty.MemberRoster.AddToCounts(@object, 1, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0009C760 File Offset: 0x0009A960
		[CompilerGenerated]
		internal static bool <AddWarriorDialogue>g__CanTransferOathGoldForInfluence|73_3()
		{
			return Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 100f;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0009C786 File Offset: 0x0009A986
		[CompilerGenerated]
		internal static void <AddWarriorDialogue>g__BuyInfluenceForOathGold|73_4()
		{
			Hero.MainHero.AddInfluenceWithKingdom(125f);
			Hero.MainHero.AddCultureSpecificCustomResource(-100f);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0009C7A9 File Offset: 0x0009A9A9
		[CompilerGenerated]
		internal static void <AddWarriorDialogue>g__ProvideTroops|73_5()
		{
			PartyScreenHelper.OpenScreenAsQuest(TroopRoster.CreateDummyTroopRoster(), TORTextHelper.GetTextObject("tor_dw_donate_warriors_to_guild_text", "Donate Warriors to the Warriors guild", false), 500, 0, null, new PartyScreenClosedDelegate(OathGoldBehavior.<AddWarriorDialogue>g__TranferCompleted|73_6), new IsTroopTransferableDelegate(OathGoldBehavior.<AddWarriorDialogue>g__IsTransferableVeteranUnit|73_8), null);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0009C7E8 File Offset: 0x0009A9E8
		[CompilerGenerated]
		internal static void <AddWarriorDialogue>g__TranferCompleted|73_6(PartyBase leftownerparty, TroopRoster leftmemberroster, TroopRoster leftprisonroster, PartyBase rightownerparty, TroopRoster rightmemberroster, TroopRoster rightprisonroster, bool fromcancel)
		{
			if (!fromcancel)
			{
				int num = 0;
				foreach (TroopRosterElement troopRosterElement in leftmemberroster.GetTroopRoster())
				{
					num += troopRosterElement.Character.Tier * troopRosterElement.Number * 7;
				}
				Hero.MainHero.AddCultureSpecificCustomResource((float)num);
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0009C868 File Offset: 0x0009AA68
		[CompilerGenerated]
		internal static bool <AddWarriorDialogue>g__HasTransferableTroops|73_7()
		{
			TroopRoster memberRoster = Hero.MainHero.PartyBelongedTo.MemberRoster;
			bool flag = memberRoster == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				flag2 = memberRoster.GetTroopRoster().Any((TroopRosterElement elem) => elem.Character.Culture.StringId == "sturgia" && elem.Character.Tier >= 5);
			}
			return flag2;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0009C8C0 File Offset: 0x0009AAC0
		[CompilerGenerated]
		internal static bool <AddWarriorDialogue>g__IsTransferableVeteranUnit|73_8(CharacterObject character, PartyScreenLogic.TroopType type, PartyScreenLogic.PartyRosterSide side, PartyBase leftownerparty)
		{
			bool flag = type != PartyScreenLogic.TroopType.Member;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = character.IsHero;
				if (isHero)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = Hero.MainHero.Culture.CaravanGuard == character;
					flag2 = !flag3 && character.Culture.StringId == "sturgia" && character.Tier >= 5;
				}
			}
			return flag2;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0009C930 File Offset: 0x0009AB30
		[CompilerGenerated]
		private bool <AddWarriorDialogue>g__IsWarrior|73_9()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			Hero hero = ((oneToOneConversationCharacter != null) ? oneToOneConversationCharacter.HeroObject : null);
			bool flag = hero == null;
			return !flag && hero.Template.StringId == this._templateWarrior.Item1;
		}

		// Token: 0x040009DC RID: 2524
		public const int MAXIMUMVALUE = 2000;

		// Token: 0x040009DD RID: 2525
		private const int MinimumSteelAmount = 25;

		// Token: 0x040009DE RID: 2526
		private const int MinimumFineSteelAmount = 10;

		// Token: 0x040009DF RID: 2527
		private const int MinimumGromrilAmount = 10;

		// Token: 0x040009E0 RID: 2528
		private const int SteelGain = 10;

		// Token: 0x040009E1 RID: 2529
		private const int FineSteelGain = 50;

		// Token: 0x040009E2 RID: 2530
		private const int GromrilGain = 150;

		// Token: 0x040009E3 RID: 2531
		private const int WheatToOathGoldGain = 2;

		// Token: 0x040009E4 RID: 2532
		private const int ArtilleryCrewOathGoldCost = 50;

		// Token: 0x040009E5 RID: 2533
		private const int ArtilleryCrewGoldCost = 500;

		// Token: 0x040009E6 RID: 2534
		private const int RangerOathGoldCost = 20;

		// Token: 0x040009E7 RID: 2535
		private const int RangerGoldCost = 500;

		// Token: 0x040009E8 RID: 2536
		private const int MinimumWarriorTier = 5;

		// Token: 0x040009E9 RID: 2537
		private const int WarriorOathGoldPerTier = 7;

		// Token: 0x040009EA RID: 2538
		private const int InfluenceOathGoldCost = 100;

		// Token: 0x040009EB RID: 2539
		private const int InfluenceGainAmount = 125;

		// Token: 0x040009EC RID: 2540
		private Dictionary<string, int> _guildValues;

		// Token: 0x040009ED RID: 2541
		private double _lastTimeVistedTown;

		// Token: 0x040009EE RID: 2542
		private int _expeditionMaximum;

		// Token: 0x040009EF RID: 2543
		private string _currentGuild;

		// Token: 0x040009F0 RID: 2544
		private readonly List<InquiryElement> _currentItems = new List<InquiryElement>();

		// Token: 0x040009F1 RID: 2545
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly ValueTuple<string, string, string> _templateRuneSmith = new ValueTuple<string, string, string>("tor_dawi_runelord_trainer_0", "runesmith", "house_1");

		// Token: 0x040009F2 RID: 2546
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly ValueTuple<string, string, string> _templateEngineer = new ValueTuple<string, string, string>("tor_dawi_engineers_guild_npc_0", "engineer", "house_2");

		// Token: 0x040009F3 RID: 2547
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly ValueTuple<string, string, string> _templateGemcutters = new ValueTuple<string, string, string>("tor_dawi_miner_guild_npc_0", "miner", "house_2");

		// Token: 0x040009F4 RID: 2548
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly ValueTuple<string, string, string> _templateBrewer = new ValueTuple<string, string, string>("tor_dawi_brewers_guild_npc_0", "brewer", "tavern");

		// Token: 0x040009F5 RID: 2549
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly ValueTuple<string, string, string> _templateWarrior = new ValueTuple<string, string, string>("tor_dawi_warriors_guild_npc_0", "warrior", "lordshall");

		// Token: 0x040009F6 RID: 2550
		[TupleElementNames(new string[] { "template", "guild", "location" })]
		private readonly List<ValueTuple<string, string, string>> _templates = new List<ValueTuple<string, string, string>>();

		// Token: 0x040009F7 RID: 2551
		private Dictionary<string, List<string>> _settlementToGuildmasters = new Dictionary<string, List<string>>();

		// Token: 0x040009F8 RID: 2552
		private Dictionary<string, double> _guildActions = new Dictionary<string, double>();

		// Token: 0x040009F9 RID: 2553
		private int _craftingOrdersCompleted;

		// Token: 0x020004D4 RID: 1236
		public class ExpeditionReward
		{
			// Token: 0x0400157E RID: 5502
			public ItemObject rewardItem;

			// Token: 0x0400157F RID: 5503
			public int GoldAmount;
		}
	}
}
