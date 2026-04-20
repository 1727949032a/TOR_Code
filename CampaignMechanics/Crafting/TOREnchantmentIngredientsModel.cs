using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000229 RID: 553
	public class TOREnchantmentIngredientsModel : GameModel
	{
		// Token: 0x060012DC RID: 4828 RVA: 0x000AB5AC File Offset: 0x000A97AC
		public int GetCustomResourceValueForIngredient(TorTradeGoodType ingredient)
		{
			int num;
			switch (ingredient)
			{
			case TorTradeGoodType.ArcaneScroll:
			case TorTradeGoodType.BlessedWater:
			case TorTradeGoodType.AmberCrystal:
			case TorTradeGoodType.WarpstoneDust:
			case TorTradeGoodType.GemStone:
				num = 10;
				break;
			case TorTradeGoodType.DragonBlood:
				num = 50;
				break;
			case TorTradeGoodType.Invalid:
				num = 0;
				break;
			default:
				throw new ArgumentOutOfRangeException("ingredient", ingredient, null);
			}
			return num;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000AB604 File Offset: 0x000A9804
		public float GetPercentOfIngredientForRecycleItems(TorTradeGoodType ingredient, ItemObject item)
		{
			float num = 0.5f;
			bool isCraftedByPlayer = item.IsCraftedByPlayer;
			if (isCraftedByPlayer)
			{
				num = 0.33f;
			}
			return num;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000AB630 File Offset: 0x000A9830
		public int CalculateResultAmount(float dropscore, TorTradeGoodType ingredient, float percentageOfLoot = 1f)
		{
			float num = 1f;
			bool flag = Hero.MainHero.HasCareerChoice("BonesAnFirepitzPassive3");
			if (flag)
			{
				CareerChoiceObject choice = TORCareerChoices.GetChoice("BonesAnFirepitzPassive3");
				bool flag2 = choice != null;
				if (flag2)
				{
					num += choice.GetPassiveValue();
				}
			}
			return (int)(dropscore * this.GetDropAmplitude(ingredient) * this.RandomMultiplier(ingredient) * (percentageOfLoot / 100f) * num);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x000AB69C File Offset: 0x000A989C
		public float GetIngredientDropFactorForCharacter(CharacterObject character, TorTradeGoodType ingredient, MapEvent mapEvent = null)
		{
			float num = 0f;
			switch (ingredient)
			{
			case TorTradeGoodType.ArcaneScroll:
			{
				bool flag = character.Culture.StringId == "empire" && character.IsHero && character.HeroObject.IsSpellCaster();
				if (flag)
				{
					num += 10f;
				}
				bool flag2 = character.IsCultist();
				if (flag2)
				{
					num += 1f;
				}
				bool flag3 = character.IsVampire();
				if (flag3)
				{
					num += 1f;
				}
				bool flag4 = character.IsHero && character.IsVampire() && !character.IsBloodDragon();
				if (flag4)
				{
					num += 5f;
				}
				bool flag5 = character.IsVampire() && character.HasAttribute("Necrarch");
				if (flag5)
				{
					num += 10f;
				}
				break;
			}
			case TorTradeGoodType.BlessedWater:
			{
				bool flag6 = false;
				bool flag7;
				if (mapEvent == null)
				{
					flag7 = false;
				}
				else
				{
					PartyBase leaderParty = mapEvent.GetLeaderParty(BattleSideEnum.Defender);
					bool? flag8;
					if (leaderParty == null)
					{
						flag8 = null;
					}
					else
					{
						MobileParty mobileParty = leaderParty.MobileParty;
						flag8 = ((mobileParty != null) ? new bool?(mobileParty.InLaurelorn()) : null);
					}
					bool? flag9 = flag8;
					flag7 = flag9.GetValueOrDefault();
				}
				bool flag10 = flag7;
				if (flag10)
				{
					flag6 = true;
				}
				bool flag11 = character.IsReligiousUnit() && (character.Culture.StringId == "vlandia" || character.Culture.StringId == "empire");
				if (flag11)
				{
					num += 1f;
				}
				bool flag12 = character.StringId == "tor_br_quest_knight";
				if (flag12)
				{
					num += 7.5f;
				}
				bool flag13 = character.IsHero && character.HeroObject.IsPriest();
				if (flag13)
				{
					num += 5f;
				}
				bool flag14 = character.Culture.StringId == "eonir";
				if (flag14)
				{
					num += 0.5f;
				}
				bool flag15 = flag6;
				if (flag15)
				{
					num += 1f;
				}
				break;
			}
			case TorTradeGoodType.DragonBlood:
			{
				bool flag16 = character.IsHero && character.HeroObject.IsLord;
				if (flag16)
				{
					num += 5f;
				}
				bool flag17 = character.IsVampire() && character.StringId == "tor_bd_blooddragon_kastelan";
				if (flag17)
				{
					num += 1f;
				}
				break;
			}
			case TorTradeGoodType.AmberCrystal:
			{
				bool flag18 = false;
				bool flag19;
				if (mapEvent == null)
				{
					flag19 = false;
				}
				else
				{
					PartyBase leaderParty2 = mapEvent.GetLeaderParty(BattleSideEnum.Defender);
					bool? flag20;
					if (leaderParty2 == null)
					{
						flag20 = null;
					}
					else
					{
						MobileParty mobileParty2 = leaderParty2.MobileParty;
						flag20 = ((mobileParty2 != null) ? new bool?(mobileParty2.InAthelLoren()) : null);
					}
					bool? flag9 = flag20;
					flag19 = flag9.GetValueOrDefault();
				}
				bool flag21 = flag19;
				if (flag21)
				{
					flag18 = true;
				}
				bool flag22 = character.StringId.Contains("treeman");
				if (flag22)
				{
					num += 5f;
				}
				bool flag23 = character.IsTreeSpirit();
				if (flag23)
				{
					num += 2.5f;
				}
				bool flag24 = character.IsBeastman() || character.IsElf();
				if (flag24)
				{
					num += 1f;
				}
				bool flag25 = flag18;
				if (flag25)
				{
					num *= 2f;
				}
				break;
			}
			case TorTradeGoodType.WarpstoneDust:
			{
				bool flag26 = false;
				bool flag27 = mapEvent != null;
				if (flag27)
				{
					flag26 = TORCommon.FindSettlementsAroundPosition(mapEvent.Position.ToVec2(), 150f, (Settlement x) => x.StringId.Contains("SY")).Count > 0;
				}
				bool flag28 = character.IsVampire();
				if (flag28)
				{
					num += 2.5f;
				}
				bool flag29 = character.Culture.StringId == "khuzait" || character.Culture.StringId == "mousillon";
				if (flag29)
				{
					num += 1f;
				}
				bool flag30 = character.IsCultist();
				if (flag30)
				{
					num += 1f;
				}
				bool flag31 = flag26;
				if (flag31)
				{
					num *= 2f;
				}
				break;
			}
			case TorTradeGoodType.GemStone:
			{
				bool flag32 = character.Culture.StringId == "sturgia" || character.Culture.StringId == "aserai" || character.Culture.StringId == "greenskin_bandit";
				if (flag32)
				{
					num += 1f;
					bool flag33 = character.Tier > 4;
					if (flag33)
					{
						num += 1f;
					}
				}
				bool flag34 = character.StringId.Contains("iron") && character.Culture.StringId == "sturgia";
				if (flag34)
				{
					num += 2f;
				}
				break;
			}
			case TorTradeGoodType.Invalid:
				return 0f;
			}
			return num;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000ABB5C File Offset: 0x000A9D5C
		private float GetDropAmplitude(TorTradeGoodType ingredient)
		{
			float num = 0.1f;
			switch (ingredient)
			{
			case TorTradeGoodType.ArcaneScroll:
				break;
			case TorTradeGoodType.BlessedWater:
				break;
			case TorTradeGoodType.DragonBlood:
				num = 0.05f;
				break;
			case TorTradeGoodType.AmberCrystal:
				num = 0.05f;
				break;
			case TorTradeGoodType.WarpstoneDust:
				num = 0.016666668f;
				break;
			case TorTradeGoodType.GemStone:
				num = 0.05f;
				break;
			case TorTradeGoodType.Invalid:
				break;
			default:
				throw new ArgumentOutOfRangeException("ingredient", ingredient, null);
			}
			return num;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000ABBD8 File Offset: 0x000A9DD8
		private float RandomMultiplier(TorTradeGoodType ingredient)
		{
			float num = 0.2f;
			float num2 = 2f;
			switch (ingredient)
			{
			case TorTradeGoodType.ArcaneScroll:
				num2 = 1.5f;
				break;
			case TorTradeGoodType.BlessedWater:
				break;
			case TorTradeGoodType.DragonBlood:
				num2 = 2f;
				break;
			case TorTradeGoodType.AmberCrystal:
				num2 = 1.5f;
				break;
			case TorTradeGoodType.WarpstoneDust:
				num2 = 3f;
				break;
			case TorTradeGoodType.GemStone:
				num2 = 1f;
				break;
			case TorTradeGoodType.Invalid:
				break;
			default:
				throw new ArgumentOutOfRangeException("ingredient", ingredient, null);
			}
			return MBRandom.RandomFloatRanged(num, num2);
		}
	}
}
