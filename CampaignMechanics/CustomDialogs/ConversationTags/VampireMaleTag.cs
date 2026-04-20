using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000216 RID: 534
	public class VampireMaleTag : ConversationTag
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x000A18E6 File Offset: 0x0009FAE6
		public override string StringId
		{
			get
			{
				return "VampireMaleTag";
			}
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x000A18F0 File Offset: 0x0009FAF0
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsVampire() && !character.IsFemale;
		}

		// Token: 0x04000A37 RID: 2615
		public const string Id = "VampireMaleTag";
	}
}
