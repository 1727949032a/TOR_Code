using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B5 RID: 437
	public class TORKingdomDecisionPermissionModel : KingdomDecisionPermissionModel
	{
		// Token: 0x06000D09 RID: 3337 RVA: 0x0007A431 File Offset: 0x00078631
		public override bool IsPolicyDecisionAllowed(PolicyObject policy)
		{
			return true;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0007A434 File Offset: 0x00078634
		public override bool IsWarDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason)
		{
			reason = TextObject.GetEmpty();
			return true;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0007A450 File Offset: 0x00078650
		public override bool IsPeaceDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason)
		{
			reason = TextObject.GetEmpty();
			bool flag = kingdom1.Culture.StringId == "chaos_culture" || kingdom2.Culture.StringId == "chaos_culture";
			return !flag;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0007A4A1 File Offset: 0x000786A1
		public override bool IsAnnexationDecisionAllowed(Settlement annexedSettlement)
		{
			return true;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0007A4A4 File Offset: 0x000786A4
		public override bool IsExpulsionDecisionAllowed(Clan expelledClan)
		{
			return true;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0007A4A7 File Offset: 0x000786A7
		public override bool IsKingSelectionDecisionAllowed(Kingdom kingdom)
		{
			return true;
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0007A4AC File Offset: 0x000786AC
		public override bool IsStartAllianceDecisionAllowedBetweenKingdoms(Kingdom kingdom1, Kingdom kingdom2, out TextObject reason)
		{
			bool flag = kingdom1.Culture.StringId == "chaos_culture" || kingdom2.Culture.StringId == "chaos_culture";
			bool flag2;
			if (flag)
			{
				reason = TORTextHelper.GetTextObject("TOR_Alliance_Chaos_Forbidden", "The forces of Chaos cannot form alliances.", false);
				flag2 = false;
			}
			else
			{
				bool? flag3;
				if (kingdom1 == null)
				{
					flag3 = null;
				}
				else
				{
					Hero leader = kingdom1.Leader;
					if (leader == null)
					{
						flag3 = null;
					}
					else
					{
						ReligionObject dominantReligion = leader.GetDominantReligion();
						if (dominantReligion == null)
						{
							flag3 = null;
						}
						else
						{
							List<ReligionObject> hostileReligions = dominantReligion.HostileReligions;
							if (hostileReligions == null)
							{
								flag3 = null;
							}
							else
							{
								ReligionObject religionObject;
								if (kingdom2 == null)
								{
									religionObject = null;
								}
								else
								{
									Hero leader2 = kingdom2.Leader;
									religionObject = ((leader2 != null) ? leader2.GetDominantReligion() : null);
								}
								flag3 = new bool?(hostileReligions.Contains(religionObject));
							}
						}
					}
				}
				bool? flag4 = flag3;
				bool value = flag4.Value;
				if (value)
				{
					reason = TORTextHelper.GetTextObject("TOR_Alliance_Religion_Conflict", "The dominant religions of the two kingdoms are hostile towards each other.", false);
					flag2 = false;
				}
				else
				{
					reason = TextObject.GetEmpty();
					flag2 = true;
				}
			}
			return flag2;
		}
	}
}
