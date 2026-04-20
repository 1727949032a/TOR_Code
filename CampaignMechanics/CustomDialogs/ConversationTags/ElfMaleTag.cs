using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000204 RID: 516
	public class ElfMaleTag : ConversationTag
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x000A14C3 File Offset: 0x0009F6C3
		public override string StringId
		{
			get
			{
				return "ElfMaleTag";
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x000A14CC File Offset: 0x0009F6CC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsElf() && !character.IsFemale;
		}

		// Token: 0x04000A25 RID: 2597
		public const string Id = "ElfMaleTag";
	}
}
