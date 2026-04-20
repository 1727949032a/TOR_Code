using System;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000233 RID: 563
	public class TORCCInvalidOptionTypeException : TORCharacterCreationException
	{
		// Token: 0x06001323 RID: 4899 RVA: 0x000AF684 File Offset: 0x000AD884
		public TORCCInvalidOptionTypeException(Type expectedType, Type actualType)
			: base(string.Concat(new string[]
			{
				"Expected option data type '",
				expectedType.Name,
				"', but received '",
				((actualType != null) ? actualType.Name : null) ?? "null",
				"'. This is likely a programming error in the character creation option setup."
			}))
		{
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x000AF6EA File Offset: 0x000AD8EA
		public Type ExpectedType { get; } = expectedType;

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x000AF6F2 File Offset: 0x000AD8F2
		public Type ActualType { get; } = actualType;
	}
}
