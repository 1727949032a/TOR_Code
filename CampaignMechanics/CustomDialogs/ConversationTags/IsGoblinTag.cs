using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020D RID: 525
	public class IsGoblinTag : ConversationTag
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x000A16DD File Offset: 0x0009F8DD
		public override string StringId
		{
			get
			{
				return "IsGoblinTag";
			}
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000A16E4 File Offset: 0x0009F8E4
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsGoblin();
		}

		// Token: 0x04000A2E RID: 2606
		public const string Id = "IsGoblinTag";
	}
}
