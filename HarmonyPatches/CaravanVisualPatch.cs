using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F9 RID: 249
	[HarmonyPatch(typeof(CaravanPartyComponent), "GetMountAndHarnessVisualIdsForPartyIcon")]
	public static class CaravanVisualPatch
	{
		// Token: 0x0600067B RID: 1659 RVA: 0x00032C4C File Offset: 0x00030E4C
		[HarmonyPostfix]
		public static void OverrideCaravanVisuals(PartyBase party, ref string mountStringId, ref string harnessStringId)
		{
			IFaction mapFaction = party.MapFaction;
			string text;
			if (mapFaction == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = mapFaction.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			string text2 = text ?? string.Empty;
			bool flag = text2 == "aserai";
			if (flag)
			{
				mountStringId = "tor_greenskin_mount_boar_001";
				harnessStringId = "tor_greenskin_mountarmor_boar_saddle_001";
			}
			else
			{
				bool flag2 = text2 == "khuzait";
				if (flag2)
				{
					mountStringId = "mule";
					int num = party.Index % 3;
					int num2 = num;
					if (num2 != 0)
					{
						if (num2 != 1)
						{
							harnessStringId = "mule_load_c";
						}
						else
						{
							harnessStringId = "mule_load_b";
						}
					}
					else
					{
						harnessStringId = "mule_load_a";
					}
				}
			}
		}
	}
}
