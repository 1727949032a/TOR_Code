using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x0200008D RID: 141
	public class TORPartySpeedCalculatingModel : DefaultPartySpeedCalculatingModel
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x0001FA2C File Offset: 0x0001DC2C
		public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
		{
			ExplainedNumber explainedNumber = base.CalculateFinalSpeed(mobileParty, finalSpeed);
			bool flag = !mobileParty.IsLordParty;
			ExplainedNumber explainedNumber2;
			if (flag)
			{
				explainedNumber2 = explainedNumber;
			}
			else
			{
				Hero hero2 = ((mobileParty != null) ? mobileParty.LeaderHero : null);
				bool flag2 = hero2 == null;
				if (flag2)
				{
					explainedNumber2 = explainedNumber;
				}
				else
				{
					bool flag3 = mobileParty != MobileParty.MainParty;
					if (flag3)
					{
						bool flag4 = hero2.IsVampire();
						if (flag4)
						{
							explainedNumber.AddFactor(0.1f, TORTextHelper.GetTextObject("tor_vampire_bonus", "Vampire bonus", false));
							bool isNight = Campaign.Current.IsNight;
							if (isNight)
							{
								explainedNumber.Add(0.25f, TORTextHelper.GetTextObject("tor_vampire_nighttime_bonus", "Vampire nighttime bonus", false), null);
							}
						}
					}
					bool flag5 = mobileParty != MobileParty.MainParty;
					if (flag5)
					{
						explainedNumber2 = explainedNumber;
					}
					else
					{
						TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
						bool flag6 = mobileParty.HasBlessing("cult_of_taal");
						if (flag6)
						{
							bool flag7 = faceTerrainType == TerrainType.Forest;
							if (flag7)
							{
								explainedNumber.AddFactor(0.1f, GameTexts.FindText("tor_religion_blessing_name", "cult_of_taal"));
							}
						}
						this.AddCareerPassivesForPartySpeed(mobileParty, ref explainedNumber);
						List<Hero> memberHeroes = mobileParty.GetMemberHeroes();
						IEnumerable<ItemTrait> enumerable = memberHeroes.SelectQ((Hero hero) => hero.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot)).SelectMany((List<ItemObject> equipment) => equipment.SelectQ((ItemObject item) => item.GetTraits()).SelectMany((List<ItemTrait> traits) => traits.WhereQ(delegate(ItemTrait trait)
						{
							bool flag22;
							if (trait != null)
							{
								StatsTuple statsTuple = trait.StatsTuple;
								flag22 = statsTuple != null && statsTuple.StatType == ItemTraitStatType.PartySpeed;
							}
							else
							{
								flag22 = false;
							}
							return flag22;
						})));
						ItemTrait itemTrait = enumerable.OrderByDescending((ItemTrait t) => t.StatsTuple.Value).FirstOrDefault<ItemTrait>();
						bool flag8 = itemTrait != null;
						if (flag8)
						{
							explainedNumber.AddFactor(itemTrait.StatsTuple.Value / 100f, GameTexts.FindText("tor_generic_enchantedEquipment", null));
						}
						bool flag9 = hero2.HasCareer(TORCareers.KnightOldWorld);
						if (flag9)
						{
							ReligionObject religionObject = ReligionObject.All.FirstOrDefaultQ((ReligionObject x) => x.StringId == "cult_of_taal");
							bool flag10 = Hero.MainHero.GetDevotionLevelForReligion(religionObject) >= DevotionLevel.Fanatic;
							if (flag10)
							{
								MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(mobileParty.StringId);
								bool flag11 = partyInfoFor != null;
								if (flag11)
								{
									Dictionary<string, List<string>> troopAttributes = partyInfoFor.TroopAttributes;
									float num = 0f;
									foreach (TroopRosterElement troopRosterElement in mobileParty.MemberRoster.GetTroopRoster())
									{
										List<string> list;
										bool flag12 = troopAttributes.TryGetValue(troopRosterElement.Character.StringId, out list);
										if (flag12)
										{
											bool flag13 = list.Contains("TaalSeal3");
											if (flag13)
											{
												num += 0.02f * (float)troopRosterElement.Number;
											}
										}
									}
									explainedNumber.Add(num, TORTextHelper.GetTextObject("tor_taal_seal", "Taal Seal", false), null);
								}
							}
						}
						bool flag14 = hero2.GetCustomResourceValue("DarkEnergy") == 0f && hero2.GetCalculatedCustomResourceUpkeep("DarkEnergy") <= -100f;
						if (flag14)
						{
							explainedNumber.AddFactor(-0.9f, TORTextHelper.GetTextObject("tor_dark_energy_burden", "Burden of Dark Energy Costs is too high!", false));
						}
						bool flag15 = hero2.IsVampire();
						if (flag15)
						{
							bool flag16 = Campaign.Current.IsNight || faceTerrainType == TerrainType.Forest || hero2.HasCareerChoice("NewBloodPassive4") || hero2.HasCareerChoice("ControlledHungerPassive1");
							if (flag16)
							{
								explainedNumber.AddFactor(0.5f, TORTextHelper.GetTextObject("tor_vampire_nighttime_bonus", "Vampire Nighttime bonus", false));
							}
							else
							{
								explainedNumber.AddFactor(-0.25f, TORTextHelper.GetTextObject("tor_suffering_sunlight", "Suffering from sun light", false));
							}
						}
						MapWeatherModel.WeatherEvent weatherEventInPosition = Campaign.Current.Models.MapWeatherModel.GetWeatherEventInPosition(mobileParty.Position.ToVec2());
						bool flag17 = weatherEventInPosition == MapWeatherModel.WeatherEvent.Snowy || weatherEventInPosition == MapWeatherModel.WeatherEvent.Blizzard;
						if (flag17)
						{
							CareerChoiceObject careerChoiceObject = null;
							bool flag18 = hero2.HasCareerChoice("FrostsBitePassive3");
							if (flag18)
							{
								careerChoiceObject = TORCareerChoices.GetChoice("FrostsBitePassive3");
							}
							else
							{
								bool flag19 = hero2.HasCareerChoice("PathfinderPassive3");
								if (flag19)
								{
									careerChoiceObject = TORCareerChoices.GetChoice("PathfinderPassive3");
								}
							}
							bool flag20 = careerChoiceObject == null;
							if (flag20)
							{
								return explainedNumber;
							}
							TextObject snowText = TORTextHelper.GetTextObject("tor_snow", "Snow", false);
							ValueTuple<string, float> valueTuple = explainedNumber.GetLines().FirstOrDefaultQ(([TupleElementNames(new string[] { "name", "number" })] ValueTuple<string, float> item) => snowText.Value.Contains(item.Item1));
							bool flag21 = valueTuple.Item1 != null;
							if (flag21)
							{
								explainedNumber.Add(-valueTuple.Item2, careerChoiceObject.BelongsToGroup.Name, null);
							}
						}
						explainedNumber2 = explainedNumber;
					}
				}
			}
			return explainedNumber2;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0001FF18 File Offset: 0x0001E118
		private void AddCareerPassivesForPartySpeed(MobileParty party, ref ExplainedNumber explainedNumber)
		{
			bool flag = party.LeaderHero == null;
			if (!flag)
			{
				bool flag2 = party.LeaderHero.HasAnyCareer();
				if (flag2)
				{
					CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref explainedNumber, PassiveEffectType.PartyMovementSpeed, false, null);
				}
			}
		}
	}
}
