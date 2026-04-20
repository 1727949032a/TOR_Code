using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Extensions
{
	// Token: 0x02000181 RID: 385
	public static class TeamExtensions
	{
		// Token: 0x06000B1F RID: 2847 RVA: 0x0006C42C File Offset: 0x0006A62C
		public static List<Formation> GetFormations(this Team team)
		{
			return team.FormationsIncludingEmpty.FindAll((Formation form) => form.CountOfUnits > 0);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0006C468 File Offset: 0x0006A668
		public static List<Formation> GetFormationsIncludingSpecial(this Team team)
		{
			return team.FormationsIncludingSpecialAndEmpty.FindAll((Formation form) => form.CountOfUnits > 0);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0006C4A4 File Offset: 0x0006A6A4
		public static List<Team> GetEnemyTeams(this Team team)
		{
			return Mission.Current.Teams.Where((Team x) => x.IsEnemyOf(team)).ToList<Team>();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0006C4E4 File Offset: 0x0006A6E4
		public static List<Team> GetAllyTeams(this Team team)
		{
			return Mission.Current.Teams.Where((Team x) => x.IsFriendOf(team)).ToList<Team>();
		}
	}
}
