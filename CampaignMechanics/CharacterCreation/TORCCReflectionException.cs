using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000231 RID: 561
	public class TORCCReflectionException : TORCharacterCreationException
	{
		// Token: 0x0600131F RID: 4895 RVA: 0x000AF618 File Offset: 0x000AD818
		public TORCCReflectionException(string fieldName, Exception innerException)
			: base("Failed to access CharacterCreationManager field '" + fieldName + "' via reflection. This may indicate a Bannerlord version incompatibility or the field name has changed. Error: " + ((innerException != null) ? innerException.Message : null), innerException)
		{
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x000AF645 File Offset: 0x000AD845
		public string FieldName { get; } = fieldName;
	}
}
