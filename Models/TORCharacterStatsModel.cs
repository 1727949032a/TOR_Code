using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000071 RID: 113
	public class TORCharacterStatsModel : DefaultCharacterStatsModel
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00015172 File Offset: 0x00013372
		public override int MaxCharacterTier
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00015178 File Offset: 0x00013378
		public override ExplainedNumber MaxHitpoints(CharacterObject character, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber = base.MaxHitpoints(character, includeDescriptions);
			return this.CalculateHitPoints(explainedNumber, character);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000151A0 File Offset: 0x000133A0
		private ExplainedNumber CalculateHitPoints(ExplainedNumber number, CharacterObject character)
		{
			bool flag = character.IsMinotaur();
			if (flag)
			{
				number.Add(350f, TORTextHelper.GetTextObject("tor_stats_minotaur_bonus_text", "Minotaur bonus", false), null);
			}
			bool flag2 = character.IsTroll();
			if (flag2)
			{
				number.Add(450f, TORTextHelper.GetTextObject("tor_stats_troll_bonus_text", "Troll bonus", false), null);
			}
			bool flag3 = character.IsTreeSpirit() && character.Race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("large_humanoid_monster");
			if (flag3)
			{
				number.Add(100f, TORTextHelper.GetTextObject("tor_stats_dryad_bonus_text", "Dryad bonus", false), null);
			}
			bool flag4 = character.Race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("large_humanoid_monster");
			if (flag4)
			{
				number.Add(1000f, TORTextHelper.GetTextObject("tor_stats_large_monster_text", "Large Monster", false), null);
			}
			bool isHero = character.IsHero;
			ExplainedNumber explainedNumber;
			if (isHero)
			{
				explainedNumber = this.CalculateHeroHealth(number, character.HeroObject);
			}
			else
			{
				explainedNumber = this.CalculateTroopHealth(number, character);
			}
			return explainedNumber;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000152AC File Offset: 0x000134AC
		private ExplainedNumber CalculateTroopHealth(ExplainedNumber number, CharacterObject character)
		{
			switch (character.Tier)
			{
			case 0:
				number.Add(-15f, null, null);
				break;
			case 1:
			case 2:
			case 3:
				break;
			case 4:
				number.Add(20f, null, null);
				break;
			default:
				number.Add((float)(character.Tier * 10), null, null);
				break;
			}
			bool flag = character.IsUndead() && !character.IsHero && !character.HasAttribute("NecromancerChampion");
			if (flag)
			{
				number.Add(-25f, null, null);
			}
			bool flag2 = character.IsDwarf();
			if (flag2)
			{
				number.Add(20f, null, null);
			}
			bool flag3 = character.IsGoblin();
			if (flag3)
			{
				number.Add(-20f, null, null);
			}
			bool flag4 = character.IsOrc();
			if (flag4)
			{
				number.Add(40f, null, null);
			}
			bool flag5 = character.HasAttribute("NecromancerChampion");
			if (flag5)
			{
				bool flag6 = Mission.Current == null;
				if (flag6)
				{
					return number;
				}
				Agent mainAgent = Mission.Current.MainAgent;
				float? num;
				if (mainAgent == null)
				{
					num = null;
				}
				else
				{
					AbilityComponent component = mainAgent.GetComponent<AbilityComponent>();
					if (component == null)
					{
						num = null;
					}
					else
					{
						CareerAbility careerAbility = component.CareerAbility;
						if (careerAbility == null)
						{
							num = null;
						}
						else
						{
							AbilityTemplate template = careerAbility.Template;
							num = ((template != null) ? new float?(template.ScaleVariable1) : null);
						}
					}
				}
				float? num2 = num;
				bool flag7 = num2 == null;
				if (flag7)
				{
					TORCommon.Log("Necromancer champion can't find player necromancer's ability scaling. Player may have died or one was cheated in. Champion being set to 1 hp and being left to die.", LogLevel.Info);
					bool flag8 = mainAgent == null;
					if (flag8)
					{
						TORCommon.Log("Player agent null.", LogLevel.Info);
					}
					else
					{
						bool flag9 = mainAgent.GetComponent<AbilityComponent>() == null;
						if (flag9)
						{
							TORCommon.Log("Component null.", LogLevel.Info);
						}
						else
						{
							bool flag10 = mainAgent.GetComponent<AbilityComponent>().CareerAbility == null;
							if (flag10)
							{
								TORCommon.Log("Career ability null.", LogLevel.Info);
							}
							else
							{
								bool flag11 = mainAgent.GetComponent<AbilityComponent>().CareerAbility.Template == null;
								if (flag11)
								{
									TORCommon.Log("Template null.", LogLevel.Info);
								}
							}
						}
					}
					num2 = new float?(number.ResultNumber - 1f);
				}
				number.Add((float)((int)num2.Value), null, null);
			}
			return number;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0001551C File Offset: 0x0001371C
		private ExplainedNumber CalculateHeroHealth(ExplainedNumber number, Hero hero)
		{
			HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
			bool flag = extendedInfo != null;
			if (flag)
			{
				bool flag2 = extendedInfo.AcquiredAttributes.Contains("Tier1");
				if (flag2)
				{
					number.Add(100f, TORTextHelper.GetTextObject("tor_stats_tier1_text", "Tier1", false), null);
				}
				else
				{
					bool flag3 = extendedInfo.AcquiredAttributes.Contains("Tier2");
					if (flag3)
					{
						number.Add(150f, TORTextHelper.GetTextObject("tor_stats_tier2_text", "Tier2", false), null);
					}
					else
					{
						bool flag4 = extendedInfo.AcquiredAttributes.Contains("Tier3");
						if (flag4)
						{
							number.Add(200f, TORTextHelper.GetTextObject("tor_stats_tier3_text", "Tier3", false), null);
						}
						else
						{
							bool flag5 = extendedInfo.AcquiredAttributes.Contains("Tier4");
							if (flag5)
							{
								number.Add(300f, TORTextHelper.GetTextObject("tor_stats_tier4_text", "Tier4", false), null);
							}
						}
					}
				}
				bool flag6 = hero.IsVampire() && !hero.IsHumanPlayerCharacter;
				if (flag6)
				{
					number.Add(100f, TORTextHelper.GetTextObject("tor_stats_vampire_body_text", "Vampire body", false), null);
				}
				bool flag7 = hero.HasAttribute("Everchosen");
				if (flag7)
				{
					number.Add(2000f, null, null);
				}
				bool flag8 = hero.IsDwarf();
				if (flag8)
				{
					number.Add(20f, null, null);
				}
				bool flag9 = hero.IsGoblin();
				if (flag9)
				{
					number.Add(-20f, null, null);
				}
				bool flag10 = hero.IsOrc();
				if (flag10)
				{
					number.Add(40f, null, null);
				}
				bool flag11 = hero.HasAttribute("Tough");
				if (flag11)
				{
					number.Add(100f, null, null);
				}
				bool flag12 = hero.HasAnyCareer();
				if (flag12)
				{
					CareerHelper.ApplyBasicCareerPassives(hero, ref number, PassiveEffectType.Health, false, null);
				}
				bool isPlayerCompanion = hero.IsPlayerCompanion;
				if (isPlayerCompanion)
				{
					bool flag13 = Hero.MainHero.HasCareerChoice("GuiltyByAssociationPassive3");
					if (flag13)
					{
						CareerChoiceObject choice7 = TORCareerChoices.GetChoice("GuiltyByAssociationPassive3");
						number.Add(choice7.GetPassiveValue(), choice7.BelongsToGroup.Name, null);
					}
					bool flag14 = Hero.MainHero.HasCareerChoice("CommanderPassive4");
					if (flag14)
					{
						CareerChoiceObject choice2 = TORCareerChoices.GetChoice("CommanderPassive4");
						number.Add(choice2.GetPassiveValue(), choice2.BelongsToGroup.Name, null);
					}
					bool flag15 = Hero.MainHero.HasCareerChoice("EnvoyOfTheLadyPassive2");
					if (flag15)
					{
						bool flag16 = hero.IsBretonnianKnight();
						if (flag16)
						{
							CareerChoiceObject choice3 = TORCareerChoices.GetChoice("EnvoyOfTheLadyPassive2");
							number.AddFactor(choice3.GetPassiveValue(), choice3.BelongsToGroup.Name);
						}
					}
					bool flag17 = Hero.MainHero.HasCareerChoice("HolyCrusaderPassive2") && hero.PartyBelongedTo == MobileParty.MainParty && hero.IsBretonnianKnight();
					if (flag17)
					{
						CareerChoiceObject choice4 = TORCareerChoices.GetChoice("HolyCrusaderPassive2");
						IEnumerable<Hero> enumerable = from knight in MobileParty.MainParty.GetMemberHeroes()
							where knight.IsBretonnianKnight()
							select knight;
						float num = (float)enumerable.Count<Hero>() * choice4.GetPassiveValue();
						number.Add(num, choice4.BelongsToGroup.Name, null);
					}
					bool flag18 = Hero.MainHero.HasCareerChoice("ForHearthAndHomePassive2");
					if (flag18)
					{
						List<ItemObject> characterEquipment = hero.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot);
						CareerChoiceObject choice = TORCareerChoices.GetChoice("ForHearthAndHomePassive2");
						int num2 = characterEquipment.WhereQ((ItemObject item) => item.HasAnyTrait()).Sum((ItemObject _) => (int)choice.GetPassiveValue());
						number.Add((float)num2, choice.BelongsToGroup.Name, null);
					}
					bool flag19 = Hero.MainHero.HasCareerChoice("BestofDaBestPassive4");
					if (flag19)
					{
						bool flag20 = hero.HasAttribute("BigBoss");
						if (flag20)
						{
							CareerChoiceObject choice5 = TORCareerChoices.GetChoice("BestofDaBestPassive4");
							number.Add(choice5.GetPassiveValue(), choice5.BelongsToGroup.Name, null);
						}
					}
					bool flag21 = Hero.MainHero.HasCareerChoice("GorkAnMorkAreWatchinPassive4");
					if (flag21)
					{
						bool flag22 = hero.HasAttribute("ShamanBoss");
						if (flag22)
						{
							CareerChoiceObject choice6 = TORCareerChoices.GetChoice("GorkAnMorkAreWatchinPassive4");
							number.Add(choice6.GetPassiveValue(), choice6.BelongsToGroup.Name, null);
						}
					}
				}
				bool flag23 = Hero.MainHero.Culture.StringId == "battania" && hero.PartyBelongedTo != null && (hero.PartyBelongedTo.IsMainParty || hero == Hero.MainHero);
				if (flag23)
				{
					bool flag24 = !Hero.MainHero.HasAttribute("WEWandererSymbol");
					if (flag24)
					{
						switch (hero.PartyBelongedTo.LeaderHero.GetForestHarmonyLevel())
						{
						case ForestHarmonyLevel.Unbound:
							number.AddFactor(ForestHarmonyHelper.HealthDebuffUnBound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Unbound.ToString()));
							break;
						case ForestHarmonyLevel.Bound:
							number.AddFactor(ForestHarmonyHelper.HealthDebuffBound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Bound.ToString()));
							break;
						}
					}
					TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
					List<string> unlockedOakUpgradeCategory = campaignBehavior.GetUnlockedOakUpgradeCategory("WEHealthUpgrade");
					foreach (string text in unlockedOakUpgradeCategory)
					{
						number.AddFactor(0.1f, new TextObject("Oak of Ages", null));
					}
					bool flag25 = Hero.MainHero.HasAttribute("WEWardancerSymbol");
					if (flag25)
					{
						number.AddFactor(0.25f, ForestHarmonyHelper.TreeSymbolText("WEWardancerSymbol"));
					}
					bool flag26 = hero == Hero.MainHero && Hero.MainHero.HasAttribute("WEDurthuSymbol");
					if (flag26)
					{
						number.AddFactor(0.1f, null);
					}
				}
				bool flag27 = hero.HasAttribute("GiftOfNurgle");
				if (flag27)
				{
					number.Add(20f, new TextObject("Gift of Nurgle", null), null);
				}
			}
			bool perkValue = hero.GetPerkValue(TORPerks.Faith.Devotee);
			if (perkValue)
			{
				number.Add(TORPerks.Faith.Devotee.PrimaryBonus * (float)hero.GetAttributeValue(TORAttributes.Discipline), new TextObject("Perks", null), null);
			}
			float aggregatedStatEffectFromEquipment = hero.GetAggregatedStatEffectFromEquipment(ItemTraitStatType.HealthMax);
			bool flag28 = aggregatedStatEffectFromEquipment > 0f;
			if (flag28)
			{
				number.Add(aggregatedStatEffectFromEquipment, GameTexts.FindText("tor_generic_enchantedEquipment", null), null);
			}
			CampaignTimeModel campaignTimeModel = Campaign.Current.Models.CampaignTimeModel;
			bool value = ((campaignTimeModel != null) ? new bool?(campaignTimeModel.CampaignStartTime.IsNow) : null).Value;
			if (value)
			{
				hero.HitPoints = (int)number.ResultNumber;
			}
			return number;
		}
	}
}
