using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CustomEvents
{
	// Token: 0x020001FC RID: 508
	public class CustomEventsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001116 RID: 4374 RVA: 0x0009DBD0 File Offset: 0x0009BDD0
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTick));
			TORCampaignEvents.Instance.ChaosUprisingStarted += this.OnChaosUprisingStarted;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0009DC40 File Offset: 0x0009BE40
		private void OnChaosUprisingStarted(object sender, ChaosUprisingStartedEventArgs e)
		{
			bool flag = e.Settlement.OwnerClan == Clan.PlayerClan;
			if (flag)
			{
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
			}
			TextObject textObject = TORTextHelper.GetTextObject("tor_chaos_rebellion_text", "Chaos corruption reaches a critical level in {SETTLEMENT_NAME} and rebellion breaks out.", false);
			textObject.SetTextVariable("SETTLEMENT_NAME", e.Settlement.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0009DCAC File Offset: 0x0009BEAC
		private void WeeklyTick()
		{
			int daysInWeek = Campaign.Current.Models.CampaignTimeModel.DaysInWeek;
			int calendarNormalizedCooldownHours = CustomEventsCampaignBehavior.GetCalendarNormalizedCooldownHours(CampaignTime.HoursInDay * CampaignTime.DaysInYear);
			int num = (int)(CampaignTime.Now.ToHours / (double)calendarNormalizedCooldownHours);
			bool flag = CampaignTime.Now.GetDayOfYear <= daysInWeek && this._lastTriggeredMorrsliebCycleIndex != num;
			if (flag)
			{
				InkStoryManager.OpenStory("MorrsliebWaxes", null);
				this._lastTriggeredMorrsliebCycleIndex = num;
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0009DD2C File Offset: 0x0009BF2C
		private static int GetCalendarNormalizedCooldownHours(int normalModeCooldownHours)
		{
			bool flag = Campaign.Current.Options.AccelerationMode != GameAccelerationMode.Fast;
			int num;
			if (flag)
			{
				num = normalModeCooldownHours;
			}
			else
			{
				CampaignTimeModel campaignTimeModel = Campaign.Current.Models.CampaignTimeModel;
				float num2 = 7f / (float)campaignTimeModel.DaysInWeek * (3f / (float)campaignTimeModel.WeeksInSeason);
				num = MathF.Round((float)normalModeCooldownHours * num2);
			}
			return num;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0009DD94 File Offset: 0x0009BF94
		private void OnSessionStart(CampaignGameStarter starter)
		{
			this._events.Clear();
			using (IEnumerator<InkStory> enumerator = InkStoryManager.AllStories.Where((InkStory x) => !x.IsDevelopmentVersion && x.Frequency != CustomEventFrequency.Invalid && x.Frequency != CustomEventFrequency.Special).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					InkStory item = enumerator.Current;
					this._events.Add(new CustomEvent(item.StringId, item.Frequency, item.Cooldown, new Func<bool>(this.StandardMovingCheck), delegate
					{
						InkStoryManager.OpenStory(item.StringId, null);
					}));
				}
			}
			this._events.Add(new CustomEvent("Duel", CustomEventFrequency.Uncommon, 900, () => this.StandardMovingCheck() && !Hero.MainHero.HasAttribute("DefeatedVittorio") && Hero.MainHero.Culture.StringId != "aserai", delegate
			{
				InkStoryManager.OpenStory("Duel", null);
			}));
			this._events.Add(new CustomEvent("CampFireLearning", CustomEventFrequency.Abundant, 300, () => this.StandardMovingCheck() && CampaignTime.Now.IsNightTime, delegate
			{
				InkStoryManager.OpenStory("CampFireLearning", null);
			}));
			bool flag = !TORConfig.DisableMinstrelEvent;
			if (flag)
			{
				this._events.Add(new CustomEvent("Minstrel", CustomEventFrequency.Common, 1000, delegate
				{
					bool flag2;
					if (this.StandardMovingCheck() && !CampaignTime.Now.IsNightTime)
					{
						Settlement settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 100f, (Settlement x) => x.IsTown);
						flag2 = ((settlement != null) ? settlement.Culture.StringId : null) == "vlandia";
					}
					else
					{
						flag2 = false;
					}
					return flag2;
				}, delegate
				{
					InkStoryManager.OpenStory("Minstrel", null);
				}));
			}
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0009DF48 File Offset: 0x0009C148
		private bool StandardMovingCheck()
		{
			return MobileParty.MainParty.IsMoving && MobileParty.MainParty.Army == null && !Hero.MainHero.IsPrisoner && MobileParty.MainParty.MemberRoster.TotalManCount > 10 && MobileParty.MainParty.CurrentSettlement == null && MobileParty.MainParty.BesiegedSettlement == null;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0009DFB0 File Offset: 0x0009C1B0
		private void HourlyTick()
		{
			bool flag = !this._triggerTimes.ContainsKey("Global");
			if (flag)
			{
				this._triggerTimes.Add("Global", 9999.0);
			}
			CustomEventFrequency chosenFrequency;
			bool flag2 = this.GetRandomFrequency(out chosenFrequency) && this.HasCooldownExpired();
			if (flag2)
			{
				CustomEvent customEvent = this._events.GetRandomElementWithPredicate((CustomEvent x) => x.Frequency == chosenFrequency && x.DoesConditionHold() && x.StringId != InkStoryManager.LastStoryId && !this._triggerTimes.ContainsKey(x.StringId));
				bool flag3 = customEvent == null;
				if (flag3)
				{
					customEvent = this._events.GetRandomElementWithPredicate((CustomEvent x) => x.Frequency == chosenFrequency && x.DoesConditionHold() && CustomEventsCampaignBehavior.GetCalendarNormalizedCooldownHours(x.Cooldown) < this.GetElapsedTimeSinceLastTrigger(x));
				}
				bool flag4 = customEvent != null;
				if (flag4)
				{
					customEvent.Trigger();
					bool flag5 = this._triggerTimes.ContainsKey(customEvent.StringId);
					if (flag5)
					{
						this._triggerTimes[customEvent.StringId] = CampaignTime.Now.ToHours;
					}
					else
					{
						this._triggerTimes.Add(customEvent.StringId, CampaignTime.Now.ToHours);
					}
					this._triggerTimes["Global"] = CampaignTime.Now.ToHours;
				}
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0009E0E4 File Offset: 0x0009C2E4
		private int GetElapsedTimeSinceLastTrigger(CustomEvent x)
		{
			bool flag = this._triggerTimes.ContainsKey(x.StringId);
			int num;
			if (flag)
			{
				num = (int)(CampaignTime.Now.ToHours - this._triggerTimes[x.StringId]);
			}
			else
			{
				num = 999;
			}
			return num;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0009E134 File Offset: 0x0009C334
		private bool HasCooldownExpired()
		{
			return CampaignTime.Now.ToHours - this._triggerTimes["Global"] > (double)CustomEventsCampaignBehavior.GetCalendarNormalizedCooldownHours(168);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0009E16C File Offset: 0x0009C36C
		private bool GetRandomFrequency(out CustomEventFrequency chosenFrequency)
		{
			float num = (float)(MBRandom.RandomInt(0, 1000) / 10);
			chosenFrequency = CustomEventFrequency.Invalid;
			bool flag = num > 7f;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = num < 0.5f;
				if (flag3)
				{
					chosenFrequency = CustomEventFrequency.Rare;
				}
				else
				{
					bool flag4 = num < 1f;
					if (flag4)
					{
						chosenFrequency = CustomEventFrequency.Special;
					}
					else
					{
						bool flag5 = num < 3f;
						if (flag5)
						{
							chosenFrequency = CustomEventFrequency.Uncommon;
						}
						else
						{
							bool flag6 = num < 5f;
							if (flag6)
							{
								chosenFrequency = CustomEventFrequency.Common;
							}
							else
							{
								bool flag7 = num <= 7f;
								if (flag7)
								{
									chosenFrequency = CustomEventFrequency.Abundant;
								}
							}
						}
					}
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0009E200 File Offset: 0x0009C400
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, double>>("_triggerTimes", ref this._triggerTimes);
			dataStore.SyncData<int>("_lastTriggeredMorrsliebCycleIndex", ref this._lastTriggeredMorrsliebCycleIndex);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0009E228 File Offset: 0x0009C428
		~CustomEventsCampaignBehavior()
		{
			TORCampaignEvents.Instance.ChaosUprisingStarted -= this.OnChaosUprisingStarted;
		}

		// Token: 0x04000A10 RID: 2576
		private const float RareChance = 0.5f;

		// Token: 0x04000A11 RID: 2577
		private const float SpecialChance = 1f;

		// Token: 0x04000A12 RID: 2578
		private const float UncommonChance = 3f;

		// Token: 0x04000A13 RID: 2579
		private const float CommonChance = 5f;

		// Token: 0x04000A14 RID: 2580
		private const float AbundantChance = 7f;

		// Token: 0x04000A15 RID: 2581
		private const int CoolDown = 168;

		// Token: 0x04000A16 RID: 2582
		private int _lastTriggeredMorrsliebCycleIndex = -1;

		// Token: 0x04000A17 RID: 2583
		private List<CustomEvent> _events = new List<CustomEvent>();

		// Token: 0x04000A18 RID: 2584
		private Dictionary<string, double> _triggerTimes = new Dictionary<string, double>();
	}
}
