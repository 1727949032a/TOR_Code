using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000315 RID: 789
	public class MindControlScript : CareerAbilityScript
	{
		// Token: 0x06001A2E RID: 6702 RVA: 0x000DA8FC File Offset: 0x000D8AFC
		protected override void OnInit()
		{
			base.OnInit();
			this._caster = base.CasterAgent;
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x000DA914 File Offset: 0x000D8B14
		protected override void OnBeforeTick(float dt)
		{
			this._init = false;
			bool init = this._init;
			if (!init)
			{
				this._targetPosition = base.CurrentGlobalPosition;
				this._init = true;
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x000DA94C File Offset: 0x000D8B4C
		protected override void OnAfterTick(float dt)
		{
			base.OnBeforeTick(dt);
			int amountOfTries = this.GetAmountOfTries();
			MBList<Agent> nearbyEnemyAgents = Mission.Current.GetNearbyEnemyAgents(this._targetPosition.AsVec2, 5f, this._caster.Team, new MBList<Agent>());
			float scaleVariable = base.Ability.Template.ScaleVariable1;
			foreach (Agent agent in nearbyEnemyAgents.TakeRandom(amountOfTries))
			{
				int num = agent.Character.Level - Hero.MainHero.Level;
				float num2 = agent.Health / agent.HealthLimit;
				float num3 = (float)num * 0.02f * num2;
				bool flag = Hero.MainHero.HasCareerChoice("ByAllMeansKeystone");
				if (flag)
				{
					num3 -= 0.1f;
				}
				float num4 = scaleVariable - num3;
				bool flag2 = MBRandom.RandomFloat < num4;
				if (flag2)
				{
					this.SetupMindControl(agent);
				}
				else
				{
					this.HandleMissed(agent);
				}
			}
			this._init = true;
			base.Stop();
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000DAA80 File Offset: 0x000D8C80
		private int GetAmountOfTries()
		{
			int num = 1;
			bool flag = Hero.MainHero.HasCareerChoice("CaelithsWisdomKeystone");
			if (flag)
			{
				num++;
				num += 2;
			}
			bool flag2 = Hero.MainHero.HasCareerChoice("UnrestrictedMagicKeystone");
			if (flag2)
			{
				num++;
			}
			bool flag3 = Hero.MainHero.HasCareerChoice("ForbiddenScrollsOfSapheryKeystone");
			if (flag3)
			{
				num++;
			}
			bool flag4 = Hero.MainHero.HasCareerChoice("ByAllMeansKeystone");
			if (flag4)
			{
				num++;
			}
			bool flag5 = Hero.MainHero.HasCareerChoice("SoulBindingKeystone");
			if (flag5)
			{
				num++;
			}
			bool flag6 = Hero.MainHero.HasCareerChoice("LegendsOfMalokKeystone");
			if (flag6)
			{
				num++;
			}
			bool flag7 = Hero.MainHero.HasCareerChoice("SecretOfFellfangKeystone");
			if (flag7)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000DAB54 File Offset: 0x000D8D54
		private void SetupMindControl(Agent target)
		{
			Team team = this._caster.Team;
			bool flag = target == null || target.State != AgentState.Active || target.IsFadingOut();
			if (!flag)
			{
				target.SetTeam(team, false);
				bool flag2 = Hero.MainHero.HasCareerChoice("SoulBindingKeystone");
				if (flag2)
				{
					target.Health = target.HealthLimit;
				}
				target.ApplyStatusEffect("fellfang_mark", this._caster, 999999f, true, false, false, -1);
				bool flag3 = Hero.MainHero.HasCareerChoice("SecretOfFellfangKeystone");
				if (flag3)
				{
					Hero.MainHero.AddWindsOfMagic(1f);
				}
			}
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x000DABF4 File Offset: 0x000D8DF4
		private void HandleMissed(Agent agent)
		{
			bool flag = Hero.MainHero.HasCareerChoice("UnrestrictedMagicKeystone");
			if (flag)
			{
				TriggeredEffect triggeredEffect = TriggeredEffectManager.CreateNew("apply_fellfang_fire");
				triggeredEffect.Trigger(agent.Position, Vec3.Up, Agent.Main, Agent.Main.GetCareerAbility().Template, new MBList<Agent> { agent }, -1);
			}
		}

		// Token: 0x04000E17 RID: 3607
		private Agent _caster;

		// Token: 0x04000E18 RID: 3608
		private float _radius;

		// Token: 0x04000E19 RID: 3609
		private bool _mindControl;

		// Token: 0x04000E1A RID: 3610
		private bool _sucessfulControl;

		// Token: 0x04000E1B RID: 3611
		private Vec3 _targetPosition;

		// Token: 0x04000E1C RID: 3612
		private bool _init;
	}
}
