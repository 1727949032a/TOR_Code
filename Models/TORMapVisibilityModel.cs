using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000087 RID: 135
	public class TORMapVisibilityModel : DefaultMapVisibilityModel
	{
		// Token: 0x060003CC RID: 972 RVA: 0x0001DA90 File Offset: 0x0001BC90
		public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber partySpottingRange = base.GetPartySpottingRange(party, includeDescriptions);
			bool flag = party.HasPerk(TORPerks.Faith.ForeSight, false);
			if (flag)
			{
				PerkHelper.AddPerkBonusForParty(TORPerks.Faith.ForeSight, party, false, ref partySpottingRange, false);
			}
			bool flag2 = party.IsMainParty && party.LeaderHero != null && party.LeaderHero.HasAnyCareer();
			if (flag2)
			{
				CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref partySpottingRange, PassiveEffectType.PartySpottingRange, true, null);
			}
			bool flag3 = party.IsMainParty && party.LeaderHero == Hero.MainHero;
			if (flag3)
			{
				bool flag4 = TORCommon.FindSettlementsAroundPosition(party.Position.ToVec2(), 30f, (Settlement x) => x.Culture.StringId == "sturgia").Any<Settlement>();
				if (flag4)
				{
					bool flag5 = Hero.MainHero.HasAttribute("DwarfBrewersIII");
					if (flag5)
					{
						partySpottingRange.AddFactor(0.3f, new TextObject("Brewers Guild", null));
					}
					else
					{
						bool flag6 = Hero.MainHero.HasAttribute("DwarfBrewersII");
						if (flag6)
						{
							partySpottingRange.AddFactor(0.2f, new TextObject("Brewers Guild", null));
						}
						else
						{
							bool flag7 = Hero.MainHero.HasAttribute("DwarfBrewersI");
							if (flag7)
							{
								partySpottingRange.AddFactor(0.1f, new TextObject("Brewers Guild", null));
							}
						}
					}
				}
			}
			return partySpottingRange;
		}
	}
}
