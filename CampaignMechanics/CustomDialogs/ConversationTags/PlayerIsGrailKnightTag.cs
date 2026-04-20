using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs.ConversationTags
{
	// Token: 0x02000215 RID: 533
	public class PlayerIsGrailKnightTag : ConversationTag
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x000A18B2 File Offset: 0x0009FAB2
		public override string StringId
		{
			get
			{
				return "PlayerIsGrailKnightTag";
			}
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x000A18BC File Offset: 0x0009FABC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.HasCareer(TORCareers.GrailKnight);
		}

		// Token: 0x04000A36 RID: 2614
		public const string Id = "PlayerIsGrailKnightTag";
	}
}
