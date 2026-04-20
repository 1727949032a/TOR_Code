using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000206 RID: 518
	public class PlayerIsAsraiTag : ConversationTag
	{
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x000A1539 File Offset: 0x0009F739
		public override string StringId
		{
			get
			{
				return "PlayerIsAsraiTag";
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000A1540 File Offset: 0x0009F740
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.CharacterObject.IsElf() && Hero.MainHero.Culture.StringId == "battania";
		}

		// Token: 0x04000A27 RID: 2599
		public const string Id = "PlayerIsAsraiTag";
	}
}
