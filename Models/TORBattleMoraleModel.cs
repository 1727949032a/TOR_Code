using System;
using System.Runtime.CompilerServices;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200006C RID: 108
	public class TORBattleMoraleModel : SandboxBattleMoraleModel
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x0001461C File Offset: 0x0001281C
		public override bool CanPanicDueToMorale(Agent agent)
		{
			CharacterObject partyLeaderCharacter = agent.GetPartyLeaderCharacter();
			bool flag = partyLeaderCharacter != null && partyLeaderCharacter.GetPerkValue(TORPerks.GunPowder.SteelTerror) && agent.HasAttribute("ArtilleryCrew");
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = agent.IsUndead() || agent.IsUnbreakable() || agent.IsTreeSpirit() || agent.Origin is SummonedAgentOrigin;
				flag2 = !flag3 && base.CanPanicDueToMorale(agent);
			}
			return flag2;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00014694 File Offset: 0x00012894
		public override float GetEffectiveInitialMorale(Agent agent, float baseMorale)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			float num;
			if (flag)
			{
				num = baseMorale;
			}
			else
			{
				num = base.GetEffectiveInitialMorale(agent, baseMorale);
			}
			return num;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000146C4 File Offset: 0x000128C4
		[return: TupleElementNames(new string[] { "affectedSideMaxMoraleLoss", "affectorSideMaxMoraleGain" })]
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentIncapacitated(Agent affectedAgent, AgentState affectedAgentState, Agent affectorAgent, in KillingBlow killingBlow)
		{
			ValueTuple<float, float> valueTuple = base.CalculateMaxMoraleChangeDueToAgentIncapacitated(affectedAgent, affectedAgentState, affectorAgent, ref killingBlow);
			MobileParty originMobileParty = affectorAgent.GetOriginMobileParty();
			bool? flag;
			if (originMobileParty == null)
			{
				flag = null;
			}
			else
			{
				Hero leaderHero = originMobileParty.LeaderHero;
				flag = ((leaderHero != null) ? new bool?(leaderHero.GetPerkValue(TORPerks.GunPowder.SteelTerror)) : null);
			}
			bool? flag2 = flag;
			bool flag3 = flag2.GetValueOrDefault() && killingBlow.WeaponRecordWeaponFlags.HasAnyFlag(WeaponFlags.AffectsArea | WeaponFlags.AffectsAreaBig) && (killingBlow.WeaponClass == 20 || killingBlow.WeaponClass == 15 || killingBlow.WeaponClass == 19);
			if (flag3)
			{
				MobileParty originMobileParty2 = affectorAgent.GetOriginMobileParty();
				ExplainedNumber explainedNumber = new ExplainedNumber(valueTuple.Item1, false, null);
				PerkHelper.AddPerkBonusForParty(TORPerks.GunPowder.SteelTerror, originMobileParty2, true, ref explainedNumber, false);
				valueTuple.Item1 = explainedNumber.ResultNumber;
			}
			Hero mainHero = Hero.MainHero;
			bool flag4 = mainHero != null && mainHero.HasAnyCareer();
			if (flag4)
			{
				ExplainedNumber explainedNumber2 = new ExplainedNumber(valueTuple.Item1, false, null);
				CareerHelper.ApplyCombatCareerPassives(Hero.MainHero, ref explainedNumber2, PassiveEffectType.MoraleDamageToEnemyOnKill, affectorAgent, affectedAgent, true);
				valueTuple.Item1 = explainedNumber2.ResultNumber;
			}
			return valueTuple;
		}
	}
}
