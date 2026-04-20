using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020E RID: 526
	public class PlayerIsOrcTag : ConversationTag
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x000A1705 File Offset: 0x0009F905
		public override string StringId
		{
			get
			{
				return "PlayerIsOrcTag";
			}
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x000A170C File Offset: 0x0009F90C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.CharacterObject.IsOrc();
		}

		// Token: 0x04000A2F RID: 2607
		public const string Id = "PlayerIsOrcTag";
	}
}
