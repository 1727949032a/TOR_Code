using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x0200020B RID: 523
	public class PlayerIsEonirTag : ConversationTag
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x000A1663 File Offset: 0x0009F863
		public override string StringId
		{
			get
			{
				return "PlayerIsEonirTag";
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x000A166C File Offset: 0x0009F86C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.CharacterObject.IsElf() && Hero.MainHero.Culture.StringId == "eonir";
		}

		// Token: 0x04000A2C RID: 2604
		public const string Id = "PlayerIsEonirTag";
	}
}
