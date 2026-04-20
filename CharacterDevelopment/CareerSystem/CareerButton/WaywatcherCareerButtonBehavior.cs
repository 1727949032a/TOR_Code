using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200016C RID: 364
	public class WaywatcherCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00062D44 File Offset: 0x00060F44
		public override string CareerButtonIcon
		{
			get
			{
				WaywatcherCareerButtonBehavior.ArrowType currentActiveArrowType = this.GetCurrentActiveArrowType(WaywatcherCareerButtonBehavior._setCharacter);
				bool flag = currentActiveArrowType == null;
				string text;
				if (flag)
				{
					text = "winds_icon_45";
				}
				else
				{
					text = this.GetArrowIconAsText(currentActiveArrowType, true);
				}
				return text;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00062D7C File Offset: 0x00060F7C
		public WaywatcherCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			WaywatcherCareerButtonBehavior._allArrows = new List<WaywatcherCareerButtonBehavior.ArrowType>
			{
				new WaywatcherCareerButtonBehavior.ArrowType
				{
					Id = "shift",
					Name = TORTextHelper.GetTextObject("tor_waywatcher_arrow_name", "Swiftshiver", "Swiftshiver Shards", false).ToString(),
					Description = TORTextHelper.GetTextObject("tor_waywatcher_arrow_desc", "Swiftshiver", "adds 15% Magical damage", false).ToString(),
					Effect = "apply_swift_shiver_trait",
					Price = 20,
					Symbol = this._swiftshiverShardsIcon
				},
				new WaywatcherCareerButtonBehavior.ArrowType
				{
					Id = "hagbane",
					Name = TORTextHelper.GetTextObject("tor_waywatcher_arrow_name", "Hagbane", "Hagbane Tipps", false).ToString(),
					Description = TORTextHelper.GetTextObject("tor_waywatcher_arrow_desc", "Hagbane", "adds a 25% chance for 40% movement speed slowdown", false).ToString(),
					Effect = "apply_hagbane_trait",
					Price = 30,
					Symbol = this._hagbaneTippsIcon
				},
				new WaywatcherCareerButtonBehavior.ArrowType
				{
					Id = "starfire",
					Name = TORTextHelper.GetTextObject("tor_waywatcher_arrow_name", "Starfire", "Starfire Shafts", false).ToString(),
					Description = TORTextHelper.GetTextObject("tor_waywatcher_arrow_desc", "Starfire", "Adds a 25% chance for fire damage over time and fire vulnerability", false).ToString(),
					Effect = "apply_starfire_trait",
					Price = 50,
					Symbol = this._starfireShaftsIcon
				}
			};
			MBTextManager.SetTextVariable("SWIFTSHIVERSHARDS_ICON", string.Format("<img src=\"{0}\"/>", this._swiftshiverShardsIcon), false);
			MBTextManager.SetTextVariable("HAGBANETIPPS_ICON", string.Format("<img src=\"{0}\"/>", this._hagbaneTippsIcon), false);
			MBTextManager.SetTextVariable("STARFIRESHAFT_ICON", string.Format("<img src=\"{0}\"/>", this._starfireShaftsIcon), false);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00062F74 File Offset: 0x00061174
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClicked = false)
		{
			WaywatcherCareerButtonBehavior._setCharacter = characterObject;
			List<InquiryElement> list = new List<InquiryElement>();
			for (int i = 0; i < WaywatcherCareerButtonBehavior._allArrows.Count; i++)
			{
				bool flag = !Hero.MainHero.HasUnlockedCareerChoiceTier(i + 1);
				if (flag)
				{
					break;
				}
				WaywatcherCareerButtonBehavior.ArrowType arrowType = WaywatcherCareerButtonBehavior._allArrows[i];
				string arrowIconAsText = this.GetArrowIconAsText(arrowType, false);
				int num = ((Hero.MainHero.Culture.StringId == "battania") ? (arrowType.Price * 3) : arrowType.Price);
				bool flag2 = (float)num > Hero.MainHero.GetCultureSpecificCustomResourceValue();
				if (!flag2)
				{
					list.Add(new InquiryElement(arrowType, new TextObject("{" + arrowIconAsText + "} " + arrowType.Name, null).ToString(), null, true, string.Format("{0}, {1}{2}", arrowType.Description, num, Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false))));
				}
			}
			WaywatcherCareerButtonBehavior.ArrowType currentActiveArrowType = this.GetCurrentActiveArrowType(WaywatcherCareerButtonBehavior._setCharacter);
			bool flag3 = currentActiveArrowType != null;
			if (flag3)
			{
				list.Add(new InquiryElement("remove", "Remove " + currentActiveArrowType.Name, null));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData("Choose special arrows.", "Empower your ranged Unit with a permanent magical effect.", list, true, 1, 1, "Accept", "Cancel", new Action<List<InquiryElement>>(this.OnSelectedOption), new Action<List<InquiryElement>>(this.OnCancel), "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00063103 File Offset: 0x00061303
		private void OnCancel(List<InquiryElement> obj)
		{
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00063108 File Offset: 0x00061308
		private void OnSelectedOption(List<InquiryElement> elements)
		{
			WaywatcherCareerButtonBehavior.ArrowType arrowType = elements[0].Identifier as WaywatcherCareerButtonBehavior.ArrowType;
			bool flag = arrowType == null;
			if (flag)
			{
				bool flag2 = (string)elements[0].Identifier != "remove";
				if (flag2)
				{
					return;
				}
			}
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			WaywatcherCareerButtonBehavior.ArrowType currentActiveArrowType = this.GetCurrentActiveArrowType(WaywatcherCareerButtonBehavior._setCharacter);
			bool flag3 = currentActiveArrowType != null;
			if (flag3)
			{
				partyInfoFor.RemoveTroopAttribute(WaywatcherCareerButtonBehavior._setCharacter.StringId, currentActiveArrowType.Effect);
			}
			bool flag4 = arrowType != null;
			if (flag4)
			{
				partyInfoFor.AddTroopAttribute(WaywatcherCareerButtonBehavior._setCharacter, arrowType.Effect);
				int num = ((Hero.MainHero.Culture.StringId == "battania") ? (arrowType.Price * 3) : arrowType.Price);
				Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num));
			}
			ExtendedInfoManager.Instance.ValidatePartyInfos(MobileParty.MainParty);
			bool flag5 = PartyVMExtension.ViewModelInstance != null;
			if (flag5)
			{
				PartyVMExtension.ViewModelInstance.RefreshValues();
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00063224 File Offset: 0x00061424
		private string GetArrowIconAsText(WaywatcherCareerButtonBehavior.ArrowType arrowType, bool asText = false)
		{
			string text2;
			if (asText)
			{
				string id = arrowType.Id;
				if (!true)
				{
				}
				string text;
				if (!(id == "shift"))
				{
					if (!(id == "hagbane"))
					{
						if (!(id == "starfire"))
						{
							text = "";
						}
						else
						{
							text = this._starfireShaftsIcon;
						}
					}
					else
					{
						text = this._hagbaneTippsIcon;
					}
				}
				else
				{
					text = this._swiftshiverShardsIcon;
				}
				if (!true)
				{
				}
				text2 = text;
			}
			else
			{
				string id2 = arrowType.Id;
				if (!true)
				{
				}
				string text;
				if (!(id2 == "shift"))
				{
					if (!(id2 == "hagbane"))
					{
						if (!(id2 == "starfire"))
						{
							text = "";
						}
						else
						{
							text = "STARFIRESHAFT_ICON";
						}
					}
					else
					{
						text = "HAGBANETIPPS_ICON";
					}
				}
				else
				{
					text = "SWIFTSHIVERSHARDS_ICON";
				}
				if (!true)
				{
				}
				text2 = text;
			}
			return text2;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000632F8 File Offset: 0x000614F8
		private WaywatcherCareerButtonBehavior.ArrowType GetCurrentActiveArrowType(CharacterObject setCharacter)
		{
			bool flag = setCharacter == null;
			WaywatcherCareerButtonBehavior.ArrowType arrowType;
			if (flag)
			{
				arrowType = null;
			}
			else
			{
				MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
				List<string> list;
				bool flag2 = partyInfoFor.TroopAttributes.TryGetValue(setCharacter.StringId, out list);
				if (flag2)
				{
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						return list.Select((string attribute) => WaywatcherCareerButtonBehavior._allArrows.Find((WaywatcherCareerButtonBehavior.ArrowType x) => x.Effect == attribute)).FirstOrDefault((WaywatcherCareerButtonBehavior.ArrowType powerstone) => powerstone != null);
					}
				}
				arrowType = null;
			}
			return arrowType;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000633B0 File Offset: 0x000615B0
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = characterObject.IsHero;
				flag2 = !isHero && !isPrisoner && characterObject.IsElf() && characterObject.IsRanged;
			}
			return flag2;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00063400 File Offset: 0x00061600
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			displayText = TextObject.GetEmpty();
			bool flag = PartyScreenHelper.GetActivePartyState().PartyScreenMode > PartyScreenHelper.PartyScreenMode.Normal;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = characterObject.IsHero;
				if (isHero)
				{
					flag2 = false;
				}
				else if (isPrisoner)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = characterObject.IsElf() && characterObject.IsRanged;
					if (flag3)
					{
						WaywatcherCareerButtonBehavior._setCharacter = characterObject;
						WaywatcherCareerButtonBehavior.ArrowType currentActiveArrowType = this.GetCurrentActiveArrowType(WaywatcherCareerButtonBehavior._setCharacter);
						bool flag4 = currentActiveArrowType != null;
						if (flag4)
						{
							displayText = new TextObject(currentActiveArrowType.Description, null);
						}
						else
						{
							displayText = TORTextHelper.GetTextObject("tor_waywatcher_select_arrows_text", "select magical arrows for this unit", false);
						}
					}
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x040007E5 RID: 2021
		private static CharacterObject _setCharacter;

		// Token: 0x040007E6 RID: 2022
		private string _swiftshiverShardsIcon = "shiftshiver_shards";

		// Token: 0x040007E7 RID: 2023
		private string _hagbaneTippsIcon = "hagbane_tips";

		// Token: 0x040007E8 RID: 2024
		private string _starfireShaftsIcon = "starfire_shafts";

		// Token: 0x040007E9 RID: 2025
		private static List<WaywatcherCareerButtonBehavior.ArrowType> _allArrows;

		// Token: 0x0200043F RID: 1087
		public class ArrowType
		{
			// Token: 0x04001358 RID: 4952
			public string Id;

			// Token: 0x04001359 RID: 4953
			public string Description;

			// Token: 0x0400135A RID: 4954
			public string Name;

			// Token: 0x0400135B RID: 4955
			public string Effect;

			// Token: 0x0400135C RID: 4956
			public int Price;

			// Token: 0x0400135D RID: 4957
			public string Symbol;
		}
	}
}
