using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000213 RID: 531
	public class IsWarriorPriestTag : ConversationTag
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x000A183F File Offset: 0x0009FA3F
		public override string StringId
		{
			get
			{
				return "IsWarriorPriestTag";
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x000A1848 File Offset: 0x0009FA48
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.HasCareer(TORCareers.WarriorPriest);
		}

		// Token: 0x04000A34 RID: 2612
		public const string Id = "IsWarriorPriestTag";
	}
}
