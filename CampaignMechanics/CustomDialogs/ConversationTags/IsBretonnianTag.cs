using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020F RID: 527
	public class IsBretonnianTag : ConversationTag
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x000A1736 File Offset: 0x0009F936
		public override string StringId
		{
			get
			{
				return "IsBretonnianTag";
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000A1740 File Offset: 0x0009F940
		public override bool IsApplicableTo(CharacterObject character)
		{
			CultureObject culture = character.Culture;
			return ((culture != null) ? culture.StringId : null) == "vlandia";
		}

		// Token: 0x04000A30 RID: 2608
		public const string Id = "IsBretonnianTag";
	}
}
