using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000073 RID: 115
	public class TORClanPoliticsModel : DefaultClanPoliticsModel
	{
		// Token: 0x06000325 RID: 805 RVA: 0x0001600C File Offset: 0x0001420C
		public override ExplainedNumber CalculateInfluenceChange(Clan clan, bool includeDescriptions = false)
		{
			bool flag = clan == Clan.PlayerClan && Hero.MainHero.IsEnlisted();
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = new ExplainedNumber(0f, includeDescriptions, null);
			}
			else
			{
				ExplainedNumber explainedNumber2 = base.CalculateInfluenceChange(clan, includeDescriptions);
				PerkHelper.AddPerkBonusForCharacter(TORPerks.Faith.Blessed, clan.Leader.CharacterObject, true, ref explainedNumber2, false);
				bool flag2 = clan != Clan.PlayerClan && clan.Influence < 550f;
				if (flag2)
				{
					explainedNumber2.Add((float)clan.Tier * 15f, new TextObject("AI Bonus", null), null);
				}
				explainedNumber = explainedNumber2;
			}
			return explainedNumber;
		}

		// Token: 0x04000145 RID: 325
		private const int INFLUENCE_TRESHHOLD = 550;
	}
}
