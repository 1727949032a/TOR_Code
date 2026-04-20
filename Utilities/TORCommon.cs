using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TOR_Core.Utilities
{
	// Token: 0x02000041 RID: 65
	public static class TORCommon
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00004590 File Offset: 0x00002790
		public static void Say(TextObject text)
		{
			TORCommon.Say(text.ToString());
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000459F File Offset: 0x0000279F
		public static void Say(string text)
		{
			InformationManager.DisplayMessage(new InformationMessage(text, new Color(134f, 114f, 250f, 1f)));
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000045C8 File Offset: 0x000027C8
		public static string GetCompleteStringValue(TextObject textObject)
		{
			bool flag = textObject == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				List<TextObject> list = new List<TextObject> { textObject };
				List<string> list2 = TextObject.ConvertToStringList(list);
				text = list2[0];
			}
			return text;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00004608 File Offset: 0x00002808
		public static Vec3 GetRandomDirection(float deviation, bool fixZ = true)
		{
			float num = MBRandom.RandomFloatRanged(-deviation, deviation);
			float num2 = MBRandom.RandomFloatRanged(-deviation, deviation);
			float num3 = (fixZ ? 1f : MBRandom.RandomFloatRanged(-deviation, deviation));
			return new Vec3(num, num2, num3, -1f);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000464C File Offset: 0x0000284C
		public static Mat3 GetRandomOrientation(Mat3 orientation, float deviation)
		{
			float num = MBRandom.RandomFloatRanged(-deviation, deviation);
			orientation.f.RotateAboutX(num);
			float num2 = MBRandom.RandomFloatRanged(-deviation, deviation);
			orientation.f.RotateAboutY(num2);
			float num3 = MBRandom.RandomFloatRanged(-deviation, deviation);
			orientation.f.RotateAboutZ(num3);
			return orientation;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000046A4 File Offset: 0x000028A4
		public static void Log(string message, LogLevel severity)
		{
			Logger currentClassLogger = LogManager.GetCurrentClassLogger();
			currentClassLogger.Log(severity, message);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000046C4 File Offset: 0x000028C4
		public static Settlement FindNearestSettlement(MobileParty party, float radius, Func<Settlement, bool> condition = null)
		{
			LocatableSearchData<Settlement> locatableSearchData = Settlement.StartFindingLocatablesAroundPosition(party.Position.ToVec2(), radius);
			List<Settlement> list = new List<Settlement>();
			for (Settlement settlement3 = Settlement.FindNextLocatable(ref locatableSearchData); settlement3 != null; settlement3 = Settlement.FindNextLocatable(ref locatableSearchData))
			{
				list.Add(settlement3);
			}
			bool flag = condition != null;
			if (flag)
			{
				list = list.FindAll((Settlement x) => condition(x));
			}
			bool flag2 = list.Count == 0;
			Settlement settlement2;
			if (flag2)
			{
				settlement2 = null;
			}
			else
			{
				settlement2 = list.MinBy(delegate(Settlement settlement)
				{
					float num;
					return Campaign.Current.Models.MapDistanceModel.GetDistance(party, settlement, false, MobileParty.NavigationType.Default, out num);
				});
			}
			return settlement2;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00004780 File Offset: 0x00002980
		public static MBList<Settlement> FindSettlementsAroundPosition(Vec2 position, float radius, Func<Settlement, bool> condition = null)
		{
			MBList<Settlement> mblist = new MBList<Settlement>();
			LocatableSearchData<Settlement> locatableSearchData = Settlement.StartFindingLocatablesAroundPosition(position, radius);
			for (Settlement settlement = Settlement.FindNextLocatable(ref locatableSearchData); settlement != null; settlement = Settlement.FindNextLocatable(ref locatableSearchData))
			{
				bool flag = condition == null || condition(settlement);
				if (flag)
				{
					mblist.Add(settlement);
				}
			}
			return mblist;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000047DC File Offset: 0x000029DC
		public static MBReadOnlyList<MobileParty> FindPartiesAroundPosition(Vec2 position, float radius, Func<MobileParty, bool> condition = null)
		{
			MBList<MobileParty> mblist = new MBList<MobileParty>();
			LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(position, radius);
			for (MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty != null; mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData))
			{
				bool flag = condition == null || condition(mobileParty);
				if (flag)
				{
					mblist.Add(mobileParty);
				}
			}
			return new MBReadOnlyList<MobileParty>(mblist);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00004840 File Offset: 0x00002A40
		public static void CopyEquipmentToClipBoard(SPInventoryVM vm)
		{
			string text = "";
			text = text + TORCommon.GetText(vm.CharacterWeapon1Slot) + ",";
			text = text + TORCommon.GetText(vm.CharacterWeapon2Slot) + ",";
			text = text + TORCommon.GetText(vm.CharacterWeapon3Slot) + ",";
			text = text + TORCommon.GetText(vm.CharacterWeapon4Slot) + ",";
			text = text + TORCommon.GetText(vm.CharacterHelmSlot) + ",";
			text = text + TORCommon.GetText(vm.CharacterTorsoSlot) + ",";
			text = text + TORCommon.GetText(vm.CharacterCloakSlot) + ",";
			text = text + TORCommon.GetText(vm.CharacterGloveSlot) + ",";
			text = text + TORCommon.GetText(vm.CharacterBootSlot) + ",";
			text = text + TORCommon.GetText(vm.CharacterMountSlot) + ",";
			text += TORCommon.GetText(vm.CharacterMountArmorSlot);
			Clipboard.SetText(text);
			InformationManager.DisplayMessage(new InformationMessage("Equipment items copied!", Colors.Green));
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00004968 File Offset: 0x00002B68
		private static string GetText(SPItemVM slot)
		{
			bool flag = slot.StringId != "" && slot.StringId != null;
			string text;
			if (flag)
			{
				text = "Item." + slot.StringId;
			}
			else
			{
				text = "none";
			}
			return text;
		}
	}
}
