using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000230 RID: 560
	public class TORCCSpecializationStageLoadException : TORCharacterCreationException
	{
		// Token: 0x0600131E RID: 4894 RVA: 0x000AF5F2 File Offset: 0x000AD7F2
		public TORCCSpecializationStageLoadException(string message, Exception innerException)
			: base("Failed to initialize specialization stage: " + message + ". Check that the CharacterCreationManager is properly initialized and the stage XML is valid. Error: " + ((innerException != null) ? innerException.Message : null), innerException)
		{
		}
	}
}
