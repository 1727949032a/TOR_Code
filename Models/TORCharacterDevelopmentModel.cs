using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000070 RID: 112
	public class TORCharacterDevelopmentModel : DefaultCharacterDevelopmentModel
	{
		// Token: 0x06000315 RID: 789 RVA: 0x00014FB4 File Offset: 0x000131B4
		public override SkillObject GetNextSkillToAddFocus(Hero hero)
		{
			SkillObject skillObject = null;
			float num = float.MinValue;
			foreach (SkillObject skillObject2 in Skills.All)
			{
				bool flag = hero.HeroDeveloper.CanAddFocusToSkill(skillObject2);
				if (flag)
				{
					bool flag2 = hero.IsDwarf() && skillObject2 == DefaultSkills.Riding && hero.CharacterObject != CharacterObject.PlayerCharacter;
					if (!flag2)
					{
						int focus = hero.HeroDeveloper.GetFocus(skillObject2);
						float num2 = (float)hero.GetSkillValue(skillObject2) - Campaign.Current.Models.CharacterDevelopmentModel.CalculateLearningLimit(hero.CharacterAttributes, focus, skillObject2, false).ResultNumber;
						bool flag3 = num2 > num;
						if (flag3)
						{
							num = num2;
							skillObject = skillObject2;
						}
					}
				}
			}
			return skillObject;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000150AC File Offset: 0x000132AC
		public override void GetTraitLevelForTraitXp(Hero hero, TraitObject trait, int xpValue, out int traitLevel, out int clampedTraitXp)
		{
			base.GetTraitLevelForTraitXp(hero, trait, xpValue, out traitLevel, out clampedTraitXp);
			bool flag = xpValue < -500;
			if (!flag)
			{
				bool flag2 = hero.Culture.StringId == "vlandia";
				if (flag2)
				{
					bool flag3 = trait.StringId == "Valor" && xpValue < 0;
					if (!flag3)
					{
						bool flag4 = trait.StringId == "Mercy" || trait.StringId == "Honor" || trait.StringId == "Valor";
						if (flag4)
						{
							hero.AddCustomResource("Chivalry", (float)xpValue);
						}
					}
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0001515F File Offset: 0x0001335F
		public override int AttributePointsAtStart
		{
			get
			{
				return base.AttributePointsAtStart + 3;
			}
		}
	}
}
