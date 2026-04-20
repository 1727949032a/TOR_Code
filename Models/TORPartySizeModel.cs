using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x0200008C RID: 140
	public class TORPartySizeModel : DefaultPartySizeLimitModel
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001EEB8 File Offset: 0x0001D0B8
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber partyMemberSizeLimit = base.GetPartyMemberSizeLimit(party, includeDescriptions);
			bool flag = ((party != null) ? party.MapFaction : null) != null && party.Culture != null && party.Culture.StringId == "khuzait";
			if (flag)
			{
				bool flag2 = party.LeaderHero != null && party.LeaderHero.IsHumanPlayerCharacter;
				if (flag2)
				{
					partyMemberSizeLimit.Add(20f, TORTextHelper.GetTextObject("tor_party_size_desc", "FriendOfUndead", "Friend of undead", false), null);
				}
				else
				{
					bool isCaravan = party.MobileParty.IsCaravan;
					if (isCaravan)
					{
						partyMemberSizeLimit.Add(50f, TORTextHelper.GetTextObject("tor_party_size_desc", "CaravanOfDeath", "Caravan of death", false), null);
					}
					else
					{
						bool isSettlement = party.IsSettlement;
						if (isSettlement)
						{
							bool isVillage = party.Settlement.IsVillage;
							if (isVillage)
							{
								partyMemberSizeLimit.Add(50f, TORTextHelper.GetTextObject("tor_party_size_desc", "SettlementVampireCounts", "Settlement of Vampire Counts", false), null);
							}
							else
							{
								partyMemberSizeLimit.Add(300f, TORTextHelper.GetTextObject("tor_party_size_desc", "SettlementVampireCounts", "Settlement of Vampire Counts", false), null);
							}
						}
						else
						{
							bool isMobile = party.IsMobile;
							if (isMobile)
							{
								partyMemberSizeLimit.Add(100f, TORTextHelper.GetTextObject("tor_party_size_desc", "VampireLord", "Vampire lord", false), null);
							}
						}
					}
				}
			}
			bool flag3;
			if (((party != null) ? party.MapFaction : null) != null)
			{
				CultureObject culture = party.Culture;
				if (((culture != null) ? culture.StringId : null) == "aserai" && party.IsMobile)
				{
					flag3 = party.LeaderHero != Hero.MainHero;
					goto IL_01A5;
				}
			}
			flag3 = false;
			IL_01A5:
			bool flag4 = flag3;
			if (flag4)
			{
				partyMemberSizeLimit.AddFactor(0.35f, TORTextHelper.GetTextObject("tor_party_size_desc", "Greenskins", "Greenskins", false));
			}
			bool flag5 = party.MobileParty.IsRaidingParty();
			if (flag5)
			{
				partyMemberSizeLimit.Add(80f, null, null);
			}
			bool flag6 = party == null || party.LeaderHero == null;
			ExplainedNumber explainedNumber;
			if (flag6)
			{
				explainedNumber = partyMemberSizeLimit;
			}
			else
			{
				bool flag7 = party.LeaderHero == Hero.MainHero;
				if (flag7)
				{
					this.AddCareerPassivesForPartySize(Hero.MainHero, party, ref partyMemberSizeLimit);
				}
				bool flag8;
				if (party.MapFaction != null)
				{
					CultureObject culture2 = party.Culture;
					flag8 = ((culture2 != null) ? culture2.StringId : null) == "sturgia";
				}
				else
				{
					flag8 = false;
				}
				bool flag9 = flag8;
				if (flag9)
				{
					partyMemberSizeLimit.AddFactor(-0.25f, TORTextHelper.GetTextObject("tor_party_size_desc", "DwarfPenalty", "Dwarf cultural penalty", false));
				}
				bool flag10;
				if (party.MapFaction != null)
				{
					CultureObject culture3 = party.Culture;
					flag10 = ((culture3 != null) ? culture3.StringId : null) == "battania";
				}
				else
				{
					flag10 = false;
				}
				bool flag11 = flag10;
				if (flag11)
				{
					partyMemberSizeLimit.AddFactor(-0.25f, TORTextHelper.GetTextObject("tor_party_size_desc", "WoodelfPenalty", "Woodelf cultural penalty", false));
					bool flag12 = party.LeaderHero == Hero.MainHero;
					if (flag12)
					{
						TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
						List<string> unlockedOakUpgradeCategory = campaignBehavior.GetUnlockedOakUpgradeCategory("WEPartySizeUpgrade");
						float num = 0f;
						foreach (string text in unlockedOakUpgradeCategory)
						{
							num += 10f;
						}
						bool flag13 = num > 0f;
						if (flag13)
						{
							partyMemberSizeLimit.Add(num, TORTextHelper.GetTextObject("tor_party_size_desc", "OakOfAgesOutposts", "Oak of Ages outposts", false), null);
						}
						bool flag14 = Hero.MainHero.HasAttribute("WEKithbandSymbol");
						if (flag14)
						{
							partyMemberSizeLimit.AddFactor(0.25f, ForestHarmonyHelper.TreeSymbolText("WEKithbandSymbol"));
						}
						bool flag15 = Hero.MainHero.HasAttribute("WEDurthuSymbol");
						if (flag15)
						{
							partyMemberSizeLimit.AddFactor(-0.2f, ForestHarmonyHelper.TreeSymbolText("WEDurthuSymbol"));
						}
					}
				}
				bool flag16 = party.LeaderHero == Hero.MainHero && Hero.MainHero.Culture.StringId == "aserai";
				if (flag16)
				{
					bool flag17 = Hero.MainHero.HasAttribute("Waaagh2");
					if (flag17)
					{
						partyMemberSizeLimit.Add(60f, TORTextHelper.GetTextObject("tor_party_size_desc", "EreWeGo", "'Ere We Go!", false), null);
					}
					else
					{
						bool flag18 = Hero.MainHero.HasAttribute("Waaagh3");
						if (flag18)
						{
							partyMemberSizeLimit.Add(120f, TORTextHelper.GetTextObject("tor_party_size_desc", "Waaagh", "WAAAGH!!!!", false), null);
						}
					}
				}
				ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, includeDescriptions, null);
				explainedNumber2.AddFromExplainedNumber(partyMemberSizeLimit, GameTexts.FindText("str_base_size", null));
				this.ApplyMonstrousUnitWeight(party, ref explainedNumber2);
				explainedNumber = explainedNumber2;
			}
			return explainedNumber;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001F388 File Offset: 0x0001D588
		public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			bool flag = !party.IsRaidingParty();
			TroopRoster troopRoster;
			if (flag)
			{
				troopRoster = base.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);
			}
			else
			{
				RaidingPartyComponent raidingPartyComponent = party.PartyComponent as RaidingPartyComponent;
				int partySize = raidingPartyComponent._partySize;
				TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
				bool flag2 = partySize <= 0;
				if (flag2)
				{
					TORCommon.Log("TORPartySizeModel : party attempted to be spawned with no troops in it. Adding one troop to it.", LogLevel.Info);
					CharacterObject firstObject = Campaign.Current.ObjectManager.GetFirstObject<CharacterObject>();
					troopRoster2.AddToCounts(firstObject, 1, false, 0, 0, true, -1);
					troopRoster = troopRoster2;
				}
				else
				{
					float num = (float)partyTemplate.Stacks.Sum((PartyTemplateStack s) => s.MaxValue);
					float num2 = (float)partySize / num;
					for (int i = partyTemplate.Stacks.Count - 1; i > -1; i--)
					{
						int maxValue = partyTemplate.Stacks[i].MaxValue;
						int num3 = (int)((float)maxValue * num2);
						CharacterObject character = partyTemplate.Stacks[i].Character;
						troopRoster2.AddToCounts(character, num3, false, 0, 0, true, -1);
					}
					troopRoster = troopRoster2;
				}
			}
			return troopRoster;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		private void AddCareerPassivesForPartySize(Hero playerHero, PartyBase party, ref ExplainedNumber number)
		{
			bool flag = playerHero == null;
			if (!flag)
			{
				bool flag2 = playerHero.HasAnyCareer();
				if (flag2)
				{
					CareerHelper.ApplyBasicCareerPassives(playerHero, ref number, PassiveEffectType.PartySize, false, null);
					this.AddUnitPartyWeightBonus(playerHero, party, ref number);
				}
				bool flag3 = playerHero.HasCareer(TORCareers.Spellsinger);
				if (flag3)
				{
					bool flag4 = Hero.MainHero.HasCareerChoice("TreeSingingPassive4");
					if (flag4)
					{
						HeroExtendedInfo extendedInfo = playerHero.GetExtendedInfo();
						List<string> allAbilities = extendedInfo.AllAbilities;
						number.Add((float)(3 * allAbilities.Count), null, null);
					}
				}
				bool flag5 = playerHero.HasCareer(TORCareers.Warden);
				if (flag5)
				{
					bool flag6 = playerHero.HasCareerChoice("WardenOfAtylwythPassive3");
					if (flag6)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("WardenOfAtylwythPassive3");
						foreach (Hero hero in playerHero.PartyBelongedTo.GetMemberHeroes())
						{
							bool flag7 = hero == playerHero;
							if (!flag7)
							{
								bool flag8 = !hero.CharacterObject.IsElf();
								if (!flag8)
								{
									bool flag9 = hero.Culture.StringId != "battania";
									if (!flag9)
									{
										bool flag10 = hero.HasAttribute("GladeCaptain");
										if (flag10)
										{
											number.Add(choice.Passive.EffectMagnitude, choice.Description, null);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001F634 File Offset: 0x0001D834
		private void AddUnitPartyWeightBonus(Hero playerHero, PartyBase party, ref ExplainedNumber number)
		{
			bool flag = ((party != null) ? party.MemberRoster : null) == null;
			if (!flag)
			{
				List<string> allCareerChoices = playerHero.GetAllCareerChoices();
				foreach (string text in allCareerChoices)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice(text);
					bool flag2 = ((choice != null) ? choice.Passive : null) == null;
					if (!flag2)
					{
						bool flag3 = choice.Passive.PassiveEffectType != PassiveEffectType.UnitPartyWeight;
						if (!flag3)
						{
							float num = MathF.Clamp(choice.Passive.EffectMagnitude, 0f, 0.9f);
							bool flag4 = num <= 0f;
							if (!flag4)
							{
								int num2 = 0;
								foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
								{
									bool flag5 = troopRosterElement.Character != null && choice.Passive.IsValidCharacterObject(troopRosterElement.Character);
									if (flag5)
									{
										num2 += troopRosterElement.Number;
									}
								}
								bool flag6 = num2 > 0;
								if (flag6)
								{
									float num3 = (float)num2 * num;
									number.Add(num3, new TextObject(choice.BelongsToGroup.Name.ToString(), null), null);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
		private void ApplyMonstrousUnitWeight(PartyBase party, ref ExplainedNumber number)
		{
			bool flag = ((party != null) ? party.MemberRoster : null) == null;
			if (!flag)
			{
				Hero leaderHero = party.LeaderHero;
				bool flag2 = ((leaderHero != null) ? leaderHero.Clan : null) != Clan.PlayerClan;
				if (!flag2)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
					{
						bool flag3 = troopRosterElement.Character == null;
						if (!flag3)
						{
							bool flag4 = troopRosterElement.Character.StringId.Contains("treeman");
							if (flag4)
							{
								num += troopRosterElement.Number;
							}
							else
							{
								bool flag5 = troopRosterElement.Character.IsMinotaur();
								if (flag5)
								{
									num2 += troopRosterElement.Number;
								}
								else
								{
									bool flag6 = troopRosterElement.Character.IsTroll();
									if (flag6)
									{
										num3 += troopRosterElement.Number;
									}
									else
									{
										bool flag7 = troopRosterElement.Character.IsGoblin();
										if (flag7)
										{
											num4 += troopRosterElement.Number;
										}
									}
								}
							}
						}
					}
					int num5 = (party.LeaderHero.HasAttribute("WEDurthuSymbol") ? 10 : 24);
					bool flag8 = num > 0;
					if (flag8)
					{
						number.Add((float)(-(float)num5 * num), TORTextHelper.GetTextObject("tor_party_size_desc", "TreemenWeight", "Treemen weight", false), null);
					}
					bool flag9 = num2 > 0;
					if (flag9)
					{
						number.Add((float)(-7 * num2), TORTextHelper.GetTextObject("tor_party_size_desc", "MinotaurWeight", "Minotaur weight", false), null);
					}
					bool flag10 = num3 > 0;
					if (flag10)
					{
						number.Add((float)(-7 * num3), TORTextHelper.GetTextObject("tor_party_size_desc", "TrollWeight", "Troll weight", false), null);
					}
					bool flag11 = num4 > 0;
					if (flag11)
					{
						number.Add(0.5f * (float)num4, TORTextHelper.GetTextObject("tor_party_size_desc", "GoblinWeight", "Goblin weight", false), null);
					}
				}
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001FA08 File Offset: 0x0001DC08
		public static void RecalculateMainPartySize()
		{
			int partySizeLimit = PartyBase.MainParty.PartySizeLimit;
		}
	}
}
