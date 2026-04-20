using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000212 RID: 530
	public class PlayerIsBretonnianTag : ConversationTag
	{
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x000A17FB File Offset: 0x0009F9FB
		public override string StringId
		{
			get
			{
				return "PlayerIsBretonnianTag";
			}
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x000A1804 File Offset: 0x0009FA04
		public override bool IsApplicableTo(CharacterObject character)
		{
			CultureObject culture = Hero.MainHero.Culture;
			return ((culture != null) ? culture.StringId : null) == "vlandia";
		}

		// Token: 0x04000A33 RID: 2611
		public const string Id = "PlayerIsBretonnianTag";
	}
}
