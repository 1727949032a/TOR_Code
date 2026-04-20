using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000211 RID: 529
	public class PlayerIsEmpireTag : ConversationTag
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000A17B7 File Offset: 0x0009F9B7
		public override string StringId
		{
			get
			{
				return "PlayerIsEmpireTag";
			}
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000A17C0 File Offset: 0x0009F9C0
		public override bool IsApplicableTo(CharacterObject character)
		{
			CultureObject culture = Hero.MainHero.Culture;
			return ((culture != null) ? culture.StringId : null) == "empire";
		}

		// Token: 0x04000A32 RID: 2610
		public const string Id = "PlayerIsEmpireTag";
	}
}
