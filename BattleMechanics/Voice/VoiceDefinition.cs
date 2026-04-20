using System;
using System.Collections.Generic;

namespace TOR_Core.BattleMechanics.Voice
{
	// Token: 0x02000289 RID: 649
	internal class VoiceDefinition
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x000BF9F0 File Offset: 0x000BDBF0
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x000BF9F8 File Offset: 0x000BDBF8
		public string Name { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x000BFA01 File Offset: 0x000BDC01
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x000BFA09 File Offset: 0x000BDC09
		public Dictionary<string, string> VoiceTypeToSoundPath { get; set; } = new Dictionary<string, string>();

		// Token: 0x060015B2 RID: 5554 RVA: 0x000BFA14 File Offset: 0x000BDC14
		public string GetSoundPathForVoiceType(string typeId)
		{
			string text;
			return this.VoiceTypeToSoundPath.TryGetValue(typeId, out text) ? text : null;
		}
	}
}
