using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.TwoDimension;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200006D RID: 109
	public class TORBattleRewardModel : DefaultBattleRewardModel
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x000147F0 File Offset: 0x000129F0
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement)
		{
			MBReadOnlyList<KeyValuePair<MapEventParty, float>> lootPrisonerChances = base.GetLootPrisonerChances(winnerParties, prisonerElement);
			MBReadOnlyList<KeyValuePair<MapEventParty, float>> mbreadOnlyList = new MBReadOnlyList<KeyValuePair<MapEventParty, float>>();
			foreach (KeyValuePair<MapEventParty, float> keyValuePair in lootPrisonerChances)
			{
				mbreadOnlyList.Add(new KeyValuePair<MapEventParty, float>(keyValuePair.Key, 0f));
			}
			return mbreadOnlyList;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001486C File Offset: 0x00012A6C
		public override float GetAITradePenalty()
		{
			return 0.3f;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00014884 File Offset: 0x00012A84
		public float DropChanceForMagicalItemsLoot(CharacterObject troop, int count, float lootPercentage)
		{
			return this.GetDropChanceForTroop(troop) * (float)count * (lootPercentage / 100f);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000148AC File Offset: 0x00012AAC
		public override ExplainedNumber CalculateRenownGain(PartyBase party, float renownValueOfBattle, float contributionShare)
		{
			ExplainedNumber explainedNumber = base.CalculateRenownGain(party, renownValueOfBattle, contributionShare);
			bool flag = party == PartyBase.MainParty;
			if (flag)
			{
				CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.BattleRenownGain, true, null);
				bool flag2 = MobileParty.MainParty.HasBlessing("cult_of_myrmidia");
				if (flag2)
				{
					explainedNumber.AddFactor(0.1f, null);
				}
			}
			return explainedNumber;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001490C File Offset: 0x00012B0C
		public override ExplainedNumber CalculateInfluenceGain(PartyBase party, float influenceValueOfBattle, float contributionShare)
		{
			ExplainedNumber explainedNumber = base.CalculateInfluenceGain(party, influenceValueOfBattle, contributionShare);
			bool flag = TORBattleRewardModel.ShouldReduceBanditBattleInfluence(party);
			if (flag)
			{
				explainedNumber.AddFactor(-0.6666667f, new TextObject("{=!}bandit battle", null));
			}
			return explainedNumber;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00014950 File Offset: 0x00012B50
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties)
		{
			MBReadOnlyList<KeyValuePair<MapEventParty, float>> lootGoldChances = base.GetLootGoldChances(winnerParties);
			bool flag = !Hero.MainHero.IsEnlisted();
			MBReadOnlyList<KeyValuePair<MapEventParty, float>> mbreadOnlyList;
			if (flag)
			{
				mbreadOnlyList = lootGoldChances;
			}
			else
			{
				MBReadOnlyList<KeyValuePair<MapEventParty, float>> mbreadOnlyList2 = new MBReadOnlyList<KeyValuePair<MapEventParty, float>>();
				float num = 0f;
				foreach (KeyValuePair<MapEventParty, float> keyValuePair in lootGoldChances)
				{
					MapEventParty key = keyValuePair.Key;
					bool flag2 = ((key != null) ? key.Party : null) == PartyBase.MainParty;
					if (!flag2)
					{
						num += keyValuePair.Value;
					}
				}
				bool flag3 = num <= 0f;
				if (flag3)
				{
					mbreadOnlyList = mbreadOnlyList2;
				}
				else
				{
					foreach (KeyValuePair<MapEventParty, float> keyValuePair2 in lootGoldChances)
					{
						MapEventParty key2 = keyValuePair2.Key;
						bool flag4 = ((key2 != null) ? key2.Party : null) == PartyBase.MainParty;
						if (!flag4)
						{
							mbreadOnlyList2.Add(new KeyValuePair<MapEventParty, float>(keyValuePair2.Key, keyValuePair2.Value / num));
						}
					}
					mbreadOnlyList = mbreadOnlyList2;
				}
			}
			return mbreadOnlyList;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00014A94 File Offset: 0x00012C94
		private static bool ShouldReduceBanditBattleInfluence(PartyBase party)
		{
			MapEvent mapEvent = party.MapEvent;
			bool flag = mapEvent.MapEventSettlement != null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				MapEventSide mapEventSide = mapEvent.GetMapEventSide(party.OpponentSide);
				bool flag3 = mapEventSide.Parties.Any((MapEventParty x) => x.Party.LeaderHero != null);
				flag2 = !flag3;
			}
			return flag2;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00014B00 File Offset: 0x00012D00
		public int GetTraitCountForTroops(CharacterObject character, int count, float playerEarnedLootPercentage)
		{
			float dropChanceForMagicalItemTrait = this.GetDropChanceForMagicalItemTrait(character);
			int num = 0;
			bool isHero = character.IsHero;
			int num2;
			if (isHero)
			{
				float randomFloatNormal = MBRandom.RandomFloatNormal;
				bool flag = randomFloatNormal < dropChanceForMagicalItemTrait;
				if (flag)
				{
					num = MBRandom.RandomInt(0, this.MaximumFindableTraitsOnItems());
				}
				num2 = num;
			}
			else
			{
				int num3 = (int)((float)count * (playerEarnedLootPercentage / 100f));
				for (int i = 0; i < num3; i++)
				{
					float num4 = MBRandom.RandomFloatRanged(0f, 1f);
					bool flag2 = num4 < dropChanceForMagicalItemTrait;
					if (flag2)
					{
						num++;
					}
				}
				num2 = Mathf.Clamp(num, 0, this.MaximumFindableTraitsOnItems());
			}
			return num2;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00014BA4 File Offset: 0x00012DA4
		public string GetNameModifierForTraits(int traitAmount)
		{
			return TORTextHelper.GetText("tor_magical_items_trait_rarity", traitAmount.ToString(), "Magical", false);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00014BD0 File Offset: 0x00012DD0
		public int MaximumFindableTraitsOnItems()
		{
			return 3;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00014BE4 File Offset: 0x00012DE4
		private float GetDropChanceForTroop(CharacterObject troop)
		{
			float num = 0f;
			bool flag = troop.Occupation == Occupation.Bandit;
			float num2;
			if (flag)
			{
				num2 = 0.0001f;
			}
			else
			{
				bool flag2 = troop.IsEliteTroop();
				if (flag2)
				{
					num = 0.0005f;
				}
				bool isHero = troop.IsHero;
				if (isHero)
				{
					num = 0.2f;
				}
				num += (float)troop.Level * 0.0005f;
				num2 = num;
			}
			return num2;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00014C4C File Offset: 0x00012E4C
		private float GetDropChanceForMagicalItemTrait(CharacterObject troop)
		{
			float num = 0f;
			bool flag = troop.Occupation == Occupation.Bandit;
			float num2;
			if (flag)
			{
				num2 = 0.0005f;
			}
			else
			{
				bool flag2 = troop.IsEliteTroop();
				if (flag2)
				{
					num = 0.05f;
				}
				bool isHero = troop.IsHero;
				if (isHero)
				{
					num = 0.25f;
				}
				num += (float)troop.Level * 0.0005f;
				num2 = num;
			}
			return num2;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00014CB4 File Offset: 0x00012EB4
		public int CalculateMeatFromBattle(MapEvent mapEvent)
		{
			int num = 0;
			MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
			foreach (MapEventParty mapEventParty in mbreadOnlyList)
			{
				IEnumerable<FlattenedTroopRosterElement> enumerable = mapEventParty.Troops.Where((FlattenedTroopRosterElement x) => x.IsKilled);
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in enumerable)
				{
					bool flag = flattenedTroopRosterElement.Troop.IsUndead();
					if (!flag)
					{
						bool flag2 = flattenedTroopRosterElement.Troop.IsLargeTarget();
						if (flag2)
						{
							num += 5;
						}
						else
						{
							bool flag3 = flattenedTroopRosterElement.Troop.IsBeastman();
							if (flag3)
							{
								num += 2;
							}
							else
							{
								num++;
							}
						}
					}
				}
			}
			float num2 = MBRandom.RandomFloatRanged(0.15f, 0.35f);
			return (int)((float)num * num2);
		}
	}
}
