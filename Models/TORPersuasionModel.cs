using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;
using TOR_Core.CharacterDevelopment;

namespace TOR_Core.Models
{
	// Token: 0x02000091 RID: 145
	public class TORPersuasionModel : DefaultPersuasionModel
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00020FA8 File Offset: 0x0001F1A8
		public override void GetChances(PersuasionOptionArgs optionArgs, out float successChance, out float critSuccessChance, out float critFailChance, out float failChance, float difficultyMultiplier)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			float num;
			float num2;
			float num3;
			float num4;
			base.GetChances(optionArgs, out num, out num2, out num3, out num4, difficultyMultiplier);
			bool perkValue = CharacterObject.PlayerCharacter.GetPerkValue(TORPerks.Spellcraft.Improvision);
			if (perkValue)
			{
				PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.Improvision, CharacterObject.PlayerCharacter, false, ref explainedNumber, false);
			}
			successChance = MathF.Clamp(num * explainedNumber.ResultNumber, 0f, 1f);
			critFailChance = num3;
			critSuccessChance = num2;
			bool flag = successChance > 0f;
			if (flag)
			{
				critSuccessChance = successChance;
				successChance = 0f;
			}
			failChance = 1f - critSuccessChance - successChance - critFailChance;
		}
	}
}
