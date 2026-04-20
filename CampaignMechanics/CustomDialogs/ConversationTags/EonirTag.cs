using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020A RID: 522
	public class EonirTag : ConversationTag
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x000A161E File Offset: 0x0009F81E
		public override string StringId
		{
			get
			{
				return "EonirTag";
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000A1628 File Offset: 0x0009F828
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsElf() && character.Culture.StringId == "eonir";
		}

		// Token: 0x04000A2B RID: 2603
		public const string Id = "EonirTag";
	}
}
