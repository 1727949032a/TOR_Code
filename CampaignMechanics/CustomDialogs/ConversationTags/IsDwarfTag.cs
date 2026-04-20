using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000208 RID: 520
	public class IsDwarfTag : ConversationTag
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x000A15C3 File Offset: 0x0009F7C3
		public override string StringId
		{
			get
			{
				return "IsDwarfTag";
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x000A15CC File Offset: 0x0009F7CC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsDwarf();
		}

		// Token: 0x04000A29 RID: 2601
		public const string Id = "IsDwarfTag";
	}
}
