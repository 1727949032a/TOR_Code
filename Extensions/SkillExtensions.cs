using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;

namespace TOR_Core.Extensions
{
	// Token: 0x02000180 RID: 384
	public static class SkillExtensions
	{
		// Token: 0x06000B1C RID: 2844 RVA: 0x0006C294 File Offset: 0x0006A494
		public static List<SkillObject> GetDefaultSkills(this DefaultSkills defaultSkills)
		{
			return new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm,
				DefaultSkills.Bow,
				DefaultSkills.Crossbow,
				DefaultSkills.Throwing,
				DefaultSkills.Athletics,
				DefaultSkills.Crafting,
				DefaultSkills.Riding,
				DefaultSkills.Tactics,
				DefaultSkills.Scouting,
				DefaultSkills.Roguery,
				DefaultSkills.Charm,
				DefaultSkills.Leadership,
				DefaultSkills.Trade,
				DefaultSkills.Engineering,
				DefaultSkills.Medicine,
				DefaultSkills.Steward
			};
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0006C388 File Offset: 0x0006A588
		public static List<SkillObject> GetTorSkills(this TORSkills torSkills)
		{
			return new List<SkillObject>
			{
				TORSkills.Faith,
				TORSkills.GunPowder,
				TORSkills.Spellcraft
			};
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0006C3C8 File Offset: 0x0006A5C8
		public static List<CharacterAttribute> GetCharacterAttributes(this DefaultCharacterAttributes characterAttributes)
		{
			return new List<CharacterAttribute>
			{
				DefaultCharacterAttributes.Vigor,
				DefaultCharacterAttributes.Control,
				DefaultCharacterAttributes.Endurance,
				DefaultCharacterAttributes.Cunning,
				DefaultCharacterAttributes.Social,
				DefaultCharacterAttributes.Intelligence
			};
		}
	}
}
