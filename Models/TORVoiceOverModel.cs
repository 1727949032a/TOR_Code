using System;
using System.IO;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200009E RID: 158
	public class TORVoiceOverModel : DefaultVoiceOverModel
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00023290 File Offset: 0x00021490
		public override string GetSoundPathForCharacter(CharacterObject character, VoiceObject voiceObject)
		{
			string text = base.GetSoundPathForCharacter(character, voiceObject);
			bool flag = voiceObject != null && voiceObject.VoicePaths.Count > 0 && this.ShouldOverrideBaseVoice(character, voiceObject);
			if (flag)
			{
				string text2 = voiceObject.VoicePaths[0];
				text2 = text2.Replace("$PLATFORM", "PC");
				string text3 = text2 + ".ogg";
				bool flag2 = File.Exists(text3);
				if (flag2)
				{
					text = text3;
				}
			}
			return text;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0002330C File Offset: 0x0002150C
		private bool ShouldOverrideBaseVoice(CharacterObject character, VoiceObject voiceObject)
		{
			return (character.IsVampire() && !character.IsFemale) || (character.IsElf() && !character.IsFemale) || character.Culture.StringId == "forest_bandits" || character.Culture.StringId == "steppe_bandits";
		}
	}
}
