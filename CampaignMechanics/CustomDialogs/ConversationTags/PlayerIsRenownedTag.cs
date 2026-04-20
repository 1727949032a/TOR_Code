using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000207 RID: 519
	public class PlayerIsRenownedTag : ConversationTag
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x000A1588 File Offset: 0x0009F788
		public override string StringId
		{
			get
			{
				return "PlayerIsRenownedTag";
			}
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000A1590 File Offset: 0x0009F790
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && Clan.PlayerClan.Tier > 2;
		}

		// Token: 0x04000A28 RID: 2600
		public const string Id = "PlayerIsRenownedTag";
	}
}
