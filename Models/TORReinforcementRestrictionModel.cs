using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TOR_Core.Models
{
	// Token: 0x02000064 RID: 100
	public class TORReinforcementRestrictionModel : GameModel
	{
		// Token: 0x06000297 RID: 663 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public virtual bool CanPartyJoinRequestedSide(MapEvent mapEvent, PartyBase joiningParty, BattleSideEnum side)
		{
			bool flag = mapEvent == null || joiningParty == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				IFaction mapFaction = joiningParty.MapFaction;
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
				string text2 = text;
				bool flag3 = !this.IsRestrictedCulture(text2);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					foreach (MapEventParty mapEventParty in mapEvent.GetMapEventSide(side).Parties)
					{
						PartyBase party = mapEventParty.Party;
						bool flag4 = party == null || party == joiningParty || !party.IsActive;
						if (!flag4)
						{
							bool flag5 = this.HasDirectJoinOverride(joiningParty, party);
							if (!flag5)
							{
								IFaction mapFaction2 = party.MapFaction;
								string text3;
								if (mapFaction2 == null)
								{
									text3 = null;
								}
								else
								{
									CultureObject culture2 = mapFaction2.Culture;
									text3 = ((culture2 != null) ? culture2.StringId : null);
								}
								string text4 = text3;
								bool flag6 = !this.IsRestrictedCulture(text4);
								if (!flag6)
								{
									bool flag7 = !this.CanCultureHelpCulture(text2, text4);
									if (flag7)
									{
										return false;
									}
								}
							}
						}
					}
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		protected virtual bool HasDirectJoinOverride(PartyBase joiningParty, PartyBase sideParty)
		{
			IFaction mapFaction = joiningParty.MapFaction;
			IFaction mapFaction2 = sideParty.MapFaction;
			bool flag = mapFaction == null || mapFaction2 == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = mapFaction == mapFaction2;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Kingdom kingdom = mapFaction as Kingdom;
					Kingdom kingdom2 = mapFaction2 as Kingdom;
					flag2 = kingdom != null && kingdom2 != null && kingdom.IsAllyWith(kingdom2);
				}
			}
			return flag2;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D95C File Offset: 0x0000BB5C
		protected virtual bool IsRestrictedCulture(string cultureId)
		{
			return cultureId == "empire" || cultureId == "vlandia" || cultureId == "khuzait" || cultureId == "mousillon" || cultureId == "battania" || cultureId == "eonir" || cultureId == "sturgia" || cultureId == "aserai" || cultureId == "chaos_culture";
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D9E4 File Offset: 0x0000BBE4
		protected virtual bool CanCultureHelpCulture(string helperCultureId, string targetCultureId)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(helperCultureId);
			if (num <= 2848701557U)
			{
				if (num <= 868434258U)
				{
					if (num != 744444005U)
					{
						if (num == 868434258U)
						{
							if (helperCultureId == "chaos_culture")
							{
								return targetCultureId == "chaos_culture";
							}
						}
					}
					else if (helperCultureId == "empire")
					{
						return targetCultureId == "empire" || targetCultureId == "vlandia" || targetCultureId == "eonir" || targetCultureId == "sturgia" || targetCultureId == "khuzait" || targetCultureId == "mousillon" || targetCultureId == "battania";
					}
				}
				else if (num != 1759932477U)
				{
					if (num == 2848701557U)
					{
						if (helperCultureId == "khuzait")
						{
							return targetCultureId == "khuzait" || targetCultureId == "empire" || targetCultureId == "mousillon";
						}
					}
				}
				else if (helperCultureId == "battania")
				{
					return targetCultureId == "battania" || targetCultureId == "eonir" || targetCultureId == "empire";
				}
			}
			else if (num <= 3158024214U)
			{
				if (num != 3015521580U)
				{
					if (num == 3158024214U)
					{
						if (helperCultureId == "eonir")
						{
							return targetCultureId == "eonir" || targetCultureId == "empire" || targetCultureId == "vlandia" || targetCultureId == "battania";
						}
					}
				}
				else if (helperCultureId == "aserai")
				{
					return targetCultureId == "aserai";
				}
			}
			else if (num != 3311783860U)
			{
				if (num != 3619923809U)
				{
					if (num == 4214512470U)
					{
						if (helperCultureId == "vlandia")
						{
							return targetCultureId == "vlandia" || targetCultureId == "empire" || targetCultureId == "eonir" || targetCultureId == "sturgia" || targetCultureId == "mousillon";
						}
					}
				}
				else if (helperCultureId == "mousillon")
				{
					return targetCultureId == "mousillon" || targetCultureId == "empire" || targetCultureId == "vlandia" || targetCultureId == "khuzait";
				}
			}
			else if (helperCultureId == "sturgia")
			{
				return targetCultureId == "sturgia" || targetCultureId == "empire" || targetCultureId == "vlandia";
			}
			return true;
		}
	}
}
