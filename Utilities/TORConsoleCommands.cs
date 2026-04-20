using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Helpers;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Items;
using TOR_Core.Missions;
using TOR_Core.Quests;

namespace TOR_Core.Utilities
{
	// Token: 0x02000043 RID: 67
	public class TORConsoleCommands
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00004B44 File Offset: 0x00002D44
		[CommandLineFunctionality.CommandLineArgumentFunction("whereisgoswin", "tor")]
		public static string TeleportPlayerToQuestParty(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				EngineerQuest currentActiveIfExists = EngineerQuest.GetCurrentActiveIfExists();
				bool flag2 = currentActiveIfExists != null;
				if (flag2)
				{
					Campaign.Current.MainParty.Position = NavigationHelper.FindReachablePointAroundPosition(currentActiveIfExists.TargetParty.Position, MobileParty.NavigationType.Default, 1f, 0f, false);
					text = " *puff*... there he is!";
				}
				else
				{
					text = "Engineer Quest is not active \n";
				}
			}
			return text;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004BB8 File Offset: 0x00002DB8
		[CommandLineFunctionality.CommandLineArgumentFunction("whereAreAICompanions", "tor")]
		public static string ShowCompanionPosition(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = CampaignCheats.CheckHelp(arguments);
				if (flag2)
				{
					string text2 = "Will attempt to find and describe the state of every AI companion. Expect a delay as it iterates through every hero and lordParty.";
					text = text2;
				}
				else
				{
					string text3 = "";
					IEnumerable<Hero> enumerable = Hero.FindAll((Hero x) => x.IsSpecial && x.SupporterOf == null);
					IEnumerable<Hero> aliveAiCompanions = enumerable.Where((Hero x) => x.IsAICompanion());
					text3 = text3.Add("Alive companions : " + aliveAiCompanions.Count<Hero>().ToString(), true);
					foreach (Hero hero in aliveAiCompanions)
					{
						string text4 = "";
						text4 = text4.Add(hero.Name.ToString() + "'s state is " + hero.HeroState.ToString() + ".", false);
						bool flag3 = hero.HeroDeveloper == null;
						if (flag3)
						{
							text4 = text4.Add(" HeroDev is null.", false);
						}
						bool flag4 = hero.CurrentSettlement != null;
						if (flag4)
						{
							string text5 = text4;
							string text6 = hero.Name.ToString();
							string text7 = "  is currently in ";
							Settlement currentSettlement = hero.CurrentSettlement;
							text4 = text5.Add(text6 + text7 + ((currentSettlement != null) ? currentSettlement.ToString() : null), true);
							text3 += text4;
						}
						else
						{
							bool flag5 = hero.PartyBelongedTo != null;
							if (flag5)
							{
								string text8 = text4;
								string[] array = new string[5];
								array[0] = hero.Name.ToString();
								array[1] = "  is part of  ";
								int num = 2;
								TextObject name = hero.PartyBelongedTo.LeaderHero.Name;
								array[num] = ((name != null) ? name.ToString() : null);
								array[3] = " Party";
								array[4] = hero.PartyBelongedTo.GetPosition2D.ToString();
								text4 = text8.Add(string.Concat(array), true);
								text3 += text4;
							}
							else
							{
								bool flag6 = hero.CurrentSettlement == null && hero.PartyBelongedTo == null;
								if (flag6)
								{
									text4 = text4.Add(hero.Name.ToString() + "  is nowhere to be found.", true);
									text3 += text4;
								}
							}
						}
					}
					IEnumerable<Hero> enumerable2 = enumerable.Where((Hero x) => !aliveAiCompanions.Contains(x));
					List<MobileParty> list = new List<MobileParty>();
					foreach (MobileParty mobileParty in MobileParty.AllLordParties)
					{
						foreach (Hero hero2 in enumerable2)
						{
							bool flag7 = mobileParty.MemberRoster.Contains(hero2.CharacterObject);
							if (flag7)
							{
								list.Add(mobileParty);
							}
						}
					}
					text3 = text3.Add("", true);
					text3 = text3.Add("Dead special heroes : " + enumerable2.Count<Hero>().ToString(), true);
					text3 = text3.Add("Parties containing a dead specHero : " + list.Count<MobileParty>().ToString(), true);
					using (IEnumerator<Hero> enumerator4 = enumerable2.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							Hero deadCompanion = enumerator4.Current;
							string text9 = "\n";
							text9 = text9.Add(deadCompanion.Name.ToString() + "'s state is " + deadCompanion.HeroState.ToString() + ".", false);
							IEnumerable<MobileParty> enumerable3 = list.Where((MobileParty x) => x.MemberRoster.Contains(deadCompanion.CharacterObject));
							foreach (MobileParty mobileParty2 in enumerable3)
							{
								bool flag8 = mobileParty2.Owner != null;
								if (flag8)
								{
									text9 = text9.Add(" Party owned by : " + mobileParty2.Owner.Name.ToString() + ".", false);
								}
								bool flag9 = mobileParty2.LeaderHero == null;
								if (flag9)
								{
									text9 = text9.Add(" Leader is null.", false);
								}
								else
								{
									text9 = text9.Add(" LeaderHero is " + mobileParty2.LeaderHero.Name.ToString() + ".", false);
								}
							}
							text3 += text9;
						}
					}
					text = text3;
				}
			}
			return text;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005128 File Offset: 0x00003328
		[CommandLineFunctionality.CommandLineArgumentFunction("set_alliance", "tor")]
		public static string SetAlliance(List<string> strings)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				string text2 = "tor.set_alliance [Kingdom1] | [Kingdom2]\nCreates an alliance between two kingdoms. Use kingdom StringIds (e.g., 'empire', 'bretonnia').";
				bool flag2 = CampaignCheats.CheckParameters(strings, 0) || CampaignCheats.CheckParameters(strings, 1) || CampaignCheats.CheckHelp(strings);
				if (flag2)
				{
					text = text2;
				}
				else
				{
					List<string> separatedNames = CampaignCheats.GetSeparatedNames(strings, true);
					bool flag3 = separatedNames.Count != 2;
					if (flag3)
					{
						text = text2;
					}
					else
					{
						string text3 = separatedNames[0].ToLower().Replace(" ", "");
						string text4 = separatedNames[1].ToLower().Replace(" ", "");
						Kingdom kingdom = null;
						Kingdom kingdom2 = null;
						foreach (Kingdom kingdom3 in Campaign.Current.Kingdoms)
						{
							bool flag4 = text3 == kingdom3.StringId.ToLower();
							if (flag4)
							{
								kingdom = kingdom3;
							}
							bool flag5 = text4 == kingdom3.StringId.ToLower();
							if (flag5)
							{
								kingdom2 = kingdom3;
							}
						}
						bool flag6 = kingdom == null;
						if (flag6)
						{
							text = "Kingdom not found: " + text3 + "\n" + text2;
						}
						else
						{
							bool flag7 = kingdom2 == null;
							if (flag7)
							{
								text = "Kingdom not found: " + text4 + "\n" + text2;
							}
							else
							{
								bool flag8 = kingdom == kingdom2;
								if (flag8)
								{
									text = "Cannot create alliance with self.\n" + text2;
								}
								else
								{
									bool flag9 = kingdom.IsAtWarWith(kingdom2);
									if (flag9)
									{
										text = "Cannot create alliance - kingdoms are at war. Use tor.declare_peace first.\n";
									}
									else
									{
										bool flag10 = kingdom.IsAllyWith(kingdom2);
										if (flag10)
										{
											TextObject name = kingdom.Name;
											string text5 = ((name != null) ? name.ToString() : null);
											string text6 = " and ";
											TextObject name2 = kingdom2.Name;
											text = text5 + text6 + ((name2 != null) ? name2.ToString() : null) + " are already allies.\n";
										}
										else
										{
											kingdom.SetAlliance(kingdom2);
											string[] array = new string[5];
											array[0] = "Alliance created between ";
											int num = 1;
											TextObject name3 = kingdom.Name;
											array[num] = ((name3 != null) ? name3.ToString() : null);
											array[2] = " and ";
											int num2 = 3;
											TextObject name4 = kingdom2.Name;
											array[num2] = ((name4 != null) ? name4.ToString() : null);
											array[4] = ".\n";
											text = string.Concat(array);
										}
									}
								}
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005390 File Offset: 0x00003590
		[CommandLineFunctionality.CommandLineArgumentFunction("break_alliance", "tor")]
		public static string BreakAlliance(List<string> strings)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				string text2 = "tor.break_alliance [Kingdom1] | [Kingdom2]\nBreaks an alliance between two kingdoms.";
				bool flag2 = CampaignCheats.CheckParameters(strings, 0) || CampaignCheats.CheckParameters(strings, 1) || CampaignCheats.CheckHelp(strings);
				if (flag2)
				{
					text = text2;
				}
				else
				{
					List<string> separatedNames = CampaignCheats.GetSeparatedNames(strings, true);
					bool flag3 = separatedNames.Count != 2;
					if (flag3)
					{
						text = text2;
					}
					else
					{
						string text3 = separatedNames[0].ToLower().Replace(" ", "");
						string text4 = separatedNames[1].ToLower().Replace(" ", "");
						Kingdom kingdom = null;
						Kingdom kingdom2 = null;
						foreach (Kingdom kingdom3 in Campaign.Current.Kingdoms)
						{
							bool flag4 = text3 == kingdom3.StringId.ToLower();
							if (flag4)
							{
								kingdom = kingdom3;
							}
							bool flag5 = text4 == kingdom3.StringId.ToLower();
							if (flag5)
							{
								kingdom2 = kingdom3;
							}
						}
						bool flag6 = kingdom == null;
						if (flag6)
						{
							text = "Kingdom not found: " + text3 + "\n" + text2;
						}
						else
						{
							bool flag7 = kingdom2 == null;
							if (flag7)
							{
								text = "Kingdom not found: " + text4 + "\n" + text2;
							}
							else
							{
								bool flag8 = !kingdom.IsAllyWith(kingdom2);
								if (flag8)
								{
									TextObject name = kingdom.Name;
									string text5 = ((name != null) ? name.ToString() : null);
									string text6 = " and ";
									TextObject name2 = kingdom2.Name;
									text = text5 + text6 + ((name2 != null) ? name2.ToString() : null) + " are not allies.\n";
								}
								else
								{
									IAllianceCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IAllianceCampaignBehavior>();
									bool flag9 = campaignBehavior != null;
									if (flag9)
									{
										campaignBehavior.EndAlliance(kingdom, kingdom2);
										string[] array = new string[5];
										array[0] = "Alliance broken between ";
										int num = 1;
										TextObject name3 = kingdom.Name;
										array[num] = ((name3 != null) ? name3.ToString() : null);
										array[2] = " and ";
										int num2 = 3;
										TextObject name4 = kingdom2.Name;
										array[num2] = ((name4 != null) ? name4.ToString() : null);
										array[4] = ".\n";
										text = string.Concat(array);
									}
									else
									{
										text = "Error: Could not find alliance behavior.\n";
									}
								}
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000055E8 File Offset: 0x000037E8
		[CommandLineFunctionality.CommandLineArgumentFunction("list_kingdoms", "tor")]
		public static string ListKingdoms(List<string> strings)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = CampaignCheats.CheckHelp(strings);
				if (flag2)
				{
					text = "Lists all kingdoms with their StringIds for use with alliance/war commands.";
				}
				else
				{
					string text2 = "Available Kingdoms:\n";
					foreach (Kingdom kingdom in Campaign.Current.Kingdoms.OrderBy((Kingdom k) => k.StringId))
					{
						string text3;
						if (kingdom.AlliedKingdoms.Count <= 0)
						{
							text3 = "";
						}
						else
						{
							text3 = " [Allies: " + string.Join(", ", kingdom.AlliedKingdoms.Select((Kingdom a) => a.StringId)) + "]";
						}
						string text4 = text3;
						text2 += string.Format("  {0} - {1}{2}\n", kingdom.StringId, kingdom.Name, text4);
					}
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005720 File Offset: 0x00003920
		[CommandLineFunctionality.CommandLineArgumentFunction("add_enchantment_blueprint", "tor")]
		public static string AddEnchantmentBlueprint(List<string> arguments)
		{
			bool flag = Campaign.Current == null;
			string text;
			if (flag)
			{
				text = "Function only available when playing in campaign mode.";
			}
			else
			{
				string trait = "";
				Hero hero = Hero.MainHero;
				bool flag2 = arguments.Count >= 3;
				if (flag2)
				{
					text = "either use 1 or 2 arguments. Just 1 argument : Main hero learns blueprint. 2 Arguments : hero with the name learns blueprint";
				}
				else
				{
					bool flag3 = arguments.Count == 1;
					if (flag3)
					{
						trait = arguments[0];
					}
					bool flag4 = arguments.Count == 2;
					if (flag4)
					{
						hero = null;
						List<Hero> list = Campaign.Current.AliveHeroes.Where((Hero x) => x.Name.ToString() == arguments[0]).ToList<Hero>();
						bool flag5 = !list.Any<Hero>();
						if (flag5)
						{
							return "no Hero with the given Name could be found";
						}
						foreach (Hero hero2 in list)
						{
							bool flag6 = hero.PartyBelongedTo == MobileParty.MainParty;
							if (flag6)
							{
								bool flag7 = hero.Name == hero2.Name;
								if (flag7)
								{
									hero = hero2;
									break;
								}
							}
							bool flag8 = hero.Clan != Clan.PlayerClan && hero.Clan.Kingdom != Hero.MainHero.Clan.Kingdom;
							if (!flag8)
							{
								bool flag9 = hero.Name != hero2.Name;
								if (!flag9)
								{
									hero = hero2;
									break;
								}
							}
						}
						trait = arguments[1];
					}
					bool flag10 = hero == null;
					if (flag10)
					{
						text = "no Hero with the given Name could be found in Clan or Kingdom";
					}
					else
					{
						ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == trait);
						bool flag11 = itemTrait == null;
						if (flag11)
						{
							text = "There exists no trait with the id " + trait;
						}
						else
						{
							hero.AddEnchantmentBlueprint(trait, false);
							string text2 = "Blueprint added: ";
							string trait2 = trait;
							string text3 = "to ";
							TextObject name = hero.Name;
							text = text2 + trait2 + text3 + ((name != null) ? name.ToString() : null);
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005974 File Offset: 0x00003B74
		[CommandLineFunctionality.CommandLineArgumentFunction("list_spells", "tor")]
		public static string ListSpells(List<string> argumentNames)
		{
			return TORConsoleCommands.AggregateOutput("Available spells are:", TORConsoleCommands.torSpellNames);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005985 File Offset: 0x00003B85
		[CommandLineFunctionality.CommandLineArgumentFunction("list_player_spells", "tor")]
		public static string ListPlayerSpells(List<string> argumentNames)
		{
			return (!CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType)) ? CampaignCheats.ErrorType : TORConsoleCommands.AggregateOutput("Player got these spells:", Hero.MainHero.GetExtendedInfo().AllAbilities);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000059B4 File Offset: 0x00003BB4
		[CommandLineFunctionality.CommandLineArgumentFunction("add_spells_to_player", "tor")]
		public static string AddSpells(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				foreach (string text2 in arguments)
				{
					foreach (string text3 in TORConsoleCommands.torSpellNames)
					{
						bool flag2 = string.Equals(text3, text2, StringComparison.CurrentCultureIgnoreCase);
						if (flag2)
						{
							list.Add(text3);
							bool flag3 = Hero.MainHero.HasAbility(text3);
							if (flag3)
							{
								list3.Add(text3);
							}
							else
							{
								Hero.MainHero.AddAbility(text3);
								list2.Add(text3);
							}
						}
					}
				}
				bool flag4 = list2.Count > 0;
				if (flag4)
				{
					TORConsoleCommands.MakePlayerSpellCaster(null);
				}
				text = TORConsoleCommands.FormatAddedSpellsOutput(list, list3, list2);
			}
			return text;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005AE8 File Offset: 0x00003CE8
		private static string FormatAddedSpellsOutput(List<string> matchedArguments, List<string> knownSpells, List<string> newSpells)
		{
			return TORConsoleCommands.AggregateOutput("Matched spells:", matchedArguments) + TORConsoleCommands.AggregateOutput("Already known spells in request:", knownSpells) + TORConsoleCommands.AggregateOutput("Added spells :", newSpells);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005B10 File Offset: 0x00003D10
		[CommandLineFunctionality.CommandLineArgumentFunction("make_player_necromancer", "tor")]
		public static string MakePlayerNecromancer(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = !Hero.MainHero.IsNecromancer();
				if (flag2)
				{
					Hero.MainHero.AddAttribute("Necromancer");
				}
				text = TORConsoleCommands.MakePlayerSpellCaster(null) + "Player is necromancer now.\n ";
			}
			return text;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00005B6C File Offset: 0x00003D6C
		[CommandLineFunctionality.CommandLineArgumentFunction("make_player_spell_caster", "tor")]
		public static string MakePlayerSpellCaster(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = !Hero.MainHero.IsSpellCaster();
				if (flag2)
				{
					Hero.MainHero.AddAttribute("SpellCaster");
				}
				bool flag3 = !Hero.MainHero.IsAbilityUser();
				if (flag3)
				{
					Hero.MainHero.AddAttribute("AbilityUser");
				}
				text = "Player is spell caster now. \n";
			}
			return text;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[CommandLineFunctionality.CommandLineArgumentFunction("damage_agent", "tor")]
		public static string DamageAgent(List<string> arguments)
		{
			bool flag = Campaign.Current != null;
			if (flag)
			{
				bool flag2 = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
				if (flag2)
				{
					return CampaignCheats.ErrorType;
				}
			}
			bool flag3 = Mission.Current == null;
			string text;
			if (flag3)
			{
				text = "not in mission";
			}
			else
			{
				Agent agent = null;
				int num;
				bool flag4 = int.TryParse(arguments[0], out num);
				if (flag4)
				{
					agent = Mission.Current.MainAgent;
				}
				else
				{
					bool flag5 = arguments.Count == 2 && int.TryParse(arguments[1], out num);
					if (flag5)
					{
						agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Name == arguments[0]);
					}
				}
				bool flag6 = agent == null;
				if (flag6)
				{
					text = "Couldn't find agent";
				}
				else
				{
					agent.ApplyDamage(num, agent.Position, null, true, false, true);
					text = string.Concat(new string[]
					{
						"Damaged ",
						agent.Name,
						" with ",
						num.ToString(),
						"\n"
					});
				}
			}
			return text;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005D18 File Offset: 0x00003F18
		[CommandLineFunctionality.CommandLineArgumentFunction("add_blessing", "tor")]
		public static string AddBlessingToPlayer(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				string deityName = arguments[0];
				ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.DeityName.ToString().Equals(deityName, StringComparison.OrdinalIgnoreCase));
				bool flag2 = religionObject != null;
				if (flag2)
				{
					bool flag3 = Hero.MainHero.PartyBelongedTo == null;
					if (flag3)
					{
						text = "not in a party";
					}
					else
					{
						TextObject blessingEffectName = religionObject.BlessingEffectName;
						bool flag4 = blessingEffectName == null;
						if (flag4)
						{
							text = "blessing description not found";
						}
						else
						{
							Hero.MainHero.PartyBelongedTo.AddBlessingToParty(religionObject.StringId);
							text = string.Format("Player now has the {0}. \n", blessingEffectName);
						}
					}
				}
				else
				{
					text = "No religion with the deity name '" + deityName + "' found. \n";
				}
			}
			return text;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005DF0 File Offset: 0x00003FF0
		[CommandLineFunctionality.CommandLineArgumentFunction("add_devotion", "tor")]
		public static string AddDevotionToPlayer(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = CampaignCheats.CheckHelp(arguments);
				if (flag2)
				{
					text = "Usage: tor.add_devotion [DeityName] [Amount]\nAdds the specified amount of devotion to the player for the given religion.\n";
				}
				else
				{
					bool flag3 = arguments == null || arguments.Count < 2;
					if (flag3)
					{
						text = "Incorrect arguments. Usage: tor.add_devotion [DeityName] [Amount]\n";
					}
					else
					{
						string deityName = arguments[0];
						int num;
						bool flag4 = !int.TryParse(arguments[1], out num);
						if (flag4)
						{
							text = "Amount must be a valid integer.\n";
						}
						else
						{
							ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.DeityName.ToString().Equals(deityName, StringComparison.OrdinalIgnoreCase));
							bool flag5 = religionObject == null;
							if (flag5)
							{
								religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId.Equals(deityName, StringComparison.OrdinalIgnoreCase));
							}
							bool flag6 = religionObject != null;
							if (flag6)
							{
								Hero.MainHero.AddReligiousInfluence(religionObject, num, true);
								DevotionLevel devotionLevelForReligion = Hero.MainHero.GetDevotionLevelForReligion(religionObject);
								text = string.Format("Added {0} devotion to {1}. Current devotion level: {2}.\n", num, religionObject.DeityName, devotionLevelForReligion);
							}
							else
							{
								text = "No religion with the deity name or id '" + deityName + "' found.\n";
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005F28 File Offset: 0x00004128
		[CommandLineFunctionality.CommandLineArgumentFunction("add_career", "tor")]
		public static string AddCareerToPlayer(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				string careerId = arguments[0];
				CareerObject careerObject = TORCareers.All.FirstOrDefault((CareerObject x) => x.StringId == careerId);
				bool flag2 = careerObject != null;
				if (flag2)
				{
					Hero.MainHero.AddCareer(careerObject);
					text = string.Format("Player now has {0} career. \n", careerObject.StringId);
				}
				else
				{
					text = "No career with the given argument found. \n";
				}
			}
			return text;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00005FAC File Offset: 0x000041AC
		[CommandLineFunctionality.CommandLineArgumentFunction("open_ink_story", "tor")]
		public static string OpenInkStory(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = arguments == null || arguments.Count == 0;
				if (flag2)
				{
					text = "Argument cannot be null. Pass in the name of the story to open. \n";
				}
				else
				{
					string text2 = arguments[0];
					InkStory story = InkStoryManager.GetStory(text2);
					bool flag3 = story == null;
					if (flag3)
					{
						text = "No story found with the specified name. \n";
					}
					else
					{
						InkStoryManager.OpenStory(text2, null);
						text = "Story opened. \n";
					}
				}
			}
			return text;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006024 File Offset: 0x00004224
		[CommandLineFunctionality.CommandLineArgumentFunction("reload_ink_stories", "tor")]
		public static string ReloadInkStories(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				InkStoryManager.ReloadStories();
				text = "Ink Stories reloaded. \n";
			}
			return text;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000605C File Offset: 0x0000425C
		[CommandLineFunctionality.CommandLineArgumentFunction("reload_config", "tor")]
		public static string ReloadTorConfig(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				TORConfig.ReadConfig();
				text = "TOR config reloaded. \n";
			}
			return text;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00006094 File Offset: 0x00004294
		[CommandLineFunctionality.CommandLineArgumentFunction("open_test_mission", "tor")]
		public static string OpenTestMission(List<string> arguments)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("chaos_cultists");
			TorMissionManager.OpenQuestMission("tor_test_scene_for_stuff", @object, 9, null, false);
			return "Scene opened.";
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000060CC File Offset: 0x000042CC
		[CommandLineFunctionality.CommandLineArgumentFunction("change_player_race", "tor")]
		public static string ChangeRace(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = arguments == null || arguments.Count == 0;
				if (flag2)
				{
					text = "Argument cannot be null. Pass in the race id. \n";
				}
				else
				{
					string text2 = arguments[0];
					int raceOrDefault = TaleWorlds.Core.FaceGen.GetRaceOrDefault(text2);
					bool flag3 = raceOrDefault == -1;
					if (flag3)
					{
						text = "race is not existent";
					}
					else
					{
						Hero.MainHero.CharacterObject.Race = raceOrDefault;
						text = string.Format("Successfully changed player race to {0}.", text2);
					}
				}
			}
			return text;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006154 File Offset: 0x00004354
		[CommandLineFunctionality.CommandLineArgumentFunction("add_player_attribute", "tor")]
		public static string AddPlayerAttribute(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = arguments == null || arguments.Count == 0;
				if (flag2)
				{
					text = "Argument cannot be null. Pass in attribute to add. \n";
				}
				else
				{
					string text2 = arguments[0];
					Hero.MainHero.AddAttribute(text2);
					text = string.Format("Successfully added attribute: {0} to player.", text2);
				}
			}
			return text;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000061BC File Offset: 0x000043BC
		[CommandLineFunctionality.CommandLineArgumentFunction("reload_animation_triggers", "tor")]
		public static string ReloadAnimationTriggers(List<string> arguments)
		{
			AnimationTriggerManager.ReloadAnimationTriggers();
			return string.Format("Successfully reloaded animation triggers", Array.Empty<object>());
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000061E4 File Offset: 0x000043E4
		[CommandLineFunctionality.CommandLineArgumentFunction("add_custom_resource", "tor")]
		public static string AddCustomResource(List<string> arguments)
		{
			bool flag = arguments.Count != 2;
			string text;
			if (flag)
			{
				text = string.Format("Incorrect arguments. Usage is \"tor.add_custom_resource ResourceName amount\" ", Array.Empty<object>());
			}
			else
			{
				string text2 = arguments[0];
				int num = 0;
				bool flag2 = int.TryParse(arguments[1], out num);
				if (flag2)
				{
					CustomResource resourceObject = CustomResourceManager.GetResourceObject(text2);
					bool flag3 = resourceObject != null;
					if (flag3)
					{
						Hero.MainHero.AddCustomResource(text2, (float)num);
						text = string.Format("Successfully added {0} {1} to main hero.", num.ToString(), resourceObject.Name);
					}
					else
					{
						text = string.Format("Custom resource with id {0} not found.", text2);
					}
				}
				else
				{
					text = string.Format("Incorrect arguments. Usage is \"tor.add_custom_resource ResourceName amount\" ", Array.Empty<object>());
				}
			}
			return text;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006294 File Offset: 0x00004494
		[CommandLineFunctionality.CommandLineArgumentFunction("trigger_fatal_crash", "tor")]
		public static string TriggerFatalCrash(List<string> arguments)
		{
			TORTests.Instance.TriggerCorruptedMemoryStateException();
			return "Should crash before this gets returned.";
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000062B8 File Offset: 0x000044B8
		[CommandLineFunctionality.CommandLineArgumentFunction("print_map_patch_data", "tor")]
		public static string PrintMapPatchData(List<string> arguments)
		{
			bool flag = Campaign.Current == null;
			string text;
			if (flag)
			{
				text = "Function only available when playing in campaign mode.";
			}
			else
			{
				bool flag2 = ScreenManager.TopScreen is MapScreen && Campaign.Current.MapSceneWrapper != null;
				if (flag2)
				{
					IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
					CampaignVec2 campaignVec = MobileParty.MainParty.Position;
					MapPatchData mapPatchAtPosition = mapSceneWrapper.GetMapPatchAtPosition(in campaignVec);
					string text2 = "Battle scene index at position ({0}) is: {1}";
					campaignVec = MobileParty.MainParty.Position;
					text = string.Format(text2, campaignVec.ToString(), mapPatchAtPosition.sceneIndex);
				}
				else
				{
					text = "Function only available while on the world map.";
				}
			}
			return text;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006354 File Offset: 0x00004554
		[CommandLineFunctionality.CommandLineArgumentFunction("print_map_position_data", "tor")]
		public static string PrintMapPositionData(List<string> arguments)
		{
			TORConsoleCommands.<>c__DisplayClass27_0 CS$<>8__locals1 = new TORConsoleCommands.<>c__DisplayClass27_0();
			bool flag = CampaignCheats.CheckHelp(arguments);
			string text;
			if (flag)
			{
				text = "\nPrints out x, y, z position of the main party on the campaign map, the battle scene index, and possible scene names.\n";
			}
			else
			{
				Campaign campaign = Campaign.Current;
				bool flag2 = campaign == null;
				if (flag2)
				{
					text = "\nFunction only available when playing in campaign mode.\n";
				}
				else
				{
					bool flag3 = !campaign.GameStarted;
					if (flag3)
					{
						text = "\nFunction only available when a game is started.\n";
					}
					else
					{
						bool flag4 = campaign.MapSceneWrapper == null;
						if (flag4)
						{
							text = "\nMap scene wrapper is null.\n";
						}
						else
						{
							string text2 = "\nCampaign Position Data\n";
							MobileParty mainParty = MobileParty.MainParty;
							text2 = text2.Add("Main party position as (x, y, z) : " + mainParty.GetPositionAsVec3().ToString(), true);
							TORConsoleCommands.<>c__DisplayClass27_0 CS$<>8__locals2 = CS$<>8__locals1;
							IMapScene mapSceneWrapper = campaign.MapSceneWrapper;
							CampaignVec2 position = mainParty.Position;
							CS$<>8__locals2.mapPatch = mapSceneWrapper.GetMapPatchAtPosition(in position);
							text2 = text2.Add("Battle scene index is " + CS$<>8__locals1.mapPatch.sceneIndex.ToString(), true);
							MBList<SingleplayerBattleSceneData> mblist = GameSceneDataManager.Instance.SingleplayerBattleScenes.WhereQ((SingleplayerBattleSceneData scene) => scene.MapIndices.Contains(CS$<>8__locals1.mapPatch.sceneIndex)).ToMBList<SingleplayerBattleSceneData>();
							CS$<>8__locals1.scenesConcatenated = "";
							mblist.ForEach(delegate(SingleplayerBattleSceneData x)
							{
								CS$<>8__locals1.scenesConcatenated = CS$<>8__locals1.scenesConcatenated.Add("\n" + x.SceneID, false);
							});
							text2 = text2.Add("Battle scenes at position : " + CS$<>8__locals1.scenesConcatenated, true);
							text = text2;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000064A4 File Offset: 0x000046A4
		[CommandLineFunctionality.CommandLineArgumentFunction("print_mission_position_data", "tor")]
		public static string PrintMissionPositionData(List<string> arguments)
		{
			bool flag = CampaignCheats.CheckHelp(arguments);
			string text;
			if (flag)
			{
				text = "\nPrints out x, y, z position of the main agent (or the camera if dead), and the battle scene name.\n";
			}
			else
			{
				Mission mission = Mission.Current;
				bool flag2 = mission == null;
				if (flag2)
				{
					text = "\nFunction only available when a mission is open.\n";
				}
				else
				{
					string text2 = "\nMission Position Data\n";
					text2 = text2.Add("Scene name : " + mission.SceneName, true);
					Agent mainAgent = mission.MainAgent;
					bool flag3 = mainAgent != null && mainAgent.IsActive();
					if (flag3)
					{
						text2 = text2.Add("Player position as (x, y, z) : " + mission.MainAgent.Position.ToString(), true);
					}
					else
					{
						MissionScreen missionScreen = ScreenManager.TopScreen as MissionScreen;
						bool flag4 = missionScreen == null;
						if (flag4)
						{
							text2 = text2.Add("Mission screen null, that's not good.", true);
						}
						else
						{
							text2 = text2.Add("Camera position with (x, y, z) : " + missionScreen.CombatCamera.Position.ToString(), true);
						}
					}
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000065A8 File Offset: 0x000047A8
		[CommandLineFunctionality.CommandLineArgumentFunction("teleport_to_coordinates", "tor")]
		public static string TeleportToCoordinates(List<string> arguments)
		{
			bool flag = CampaignCheats.CheckHelp(arguments);
			string text;
			if (flag)
			{
				text = "\nTeleports MainParty to a pair of coordinates on the campaign map with disregard for terrain. Arguments are interpreted as floats with a period as the decimal separator. Enter as form : x value | y value, eg. 1203.956 | 957.18).\n";
			}
			else
			{
				bool flag2 = arguments.Count<string>() != 3;
				if (flag2)
				{
					text = "\nIncorrect arguments. Check that there is a space before and after the vertical bar, and that there are only 2 numbers.\n";
				}
				else
				{
					float num;
					float num2;
					bool flag3 = float.TryParse(arguments[0], NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out num) && float.TryParse(arguments[2], NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out num2);
					if (flag3)
					{
						CampaignVec2 campaignVec = new CampaignVec2(new Vec2(num, num2), true);
						MobileParty.MainParty.SetPositionAfterMapChange(campaignVec);
						MapState mapState = GameStateManager.Current.ActiveState as MapState;
						bool flag4 = mapState != null;
						if (flag4)
						{
							mapState.Handler.ResetCamera(false, true);
						}
						text = string.Concat(new string[]
						{
							"MainParty teleported to : ",
							num.ToString(),
							", ",
							num2.ToString(),
							"."
						});
					}
					else
					{
						text = "Possibly an incorrect separator has broken the parsing for the coordinate value.";
					}
				}
			}
			return text;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000066B0 File Offset: 0x000048B0
		[CommandLineFunctionality.CommandLineArgumentFunction("finalize_quest", "tor")]
		public static string FinalizeQuest(List<string> arguments)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string text;
			if (flag)
			{
				text = CampaignCheats.ErrorType;
			}
			else
			{
				bool flag2 = Campaign.Current == null;
				if (flag2)
				{
					text = "Function only available when playing in campaign mode.";
				}
				else
				{
					bool flag3 = arguments.Count == 0;
					if (flag3)
					{
						text = "Please provide a quest ID. Usage: tor.finalize_quest <questId>\n";
					}
					else
					{
						string questId = arguments[0];
						string[] array = new string[] { "OrcBossQuest1", "OrcBossQuest2", "OrcShamanQuest1", "OrcShamanQuest2" };
						bool flag4 = !array.Contains(questId);
						if (flag4)
						{
							text = string.Concat(new string[]
							{
								"Quest '",
								questId,
								"' cannot be finalized this way. Supported quests: ",
								string.Join(", ", array),
								"\n"
							});
						}
						else
						{
							QuestBase questBase = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase q) => q.StringId == questId);
							bool flag5 = questBase == null;
							if (flag5)
							{
								text = "Quest with ID '" + questId + "' is not active.\n";
							}
							else
							{
								foreach (JournalLog journalLog in questBase.JournalEntries)
								{
									journalLog.UpdateCurrentProgress(int.MaxValue);
								}
								text = "Quest '" + questId + "' requirements completed! Quest will finalize on next hourly tick.\n";
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006854 File Offset: 0x00004A54
		private static string AggregateOutput(string topicHeader, List<string> matchedSpells)
		{
			return matchedSpells.Aggregate("\n" + topicHeader + "\n", (string current, string spell) => current + spell + "\n");
		}

		// Token: 0x04000071 RID: 113
		private static List<string> torSpellNames = AbilityFactory.GetAllSpellNamesAsList();
	}
}
