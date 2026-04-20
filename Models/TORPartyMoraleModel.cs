using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Models
{
	// Token: 0x0200008B RID: 139
	public class TORPartyMoraleModel : DefaultPartyMoraleModel
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
		public override ExplainedNumber GetEffectivePartyMorale(MobileParty mobileParty, bool includeDescription = false)
		{
			ExplainedNumber effectivePartyMorale = base.GetEffectivePartyMorale(mobileParty, includeDescription);
			bool flag = !mobileParty.IsLordParty;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = effectivePartyMorale;
			}
			else
			{
				bool flag2 = mobileParty.HasPerk(TORPerks.Spellcraft.StoryTeller, false);
				if (flag2)
				{
					effectivePartyMorale.Add(TORPerks.Spellcraft.StoryTeller.SecondaryBonus, TORPerks.Spellcraft.StoryTeller.Name, null);
				}
				bool flag3 = !mobileParty.IsMainParty || mobileParty.LeaderHero != Hero.MainHero;
				if (flag3)
				{
					explainedNumber = effectivePartyMorale;
				}
				else
				{
					this.AddCareerPassivesForTroopMorale(mobileParty, ref effectivePartyMorale);
					bool flag4 = Hero.MainHero.Culture.StringId == "vlandia";
					if (flag4)
					{
						ChivalryLevel chivalryLevel = mobileParty.LeaderHero.GetChivalryLevel();
						float num = 0f;
						bool flag5 = chivalryLevel == ChivalryLevel.Unknightly;
						if (flag5)
						{
							num = -0.75f;
						}
						bool flag6 = chivalryLevel == ChivalryLevel.Uninspiring;
						if (flag6)
						{
							num = -0.5f;
						}
						bool flag7 = chivalryLevel == ChivalryLevel.Sincere;
						if (flag7)
						{
							num = -0.2f;
						}
						bool flag8 = chivalryLevel == ChivalryLevel.Noteworthy;
						if (flag8)
						{
							num = 0f;
						}
						bool flag9 = chivalryLevel == ChivalryLevel.PureHearted;
						if (flag9)
						{
							num = 0.1f;
						}
						bool flag10 = chivalryLevel == ChivalryLevel.Honourable;
						if (flag10)
						{
							num = 0.2f;
						}
						bool flag11 = chivalryLevel == ChivalryLevel.Chivalrous;
						if (flag11)
						{
							num = 0.2f;
						}
						effectivePartyMorale.AddFactor(num, ChivalryHelper.GetChivalryRankText(chivalryLevel));
					}
					bool flag12 = Hero.MainHero.Culture.StringId == "aserai";
					if (flag12)
					{
						bool flag13 = Hero.MainHero.HasAttribute("Waaagh0");
						if (flag13)
						{
							effectivePartyMorale.Add(-40f, TORTextHelper.GetTextObject("tor_greenskin_internal_fightin_text", "Internal Fightin'", false), null);
							bool flag14 = Hero.MainHero.PartyBelongedTo != null && Hero.MainHero.PartyBelongedTo.Party.NumberOfAllMembers < 50;
							if (flag14)
							{
								effectivePartyMorale.Add(20f, TORTextHelper.GetTextObject("tor_greenskin_internal_fightin_bonus_low_member_text", "Small Mob Pansies", false), null);
							}
						}
						else
						{
							bool flag15 = Hero.MainHero.HasAttribute("Waaagh1");
							if (flag15)
							{
								effectivePartyMorale.Add(-20f, TORTextHelper.GetTextObject("tor_greenskin_petty_squabblin_text", "Petty Squabblin'", false), null);
							}
						}
						bool flag16 = Hero.MainHero.HasCareer(TORCareers.OrcBoss);
						if (flag16)
						{
							MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(mobileParty.StringId);
							bool flag17 = partyInfoFor != null;
							if (flag17)
							{
								float num2 = 0f;
								foreach (KeyValuePair<string, List<string>> keyValuePair in partyInfoFor.TroopAttributes)
								{
									List<string> value = keyValuePair.Value;
									bool flag18 = value != null && value.Contains("Extorsion");
									if (flag18)
									{
										string key = keyValuePair.Key;
										CharacterObject troop = MBObjectManager.Instance.GetObject<CharacterObject>(key);
										bool flag19 = troop != null;
										if (flag19)
										{
											TroopRosterElement troopRosterElement = mobileParty.MemberRoster.GetTroopRoster().FirstOrDefault((TroopRosterElement x) => x.Character == troop);
											bool flag20 = troopRosterElement.Character != null;
											if (flag20)
											{
												num2 += (float)troopRosterElement.Number * 0.5f;
											}
										}
									}
								}
								bool flag21 = num2 > 0f;
								if (flag21)
								{
									effectivePartyMorale.Add(-num2, TORTextHelper.GetTextObject("tor_greenskin_teef_extorsion_text", "Teef Extorsion", false), null);
								}
							}
						}
					}
					explainedNumber = effectivePartyMorale;
				}
			}
			return explainedNumber;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001EE70 File Offset: 0x0001D070
		private void AddCareerPassivesForTroopMorale(MobileParty party, ref ExplainedNumber explainedNumber)
		{
			bool flag = party.LeaderHero == null;
			if (!flag)
			{
				bool flag2 = party.LeaderHero.HasAnyCareer();
				if (flag2)
				{
					CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref explainedNumber, PassiveEffectType.TroopMorale, true, null);
				}
			}
		}
	}
}
