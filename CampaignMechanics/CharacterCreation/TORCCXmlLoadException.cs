using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022F RID: 559
	public class TORCCXmlLoadException : TORCharacterCreationException
	{
		// Token: 0x0600131C RID: 4892 RVA: 0x000AF5BD File Offset: 0x000AD7BD
		public TORCCXmlLoadException(string filePath, Exception innerException)
			: base("Failed to load character creation XML from '" + filePath + "'. Ensure the file exists, is valid XML, and follows the TOR character creation schema. Error: " + ((innerException != null) ? innerException.Message : null), innerException)
		{
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x000AF5EA File Offset: 0x000AD7EA
		public string FilePath { get; } = filePath;
	}
}
