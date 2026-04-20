using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using HarmonyLib;
using Helpers;
using SandBox.ViewModelCollection.Nameplate;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics;
using TOR_Core.CampaignMechanics.RegimentsOfRenown;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011A RID: 282
	[HarmonyPatch]
	public static class SettlementPatches
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x00038B2C File Offset: 0x00036D2C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Settlement), "Deserialize")]
		public static void DeserializePostfix(MBObjectManager objectManager, XmlNode node, Settlement __instance)
		{
			bool flag = __instance.SettlementComponent is TORBaseSettlementComponent;
			if (flag)
			{
				bool flag2 = Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.NewCampaign;
				Clan clan;
				if (flag2)
				{
					clan = MBObjectManager.Instance.ReadObjectReferenceFromXml<Clan>("owner", node);
				}
				else
				{
					string value = node.Attributes["owner"].Value;
					string clanName = value.Split(new char[] { '.' })[1];
					clan = Clan.All.FirstOrDefault((Clan x) => x.StringId == clanName);
				}
				bool flag3 = clan != null;
				if (flag3)
				{
					TORBaseSettlementComponent torbaseSettlementComponent = __instance.SettlementComponent as TORBaseSettlementComponent;
					torbaseSettlementComponent.OwnerClan = clan;
				}
			}
			XmlAttribute xmlAttribute = node.Attributes["is_unwalled_settlement"];
			string text;
			if (xmlAttribute == null)
			{
				text = null;
			}
			else
			{
				string value2 = xmlAttribute.Value;
				text = ((value2 != null) ? value2.Trim() : null);
			}
			bool flag4 = text == "true";
			if (flag4)
			{
				ExtendedInfoManager.AddSettlementInfo(__instance, "IsUnwalledSettlement");
			}
			XmlAttribute xmlAttribute2 = node.Attributes["has_sea_port"];
			string text2;
			if (xmlAttribute2 == null)
			{
				text2 = null;
			}
			else
			{
				string value3 = xmlAttribute2.Value;
				text2 = ((value3 != null) ? value3.Trim() : null);
			}
			bool flag5 = text2 == "true";
			if (flag5)
			{
				ExtendedInfoManager.AddSettlementInfo(__instance, "HasSeaPort");
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00038C78 File Offset: 0x00036E78
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Settlement))]
		[HarmonyPatch("OwnerClan", MethodType.Getter)]
		public static bool OwnerClanPrefix(ref Clan __result, Settlement __instance)
		{
			bool flag = __instance.SettlementComponent is TORBaseSettlementComponent;
			bool flag2;
			if (flag)
			{
				TORBaseSettlementComponent torbaseSettlementComponent = __instance.SettlementComponent as TORBaseSettlementComponent;
				__result = torbaseSettlementComponent.OwnerClan;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00038CB6 File Offset: 0x00036EB6
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Town), "GetWallLevel")]
		public static void SetWallLevel(ref int __result)
		{
			__result = 3;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00038CBC File Offset: 0x00036EBC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CaravansCampaignBehavior), "GetTradeScoreForTown")]
		public static bool NoValueForRestrictedSettlement(ref float __result, MobileParty caravanParty, Town town)
		{
			Hero owner = caravanParty.Owner;
			string text;
			if (owner == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = owner.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			PartyBase owner2 = town.Owner;
			string text2;
			if (owner2 == null)
			{
				text2 = null;
			}
			else
			{
				CultureObject culture2 = owner2.Culture;
				text2 = ((culture2 != null) ? culture2.StringId : null);
			}
			bool flag;
			if (text != text2)
			{
				PartyBase owner3 = town.Owner;
				string text3;
				if (owner3 == null)
				{
					text3 = null;
				}
				else
				{
					CultureObject culture3 = owner3.Culture;
					text3 = ((culture3 != null) ? culture3.StringId : null);
				}
				flag = text3 == "battania";
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				__result = 0f;
				flag3 = false;
			}
			else
			{
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00038D50 File Offset: 0x00036F50
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PropertyBasedTooltipVM), "Refresh")]
		public static void AddExtrasToSettlementInfo(PropertyBasedTooltipVM __instance, Type ____invokedType, object[] ____invokedArgs)
		{
			bool flag = ____invokedType == typeof(Settlement);
			if (flag)
			{
				Settlement settlement = ____invokedArgs[0] as Settlement;
				bool flag2 = settlement.SettlementComponent is ShrineComponent;
				if (flag2)
				{
					ShrineComponent shrineComponent = settlement.SettlementComponent as ShrineComponent;
					bool flag3 = shrineComponent.Religion != null;
					if (flag3)
					{
						List<TooltipProperty> list = __instance.TooltipPropertyList.Where((TooltipProperty x) => !string.IsNullOrWhiteSpace(x.ValueLabel)).ToList<TooltipProperty>();
						list.Insert(list.Count - 1, new TooltipProperty("Affiliation", shrineComponent.Religion.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
						__instance.TooltipPropertyList.Clear();
						foreach (TooltipProperty tooltipProperty in list)
						{
							__instance.TooltipPropertyList.Add(tooltipProperty);
						}
					}
				}
			}
			else
			{
				bool flag4 = ____invokedType == typeof(MobileParty) && __instance.IsExtended;
				if (flag4)
				{
					MobileParty mobileParty = ____invokedArgs[0] as MobileParty;
					bool flag5 = mobileParty != null;
					if (flag5)
					{
						MobilePartyExtendedInfo partyInfo = mobileParty.GetPartyInfo();
						bool flag6 = partyInfo != null && partyInfo.CurrentBlessingRemainingDuration > 0 && !string.IsNullOrWhiteSpace(partyInfo.CurrentBlessingStringId);
						if (flag6)
						{
							TextObject textObject = GameTexts.FindText("tor_religion_blessing_name", partyInfo.CurrentBlessingStringId);
							__instance.TooltipPropertyList.Add(new TooltipProperty("Blessing", textObject.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
						}
					}
				}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00038F14 File Offset: 0x00037114
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SettlementNameplatesVM), "AddNameplate")]
		public static bool AddCustomNamePlateVM(SettlementNameplatesVM __instance, SettlementNameplateVM nameplate, MBList<SettlementNameplateVM> ____allNameplates, Dictionary<Settlement, SettlementNameplateVM> ____allNameplatesBySettlements, Camera ____mapCamera, Action<CampaignVec2> ____fastMoveCameraToPosition)
		{
			Settlement settlement = nameplate.Settlement;
			SettlementNameplateVM settlementNameplateVM;
			bool flag = ____allNameplatesBySettlements.TryGetValue(settlement, out settlementNameplateVM) && settlementNameplateVM != null;
			bool flag6;
			if (flag)
			{
				bool flag2 = !____allNameplates.Contains(settlementNameplateVM);
				if (flag2)
				{
					____allNameplates.Add(settlementNameplateVM);
				}
				switch (nameplate.SettlementTypeEnum)
				{
				case 0:
				{
					bool flag3 = !__instance.SmallNameplates.Contains(settlementNameplateVM);
					if (flag3)
					{
						__instance.SmallNameplates.Add(settlementNameplateVM);
					}
					break;
				}
				case 1:
				{
					bool flag4 = !__instance.MediumNameplates.Contains(settlementNameplateVM);
					if (flag4)
					{
						__instance.MediumNameplates.Add(settlementNameplateVM);
					}
					break;
				}
				case 2:
				{
					bool flag5 = !__instance.LargeNameplates.Contains(settlementNameplateVM);
					if (flag5)
					{
						__instance.LargeNameplates.Add(settlementNameplateVM);
					}
					break;
				}
				}
				nameplate.OnFinalize();
				flag6 = false;
			}
			else
			{
				GameEntity gameEntity = AccessTools.Field(typeof(SettlementNameplateVM), "_entity").GetValue(nameplate) as GameEntity;
				ToRSettlementNameplateVM toRSettlementNameplateVM = new ToRSettlementNameplateVM(nameplate.Settlement, gameEntity, ____mapCamera, ____fastMoveCameraToPosition);
				nameplate.OnFinalize();
				bool flag7 = !____allNameplates.Contains(toRSettlementNameplateVM);
				if (flag7)
				{
					____allNameplates.Add(toRSettlementNameplateVM);
				}
				____allNameplatesBySettlements[nameplate.Settlement] = toRSettlementNameplateVM;
				switch (nameplate.SettlementTypeEnum)
				{
				case 0:
					__instance.SmallNameplates.Add(toRSettlementNameplateVM);
					flag6 = false;
					break;
				case 1:
					__instance.MediumNameplates.Add(toRSettlementNameplateVM);
					flag6 = false;
					break;
				case 2:
					__instance.LargeNameplates.Add(toRSettlementNameplateVM);
					flag6 = false;
					break;
				default:
					flag6 = false;
					break;
				}
			}
			return flag6;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000390B8 File Offset: 0x000372B8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SettlementNameplateEventsVM), MethodType.Constructor, new Type[] { typeof(Settlement) })]
		public static void AddVillageIconForTorVillages(SettlementNameplateEventsVM __instance, Settlement settlement)
		{
			bool isVillage = settlement.IsVillage;
			if (isVillage)
			{
				bool flag = __instance.EventsList.AnyQ((SettlementNameplateEventItemVM x) => x.Type == 6);
				if (flag)
				{
					string text = "";
					bool flag2 = settlement.Village.VillageType == TORVillageTypes.GreenskinSwineFarm;
					if (flag2)
					{
						text = "boarfarm_icon";
					}
					else
					{
						bool flag3 = settlement.Village.VillageType == TORVillageTypes.GreenskinWolfFarm;
						if (flag3)
						{
							text = "wolffarm_icon";
						}
					}
					bool flag4 = !text.IsEmpty<char>();
					if (flag4)
					{
						__instance.EventsList.Clear();
						__instance.EventsList.Add(new SettlementNameplateEventItemVM(text));
					}
				}
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00039178 File Offset: 0x00037378
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PlayerTownVisitCampaignBehavior), "game_menu_town_town_leave_on_condition")]
		public static void DisableEnlistedLeaveTown(ref bool __result)
		{
			bool flag = Hero.MainHero.IsEnlisted();
			if (flag)
			{
				__result = false;
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00039198 File Offset: 0x00037398
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PlayerTownVisitCampaignBehavior), "SetIntroductionText")]
		public static bool AddRoRtoIntroductionText(Settlement settlement, bool fromKeep)
		{
			TextObject textObject = new TextObject("", null);
			bool isTown = settlement.IsTown;
			if (isTown)
			{
				bool flag = settlement.OwnerClan == Clan.PlayerClan;
				if (flag)
				{
					textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_town_player", "You have arrived at your fief of {SETTLEMENT_LINK}. {PROSPERITY_INFO} {MORALE_INFO} {ROR_INFO}", false);
				}
				else
				{
					textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_town_other", "{SETTLEMENT_LINK} is governed by {LORD.LINK}, {FACTION_OFFICIAL} of the {FACTION_TERM}. {PROSPERITY_INFO} {MORALE_INFO} {ROR_INFO}", false);
				}
			}
			else
			{
				bool isCastle = settlement.IsCastle;
				if (isCastle)
				{
					bool flag2 = settlement.OwnerClan == Clan.PlayerClan;
					if (flag2)
					{
						textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_castle_player", "You have arrived at {SETTLEMENT_LINK}. {KEEP_INFO} {ROR_INFO}", false);
					}
					else
					{
						textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_castle_other", "The castle of {SETTLEMENT_LINK} is owned by {LORD.LINK}, {FACTION_OFFICIAL} of the {FACTION_TERM}. {KEEP_INFO} {ROR_INFO}", false);
					}
				}
				else
				{
					bool isVillage = settlement.IsVillage;
					if (isVillage)
					{
						bool flag3 = settlement.OwnerClan == Clan.PlayerClan;
						if (flag3)
						{
							textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_village_player", "You have arrived at your fief of {SETTLEMENT_LINK}. {PROSPERITY_INFO} {ROR_INFO}", false);
						}
						else
						{
							textObject = TORTextHelper.GetTextObject("tor_settlement_arrival_village_other", "The lands around {SETTLEMENT_LINK} are owned mostly by {LORD.LINK}, {FACTION_OFFICIAL} of the {FACTION_TERM}. {PROSPERITY_INFO} {ROR_INFO}", false);
						}
					}
				}
			}
			settlement.OwnerClan.Leader.SetPropertiesToTextObject(textObject, "LORD");
			string text = settlement.OwnerClan.Leader.MapFaction.Culture.StringId;
			bool isFemale = settlement.OwnerClan.Leader.IsFemale;
			if (isFemale)
			{
				text += "_f";
			}
			bool flag4 = settlement.OwnerClan.Leader == Hero.MainHero && !Hero.MainHero.MapFaction.IsKingdomFaction;
			if (flag4)
			{
				textObject.SetTextVariable("FACTION_TERM", Hero.MainHero.Clan.EncyclopediaLinkWithName);
				textObject.SetTextVariable("FACTION_OFFICIAL", TORTextHelper.GetTextObject("tor_faction_leader", "leader", false));
			}
			else
			{
				textObject.SetTextVariable("FACTION_TERM", settlement.MapFaction.EncyclopediaLinkWithName);
				bool flag5 = settlement.OwnerClan.MapFaction.IsKingdomFaction && settlement.OwnerClan.Leader == settlement.OwnerClan.Leader.MapFaction.Leader;
				if (flag5)
				{
					textObject.SetTextVariable("FACTION_OFFICIAL", GameTexts.FindText("str_faction_ruler", text));
				}
				else
				{
					textObject.SetTextVariable("FACTION_OFFICIAL", GameTexts.FindText("str_faction_official", text));
				}
			}
			textObject.SetTextVariable("SETTLEMENT_LINK", settlement.EncyclopediaLinkWithName);
			settlement.SetPropertiesToTextObject(textObject, "SETTLEMENT_OBJECT");
			string text2 = settlement.SettlementComponent.GetProsperityLevel().ToString();
			bool flag6 = (settlement.IsTown && settlement.Town.InRebelliousState) || (settlement.IsVillage && settlement.Village.Bound.Town.InRebelliousState);
			if (flag6)
			{
				textObject.SetTextVariable("PROSPERITY_INFO", GameTexts.FindText("str_settlement_rebellion", null));
				textObject.SetTextVariable("MORALE_INFO", "");
			}
			else
			{
				bool isTown2 = settlement.IsTown;
				if (isTown2)
				{
					textObject.SetTextVariable("PROSPERITY_INFO", GameTexts.FindText("str_town_long_prosperity_1", text2));
					textObject.SetTextVariable("MORALE_INFO", SettlementPatches.SetTownMoraleText(settlement));
				}
				else
				{
					bool isVillage2 = settlement.IsVillage;
					if (isVillage2)
					{
						textObject.SetTextVariable("PROSPERITY_INFO", GameTexts.FindText("str_village_long_prosperity", text2));
					}
				}
			}
			textObject.SetTextVariable("KEEP_INFO", "");
			bool flag7 = fromKeep && LocationComplex.Current != null;
			if (flag7)
			{
				bool flag8 = !LocationComplex.Current.GetLocationWithId("lordshall").GetCharacterList().Any((LocationCharacter x) => x.Character.IsHero);
				if (flag8)
				{
					textObject.SetTextVariable("KEEP_INFO", "{=OgkSLkFi}There is nobody in the lord's hall.");
				}
			}
			bool flag9 = settlement.IsRoRSettlement();
			if (flag9)
			{
				RORSettlementTemplate roRTemplate = settlement.GetRoRTemplate();
				bool flag10 = roRTemplate != null;
				if (flag10)
				{
					textObject.SetTextVariable("ROR_INFO", "{newline} {newline}" + roRTemplate.MenuHeaderText);
					MBTextManager.SetTextVariable("newline", "\n", false);
				}
			}
			MBTextManager.SetTextVariable("SETTLEMENT_INFO", textObject, false);
			return false;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000395C0 File Offset: 0x000377C0
		private static TextObject SetTownMoraleText(Settlement settlement)
		{
			SettlementComponent.ProsperityLevel prosperityLevel = settlement.SettlementComponent.GetProsperityLevel();
			bool flag = settlement.Town.Loyalty < 25f;
			string text;
			if (flag)
			{
				bool flag2 = prosperityLevel <= SettlementComponent.ProsperityLevel.Low;
				if (flag2)
				{
					text = "str_settlement_morale_rebellious_adversity";
				}
				else
				{
					bool flag3 = prosperityLevel <= SettlementComponent.ProsperityLevel.Mid;
					if (flag3)
					{
						text = "str_settlement_morale_rebellious_average";
					}
					else
					{
						text = "str_settlement_morale_rebellious_prosperity";
					}
				}
			}
			else
			{
				bool flag4 = settlement.Town.Loyalty < 65f;
				if (flag4)
				{
					bool flag5 = prosperityLevel <= SettlementComponent.ProsperityLevel.Low;
					if (flag5)
					{
					}
					bool flag6 = prosperityLevel <= SettlementComponent.ProsperityLevel.Mid;
					if (flag6)
					{
						text = "str_settlement_morale_medium_average";
					}
					else
					{
						text = "str_settlement_morale_medium_prosperity";
					}
				}
				else
				{
					bool flag7 = prosperityLevel <= SettlementComponent.ProsperityLevel.Low;
					if (flag7)
					{
						text = "str_settlement_morale_high_adversity";
					}
					else
					{
						bool flag8 = prosperityLevel <= SettlementComponent.ProsperityLevel.Mid;
						if (flag8)
						{
							text = "str_settlement_morale_high_average";
						}
						else
						{
							text = "str_settlement_morale_high_prosperity";
						}
					}
				}
			}
			return GameTexts.FindText(text, null);
		}
	}
}
