using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000203 RID: 515
	public class AsraiTag : ConversationTag
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x000A1481 File Offset: 0x0009F681
		public override string StringId
		{
			get
			{
				return "AsraiTag";
			}
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x000A1488 File Offset: 0x0009F688
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsElf() && character.Culture.StringId == "battania";
		}

		// Token: 0x04000A24 RID: 2596
		public const string Id = "AsraiTag";
	}
}
