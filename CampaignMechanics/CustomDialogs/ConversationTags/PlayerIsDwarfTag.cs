using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000209 RID: 521
	public class PlayerIsDwarfTag : ConversationTag
	{
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x000A15ED File Offset: 0x0009F7ED
		public override string StringId
		{
			get
			{
				return "PlayerIsDwarfTag";
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000A15F4 File Offset: 0x0009F7F4
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.CharacterObject.IsDwarf();
		}

		// Token: 0x04000A2A RID: 2602
		public const string Id = "PlayerIsDwarfTag";
	}
}
