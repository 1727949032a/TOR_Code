using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000277 RID: 631
	public class SummonScript : ITriggeredScript
	{
		// Token: 0x0600151E RID: 5406 RVA: 0x000BC2CD File Offset: 0x000BA4CD
		public void OnInit(string troopId, int number)
		{
			this.SummonedUnitID = troopId;
			this.NumberToSummon = number;
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x000BC2E0 File Offset: 0x000BA4E0
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = !TORSummonHelper.CanSummon();
			if (!flag)
			{
				AgentBuildData agentBuildData = TORSummonHelper.GetAgentBuildData(triggeredByAgent, this.SummonedUnitID);
				int num = 0;
				bool flag2 = Game.Current.GameType is Campaign;
				if (flag2)
				{
					bool flag3 = triggeredByAgent.GetHero() == Hero.MainHero && Hero.MainHero.HasCareer(TORCareers.Necromancer);
					if (flag3)
					{
						bool flag4 = Hero.MainHero.HasCareerChoice("GrimoireNecrisPassive4");
						if (flag4)
						{
							List<ItemObject> characterEquipment = triggeredByAgent.Character.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot);
							foreach (ItemObject itemObject in characterEquipment)
							{
								num += itemObject.GetTraits().Count;
							}
						}
					}
				}
				Vec3 vec = position;
				int num2 = this.NumberToSummon + num;
				int clampedSummonCount = TORSummonHelper.GetClampedSummonCount(num2);
				for (int i = 1; i < clampedSummonCount + 1; i++)
				{
					vec = Mission.Current.GetRandomPositionAroundPoint(vec, 0.1f, 0.6f, false);
					TORSummonHelper.SpawnAgent(agentBuildData, vec, true);
				}
				bool flag5 = Game.Current.GameType is Campaign && triggeredByAgent.GetHero() == Hero.MainHero;
				if (flag5)
				{
					bool flag6 = Hero.MainHero.HasCareer(TORCareers.Necromancer);
					if (flag6)
					{
						int num3 = 50;
						int num4 = num3 * clampedSummonCount;
						CareerHelper.ApplyCareerAbilityCharge(num4, ChargeType.Custom, AttackTypeMask.Spell, triggeredByAgent, null, default(AttackCollisionData));
					}
				}
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x000BC47C File Offset: 0x000BA67C
		// (set) Token: 0x06001521 RID: 5409 RVA: 0x000BC484 File Offset: 0x000BA684
		public string SummonedUnitID { get; private set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x000BC48D File Offset: 0x000BA68D
		// (set) Token: 0x06001523 RID: 5411 RVA: 0x000BC495 File Offset: 0x000BA695
		public int NumberToSummon { get; private set; }
	}
}
