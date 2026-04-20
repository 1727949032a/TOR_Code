using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.TwoDimension;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.RaiseDead
{
	// Token: 0x020001E1 RID: 481
	public static class TreeSpiritHelpers
	{
		// Token: 0x06000F45 RID: 3909 RVA: 0x0008D658 File Offset: 0x0008B858
		public static float GetSuccessChance(Hero spellsinger)
		{
			return Mathf.Min(0.7f, (float)spellsinger.GetSkillValue(TORSkills.Spellcraft) * 0.002f);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0008D688 File Offset: 0x0008B888
		public static bool CanBindTreeSpirits()
		{
			List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
			return memberHeroes.Any((Hero hero) => hero.IsSpellSinger());
		}
	}
}
