using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000232 RID: 562
	public class TORCCEquipmentUpdateException : TORCharacterCreationException
	{
		// Token: 0x06001321 RID: 4897 RVA: 0x000AF64D File Offset: 0x000AD84D
		public TORCCEquipmentUpdateException(string equipmentSetId, Exception innerException)
			: base("Failed to update equipment with roster '" + equipmentSetId + "'. Ensure the equipment roster exists in your module's XML files and is properly formatted. Error: " + ((innerException != null) ? innerException.Message : null), innerException)
		{
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x000AF67A File Offset: 0x000AD87A
		public string EquipmentSetId { get; } = equipmentSetId;
	}
}
