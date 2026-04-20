using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A9 RID: 425
	public class TORPartyUpgraderCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x00076300 File Offset: 0x00074500
		public override void RegisterEvents()
		{
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyGarrisonUpgrade));
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.CalculateTemplateDataOnLoad));
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00076370 File Offset: 0x00074570
		private void CalculateTemplateDataOnLoad(CampaignGameStarter starter)
		{
			IEnumerable<BasicCultureObject> enumerable = MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>().WhereQ((BasicCultureObject x) => !x.IsBandit);
			foreach (BasicCultureObject basicCultureObject in enumerable)
			{
				Tuple<int, List<PartyTemplateStack>> tuple;
				bool flag = TORPartyUpgraderCampaignBehavior._cultureTemplateData.TryGetValue(basicCultureObject.StringId, out tuple);
				if (!flag)
				{
					CultureObject cultureObject = basicCultureObject as CultureObject;
					PartyTemplateObject defaultPartyTemplate = cultureObject.DefaultPartyTemplate;
					MBList<PartyTemplateStack> mblist = ((defaultPartyTemplate != null) ? defaultPartyTemplate.Stacks : null);
					bool flag2 = mblist == null;
					if (!flag2)
					{
						List<PartyTemplateStack> list = (from highFirst in mblist.WhereQ((PartyTemplateStack tier) => tier.Character.Level > this._cutoffLevel)
							orderby highFirst.Character.Level descending
							select highFirst).ToList<PartyTemplateStack>();
						int num = mblist.Sum((PartyTemplateStack x) => x.MaxValue);
						TORPartyUpgraderCampaignBehavior._cultureTemplateData.Add(basicCultureObject.StringId, new Tuple<int, List<PartyTemplateStack>>(num, list));
					}
				}
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x000764B4 File Offset: 0x000746B4
		private void WeeklyGarrisonUpgrade()
		{
			foreach (Town town in Town.AllFiefs.Where((Town x) => !x.IsUnderSiege))
			{
				MobileParty garrisonParty = town.GarrisonParty;
				bool flag = garrisonParty != null && garrisonParty.MapEvent == null;
				if (flag)
				{
					this.UpgradeReadyTroops(garrisonParty.Party);
				}
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0007654C File Offset: 0x0007474C
		private void MapEventEnded(MapEvent mapEvent)
		{
			foreach (PartyBase partyBase in mapEvent.InvolvedParties)
			{
				bool flag = partyBase.MobileParty == null;
				if (!flag)
				{
					bool flag2 = partyBase.MobileParty == MobileParty.MainParty;
					if (!flag2)
					{
						this.UpgradeReadyTroops(partyBase);
					}
				}
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000765C4 File Offset: 0x000747C4
		private void DailyTickParty(MobileParty party)
		{
			bool flag = party.IsLordParty && party.MapEvent == null && party != MobileParty.MainParty;
			if (flag)
			{
				this.UpgradeReadyTroops(party.Party);
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00076604 File Offset: 0x00074804
		public void UpgradeReadyTroops(PartyBase party)
		{
			bool isActive = party.IsActive;
			if (isActive)
			{
				IOrderedEnumerable<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> orderedEnumerable = from troopArg in this.GetTroopUpgradeList(party)
					orderby troopArg.UpgradeTarget.Level
					select troopArg;
				PartyWageModel partyWageModel = Campaign.Current.Models.PartyWageModel;
				foreach (TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs tortroopUpgradeArgs in orderedEnumerable)
				{
					this.UpgradeTroop(partyWageModel, party, party.MemberRoster.FindIndexOfTroop(tortroopUpgradeArgs.UpgradeSource), tortroopUpgradeArgs);
				}
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x000766B4 File Offset: 0x000748B4
		private List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> GetTroopUpgradeList(PartyBase party)
		{
			List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> list = new List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs>();
			PartyTroopUpgradeModel partyTroopUpgradeModel = Campaign.Current.Models.PartyTroopUpgradeModel;
			TroopRoster memberRoster = party.MemberRoster;
			IEnumerable<TroopRosterElement> enumerable = from t in memberRoster.GetTroopRoster()
				where !t.Character.IsHero && t.Character.UpgradeTargets.Length != 0
				select t into x
				orderby x.Character.Level descending
				select x;
			float num = (float)memberRoster.TotalRegulars;
			MobileParty mobileParty = party.MobileParty;
			PartyTemplateObject partyTemplateObject;
			if (((mobileParty != null) ? mobileParty.ActualClan : null) == null)
			{
				CultureObject culture = party.Culture;
				partyTemplateObject = ((culture != null) ? culture.DefaultPartyTemplate : null);
			}
			else
			{
				partyTemplateObject = party.MobileParty.ActualClan.DefaultPartyTemplate;
			}
			PartyTemplateObject partyTemplateObject2 = partyTemplateObject;
			MBList<PartyTemplateStack> mblist = ((partyTemplateObject2 != null) ? partyTemplateObject2.Stacks : null);
			Dictionary<CharacterObject, float> dictionary = new Dictionary<CharacterObject, float>();
			PartyBase party2 = party;
			Tuple<int, List<PartyTemplateStack>> tuple;
			bool flag = ((party2 != null) ? party2.Culture : null) != null && TORPartyUpgraderCampaignBehavior._cultureTemplateData.TryGetValue(party.Culture.StringId, out tuple) && tuple != null;
			if (flag)
			{
				float num2 = (float)tuple.Item1;
				List<PartyTemplateStack> item = tuple.Item2;
				float num3 = num / num2;
				foreach (PartyTemplateStack partyTemplateStack in item)
				{
					float num4 = (float)partyTemplateStack.MaxValue * num3;
					bool flag2 = memberRoster.GetTroopCount(partyTemplateStack.Character) > 0;
					if (flag2)
					{
						num4 -= (float)memberRoster.GetTroopCount(partyTemplateStack.Character);
					}
					foreach (CharacterObject characterObject in partyTemplateStack.Character.UpgradeTargets)
					{
						float num5;
						bool flag3 = dictionary.TryGetValue(characterObject, out num5);
						if (flag3)
						{
							num4 += num5;
						}
					}
					dictionary.Add(partyTemplateStack.Character, num4);
				}
			}
			Func<CharacterObject, bool> <>9__3;
			foreach (TroopRosterElement troopRosterElement in enumerable)
			{
				CharacterObject upgradingCharacter = troopRosterElement.Character;
				int number = troopRosterElement.Number;
				int healthyCount = number - troopRosterElement.WoundedNumber;
				IEnumerable<CharacterObject> enumerable2 = upgradingCharacter.UpgradeTargets.Where((CharacterObject possibleTarget) => this.BanditPerkAndItemCheck(party, upgradingCharacter, possibleTarget, partyTroopUpgradeModel) && healthyCount > 0);
				bool flag4 = !enumerable2.Any<CharacterObject>();
				if (!flag4)
				{
					IEnumerable<CharacterObject> enumerable3 = enumerable2;
					Func<CharacterObject, bool> func;
					if ((func = <>9__3) == null)
					{
						func = (<>9__3 = (CharacterObject target) => target.Level > this._cutoffLevel);
					}
					bool flag5 = !enumerable3.Where(func).Any<CharacterObject>();
					if (flag5)
					{
						CharacterObject randomElementInefficiently = enumerable2.GetRandomElementInefficiently<CharacterObject>();
						int xpCostForUpgrade = partyTroopUpgradeModel.GetXpCostForUpgrade(party, upgradingCharacter, randomElementInefficiently);
						int xp = troopRosterElement.Xp;
						bool flag6 = xpCostForUpgrade <= xp;
						if (flag6)
						{
							int num6 = xp / xpCostForUpgrade;
							num6 = Math.Min(num6, healthyCount);
							list.Add(new TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs(upgradingCharacter, randomElementInefficiently, num6, (int)partyTroopUpgradeModel.GetGoldCostForUpgrade(party, upgradingCharacter, randomElementInefficiently).ResultNumber, xpCostForUpgrade, 1f));
						}
					}
					else
					{
						List<CharacterObject> list2 = new List<CharacterObject>();
						foreach (CharacterObject characterObject2 in enumerable2)
						{
							float num7;
							bool flag7 = dictionary.TryGetValue(characterObject2, out num7);
							bool flag8 = characterObject2.Level <= this._cutoffLevel || (flag7 && num7 >= 1f) || (!flag7 && (int)(num * this._offTemplateRatio) - memberRoster.GetTroopCount(characterObject2) >= 1);
							if (flag8)
							{
								list2.Add(characterObject2);
							}
						}
						bool flag9 = !list2.Any<CharacterObject>();
						if (!flag9)
						{
							CharacterObject randomElementInefficiently2 = list2.GetRandomElementInefficiently<CharacterObject>();
							int xpCostForUpgrade2 = partyTroopUpgradeModel.GetXpCostForUpgrade(party, upgradingCharacter, randomElementInefficiently2);
							int xp2 = troopRosterElement.Xp;
							bool flag10 = xpCostForUpgrade2 <= xp2;
							if (flag10)
							{
								float num8;
								bool flag11 = dictionary.TryGetValue(randomElementInefficiently2, out num8);
								bool flag12 = randomElementInefficiently2.Level > this._cutoffLevel && !flag11;
								if (flag12)
								{
									num8 = num * this._offTemplateRatio - (float)memberRoster.GetTroopCount(randomElementInefficiently2);
								}
								bool flag13 = num8 != 0f && num8 < 1f;
								if (!flag13)
								{
									int num9 = Math.Min(xp2 / xpCostForUpgrade2, healthyCount);
									bool flag14 = randomElementInefficiently2.Level > this._cutoffLevel;
									if (flag14)
									{
										num9 = Math.Min(num9, (int)num8);
									}
									bool flag15 = num9 < 1;
									if (!flag15)
									{
										bool flag16 = troopRosterElement.Number > 30;
										if (flag16)
										{
											num9 = Math.Min(num9, (int)((double)number * 0.25));
										}
										list.Add(new TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs(upgradingCharacter, randomElementInefficiently2, num9, (int)partyTroopUpgradeModel.GetGoldCostForUpgrade(party, upgradingCharacter, randomElementInefficiently2).ResultNumber, xpCostForUpgrade2, 1f));
									}
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00076CE4 File Offset: 0x00074EE4
		private bool BanditPerkAndItemCheck(PartyBase party, CharacterObject troopCharacter, CharacterObject upgradeTargetCharacter, PartyTroopUpgradeModel partyTroopUpgradeModel)
		{
			return (!party.Culture.IsBandit || upgradeTargetCharacter.Culture.IsBandit) && (troopCharacter.Occupation != Occupation.Bandit || partyTroopUpgradeModel.CanPartyUpgradeTroopToTarget(party, troopCharacter, upgradeTargetCharacter));
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00076D2C File Offset: 0x00074F2C
		private List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> GetPossibleUpgradeTargets(PartyBase party, TroopRosterElement rosterElement)
		{
			PartyWageModel partyWageModel = Campaign.Current.Models.PartyWageModel;
			List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> list = new List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs>();
			CharacterObject character = rosterElement.Character;
			int num = rosterElement.Number - rosterElement.WoundedNumber;
			bool flag = num > 0;
			if (flag)
			{
				PartyTroopUpgradeModel partyTroopUpgradeModel = Campaign.Current.Models.PartyTroopUpgradeModel;
				int i = 0;
				while (i < character.UpgradeTargets.Length)
				{
					CharacterObject characterObject = character.UpgradeTargets[i];
					int upgradeXpCost = character.GetUpgradeXpCost(party, i);
					bool flag2 = upgradeXpCost > 0;
					if (flag2)
					{
						num = MathF.Min(num, rosterElement.Xp / upgradeXpCost);
					}
					int upgradeGoldCost = character.GetUpgradeGoldCost(party, i);
					bool flag3 = upgradeGoldCost > 0 && party.LeaderHero != null && num * upgradeGoldCost > party.LeaderHero.Gold;
					if (!flag3)
					{
						goto IL_00E0;
					}
					num = party.LeaderHero.Gold / upgradeGoldCost;
					bool flag4 = num <= 1;
					if (!flag4)
					{
						goto IL_00E0;
					}
					IL_01E7:
					i++;
					continue;
					IL_00E0:
					bool flag5 = characterObject.Tier > character.Tier && party.MobileParty.HasLimitedWage() && !party.MobileParty.IsWageLimitExceeded() && party.MobileParty.TotalWage + num * (partyWageModel.GetCharacterWage(characterObject) - partyWageModel.GetCharacterWage(character)) > party.MobileParty.PaymentLimit;
					if (flag5)
					{
						num = (party.MobileParty.PaymentLimit - party.MobileParty.TotalWage) / (partyWageModel.GetCharacterWage(characterObject) - partyWageModel.GetCharacterWage(character));
						bool flag6 = num <= 1;
						if (flag6)
						{
							goto IL_01E7;
						}
					}
					bool flag7 = (!party.Culture.IsBandit || characterObject.Culture.IsBandit) && (character.Occupation != Occupation.Bandit || partyTroopUpgradeModel.CanPartyUpgradeTroopToTarget(party, character, characterObject));
					if (flag7)
					{
						float upgradeChanceForTroopUpgrade = Campaign.Current.Models.PartyTroopUpgradeModel.GetUpgradeChanceForTroopUpgrade(party, character, i);
						list.Add(new TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs(character, characterObject, num, upgradeGoldCost, upgradeXpCost, upgradeChanceForTroopUpgrade));
					}
					goto IL_01E7;
				}
			}
			return list;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00076F44 File Offset: 0x00075144
		private TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs SelectPossibleUpgrade(List<TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs> possibleUpgrades)
		{
			TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs tortroopUpgradeArgs = possibleUpgrades[0];
			bool flag = possibleUpgrades.Count > 1;
			if (flag)
			{
				float num = 0f;
				foreach (TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs tortroopUpgradeArgs2 in possibleUpgrades)
				{
					num += tortroopUpgradeArgs2.UpgradeChance;
				}
				float num2 = num * MBRandom.RandomFloat;
				foreach (TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs tortroopUpgradeArgs3 in possibleUpgrades)
				{
					num2 -= tortroopUpgradeArgs3.UpgradeChance;
					bool flag2 = num2 <= 0f;
					if (flag2)
					{
						tortroopUpgradeArgs = tortroopUpgradeArgs3;
						break;
					}
				}
			}
			return tortroopUpgradeArgs;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00077028 File Offset: 0x00075228
		private void UpgradeTroop(PartyWageModel partyWageModel, PartyBase party, int rosterIndex, TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs upgradeArgs)
		{
			TroopRoster memberRoster = party.MemberRoster;
			CharacterObject upgradeSource = upgradeArgs.UpgradeSource;
			CharacterObject upgradeTarget = upgradeArgs.UpgradeTarget;
			int num = upgradeArgs.PossibleUpgradeCount;
			int totalWage = party.MobileParty.TotalWage;
			bool flag = upgradeTarget.Tier > upgradeSource.Tier && !party.MobileParty.IsWageLimitExceeded() && totalWage + num * (partyWageModel.GetCharacterWage(upgradeTarget) - partyWageModel.GetCharacterWage(upgradeSource)) > party.MobileParty.PaymentLimit;
			if (flag)
			{
				num = (party.MobileParty.PaymentLimit - totalWage) / (partyWageModel.GetCharacterWage(upgradeTarget) - partyWageModel.GetCharacterWage(upgradeSource));
				bool flag2 = num < 1;
				if (flag2)
				{
					return;
				}
			}
			int num2 = upgradeArgs.UpgradeXpCost * num;
			bool flag3 = num2 > 0;
			if (flag3)
			{
				memberRoster.SetElementXp(rosterIndex, memberRoster.GetElementXp(rosterIndex) - num2);
				party.AddMember(upgradeArgs.UpgradeSource, -num, 0);
				party.AddMember(upgradeArgs.UpgradeTarget, num, 0);
				this.ApplyEffects(party, upgradeArgs);
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0007712C File Offset: 0x0007532C
		private void ApplyEffects(PartyBase party, TORPartyUpgraderCampaignBehavior.TORTroopUpgradeArgs upgradeArgs)
		{
			bool flag = party.Owner != null && party.Owner.IsAlive;
			if (flag)
			{
				SkillLevelingManager.OnUpgradeTroops(party, upgradeArgs.UpgradeSource, upgradeArgs.UpgradeTarget, upgradeArgs.PossibleUpgradeCount);
				GiveGoldAction.ApplyBetweenCharacters(party.Owner, null, upgradeArgs.UpgradeGoldCost * upgradeArgs.PossibleUpgradeCount, true);
			}
			else
			{
				bool flag2 = party.LeaderHero != null && party.LeaderHero.IsAlive;
				if (flag2)
				{
					SkillLevelingManager.OnUpgradeTroops(party, upgradeArgs.UpgradeSource, upgradeArgs.UpgradeTarget, upgradeArgs.PossibleUpgradeCount);
					GiveGoldAction.ApplyBetweenCharacters(party.LeaderHero, null, upgradeArgs.UpgradeGoldCost * upgradeArgs.PossibleUpgradeCount, true);
				}
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000771DB File Offset: 0x000753DB
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0400089C RID: 2204
		private float _offTemplateRatio = 0.05f;

		// Token: 0x0400089D RID: 2205
		private int _cutoffLevel = 25;

		// Token: 0x0400089E RID: 2206
		private static Dictionary<string, Tuple<int, List<PartyTemplateStack>>> _cultureTemplateData = new Dictionary<string, Tuple<int, List<PartyTemplateStack>>>();

		// Token: 0x02000489 RID: 1161
		private readonly struct TORTroopUpgradeArgs
		{
			// Token: 0x06002121 RID: 8481 RVA: 0x000EB373 File Offset: 0x000E9573
			public TORTroopUpgradeArgs(CharacterObject upgradeSource, CharacterObject upgradeTarget, int possibleUpgradeCount, int upgradeGoldCost, int upgradeXpCost, float upgradeChance)
			{
				this.UpgradeSource = upgradeSource;
				this.UpgradeTarget = upgradeTarget;
				this.PossibleUpgradeCount = possibleUpgradeCount;
				this.UpgradeGoldCost = upgradeGoldCost;
				this.UpgradeXpCost = upgradeXpCost;
				this.UpgradeChance = upgradeChance;
			}

			// Token: 0x040013FD RID: 5117
			public readonly CharacterObject UpgradeSource;

			// Token: 0x040013FE RID: 5118
			public readonly CharacterObject UpgradeTarget;

			// Token: 0x040013FF RID: 5119
			public readonly int PossibleUpgradeCount;

			// Token: 0x04001400 RID: 5120
			public readonly int UpgradeGoldCost;

			// Token: 0x04001401 RID: 5121
			public readonly int UpgradeXpCost;

			// Token: 0x04001402 RID: 5122
			public readonly float UpgradeChance;
		}
	}
}
