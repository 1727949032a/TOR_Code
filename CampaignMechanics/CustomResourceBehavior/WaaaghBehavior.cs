using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ScreenSystem;
using TOR_Core.CampaignMechanics.WaaaghMeter;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomResourceBehavior
{
	// Token: 0x020001F6 RID: 502
	public class WaaaghBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001008 RID: 4104 RVA: 0x00093ADC File Offset: 0x00091CDC
		public override void RegisterEvents()
		{
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.InitialCombatStrengthCalculation));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.CalculateWaaaghGainFromBattle));
			ScreenManager.OnPushScreenEvent onPushScreenEvent;
			if ((onPushScreenEvent = WaaaghBehavior.<>O.<0>__ScreenManager_OnPushScreen) == null)
			{
				onPushScreenEvent = (WaaaghBehavior.<>O.<0>__ScreenManager_OnPushScreen = new ScreenManager.OnPushScreenEvent(WaaaghBehavior.ScreenManager_OnPushScreen));
			}
			ScreenManager.OnPushScreen -= onPushScreenEvent;
			ScreenManager.OnPushScreenEvent onPushScreenEvent2;
			if ((onPushScreenEvent2 = WaaaghBehavior.<>O.<0>__ScreenManager_OnPushScreen) == null)
			{
				onPushScreenEvent2 = (WaaaghBehavior.<>O.<0>__ScreenManager_OnPushScreen = new ScreenManager.OnPushScreenEvent(WaaaghBehavior.ScreenManager_OnPushScreen));
			}
			ScreenManager.OnPushScreen += onPushScreenEvent2;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x00093B74 File Offset: 0x00091D74
		private static void ScreenManager_OnPushScreen(ScreenBase pushedScreen)
		{
			MapScreen mapScreen = pushedScreen as MapScreen;
			bool flag = mapScreen == null;
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				string text;
				if (mainHero == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = mainHero.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag2 = text != "aserai";
				if (!flag2)
				{
					WaaaghMeterMapView mapView = mapScreen.GetMapView<WaaaghMeterMapView>();
					bool flag3 = mapView == null;
					if (flag3)
					{
						mapScreen.AddMapView<WaaaghMeterMapView>(Array.Empty<object>());
					}
				}
			}
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x00093BE4 File Offset: 0x00091DE4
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

		// Token: 0x0600100B RID: 4107 RVA: 0x00093C54 File Offset: 0x00091E54
		private void CalculateWaaaghGainFromBattle(MapEvent mapEvent)
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			if (!flag)
			{
				bool flag2 = mapEvent == null || !mapEvent.IsPlayerMapEvent;
				if (!flag2)
				{
					bool flag3;
					if (mapEvent.IsRaid)
					{
						Settlement mapEventSettlement = mapEvent.MapEventSettlement;
						if (mapEventSettlement != null && mapEventSettlement.IsVillage && mapEvent.BattleState == BattleState.None && mapEvent.PlayerSide == BattleSideEnum.Attacker)
						{
							flag3 = mapEvent.AttackerSide.TroopCount > 0;
							goto IL_007D;
						}
					}
					flag3 = false;
					IL_007D:
					bool flag4 = flag3;
					if (flag4)
					{
						this.UpdateWaaaghState();
					}
					else
					{
						bool flag5 = mapEvent.WinningSide == mapEvent.PlayerSide;
						bool flag6 = !flag5;
						if (flag6)
						{
							Hero.MainHero.AddCustomResource("Waaagh", -200f);
							this.UpdateWaaaghState();
						}
						else
						{
							float num = this._initialCombatRatio;
							bool flag7 = num <= 0f;
							if (flag7)
							{
								float num2;
								float num3;
								mapEvent.GetStrengthsRelativeToParty(mapEvent.PlayerSide, out num2, out num3);
								bool flag8 = num3 > 0f;
								if (flag8)
								{
									num = num2 / num3;
								}
							}
							float num4;
							float num5;
							float num6;
							float num7;
							float num8;
							mapEvent.GetBattleRewards(PartyBase.MainParty, out num4, out num5, out num6, out num7, out num8);
							double num9 = Math.Max(0.0, (double)num4);
							bool flag9 = false;
							bool isPlayerSimulation = mapEvent.IsPlayerSimulation;
							if (isPlayerSimulation)
							{
								flag9 = true;
							}
							bool flag10 = flag9;
							double num10;
							if (flag10)
							{
								num10 = 0.20000000298023224;
							}
							else
							{
								bool flag11 = num > 2f;
								if (flag11)
								{
									num10 = 0.2;
								}
								else
								{
									bool flag12 = num > 1.5f;
									if (flag12)
									{
										num10 = 0.5;
									}
									else
									{
										bool flag13 = num < 0.8f;
										if (flag13)
										{
											num10 = 2.0;
										}
										else
										{
											num10 = 1.0;
										}
									}
								}
							}
							int num11 = (int)Math.Round(num9 * 10.0 * num10, MidpointRounding.AwayFromZero);
							bool flag14 = num11 != 0;
							if (flag14)
							{
								Hero.MainHero.AddCustomResource("Waaagh", (float)num11);
							}
							this.UpdateWaaaghState();
						}
					}
				}
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00093E60 File Offset: 0x00092060
		private void OnDailyTick()
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			if (!flag)
			{
				Hero.MainHero.AddCustomResource("Waaagh", -5f);
				this.ApplyDailyWaaaghEffects();
				this.UpdateWaaaghState();
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00093EB0 File Offset: 0x000920B0
		private void ApplyDailyWaaaghEffects()
		{
			bool flag = Hero.MainHero.PartyBelongedTo == null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.HasAttribute("Waaagh0");
				if (flag2)
				{
					this.WoundTroopsFromInfighting(0.05f);
				}
				else
				{
					bool flag3 = Hero.MainHero.HasAttribute("Waaagh1");
					if (flag3)
					{
						this.WoundTroopsFromInfighting(0.02f);
					}
				}
				bool flag4 = Hero.MainHero.HasAttribute("Waaagh2");
				if (flag4)
				{
					float num = 0.3f;
					bool flag5 = MBRandom.RandomFloat < num;
					if (flag5)
					{
						this.RecruitRandomGreenskinTroop();
					}
				}
				else
				{
					bool flag6 = Hero.MainHero.HasAttribute("Waaagh3");
					if (flag6)
					{
						float num2 = 0.6f;
						bool flag7 = MBRandom.RandomFloat < num2;
						if (flag7)
						{
							this.RecruitRandomGreenskinTroop();
						}
					}
				}
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00093F84 File Offset: 0x00092184
		private void WoundTroopsFromInfighting(float woundChancePerTroop)
		{
			TroopRoster memberRoster = Hero.MainHero.PartyBelongedTo.MemberRoster;
			MBList<TroopRosterElement> troopRoster = memberRoster.GetTroopRoster();
			for (int i = 0; i < troopRoster.Count; i++)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				int num = troopRosterElement.Number - troopRosterElement.WoundedNumber;
				bool flag = num > 0;
				if (flag)
				{
					int num2 = 0;
					for (int j = 0; j < num; j++)
					{
						bool flag2 = MBRandom.RandomFloat < woundChancePerTroop;
						if (flag2)
						{
							num2++;
						}
					}
					bool flag3 = num2 > 0;
					if (flag3)
					{
						memberRoster.AddToCountsAtIndex(i, 0, num2, 0, true);
					}
				}
			}
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00094038 File Offset: 0x00092238
		private void RecruitRandomGreenskinTroop()
		{
			bool flag = this._troops == null;
			if (flag)
			{
				this._troops = CharacterObject.All.WhereQ((CharacterObject x) => x.Culture.StringId == "aserai" && x.Tier >= 1 && x.Tier <= 3 && x.Occupation == Occupation.Soldier && !x.IsHero && (x.IsGoblin() || x.IsOrc())).ToList<CharacterObject>();
			}
			bool flag2 = this._troops.Count == 0;
			if (!flag2)
			{
				MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
				bool flag3 = partyBelongedTo == null;
				if (!flag3)
				{
					float resultNumber = Campaign.Current.Models.PartySizeLimitModel.GetPartyMemberSizeLimit(partyBelongedTo.Party, false).ResultNumber;
					int totalManCount = partyBelongedTo.MemberRoster.TotalManCount;
					int num = (int)resultNumber - totalManCount;
					bool flag4 = num <= 0;
					if (!flag4)
					{
						CharacterObject randomElement = this._troops.GetRandomElement<CharacterObject>();
						int num2 = MBRandom.RandomInt(1, 4);
						num2 = Math.Min(num2, num);
						bool flag5 = num2 <= 0;
						if (!flag5)
						{
							partyBelongedTo.MemberRoster.AddToCounts(randomElement, num2, false, 0, 0, true, -1);
						}
					}
				}
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0009414C File Offset: 0x0009234C
		private void UpdateWaaaghState()
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			if (!flag)
			{
				float num = Hero.MainHero.GetCustomResourceValue("Waaagh");
				bool flag2 = num > 1000f;
				if (flag2)
				{
					Hero.MainHero.AddCustomResource("Waaagh", (float)(-(float)((int)(num - 1000f))));
					num = 1000f;
				}
				bool flag3 = num < 0f;
				if (flag3)
				{
					Hero.MainHero.AddCustomResource("Waaagh", (float)((int)(-(int)num)));
					num = 0f;
				}
				WaaaghLevel waaaghLevel = WaaaghHelper.GetWaaaghLevelForResource(num);
				bool flag4 = this._previousWaaaghLevel == WaaaghLevel.WAAAGH && waaaghLevel == WaaaghLevel.EreWeGo;
				if (flag4)
				{
					Hero.MainHero.AddCustomResource("Waaagh", (float)(-(float)((int)Hero.MainHero.GetCustomResourceValue("Waaagh"))));
					waaaghLevel = WaaaghLevel.InternalFightin;
				}
				this._previousWaaaghLevel = waaaghLevel;
				Hero.MainHero.RemoveAttribute("Waaagh0");
				Hero.MainHero.RemoveAttribute("Waaagh1");
				Hero.MainHero.RemoveAttribute("Waaagh2");
				Hero.MainHero.RemoveAttribute("Waaagh3");
				switch (waaaghLevel)
				{
				case WaaaghLevel.InternalFightin:
					Hero.MainHero.AddAttribute("Waaagh0");
					break;
				case WaaaghLevel.PettySquabblin:
					Hero.MainHero.AddAttribute("Waaagh1");
					break;
				case WaaaghLevel.EreWeGo:
					Hero.MainHero.AddAttribute("Waaagh2");
					break;
				case WaaaghLevel.WAAAGH:
					Hero.MainHero.AddAttribute("Waaagh3");
					break;
				}
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x000942DC File Offset: 0x000924DC
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040009C1 RID: 2497
		private const float DailyWaaaghDecay = 5f;

		// Token: 0x040009C2 RID: 2498
		private const float MaxWaaagh = 1000f;

		// Token: 0x040009C3 RID: 2499
		private float _initialCombatRatio;

		// Token: 0x040009C4 RID: 2500
		private WaaaghLevel _previousWaaaghLevel = WaaaghLevel.InternalFightin;

		// Token: 0x040009C5 RID: 2501
		private List<CharacterObject> _troops;

		// Token: 0x020004CE RID: 1230
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001533 RID: 5427
			public static ScreenManager.OnPushScreenEvent <0>__ScreenManager_OnPushScreen;
		}
	}
}
