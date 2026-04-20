using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200002A RID: 42
	public class MousillonTag : ConversationTag
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public override string StringId
		{
			get
			{
				return "MousillonTag";
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "mousillon";
		}

		// Token: 0x04000031 RID: 49
		public const string Id = "MousillonTag";
	}
}
