using System;
using TOR_Core.Extensions;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000029 RID: 41
	public class BloodDragonTag : ConversationTag
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002ABC File Offset: 0x00000CBC
		public override string StringId
		{
			get
			{
				return "BloodDragonTag";
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsVampire() && character.IsBloodDragon();
		}

		// Token: 0x04000030 RID: 48
		public const string Id = "BloodDragonTag";
	}
}
