using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000076 RID: 118
	public class TORCombatXpModel : DefaultCombatXpModel
	{
		// Token: 0x0600032E RID: 814 RVA: 0x00016308 File Offset: 0x00014508
		public override SkillObject GetSkillForWeapon(WeaponComponentData weapon, bool isSiegeWeaponHit)
		{
			SkillObject skillObject = DefaultSkills.Athletics;
			SkillObject skillForWeapon = base.GetSkillForWeapon(weapon, isSiegeWeaponHit);
			bool flag = skillForWeapon != null;
			if (flag)
			{
				skillObject = skillForWeapon;
			}
			return skillObject;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00016334 File Offset: 0x00014534
		public override ExplainedNumber GetXpFromHit(CharacterObject attackerTroop, CharacterObject captain, CharacterObject attackedTroop, PartyBase party, int damage, bool isFatal, CombatXpModel.MissionTypeEnum missionType)
		{
			bool isProcessingSpellHit = TORSpellBlowHelper.IsProcessingSpellHit;
			ExplainedNumber explainedNumber;
			if (isProcessingSpellHit)
			{
				explainedNumber = new ExplainedNumber(0f, false, null);
			}
			else
			{
				ExplainedNumber xpFromHit = base.GetXpFromHit(attackerTroop, captain, attackedTroop, party, damage, isFatal, missionType);
				float sumOfFactors = xpFromHit.SumOfFactors;
				float num = this.AdjustXpMultiplierToBattle(missionType);
				xpFromHit.AddFactor((sumOfFactors + 1f) * (num - 1f), null);
				bool flag = missionType > CombatXpModel.MissionTypeEnum.Battle;
				if (flag)
				{
					explainedNumber = xpFromHit;
				}
				else
				{
					bool flag2 = party == null || (party != PartyBase.MainParty && !MobileParty.MainParty.LeaderHero.HasAnyCareer());
					if (flag2)
					{
						explainedNumber = xpFromHit;
					}
					else
					{
						List<string> allCareerChoices = MobileParty.MainParty.LeaderHero.GetAllCareerChoices();
						bool flag3 = isFatal && attackerTroop.Tier > 3 && party.MobileParty == MobileParty.MainParty && allCareerChoices.Contains("PeerlessWarriorPassive3");
						if (flag3)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("PeerlessWarriorPassive3");
							bool flag4 = choice != null;
							if (flag4)
							{
								xpFromHit.AddFactor(choice.GetPassiveValue(), null);
							}
						}
						bool flag5 = isFatal && party.MobileParty == MobileParty.MainParty && MobileParty.MainParty.HasBlessing("cult_of_ulric");
						if (flag5)
						{
							xpFromHit.AddFactor(0.2f, null);
						}
						bool flag6 = attackedTroop.IsHero && party.MobileParty == MobileParty.MainParty && MobileParty.MainParty.HasBlessing("cult_of_myrmidia");
						if (flag6)
						{
							xpFromHit.AddFactor(0.1f, null);
						}
						bool flag7 = ((party != null) ? party.MobileParty : null) != null && attackerTroop != null;
						if (flag7)
						{
							MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(party.MobileParty.StringId);
							List<string> list;
							bool flag8 = partyInfoFor != null && partyInfoFor.TroopAttributes.TryGetValue(attackerTroop.StringId, out list);
							if (flag8)
							{
								bool flag9 = list.Contains("MyrmidiaSeal2");
								if (flag9)
								{
									xpFromHit.AddFactor(0.1f, null);
								}
							}
						}
						explainedNumber = xpFromHit;
					}
				}
			}
			return explainedNumber;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00016548 File Offset: 0x00014748
		public float AdjustXpMultiplierToBattle(CombatXpModel.MissionTypeEnum missionType)
		{
			float num = 1f;
			if (!true)
			{
			}
			float num2;
			switch (missionType)
			{
			case CombatXpModel.MissionTypeEnum.Battle:
				num2 = 1f;
				break;
			case CombatXpModel.MissionTypeEnum.PracticeFight:
				num2 = 0.125f;
				break;
			case CombatXpModel.MissionTypeEnum.Tournament:
				num2 = 0.4f;
				break;
			case CombatXpModel.MissionTypeEnum.SimulationBattle:
				num2 = 0.9f;
				break;
			case CombatXpModel.MissionTypeEnum.NoXp:
				num2 = 1f;
				break;
			default:
				num2 = 1f;
				break;
			}
			if (!true)
			{
			}
			float num3 = num2;
			return num / num3;
		}
	}
}
