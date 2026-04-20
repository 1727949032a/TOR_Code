using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000205 RID: 517
	public class PlayerIsElfTag : ConversationTag
	{
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x000A14FB File Offset: 0x0009F6FB
		public override string StringId
		{
			get
			{
				return "PlayerIsElfTag";
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x000A1504 File Offset: 0x0009F704
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsElf() && Hero.MainHero.CharacterObject.IsElf();
		}

		// Token: 0x04000A26 RID: 2598
		public const string Id = "PlayerIsElfTag";
	}
}
