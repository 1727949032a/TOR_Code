using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020C RID: 524
	public class IsOrcTag : ConversationTag
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x000A16B4 File Offset: 0x0009F8B4
		public override string StringId
		{
			get
			{
				return "IsOrcTag";
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000A16BC File Offset: 0x0009F8BC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsOrc();
		}

		// Token: 0x04000A2D RID: 2605
		public const string Id = "IsOrcTag";
	}
}
