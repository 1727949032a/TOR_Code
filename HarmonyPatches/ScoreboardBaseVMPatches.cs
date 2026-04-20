using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011F RID: 287
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class ScoreboardBaseVMPatches
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x00039D98 File Offset: 0x00037F98
		[HarmonyPrefix]
		[HarmonyPatch("TaleWorlds.MountAndBlade.ViewModelCollection.Scoreboard.ScoreboardBaseVM", "OnMainHeroDeath", MethodType.Normal)]
		public static bool OnMainHeroDeath_Prefix()
		{
			bool flag = Game.Current.GameType is Campaign && Agent.Main == null && Hero.MainHero.HasCareer(TORCareers.Necromancer);
			if (flag)
			{
				bool flag2 = Mission.Current.Agents.AnyQ((Agent x) => x.IsHero && x.IsActive() && x.GetHero() == Hero.MainHero);
				if (flag2)
				{
					return false;
				}
			}
			return true;
		}
	}
}
