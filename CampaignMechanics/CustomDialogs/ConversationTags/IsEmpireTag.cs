using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000210 RID: 528
	public class IsEmpireTag : ConversationTag
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x000A1777 File Offset: 0x0009F977
		public override string StringId
		{
			get
			{
				return "IsEmpireTag";
			}
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000A1780 File Offset: 0x0009F980
		public override bool IsApplicableTo(CharacterObject character)
		{
			CultureObject culture = character.Culture;
			return ((culture != null) ? culture.StringId : null) == "empire";
		}

		// Token: 0x04000A31 RID: 2609
		public const string Id = "IsEmpireTag";
	}
}
