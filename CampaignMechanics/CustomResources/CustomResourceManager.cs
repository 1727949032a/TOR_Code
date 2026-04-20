using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ScreenSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001EE RID: 494
	public class CustomResourceManager
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0008F2B5 File Offset: 0x0008D4B5
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0008F2BC File Offset: 0x0008D4BC
		public static CustomResourceManager Instance { get; private set; }

		// Token: 0x06000FBE RID: 4030 RVA: 0x0008F2C4 File Offset: 0x0008D4C4
		private CustomResourceManager()
		{
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0008F2F0 File Offset: 0x0008D4F0
		public static void Initialize()
		{
			CustomResourceManager.Instance = new CustomResourceManager();
			CustomResourceManager._eventsRegistered = false;
			ScreenManager.OnPushScreenEvent onPushScreenEvent;
			if ((onPushScreenEvent = CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen) == null)
			{
				onPushScreenEvent = (CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen = new ScreenManager.OnPushScreenEvent(CustomResourceManager.ScreenManager_OnPushScreen));
			}
			ScreenManager.OnPushScreen -= onPushScreenEvent;
			ScreenManager.OnPopScreenEvent onPopScreenEvent;
			if ((onPopScreenEvent = CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen) == null)
			{
				onPopScreenEvent = (CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen = new ScreenManager.OnPopScreenEvent(CustomResourceManager.ScreenManager_OnPopScreen));
			}
			ScreenManager.OnPopScreen -= onPopScreenEvent;
			CustomResourceManager.Instance._resources.Clear();
			CustomResourceManager.Instance._resources.Add("Prestige", new CustomResource("Prestige", "prestige_icon_45", "empire", null));
			Dictionary<string, CustomResource> resources = CustomResourceManager.Instance._resources;
			string text = "Chivalry";
			string text2 = "Chivalry";
			string text3 = "chivalry_icon_45";
			string text4 = "vlandia";
			CustomResource.TextToolTipFunction textToolTipFunction;
			if ((textToolTipFunction = CustomResourceManager.<>O.<2>__GetChivalryInfo) == null)
			{
				textToolTipFunction = (CustomResourceManager.<>O.<2>__GetChivalryInfo = new CustomResource.TextToolTipFunction(ChivalryHelper.GetChivalryInfo));
			}
			resources.Add(text, new CustomResource(text2, text3, text4, textToolTipFunction));
			CustomResourceManager.Instance._resources.Add("DarkEnergy", new CustomResource("DarkEnergy", "darkenergy_icon_45", new string[] { "khuzait", "mousillon" }));
			Dictionary<string, CustomResource> resources2 = CustomResourceManager.Instance._resources;
			string text5 = "ForestHarmony";
			string text6 = "ForestHarmony";
			string text7 = "harmony_icon_45";
			string text8 = "battania";
			CustomResource.TextToolTipFunction textToolTipFunction2;
			if ((textToolTipFunction2 = CustomResourceManager.<>O.<3>__GetForestHarmonyInfo) == null)
			{
				textToolTipFunction2 = (CustomResourceManager.<>O.<3>__GetForestHarmonyInfo = new CustomResource.TextToolTipFunction(ForestHarmonyHelper.GetForestHarmonyInfo));
			}
			resources2.Add(text5, new CustomResource(text6, text7, text8, textToolTipFunction2));
			Dictionary<string, CustomResource> resources3 = CustomResourceManager.Instance._resources;
			string text9 = "CouncilFavor";
			string text10 = "CouncilFavor";
			string text11 = "favor_icon_45";
			string text12 = "eonir";
			CustomResource.TextToolTipFunction textToolTipFunction3;
			if ((textToolTipFunction3 = CustomResourceManager.<>O.<4>__GetFavorInfo) == null)
			{
				textToolTipFunction3 = (CustomResourceManager.<>O.<4>__GetFavorInfo = new CustomResource.TextToolTipFunction(FavorHelper.GetFavorInfo));
			}
			resources3.Add(text9, new CustomResource(text10, text11, text12, textToolTipFunction3));
			Dictionary<string, CustomResource> resources4 = CustomResourceManager.Instance._resources;
			string text13 = "OathGold";
			string text14 = "OathGold";
			string text15 = "oathgold_icon_45";
			string text16 = "sturgia";
			CustomResource.TextToolTipFunction textToolTipFunction4;
			if ((textToolTipFunction4 = CustomResourceManager.<>O.<5>__GetOathGoldInfo) == null)
			{
				textToolTipFunction4 = (CustomResourceManager.<>O.<5>__GetOathGoldInfo = new CustomResource.TextToolTipFunction(OathGoldHelper.GetOathGoldInfo));
			}
			resources4.Add(text13, new CustomResource(text14, text15, text16, textToolTipFunction4));
			Dictionary<string, CustomResource> resources5 = CustomResourceManager.Instance._resources;
			string text17 = "Teef";
			string text18 = "Teef";
			string text19 = "teef_icon_45";
			string text20 = "aserai";
			CustomResource.TextToolTipFunction textToolTipFunction5;
			if ((textToolTipFunction5 = CustomResourceManager.<>O.<6>__GetTeefInfo) == null)
			{
				textToolTipFunction5 = (CustomResourceManager.<>O.<6>__GetTeefInfo = new CustomResource.TextToolTipFunction(TeefHelper.GetTeefInfo));
			}
			resources5.Add(text17, new CustomResource(text18, text19, text20, textToolTipFunction5));
			CustomResourceManager.Instance._resources.Add("Meat", new CustomResource("Meat", "meat_icon_45", null, null));
			CustomResourceManager.Instance._resources.Add("Waaagh", new CustomResource("Waaagh", "winds_icon_45", null));
			CustomResourceManager.Instance._resources.Add("WindsOfMagic", new CustomResource("WindsOfMagic", "winds_icon_45", null, null));
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0008F58C File Offset: 0x0008D78C
		public static CustomResource GetResourceObject(string id)
		{
			CustomResource customResource;
			bool flag = CustomResourceManager.Instance._resources.TryGetValue(id, out customResource);
			CustomResource customResource2;
			if (flag)
			{
				customResource2 = customResource;
			}
			else
			{
				customResource2 = null;
			}
			return customResource2;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0008F5BC File Offset: 0x0008D7BC
		public static CustomResource GetResourceObject(Func<List<CustomResource>, CustomResource> query)
		{
			return query(CustomResourceManager.Instance._resources.Values.ToList<CustomResource>());
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0008F5E8 File Offset: 0x0008D7E8
		public static bool DoesResourceObjectExist(string id)
		{
			CustomResource customResource;
			return CustomResourceManager.Instance._resources.TryGetValue(id, out customResource);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0008F60C File Offset: 0x0008D80C
		public static void RegisterEvents()
		{
			bool eventsRegistered = CustomResourceManager._eventsRegistered;
			if (!eventsRegistered)
			{
				CustomResourceManager._eventsRegistered = true;
				ScreenManager.OnPushScreenEvent onPushScreenEvent;
				if ((onPushScreenEvent = CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen) == null)
				{
					onPushScreenEvent = (CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen = new ScreenManager.OnPushScreenEvent(CustomResourceManager.ScreenManager_OnPushScreen));
				}
				ScreenManager.OnPushScreen -= onPushScreenEvent;
				ScreenManager.OnPopScreenEvent onPopScreenEvent;
				if ((onPopScreenEvent = CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen) == null)
				{
					onPopScreenEvent = (CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen = new ScreenManager.OnPopScreenEvent(CustomResourceManager.ScreenManager_OnPopScreen));
				}
				ScreenManager.OnPopScreen -= onPopScreenEvent;
				ScreenManager.OnPushScreenEvent onPushScreenEvent2;
				if ((onPushScreenEvent2 = CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen) == null)
				{
					onPushScreenEvent2 = (CustomResourceManager.<>O.<0>__ScreenManager_OnPushScreen = new ScreenManager.OnPushScreenEvent(CustomResourceManager.ScreenManager_OnPushScreen));
				}
				ScreenManager.OnPushScreen += onPushScreenEvent2;
				ScreenManager.OnPopScreenEvent onPopScreenEvent2;
				if ((onPopScreenEvent2 = CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen) == null)
				{
					onPopScreenEvent2 = (CustomResourceManager.<>O.<1>__ScreenManager_OnPopScreen = new ScreenManager.OnPopScreenEvent(CustomResourceManager.ScreenManager_OnPopScreen));
				}
				ScreenManager.OnPopScreen += onPopScreenEvent2;
				CustomResourceManager.Instance.RegisterCampaignEvents();
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0008F6C0 File Offset: 0x0008D8C0
		private void RegisterCampaignEvents()
		{
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.InitialCombatStrengthCalculation));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.CalculateCustomResourceGainFromBattles));
			CampaignEvents.OnHideoutBattleCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, HideoutEventComponent>(this.CalculateHideOutCompletedGain));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail, bool>(this.PrisonerReleasedChange));
			CampaignEvents.TournamentFinished.AddNonSerializedListener(this, new Action<CharacterObject, MBReadOnlyList<CharacterObject>, Town, ItemObject>(this.TournamentFinishedChange));
			CampaignEvents.HeroLevelledUp.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroLevelUp));
			CampaignEvents.OnIssueUpdatedEvent.AddNonSerializedListener(this, new Action<IssueBase, IssueBase.IssueUpdateDetails, Hero>(this.OnIssueSolved));
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0008F778 File Offset: 0x0008D978
		private void OnIssueSolved(IssueBase issue, IssueBase.IssueUpdateDetails issueState, Hero hero)
		{
			bool flag = issueState != IssueBase.IssueUpdateDetails.IssueFinishedWithSuccess;
			if (!flag)
			{
				bool flag2 = hero.Clan != null && hero.Clan == Clan.PlayerClan;
				if (flag2)
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(15f, false, null);
					bool flag3 = Hero.MainHero.Culture.StringId == "khuzait" || Hero.MainHero.Culture.StringId == "mousillon";
					if (flag3)
					{
						explainedNumber.AddFactor(0.25f, null);
					}
					Hero.MainHero.AddCultureSpecificCustomResource(explainedNumber.ResultNumber);
				}
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0008F820 File Offset: 0x0008DA20
		private void OnHeroLevelUp(Hero hero, bool shouldNotify)
		{
			bool flag = hero.Clan != null && hero.Clan == Clan.PlayerClan;
			if (flag)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(10f, false, null);
				bool flag2 = Hero.MainHero.Culture.StringId == "khuzait" || Hero.MainHero.Culture.StringId == "mousillon";
				if (flag2)
				{
					explainedNumber.AddFactor(0.25f, null);
				}
				Hero.MainHero.AddCultureSpecificCustomResource(explainedNumber.ResultNumber);
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0008F8B8 File Offset: 0x0008DAB8
		private void TournamentFinishedChange(CharacterObject winner, MBReadOnlyList<CharacterObject> participants, Town settlement, ItemObject wonItem)
		{
			bool isPlayerCharacter = winner.IsPlayerCharacter;
			if (isPlayerCharacter)
			{
				TORCampaignEvents.Instance.OnTournamentWon(Hero.MainHero);
				bool flag = winner.Culture.StringId == "vlandia";
				if (flag)
				{
					bool flag2 = settlement.Culture.StringId == "vlandia";
					if (flag2)
					{
						Hero.MainHero.AddCultureSpecificCustomResource(40f);
					}
				}
				bool flag3 = winner.Culture.StringId == "sturgia";
				if (flag3)
				{
					bool flag4 = settlement.Culture.StringId == "sturgia";
					if (flag4)
					{
						bool flag5 = winner.HasAttribute("DwarfWarriorIII");
						if (flag5)
						{
							Hero.MainHero.AddCultureSpecificCustomResource(25f);
						}
						else
						{
							bool flag6 = winner.HasAttribute("DwarfWarriorII");
							if (flag6)
							{
								Hero.MainHero.AddCultureSpecificCustomResource(20f);
							}
							else
							{
								bool flag7 = winner.HasAttribute("DwarfWarriorI");
								if (flag7)
								{
									Hero.MainHero.AddCultureSpecificCustomResource(15f);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0008F9D4 File Offset: 0x0008DBD4
		private void PrisonerReleasedChange(Hero prisoner, PartyBase party, IFaction faction, EndCaptivityDetail detail, bool arg5)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			bool flag = party == PartyBase.MainParty && detail == EndCaptivityDetail.ReleasedByChoice;
			if (flag)
			{
				bool flag2 = Hero.MainHero.Culture.StringId == "vlandia";
				if (flag2)
				{
					explainedNumber.Add(50f, null, null);
					bool flag3 = prisoner.Culture.StringId == "vlandia";
					if (flag3)
					{
						explainedNumber.AddFactor(1f, null);
					}
				}
				Hero.MainHero.AddCultureSpecificCustomResource(explainedNumber.ResultNumber);
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0008FA6C File Offset: 0x0008DC6C
		private void CalculateHideOutCompletedGain(BattleSideEnum battleSideEnum, HideoutEventComponent eventComponent)
		{
			Settlement mapEventSettlement = eventComponent.MapEvent.MapEventSettlement;
			bool flag = eventComponent.MapEvent.PlayerSide == eventComponent.MapEvent.WinningSide;
			if (flag)
			{
				bool flag2 = Hero.MainHero.Culture.StringId == "khuzait";
				if (!flag2)
				{
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					explainedNumber.Add(20f, null, null);
					bool flag3 = Hero.MainHero.Culture.StringId == "vlandia";
					if (flag3)
					{
						Settlement settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 50f, (Settlement x) => x.IsTown && x.IsBretonnianMajorSettlement());
						bool flag4 = settlement != null;
						if (flag4)
						{
							explainedNumber.AddFactor(1f, null);
						}
					}
					bool flag5 = Hero.MainHero.Culture.StringId == "empire";
					if (flag5)
					{
						Settlement settlement2 = TORCommon.FindNearestSettlement(MobileParty.MainParty, 50f, (Settlement x) => x.IsTown && x.Culture.StringId == "empire");
						bool flag6 = settlement2 != null;
						if (flag6)
						{
							explainedNumber.AddFactor(0.5f, null);
						}
					}
					bool flag7 = Hero.MainHero.Culture.StringId == "battania" && MobileParty.MainParty.InAthelLoren();
					if (flag7)
					{
						explainedNumber.AddFactor(2f, null);
					}
					Hero.MainHero.AddCultureSpecificCustomResource(explainedNumber.ResultNumber);
				}
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0008FC08 File Offset: 0x0008DE08
		private void InitialCombatStrengthCalculation(IMission mission)
		{
			bool flag = Campaign.Current != null;
			if (flag)
			{
				this._initialCombatRatio = 0f;
				MapEvent mapEvent = Campaign.Current.MainParty.MapEvent;
				bool flag2 = mapEvent == null;
				if (!flag2)
				{
					float num;
					float num2;
					mapEvent.GetStrengthsRelativeToParty(mapEvent.PlayerSide, out num, out num2);
					bool flag3 = num2 > 0f;
					if (flag3)
					{
						this._initialCombatRatio = num / num2;
					}
				}
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0008FC78 File Offset: 0x0008DE78
		private void CalculateCustomResourceGainFromBattles(MapEvent mapEvent)
		{
			bool flag = mapEvent == null || !mapEvent.IsPlayerMapEvent;
			if (!flag)
			{
				bool endedByRetreat = mapEvent.EndedByRetreat;
				if (endedByRetreat)
				{
					TORCommon.Say("test");
				}
				bool flag2 = !mapEvent.HasWinner;
				if (!flag2)
				{
					bool flag3 = mapEvent.WinningSide == mapEvent.PlayerSide;
					Hero mainHero = Hero.MainHero;
					MobileParty mainParty = MobileParty.MainParty;
					CultureObject culture = mainHero.Culture;
					MapEventSide mapEventSide = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
					float num;
					float num2;
					float num3;
					float num4;
					float num5;
					mapEvent.GetBattleRewards(mainParty.Party, out num, out num2, out num3, out num4, out num5);
					bool flag4 = culture.StringId == "empire" || culture.StringId == "vlandia" || culture.StringId == "eonir" || culture.StringId == "battania" || culture.StringId == "sturgia";
					if (flag4)
					{
						bool flag5 = this._initialCombatRatio < 1.1f;
						bool flag6 = mainParty.HasBlessing("cult_of_sigmar");
						if (flag6)
						{
							num *= 1.2f;
						}
						bool flag7 = mainHero.HasCareerChoice("SquiresPassive4");
						if (flag7)
						{
							foreach (MapEventParty mapEventParty in mapEventSide.Parties)
							{
								bool flag8 = mapEventParty.Party.LeaderHero != null && mapEventParty.Party.LeaderHero.CharacterObject.Race != 0;
								if (flag8)
								{
									bool flag9 = num > 0f;
									if (flag9)
									{
										num *= 2f;
									}
									break;
								}
							}
						}
						bool flag10 = mainHero.HasCareerChoice("HolyPurgePassive2");
						if (flag10)
						{
							foreach (MapEventParty mapEventParty2 in mapEventSide.Parties)
							{
								bool flag11 = mapEventParty2.Party.LeaderHero != null && (mapEventParty2.Party.LeaderHero.IsChaos() || mapEventParty2.Party.LeaderHero.IsVampire());
								if (flag11)
								{
									CareerChoiceObject choice = TORCareerChoices.GetChoice("HolyPurgePassive2");
									float num6 = choice.Passive.EffectMagnitude;
									bool interpretAsPercentage = choice.Passive.InterpretAsPercentage;
									if (interpretAsPercentage)
									{
										num6 /= 100f;
									}
									num *= num6;
									break;
								}
							}
						}
						bool flag12 = mainHero.HasCareerChoice("HuntTheWickedPassive2");
						if (flag12)
						{
							string[] array = new string[] { "chaos_culture", "steppe_bandits", "khuzait", "mousillon" };
							foreach (MapEventParty mapEventParty3 in mapEventSide.Parties)
							{
								bool flag13 = array.Contains(mapEventParty3.Party.Culture.StringId);
								if (flag13)
								{
									CareerChoiceObject choice2 = TORCareerChoices.GetChoice("HuntTheWickedPassive2");
									float num7 = choice2.GetPassiveValue() / 100f;
									num *= 1f + num7;
									break;
								}
							}
						}
						bool flag14 = mainHero.HasCareerChoice("UnrestrictedMagicPassive3");
						if (flag14)
						{
							CareerChoiceObject choice3 = TORCareerChoices.GetChoice("UnrestrictedMagicPassive3");
							bool flag15 = choice3 != null;
							if (flag15)
							{
								float num8 = choice3.GetPassiveValue();
								bool interpretAsPercentage2 = choice3.Passive.InterpretAsPercentage;
								if (interpretAsPercentage2)
								{
									num8 /= 100f;
								}
								num *= 1f + num8;
							}
						}
						bool flag16 = mainHero.HasCareerChoice("CollegeOrdersPassive3");
						if (flag16)
						{
							List<Hero> memberHeroes = mainParty.GetMemberHeroes();
							memberHeroes.Remove(mainHero);
							memberHeroes.RemoveAll((Hero x) => x.Culture.StringId != "empire");
							float num9 = 1f;
							bool flag17 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfMetal"));
							if (flag17)
							{
								num9 += 0.1f;
							}
							bool flag18 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfFire"));
							if (flag18)
							{
								num9 += 0.1f;
							}
							bool flag19 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfHeavens"));
							if (flag19)
							{
								num9 += 0.1f;
							}
							bool flag20 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfLife"));
							if (flag20)
							{
								num9 += 0.1f;
							}
							bool flag21 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfBeasts"));
							if (flag21)
							{
								num9 += 0.1f;
							}
							bool flag22 = memberHeroes.Any((Hero x) => x.HasKnownLore("LoreOfLight"));
							if (flag22)
							{
								num9 += 0.1f;
							}
							num *= num9;
						}
						bool flag23;
						if (culture.StringId == "battania" && mainParty.InAthelLoren())
						{
							flag23 = mapEventSide.Parties.AnyQ((MapEventParty x) => x.Party.Culture.StringId == "steppe_bandits");
						}
						else
						{
							flag23 = false;
						}
						bool flag24 = flag23;
						if (flag24)
						{
							num *= 3f;
						}
						bool flag25 = flag5;
						if (flag25)
						{
							bool flag26 = mainHero.HasCareerChoice("FuryOfWarPassive3");
							if (flag26)
							{
								num *= 2f;
							}
							bool flag27 = mainHero.HasCareerChoice("FlameOfUlricPassive3");
							if (flag27)
							{
								TORFaithModel faithModel = Campaign.Current.Models.GetFaithModel();
								faithModel.AddBlessingToParty(mainParty, "cult_of_ulric");
							}
						}
						bool flag28 = culture.StringId == "sturgia";
						if (flag28)
						{
							bool flag29 = false;
							foreach (MapEventParty mapEventParty4 in mapEventSide.Parties)
							{
								bool flag30 = flag29;
								if (flag30)
								{
									break;
								}
								bool flag31 = mainHero.HasAttribute("HumanGrudge");
								if (flag31)
								{
									string[] array2 = new string[] { "empire", "vlandia" };
									bool flag32 = mapEventParty4.Party.MobileParty != null && mapEventParty4.Party.MobileParty.IsBandit;
									if (flag32)
									{
										bool flag33 = mapEventParty4.Troops.Any((FlattenedTroopRosterElement elem) => elem.Troop.Race == 0);
										if (flag33)
										{
											flag29 = true;
										}
									}
									else
									{
										bool flag34 = array2.Contains(mapEventParty4.Party.Culture.StringId);
										if (flag34)
										{
											flag29 = true;
										}
									}
								}
								bool flag35 = mainHero.HasAttribute("GreenskinGrudge");
								if (flag35)
								{
									string[] array3 = new string[] { "aserai" };
									bool flag36 = array3.Contains(mapEventParty4.Party.Culture.StringId);
									if (flag36)
									{
										flag29 = true;
									}
								}
								bool flag37 = mainHero.HasAttribute("UndeadGrudge");
								if (flag37)
								{
									string[] array4 = new string[] { "khuzait", "mousillon" };
									bool flag38 = array4.Contains(mapEventParty4.Party.Culture.StringId);
									if (flag38)
									{
										flag29 = true;
									}
								}
								bool flag39 = mainHero.HasAttribute("ElfGrudge");
								if (flag39)
								{
									string[] array5 = new string[] { "battania", "eonir", "druchii" };
									bool flag40 = array5.Contains(mapEventParty4.Party.Culture.StringId);
									if (flag40)
									{
										flag29 = true;
									}
								}
								bool flag41 = mainHero.HasAttribute("SkavenGrudge");
								if (flag41)
								{
									flag29 = TORCommon.FindSettlementsAroundPosition(mapEvent.Position.ToVec2(), 30f, (Settlement x) => (x.Culture.StringId == "aserai" && x.IsTown) || x.IsVillage || (x.Culture.StringId == "sturgia" && x.IsDwarfKarak())).AnyQ<Settlement>();
								}
							}
							bool flag42 = flag29;
							if (flag42)
							{
								num *= 2f;
							}
							bool flag43 = mainHero.HasAttribute("DwarfWarriorIII");
							if (flag43)
							{
								num *= 3f;
							}
							else
							{
								bool flag44 = mainHero.HasAttribute("DwarfWarriorII");
								if (flag44)
								{
									num *= 2f;
								}
								else
								{
									bool flag45 = mainHero.HasAttribute("DwarfWarriorI");
									if (flag45)
									{
										num *= 1.5f;
									}
								}
							}
						}
						bool flag46 = mainHero.HasCareerChoice("MercenaryLordPassive4");
						if (flag46)
						{
							int skillValue = mainHero.GetSkillValue(DefaultSkills.Leadership);
							float num10 = 2f;
							bool flag47 = skillValue >= 300;
							if (flag47)
							{
								num10 += 1f;
							}
							num *= num10;
						}
						int num11 = (int)(1f + num);
						bool flag48 = flag3;
						if (flag48)
						{
							num11 = Math.Max(1, num11);
						}
						mainHero.AddCultureSpecificCustomResource((float)num11);
					}
				}
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00090618 File Offset: 0x0008E818
		private static void ScreenManager_OnPopScreen(ScreenBase poppedScreen)
		{
			bool flag = poppedScreen == CustomResourceManager.Instance._currentPartyScreen;
			if (flag)
			{
				CustomResourceManager.Instance._currentPartyScreen = null;
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00090644 File Offset: 0x0008E844
		private static void ScreenManager_OnPushScreen(ScreenBase pushedScreen)
		{
			bool flag = pushedScreen is GauntletPartyScreen;
			if (flag)
			{
				CustomResourceManager.Instance._currentPartyScreen = pushedScreen;
				CustomResourceManager.ResetResourcesAndRefillInitially();
				PartyScreenLogic partyScreenLogic = PartyScreenHelper.GetActivePartyState().PartyScreenLogic;
				PartyScreenClosedDelegate partyScreenClosedDelegate;
				if ((partyScreenClosedDelegate = CustomResourceManager.<>O.<7>__PartyScreenLogic_PartyScreenClosedEvent) == null)
				{
					partyScreenClosedDelegate = (CustomResourceManager.<>O.<7>__PartyScreenLogic_PartyScreenClosedEvent = new PartyScreenClosedDelegate(CustomResourceManager.PartyScreenLogic_PartyScreenClosedEvent));
				}
				partyScreenLogic.PartyScreenClosedEvent += partyScreenClosedDelegate;
				PartyScreenLogic partyScreenLogic2 = PartyScreenHelper.GetActivePartyState().PartyScreenLogic;
				PartyScreenLogic.AfterResetDelegate afterResetDelegate;
				if ((afterResetDelegate = CustomResourceManager.<>O.<8>__PartyScreenLogic_AfterReset) == null)
				{
					afterResetDelegate = (CustomResourceManager.<>O.<8>__PartyScreenLogic_AfterReset = new PartyScreenLogic.AfterResetDelegate(CustomResourceManager.PartyScreenLogic_AfterReset));
				}
				partyScreenLogic2.AfterReset += afterResetDelegate;
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x000906C8 File Offset: 0x0008E8C8
		private static int CalculateTeefFromBattle(MapEvent mapEvent)
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int num2 = 0;
				MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
				foreach (MapEventParty mapEventParty in mbreadOnlyList)
				{
					IEnumerable<FlattenedTroopRosterElement> enumerable = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
					foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
					{
						int num3 = Math.Max(1, flattenedTroopRosterElement.Troop.Tier);
						int num4 = 2 * num3;
						bool isHero = flattenedTroopRosterElement.Troop.IsHero;
						if (isHero)
						{
							num4 += 50;
						}
						num2 += num4;
					}
				}
				bool flag2 = mapEvent.GetLeaderParty(mapEvent.PlayerSide) != PartyBase.MainParty;
				if (flag2)
				{
					int count = mapEvent.PartiesOnSide(mapEvent.PlayerSide).Count;
					num2 /= count;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00090830 File Offset: 0x0008EA30
		private static void ResetResourcesAndRefillInitially()
		{
			CustomResourceManager.Instance._resourceChanges.Clear();
			CustomResourceManager.Instance._massBudget.Clear();
			CustomResourceManager.AddInitialChange();
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0009085C File Offset: 0x0008EA5C
		private static void AddInitialChange()
		{
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			bool flag = playerMapEvent == null;
			if (!flag)
			{
				bool flag2 = PartyScreenHelper.GetActivePartyState().PartyScreenLogic == null;
				if (!flag2)
				{
					bool flag3 = PartyScreenHelper.GetActivePartyState().PartyScreenMode != PartyScreenHelper.PartyScreenMode.Loot;
					if (!flag3)
					{
						bool flag4 = playerMapEvent.DefeatedSide == BattleSideEnum.None;
						if (!flag4)
						{
							float num = 0f;
							TroopRoster troopRoster = PartyScreenHelper.GetActivePartyState().PartyScreenLogic.PrisonerRosters[0];
							TroopRoster troopRoster2 = PartyScreenHelper.GetActivePartyState().PartyScreenLogic.MemberRosters[0];
							bool flag5 = Hero.MainHero.Culture.StringId == "battania";
							if (flag5)
							{
								foreach (TroopRosterElement troopRosterElement in troopRoster.GetTroopRoster())
								{
									bool flag6 = troopRosterElement.Character.Culture.StringId != "steppe_bandits";
									if (!flag6)
									{
										num += (float)(3 * troopRosterElement.Number);
									}
								}
							}
							bool flag7 = Hero.MainHero.Culture.StringId == "khuzait" || Hero.MainHero.Culture.StringId == "mousillon";
							if (flag7)
							{
								bool flag8 = Hero.MainHero.IsNecromancer() || Hero.MainHero.CanRaiseDead();
								if (flag8)
								{
									MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
									bool flag9 = partyBelongedTo != null && partyBelongedTo.MapEvent != null;
									if (flag9)
									{
										int troopCasualties = partyBelongedTo.MapEvent.GetMapEventSide(partyBelongedTo.MapEvent.DefeatedSide).TroopCasualties;
										num += (float)Math.Max(0, troopCasualties - troopRoster.ToFlattenedRoster().Count<FlattenedTroopRosterElement>());
										num += CustomResourceManager.CalculateGreenskinDarkEnergyBonus(partyBelongedTo.MapEvent);
									}
									bool flag10 = troopRoster2 != null && troopRoster2.Count > 0;
									if (flag10)
									{
										num += CustomResourceManager.AdjustBattleSpoilsForDarkEnergy(troopRoster2, false);
									}
									bool flag11 = troopRoster != null && troopRoster.Count > 0;
									if (flag11)
									{
										num += CustomResourceManager.AdjustBattleSpoilsForDarkEnergy(troopRoster, true);
									}
								}
							}
							bool flag12 = Hero.MainHero.Culture.StringId == "vlandia";
							if (flag12)
							{
								MBList<TroopRosterElement> troopRoster3 = troopRoster.GetTroopRoster();
								bool flag13 = troopRoster3.Any<TroopRosterElement>();
								if (flag13)
								{
									ExplainedNumber explainedNumber = default(ExplainedNumber);
									foreach (TroopRosterElement troopRosterElement2 in troopRoster3)
									{
										CustomResourceManager.AddChivarlyForUnit(ref explainedNumber, troopRosterElement2.Character, troopRosterElement2.Number);
									}
									num += explainedNumber.ResultNumber;
								}
							}
							bool flag14 = playerMapEvent.PlayerSide == playerMapEvent.WinningSide && Hero.MainHero.Culture.StringId == "aserai";
							if (flag14)
							{
								CustomResource resourceObject = CustomResourceManager.GetResourceObject("Meat");
								bool flag15 = resourceObject != null;
								if (flag15)
								{
									TORBattleRewardModel torbattleRewardModel = (TORBattleRewardModel)Campaign.Current.Models.BattleRewardModel;
									bool flag16 = torbattleRewardModel != null;
									if (flag16)
									{
										int num2 = torbattleRewardModel.CalculateMeatFromBattle(playerMapEvent);
										bool flag17 = num2 > 0;
										if (flag17)
										{
											CustomResourceManager.AddResourceChanges(resourceObject, -num2);
										}
									}
									bool flag18 = troopRoster != null && troopRoster.Count > 0;
									if (flag18)
									{
										int num3 = CustomResourceManager.CalculateGreenskinPrisonerMeat(troopRoster);
										bool flag19 = num3 > 0;
										if (flag19)
										{
											CustomResourceManager.AddResourceChanges(resourceObject, -num3);
										}
									}
								}
							}
							bool flag20 = Hero.MainHero.Culture.StringId == "aserai";
							if (flag20)
							{
								int num4 = CustomResourceManager.CalculateTeefFromBattle(playerMapEvent);
								bool flag21 = num4 > 0;
								if (flag21)
								{
									CustomResource resourceObject2 = CustomResourceManager.GetResourceObject("Teef");
									bool flag22 = resourceObject2 != null;
									if (flag22)
									{
										CustomResourceManager.AddResourceChanges(resourceObject2, -num4);
									}
								}
							}
							CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), -(int)num);
						}
					}
				}
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00090C70 File Offset: 0x0008EE70
		private static void PartyScreenLogic_AfterReset(PartyScreenLogic partyScreenLogic, bool fromCancel)
		{
			CustomResourceManager.ResetResourcesAndRefillInitially();
			PartyVM viewModelInstance = PartyVMExtension.ViewModelInstance;
			if (viewModelInstance != null)
			{
				IViewModelExtension extensionInstance = viewModelInstance.GetExtensionInstance();
				if (extensionInstance != null)
				{
					extensionInstance.RefreshValues();
				}
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00090C98 File Offset: 0x0008EE98
		private static void PartyScreenLogic_PartyScreenClosedEvent(PartyBase leftOwnerParty, TroopRoster leftMemberRoster, TroopRoster leftPrisonRoster, PartyBase rightOwnerParty, TroopRoster rightMemberRoster, TroopRoster rightPrisonRoster, bool fromCancel)
		{
			PartyScreenLogic partyScreenLogic = PartyScreenHelper.GetActivePartyState().PartyScreenLogic;
			PartyScreenClosedDelegate partyScreenClosedDelegate;
			if ((partyScreenClosedDelegate = CustomResourceManager.<>O.<7>__PartyScreenLogic_PartyScreenClosedEvent) == null)
			{
				partyScreenClosedDelegate = (CustomResourceManager.<>O.<7>__PartyScreenLogic_PartyScreenClosedEvent = new PartyScreenClosedDelegate(CustomResourceManager.PartyScreenLogic_PartyScreenClosedEvent));
			}
			partyScreenLogic.PartyScreenClosedEvent -= partyScreenClosedDelegate;
			PartyScreenLogic partyScreenLogic2 = PartyScreenHelper.GetActivePartyState().PartyScreenLogic;
			PartyScreenLogic.AfterResetDelegate afterResetDelegate;
			if ((afterResetDelegate = CustomResourceManager.<>O.<8>__PartyScreenLogic_AfterReset) == null)
			{
				afterResetDelegate = (CustomResourceManager.<>O.<8>__PartyScreenLogic_AfterReset = new PartyScreenLogic.AfterResetDelegate(CustomResourceManager.PartyScreenLogic_AfterReset));
			}
			partyScreenLogic2.AfterReset -= afterResetDelegate;
			bool flag = !fromCancel;
			if (flag)
			{
				foreach (Tuple<string, int> tuple in CustomResourceManager.Instance._resourceChanges)
				{
					bool flag2 = tuple.Item1 == "Meat";
					if (flag2)
					{
						ItemObject meat = DefaultItems.Meat;
						Hero.MainHero.PartyBelongedTo.ItemRoster.AddToCounts(meat, -tuple.Item2);
						Hero.MainHero.AddCustomResource("Meat", -1000f);
					}
					else
					{
						Hero.MainHero.AddCustomResource(tuple.Item1, (float)(-(float)tuple.Item2));
						float customResourceValue = Hero.MainHero.GetCustomResourceValue("Meat");
						Hero.MainHero.AddCustomResource("Meat", -customResourceValue);
					}
				}
			}
			CustomResourceManager.Instance._resourceChanges.Clear();
			CustomResourceManager.Instance._massBudget.Clear();
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00090E08 File Offset: 0x0008F008
		private static float AdjustBattleSpoilsForDarkEnergy(TroopRoster leftUnits, bool isPrisoner = false)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			foreach (TroopRosterElement troopRosterElement in leftUnits.GetTroopRoster().ToList<TroopRosterElement>())
			{
				bool isHero = troopRosterElement.Character.IsHero;
				if (!isHero)
				{
					CustomResourceManager.AddDarkEnergyForUnit(ref explainedNumber, troopRosterElement.Character, troopRosterElement.Number);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00090E9C File Offset: 0x0008F09C
		private static void AddDarkEnergyForUnit(ref ExplainedNumber number, CharacterObject characterObject, int amount)
		{
			bool isHero = characterObject.IsHero;
			if (!isHero)
			{
				int tier = characterObject.Tier;
				int num = amount * tier;
				number.Add((float)num, null, null);
			}
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00090ECC File Offset: 0x0008F0CC
		private static float CalculateGreenskinDarkEnergyBonus(MapEvent mapEvent)
		{
			float num = 0f;
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				IEnumerable<FlattenedTroopRosterElement> enumerable = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
				{
					bool flag = flattenedTroopRosterElement.Troop.IsGreenskin();
					if (flag)
					{
						num += (float)flattenedTroopRosterElement.Troop.Tier;
					}
				}
			}
			return num;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00090FC4 File Offset: 0x0008F1C4
		private static int CalculateGreenskinPrisonerMeat(TroopRoster prisonerRoster)
		{
			int num = 0;
			foreach (TroopRosterElement troopRosterElement in prisonerRoster.GetTroopRoster())
			{
				bool flag = !GreenskinCareerButton.IsChoppablePrisoner(troopRosterElement.Character);
				if (!flag)
				{
					num += GreenskinCareerButton.GetChopMeatAmount(troopRosterElement.Character) * troopRosterElement.Number;
				}
			}
			return num;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00091048 File Offset: 0x0008F248
		private static void AddChivarlyForUnit(ref ExplainedNumber number, CharacterObject characterObject, int amount)
		{
			bool flag = !characterObject.IsHuman();
			if (!flag)
			{
				bool isBandit = characterObject.Culture.IsBandit;
				if (isBandit)
				{
					number.Add((float)amount, null, null);
				}
				else
				{
					number.Add((float)(2 * amount), null, null);
					bool flag2 = characterObject.IsKnightUnit();
					if (flag2)
					{
						number.Add((float)(2 * amount), null, null);
					}
				}
			}
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000910A8 File Offset: 0x0008F2A8
		public static void OnPartyScreenTroopUpgrade(PartyVM partyVM, PartyScreenLogic.PartyCommand command)
		{
			bool flag = CustomResourceManager.Instance._currentPartyVM != partyVM;
			if (flag)
			{
				CustomResourceManager.Instance._currentPartyVM = partyVM;
			}
			bool flag2 = command.Code == PartyScreenLogic.PartyCommandCode.UpgradeTroop;
			if (flag2)
			{
				CharacterObject character = command.Character;
				CharacterObject characterObject = character.UpgradeTargets[command.UpgradeTarget];
				Tuple<CustomResource, int> customResourceRequiredForUpgrade = characterObject.GetCustomResourceRequiredForUpgrade(true);
				bool flag3 = customResourceRequiredForUpgrade != null;
				if (flag3)
				{
					CustomResourceManager.AddResourceChanges(customResourceRequiredForUpgrade.Item1, customResourceRequiredForUpgrade.Item2 * command.TotalNumber);
					partyVM.GetExtensionInstance().RefreshValues();
				}
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00091136 File Offset: 0x0008F336
		public static void AddResourceChanges(CustomResource resource, int amount)
		{
			CustomResourceManager.Instance._resourceChanges.Add(new Tuple<string, int>(resource.StringId, amount));
			PartyVM viewModelInstance = PartyVMExtension.ViewModelInstance;
			if (viewModelInstance != null)
			{
				IViewModelExtension extensionInstance = viewModelInstance.GetExtensionInstance();
				if (extensionInstance != null)
				{
					extensionInstance.RefreshValues();
				}
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00091174 File Offset: 0x0008F374
		public static Dictionary<CustomResource, int> GetPendingResources()
		{
			Dictionary<CustomResource, int> dictionary = new Dictionary<CustomResource, int>();
			foreach (Tuple<string, int> tuple in CustomResourceManager.Instance._resourceChanges)
			{
				CustomResource resourceObject = CustomResourceManager.GetResourceObject(tuple.Item1);
				bool flag = dictionary.ContainsKey(resourceObject);
				if (flag)
				{
					Dictionary<CustomResource, int> dictionary2 = dictionary;
					CustomResource customResource = resourceObject;
					dictionary2[customResource] += tuple.Item2;
				}
				else
				{
					dictionary.Add(resourceObject, tuple.Item2);
				}
			}
			return dictionary;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00091224 File Offset: 0x0008F424
		public static void OnTroopTransferred(PartyVM partyVm, PartyScreenLogic.PartyRosterSide fromSide, CharacterObject troop, int transferAmount, bool isPrisoner = false)
		{
			int num = ((fromSide == PartyScreenLogic.PartyRosterSide.Left) ? 1 : (-1));
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			PartyState activePartyState = PartyScreenHelper.GetActivePartyState();
			bool flag = activePartyState != null && activePartyState.PartyScreenMode == PartyScreenHelper.PartyScreenMode.Loot;
			bool flag2 = Hero.MainHero.Culture.StringId == "battania";
			if (flag2)
			{
				bool flag3 = troop.Culture.StringId == "steppe_bandits";
				if (flag3)
				{
					explainedNumber.Add((float)(3 * transferAmount), null, null);
				}
			}
			bool flag4 = Hero.MainHero.IsNecromancer() || Hero.MainHero.CanRaiseDead();
			if (flag4)
			{
				CustomResourceManager.AddDarkEnergyForUnit(ref explainedNumber, troop, transferAmount);
			}
			bool flag5 = Hero.MainHero.Culture.StringId == "vlandia" && isPrisoner;
			if (flag5)
			{
				CustomResourceManager.AddChivarlyForUnit(ref explainedNumber, troop, transferAmount);
			}
			bool flag6 = flag && isPrisoner && Hero.MainHero.Culture.StringId == "aserai" && GreenskinCareerButton.IsChoppablePrisoner(troop);
			if (flag6)
			{
				CustomResource resourceObject = CustomResourceManager.GetResourceObject("Meat");
				bool flag7 = resourceObject != null;
				if (flag7)
				{
					int num2 = GreenskinCareerButton.GetChopMeatAmount(troop) * transferAmount;
					CustomResourceManager.AddResourceChanges(resourceObject, num * num2);
				}
			}
			int num3 = num * (int)explainedNumber.ResultNumber;
			bool flag8 = !flag;
			if (flag8)
			{
				num3 = Math.Min(0, num3);
			}
			bool flag9 = num3 != 0;
			if (flag9)
			{
				CustomResourceManager.AddResourceChanges(Hero.MainHero.GetCultureSpecificCustomResource(), num3);
			}
			IViewModelExtension extensionInstance = partyVm.GetExtensionInstance();
			if (extensionInstance != null)
			{
				extensionInstance.RefreshValues();
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000913AC File Offset: 0x0008F5AC
		public static void OverridePendingResources(Dictionary<CustomResource, int> spendMap)
		{
			CustomResourceManager.Instance._resourceChanges.Clear();
			foreach (KeyValuePair<CustomResource, int> keyValuePair in spendMap)
			{
				string stringId = keyValuePair.Key.StringId;
				int value = keyValuePair.Value;
				CustomResourceManager.Instance._resourceChanges.Add(new Tuple<string, int>(stringId, value));
			}
			PartyVM viewModelInstance = PartyVMExtension.ViewModelInstance;
			if (viewModelInstance != null)
			{
				IViewModelExtension extensionInstance = viewModelInstance.GetExtensionInstance();
				if (extensionInstance != null)
				{
					extensionInstance.RefreshValues();
				}
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00091450 File Offset: 0x0008F650
		public static int GetPendingFor(string resourceId)
		{
			int num = 0;
			foreach (Tuple<string, int> tuple in CustomResourceManager.Instance._resourceChanges)
			{
				bool flag = tuple.Item1 == resourceId;
				if (flag)
				{
					num += tuple.Item2;
				}
			}
			return num;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000914C8 File Offset: 0x0008F6C8
		public static int ClampMassUpgradeAndConsume(string resourceId, int unitCost, int requestedCount)
		{
			int num;
			bool flag = !CustomResourceManager.Instance._massBudget.TryGetValue(resourceId, out num);
			if (flag)
			{
				int num2 = (int)Hero.MainHero.GetCustomResourceValue(resourceId);
				int pendingFor = CustomResourceManager.GetPendingFor(resourceId);
				num = num2 - pendingFor;
			}
			int num3 = num / unitCost;
			int num4 = Math.Max(0, Math.Min(requestedCount, num3));
			int num5 = num4 * unitCost;
			num -= num5;
			CustomResourceManager.Instance._massBudget[resourceId] = num;
			bool flag2 = num5 > 0;
			if (flag2)
			{
				CustomResource resourceObject = CustomResourceManager.GetResourceObject(resourceId);
				bool flag3 = resourceObject != null;
				if (flag3)
				{
					CustomResourceManager.AddResourceChanges(resourceObject, num5);
				}
			}
			return num4;
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0009156A File Offset: 0x0008F76A
		public static void ResetMassBudget()
		{
			CustomResourceManager.Instance._massBudget.Clear();
		}

		// Token: 0x040009A6 RID: 2470
		private static bool _eventsRegistered;

		// Token: 0x040009A7 RID: 2471
		private readonly Dictionary<string, CustomResource> _resources = new Dictionary<string, CustomResource>();

		// Token: 0x040009A8 RID: 2472
		private ScreenBase _currentPartyScreen;

		// Token: 0x040009A9 RID: 2473
		private PartyVM _currentPartyVM;

		// Token: 0x040009AA RID: 2474
		private readonly List<Tuple<string, int>> _resourceChanges = new List<Tuple<string, int>>();

		// Token: 0x040009AB RID: 2475
		private float _initialCombatRatio;

		// Token: 0x040009AC RID: 2476
		private readonly Dictionary<string, int> _massBudget = new Dictionary<string, int>();

		// Token: 0x020004C9 RID: 1225
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001510 RID: 5392
			public static ScreenManager.OnPushScreenEvent <0>__ScreenManager_OnPushScreen;

			// Token: 0x04001511 RID: 5393
			public static ScreenManager.OnPopScreenEvent <1>__ScreenManager_OnPopScreen;

			// Token: 0x04001512 RID: 5394
			public static CustomResource.TextToolTipFunction <2>__GetChivalryInfo;

			// Token: 0x04001513 RID: 5395
			public static CustomResource.TextToolTipFunction <3>__GetForestHarmonyInfo;

			// Token: 0x04001514 RID: 5396
			public static CustomResource.TextToolTipFunction <4>__GetFavorInfo;

			// Token: 0x04001515 RID: 5397
			public static CustomResource.TextToolTipFunction <5>__GetOathGoldInfo;

			// Token: 0x04001516 RID: 5398
			public static CustomResource.TextToolTipFunction <6>__GetTeefInfo;

			// Token: 0x04001517 RID: 5399
			public static PartyScreenClosedDelegate <7>__PartyScreenLogic_PartyScreenClosedEvent;

			// Token: 0x04001518 RID: 5400
			public static PartyScreenLogic.AfterResetDelegate <8>__PartyScreenLogic_AfterReset;
		}
	}
}
