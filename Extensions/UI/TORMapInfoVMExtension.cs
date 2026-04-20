using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000193 RID: 403
	[ViewModelExtension(typeof(MapInfoVM), "Refresh")]
	public class TORMapInfoVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BB9 RID: 3001 RVA: 0x0006F7A4 File Offset: 0x0006D9A4
		public TORMapInfoVMExtension(ViewModel vm)
			: base(vm)
		{
			this._windsInfo = new MapInfoItemVM("winds", new Func<List<TooltipProperty>>(this.GetWindsHintText));
			this._artilleryInfo = new MapInfoItemVM("artillery", new Func<List<TooltipProperty>>(this.GetArtilleryHintText));
			this._resourceInfo = new MapInfoItemVM("resources", new Func<List<TooltipProperty>>(this.GetCultureResourceHintText));
			this._blessingInfo = new MapInfoItemVM("blessing", new Func<List<TooltipProperty>>(this.GetBlessingHintText));
			this._partySpeedInfo = new MapInfoItemVM("speed", new Func<List<TooltipProperty>>(this.GetPartySpeedHintText));
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0006F87C File Offset: 0x0006DA7C
		private List<TooltipProperty> GetCultureResourceHintText()
		{
			Hero mainHero = Hero.MainHero;
			CustomResource cultureSpecificCustomResource = mainHero.GetCultureSpecificCustomResource();
			string text = cultureSpecificCustomResource.Name.ToString();
			string text2 = mainHero.GetCustomResourceValue(cultureSpecificCustomResource.StringId).ToString("0");
			string customResourceIconAsText = cultureSpecificCustomResource.GetCustomResourceIconAsText(false);
			string text3 = cultureSpecificCustomResource.Description.ToString();
			TORCustomResourceModel customResourceModel = Campaign.Current.Models.GetCustomResourceModel();
			bool flag = customResourceModel == null;
			List<TooltipProperty> list;
			if (flag)
			{
				list = new List<TooltipProperty>();
			}
			else
			{
				ExplainedNumber cultureSpecificCustomResourceChange = customResourceModel.GetCultureSpecificCustomResourceChange(mainHero, cultureSpecificCustomResource.StringId);
				List<TooltipProperty> customTooltipDescription = cultureSpecificCustomResource.GetCustomTooltipDescription();
				TooltipProperty tooltipProperty = new TooltipProperty(text, text2 + customResourceIconAsText, 0, false, TooltipProperty.TooltipPropertyFlags.Title);
				TooltipProperty tooltipProperty2 = new TooltipProperty("", text3, 0, false, TooltipProperty.TooltipPropertyFlags.MultiLine);
				List<TooltipProperty> list2 = customTooltipDescription;
				List<TooltipProperty> list3 = new List<TooltipProperty>(2 + list2.Count);
				list3.Add(tooltipProperty);
				list3.Add(tooltipProperty2);
				list3.AddRange(list2);
				List<TooltipProperty> list4 = list3;
				bool flag2 = cultureSpecificCustomResourceChange.GetLines().Any<ValueTuple<string, float>>();
				if (flag2)
				{
					list4.Add(new TooltipProperty("Daily Change", "", 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
				}
				foreach (ValueTuple<string, float> valueTuple in cultureSpecificCustomResourceChange.GetLines())
				{
					bool flag3 = !valueTuple.Item2.ApproximatelyEqualsTo(0f, 1E-05f);
					if (flag3)
					{
						List<TooltipProperty> list5 = list4;
						string item = valueTuple.Item1;
						float item2 = valueTuple.Item2;
						list5.Add(new TooltipProperty(item, item2.ToString("+#;-#;0"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
				}
				list = list4;
			}
			return list;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0006FA38 File Offset: 0x0006DC38
		private List<TooltipProperty> GetArtilleryHintText()
		{
			string text = TORTextHelper.GetText("tor_ui_artillery_title", "Artillery", false);
			string text2 = TORTextHelper.GetText("tor_ui_artillery_amount", "Current Artillery Pieces in Inventory:", false);
			string text3 = TORTextHelper.GetText("tor_ui_artillery_max_deployable", "Maximum Deployable Artillery Pieces:", false);
			return new List<TooltipProperty>(3)
			{
				new TooltipProperty(text, this._maxArtillery.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.Title),
				new TooltipProperty(text2, this._currentArtilleryItems.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None),
				new TooltipProperty(text3, this._maxArtillery.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None)
			};
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0006FADC File Offset: 0x0006DCDC
		private List<TooltipProperty> GetWindsHintText()
		{
			string text = TORTextHelper.GetText("tor_ui_winds_of_magic_title", "Winds of Magic", false);
			string text2 = TORTextHelper.GetText("tor_ui_winds_of_magic_maximum", "Maximum:", false);
			string text3 = TORTextHelper.GetText("tor_ui_winds_of_magic_recharge_rate", "Recharge Rate:", false);
			return new List<TooltipProperty>
			{
				new TooltipProperty(text, this._windsOfMagic.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.Title),
				new TooltipProperty(text2, this._maxWinds.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None),
				new TooltipProperty(text3, string.Format("{0:0.00}", this._windRechargeRate), 0, false, TooltipProperty.TooltipPropertyFlags.None)
			};
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0006FB8C File Offset: 0x0006DD8C
		private List<TooltipProperty> GetBlessingHintText()
		{
			string text = TORTextHelper.GetText("tor_ui_blessing_title", "Blessing: ", false);
			string text2 = TORTextHelper.GetText("tor_ui_blessing_duration", "Duration:", false);
			string text3 = TORTextHelper.GetText("tor_ui_blessing_effect", "Effect:", false);
			List<TooltipProperty> list = new List<TooltipProperty>();
			bool flag = Hero.MainHero.PartyBelongedTo == null;
			List<TooltipProperty> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
				bool flag2 = extendedInfo != null;
				if (flag2)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_ui_devotion", "Devotion", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.Title));
					bool flag3 = extendedInfo.ReligionDevotionLevels.Count > 0;
					if (flag3)
					{
						using (IEnumerator<KeyValuePair<string, int>> enumerator = (from x in extendedInfo.ReligionDevotionLevels
							where x.Value > 0
							orderby x.Value descending
							select x).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, int> entry = enumerator.Current;
								ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == entry.Key);
								bool flag4 = religionObject == null;
								if (!flag4)
								{
									TextObject textObject;
									string text4 = (GameTexts.TryGetText("tor_religion_name_of_god", out textObject, religionObject.StringId) ? textObject.ToString() : religionObject.DeityName.ToString());
									DevotionLevel devotionLevelForReligion = Hero.MainHero.GetDevotionLevelForReligion(religionObject);
									TextObject textObject2;
									string text5 = (GameTexts.TryGetText("tor_religion_devotionlevel", out textObject2, devotionLevelForReligion.ToString()) ? textObject2.ToString() : devotionLevelForReligion.ToString());
									string text6 = (Game.Current.CheatMode ? string.Format("{0} ({1})", text5, entry.Value) : text5);
									list.Add(new TooltipProperty(text4, text6, 0, false, TooltipProperty.TooltipPropertyFlags.None));
								}
							}
						}
					}
					else
					{
						list.Add(new TooltipProperty(TORTextHelper.GetText("tor_ui_no_devotion", "No devotion", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
					list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
				MobilePartyExtendedInfo partyInfo = Hero.MainHero.PartyBelongedTo.GetPartyInfo();
				string blessing = partyInfo.CurrentBlessingStringId;
				bool flag5 = blessing == null;
				if (flag5)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_ui_active_blessing", "Active Blessing", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.Title));
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_ui_no_blessing", "No active blessing", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
					bool flag6 = Hero.MainHero.IsVampire();
					if (flag6)
					{
						list.Add(new TooltipProperty("You are a vampire, you are your own god", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
					list2 = list;
				}
				else
				{
					ReligionObject religionObject2 = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == blessing);
					bool flag7 = religionObject2 == null;
					if (flag7)
					{
						list2 = list;
					}
					else
					{
						TextObject textObject3 = GameTexts.FindText("tor_religion_blessing_effect_description", religionObject2.StringId);
						int currentBlessingRemainingDuration = partyInfo.CurrentBlessingRemainingDuration;
						TextObject textObject4 = GameTexts.FindText("tor_religion_blessing_name", religionObject2.StringId);
						list.Add(new TooltipProperty(text, new Func<string>(textObject4.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.Title));
						this._remainingBlessingTime = this.GetBlessingTimeInDays(currentBlessingRemainingDuration);
						string text7 = this._remainingBlessingTime + " days";
						list.Add(new TooltipProperty(text2, text7, 0, false, TooltipProperty.TooltipPropertyFlags.None));
						bool flag8 = textObject3 != null;
						if (flag8)
						{
							list.Add(new TooltipProperty(text3, new Func<string>(textObject3.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.MultiLine));
						}
						list2 = list;
					}
				}
			}
			return list2;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0006FFB4 File Offset: 0x0006E1B4
		private void ReplaceSpeedInfoItemIfNeeded(MapInfoVM mapInfoVm)
		{
			MapInfoItemVM mapInfoItemVM = (MapInfoItemVM)TORMapInfoVMExtension.SpeedInfoField.GetValue(mapInfoVm);
			bool flag = mapInfoItemVM == this._partySpeedInfo;
			if (!flag)
			{
				bool flag2 = mapInfoItemVM != null;
				if (flag2)
				{
					this._partySpeedInfo.Value = mapInfoItemVM.Value;
					this._partySpeedInfo.VisualId = mapInfoItemVM.VisualId;
				}
				for (int i = 0; i < mapInfoVm.PrimaryInfoItems.Count; i++)
				{
					MapInfoItemVM mapInfoItemVM2 = mapInfoVm.PrimaryInfoItems[i];
					bool flag3 = mapInfoItemVM2.ItemId == "speed" && mapInfoItemVM2 != this._partySpeedInfo;
					if (flag3)
					{
						mapInfoVm.PrimaryInfoItems.RemoveAt(i);
						mapInfoVm.PrimaryInfoItems.Insert(i, this._partySpeedInfo);
						break;
					}
				}
				TORMapInfoVMExtension.SpeedInfoField.SetValue(mapInfoVm, this._partySpeedInfo);
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000700A0 File Offset: 0x0006E2A0
		private static string FormatSignedSpeedNumber(float value)
		{
			return value.ToString("+0.##;-0.##;0.##", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000700C4 File Offset: 0x0006E2C4
		private List<TooltipProperty> GetPartySpeedHintText()
		{
			Army army = MobileParty.MainParty.Army;
			MobileParty mobileParty = ((army != null) ? army.LeaderParty : null) ?? MobileParty.MainParty;
			float num = ((mobileParty.IsActive && mobileParty.CurrentNavigationFace.IsValid()) ? mobileParty.Speed : 0f);
			float num2 = MathF.Round(num, 1);
			PartySpeedModel partySpeedCalculatingModel = Campaign.Current.Models.PartySpeedCalculatingModel;
			ExplainedNumber explainedNumber = partySpeedCalculatingModel.CalculateBaseSpeed(mobileParty, true, 0, 0);
			ExplainedNumber explainedNumber2 = partySpeedCalculatingModel.CalculateFinalSpeed(mobileParty, explainedNumber);
			List<TooltipProperty> list = new List<TooltipProperty>(1)
			{
				new TooltipProperty("Party Speed", num2.ToString("0.0", CultureInfo.InvariantCulture), 0, false, TooltipProperty.TooltipPropertyFlags.Title)
			};
			foreach (ValueTuple<string, float> valueTuple in explainedNumber2.GetLines())
			{
				bool flag = !valueTuple.Item2.ApproximatelyEqualsTo(0f, 1E-05f);
				if (flag)
				{
					list.Add(new TooltipProperty(valueTuple.Item1, TORMapInfoVMExtension.FormatSignedSpeedNumber(valueTuple.Item2), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			list.Add(new TooltipProperty("Total", num2.ToString("0.0", CultureInfo.InvariantCulture), 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
			return list;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00070238 File Offset: 0x0006E438
		public override void RefreshValues()
		{
			base.RefreshValues();
			MapInfoVM mapInfoVM = (MapInfoVM)this._vm;
			this.ReplaceSpeedInfoItemIfNeeded(mapInfoVM);
			bool flag = this._hasBaseVMBeenInitialized && !this._haveInfoItemsBeenAdded;
			if (flag)
			{
				(this._vm as MapInfoVM).SecondaryInfoItems.Add(this._windsInfo);
				(this._vm as MapInfoVM).SecondaryInfoItems.Add(this._artilleryInfo);
				(this._vm as MapInfoVM).SecondaryInfoItems.Add(this._resourceInfo);
				(this._vm as MapInfoVM).SecondaryInfoItems.Add(this._blessingInfo);
				this._haveInfoItemsBeenAdded = true;
			}
			long timestamp = Stopwatch.GetTimestamp();
			bool flag2 = this._lastRefreshTimestamp != 0L && timestamp - this._lastRefreshTimestamp <= TORMapInfoVMExtension.MapInfoRefreshThrottleTicks;
			if (!flag2)
			{
				this._lastRefreshTimestamp = timestamp;
				HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
				this._windsOfMagic = (int)extendedInfo.GetCustomResourceValue("WindsOfMagic");
				this._maxWinds = (int)extendedInfo.MaxWindsOfMagic;
				this._windRechargeRate = extendedInfo.WindsOfMagicRechargeRate;
				this._windsInfo.HasWarning = this._windsOfMagic < 0;
				this._windsInfo.Value = this._windsOfMagic.ToString();
				this._windsInfo.IntValue = this._windsOfMagic;
				this._maxArtillery = MobileParty.MainParty.GetMaxNumberOfArtillery();
				this._currentArtilleryItems = MobileParty.MainParty.GetArtilleryItems().Count;
				this._artilleryInfo.HasWarning = false;
				this._artilleryInfo.Value = this._maxArtillery.ToString();
				this._artilleryInfo.IntValue = this._maxArtillery;
				float cultureSpecificCustomResourceValue = Hero.MainHero.GetCultureSpecificCustomResourceValue();
				this._resourceInfo.HasWarning = cultureSpecificCustomResourceValue < 0f;
				this._resourceInfo.Value = ((int)cultureSpecificCustomResourceValue).ToString();
				this._resourceInfo.IntValue = (int)cultureSpecificCustomResourceValue;
				MobilePartyExtendedInfo partyInfo = MobileParty.MainParty.GetPartyInfo();
				bool flag3 = partyInfo != null;
				if (flag3)
				{
					this._remainingBlessingTime = this.GetBlessingTimeInDays(partyInfo.CurrentBlessingRemainingDuration);
					string currentBlessingStringId = partyInfo.CurrentBlessingStringId;
					bool flag4 = currentBlessingStringId == null;
					if (flag4)
					{
						this._blessingInfo.Value = "-";
					}
					else
					{
						this._blessingInfo.Value = this._remainingBlessingTime;
					}
				}
				else
				{
					this._blessingInfo.Value = "-";
				}
				this._hasBaseVMBeenInitialized = true;
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000704C0 File Offset: 0x0006E6C0
		private string GetBlessingTimeInDays(int blessingHours)
		{
			return string.Format("{0:0.0}", (float)blessingHours / (float)CampaignTime.HoursInDay);
		}

		// Token: 0x04000842 RID: 2114
		private int _windsOfMagic = 0;

		// Token: 0x04000843 RID: 2115
		private float _windRechargeRate = 0f;

		// Token: 0x04000844 RID: 2116
		private int _maxWinds = 0;

		// Token: 0x04000845 RID: 2117
		private int _maxArtillery = 0;

		// Token: 0x04000846 RID: 2118
		private int _currentArtilleryItems = 0;

		// Token: 0x04000847 RID: 2119
		private string _remainingBlessingTime;

		// Token: 0x04000848 RID: 2120
		private bool _hasBaseVMBeenInitialized = false;

		// Token: 0x04000849 RID: 2121
		private bool _haveInfoItemsBeenAdded = false;

		// Token: 0x0400084A RID: 2122
		private const double MAP_INFO_REFRESH_THROTTLE_SECONDS = 0.2;

		// Token: 0x0400084B RID: 2123
		private static readonly long MapInfoRefreshThrottleTicks = (long)((double)Stopwatch.Frequency * 0.2);

		// Token: 0x0400084C RID: 2124
		private long _lastRefreshTimestamp;

		// Token: 0x0400084D RID: 2125
		private static readonly FieldInfo SpeedInfoField = typeof(MapInfoVM).GetField("_speedInfo", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400084E RID: 2126
		private MapInfoItemVM _windsInfo;

		// Token: 0x0400084F RID: 2127
		private MapInfoItemVM _artilleryInfo;

		// Token: 0x04000850 RID: 2128
		private MapInfoItemVM _resourceInfo;

		// Token: 0x04000851 RID: 2129
		private MapInfoItemVM _blessingInfo;

		// Token: 0x04000852 RID: 2130
		private MapInfoItemVM _partySpeedInfo;
	}
}
