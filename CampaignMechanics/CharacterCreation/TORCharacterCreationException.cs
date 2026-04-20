using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022E RID: 558
	public class TORCharacterCreationException : Exception
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x000AF5A6 File Offset: 0x000AD7A6
		public TORCharacterCreationException(string message)
			: base(message)
		{
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000AF5B1 File Offset: 0x000AD7B1
		public TORCharacterCreationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
