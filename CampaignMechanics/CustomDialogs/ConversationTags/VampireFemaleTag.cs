using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000217 RID: 535
	public class VampireFemaleTag : ConversationTag
	{
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x000A191F File Offset: 0x0009FB1F
		public override string StringId
		{
			get
			{
				return "VampireFemaleTag";
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x000A1928 File Offset: 0x0009FB28
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsVampire() && character.IsFemale;
		}

		// Token: 0x04000A38 RID: 2616
		public const string Id = "VampireFemaleTag";
	}
}
