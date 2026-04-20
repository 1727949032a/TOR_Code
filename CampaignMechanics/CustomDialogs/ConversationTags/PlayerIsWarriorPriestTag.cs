using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000214 RID: 532
	public class PlayerIsWarriorPriestTag : ConversationTag
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x000A187E File Offset: 0x0009FA7E
		public override string StringId
		{
			get
			{
				return "PlayerIsWarriorPriestTag";
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x000A1888 File Offset: 0x0009FA88
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.HasCareer(TORCareers.WarriorPriest);
		}

		// Token: 0x04000A35 RID: 2613
		public const string Id = "PlayerIsWarriorPriestTag";
	}
}
