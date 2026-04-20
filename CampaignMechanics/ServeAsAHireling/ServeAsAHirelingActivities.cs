using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;

namespace TOR_Core.CampaignMechanics.ServeAsAHireling
{
	// Token: 0x020001CD RID: 461
	public class ServeAsAHirelingActivities
	{
		// Token: 0x06000E4E RID: 3662 RVA: 0x00085B50 File Offset: 0x00083D50
		public ServeAsAHirelingActivities()
		{
			this._activitySets = new Dictionary<CareerObject, List<SkillObject>>
			{
				{
					TORCareers.BlackGrailKnight,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.Charm,
						DefaultSkills.Riding,
						DefaultSkills.Polearm,
						DefaultSkills.Roguery
					}
				},
				{
					TORCareers.GrailKnight,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.Charm,
						DefaultSkills.Riding,
						DefaultSkills.Polearm,
						TORSkills.Faith
					}
				},
				{
					TORCareers.GrailDamsel,
					new List<SkillObject>(5)
					{
						DefaultSkills.Riding,
						TORSkills.Spellcraft,
						TORSkills.Faith,
						DefaultSkills.Steward,
						DefaultSkills.Medicine
					}
				},
				{
					TORCareers.Necromancer,
					new List<SkillObject>(5)
					{
						TORSkills.Spellcraft,
						DefaultSkills.Roguery,
						DefaultSkills.Medicine,
						DefaultSkills.Leadership,
						DefaultSkills.Steward
					}
				},
				{
					TORCareers.BloodKnight,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.TwoHanded,
						DefaultSkills.Riding,
						DefaultSkills.Tactics,
						DefaultSkills.Leadership
					}
				},
				{
					TORCareers.MinorVampire,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.Charm,
						TORSkills.Spellcraft,
						DefaultSkills.Roguery,
						DefaultSkills.Leadership
					}
				},
				{
					TORCareers.Necrarch,
					new List<SkillObject>(5)
					{
						TORSkills.Spellcraft,
						DefaultSkills.Roguery,
						DefaultSkills.Medicine,
						DefaultSkills.Engineering,
						DefaultSkills.Steward
					}
				},
				{
					TORCareers.Mercenary,
					new List<SkillObject>(5)
					{
						DefaultSkills.TwoHanded,
						DefaultSkills.Bow,
						TORSkills.GunPowder,
						DefaultSkills.Trade,
						DefaultSkills.Tactics
					}
				},
				{
					TORCareers.ImperialMagister,
					new List<SkillObject>(5)
					{
						TORSkills.Spellcraft,
						DefaultSkills.Steward,
						DefaultSkills.OneHanded,
						DefaultSkills.Medicine,
						DefaultSkills.Tactics
					}
				},
				{
					TORCareers.WitchHunter,
					new List<SkillObject>(5)
					{
						DefaultSkills.TwoHanded,
						DefaultSkills.Crossbow,
						TORSkills.GunPowder,
						TORSkills.Faith,
						DefaultSkills.OneHanded
					}
				},
				{
					TORCareers.WarriorPriest,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.TwoHanded,
						DefaultSkills.Athletics,
						DefaultSkills.Medicine,
						TORSkills.Faith
					}
				},
				{
					TORCareers.WarriorPriestUlric,
					new List<SkillObject>(5)
					{
						DefaultSkills.Scouting,
						DefaultSkills.TwoHanded,
						DefaultSkills.Athletics,
						DefaultSkills.Leadership,
						TORSkills.Faith
					}
				},
				{
					TORCareers.KnightOldWorld,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.TwoHanded,
						DefaultSkills.Polearm,
						DefaultSkills.Riding,
						DefaultSkills.Leadership
					}
				},
				{
					TORCareers.Waywatcher,
					new List<SkillObject>(5)
					{
						DefaultSkills.Bow,
						DefaultSkills.Scouting,
						DefaultSkills.Roguery,
						DefaultSkills.Athletics,
						DefaultSkills.Medicine
					}
				},
				{
					TORCareers.Spellsinger,
					new List<SkillObject>(5)
					{
						TORSkills.Spellcraft,
						DefaultSkills.Riding,
						TORSkills.Faith,
						DefaultSkills.Charm,
						DefaultSkills.Medicine
					}
				},
				{
					TORCareers.Warden,
					new List<SkillObject>(5)
					{
						DefaultSkills.Polearm,
						DefaultSkills.Throwing,
						DefaultSkills.Bow,
						DefaultSkills.Scouting,
						DefaultSkills.Leadership
					}
				},
				{
					TORCareers.GreyLord,
					new List<SkillObject>(5)
					{
						TORSkills.Spellcraft,
						DefaultSkills.Steward,
						DefaultSkills.Leadership,
						DefaultSkills.Charm,
						DefaultSkills.Medicine
					}
				},
				{
					TORCareers.Ironbreaker,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.Crafting,
						DefaultSkills.Scouting,
						DefaultSkills.Athletics,
						TORSkills.GunPowder
					}
				},
				{
					TORCareers.Slayer,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.TwoHanded,
						DefaultSkills.Athletics,
						TORSkills.Faith,
						DefaultSkills.Medicine
					}
				},
				{
					TORCareers.Runelord,
					new List<SkillObject>(5)
					{
						DefaultSkills.TwoHanded,
						TORSkills.Faith,
						DefaultSkills.Crafting,
						DefaultSkills.OneHanded,
						DefaultSkills.Trade
					}
				},
				{
					TORCareers.OrcBoss,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						DefaultSkills.TwoHanded,
						DefaultSkills.Polearm,
						DefaultSkills.Athletics,
						DefaultSkills.Leadership
					}
				},
				{
					TORCareers.OrcShaman,
					new List<SkillObject>(5)
					{
						DefaultSkills.OneHanded,
						TORSkills.Spellcraft,
						TORSkills.Faith,
						DefaultSkills.Medicine,
						DefaultSkills.Scouting
					}
				}
			};
			foreach (CareerObject careerObject in TORCareers.All)
			{
				bool flag = !this._activitySets.ContainsKey(careerObject);
				if (flag)
				{
					string text = "Zerca register the hireling career acitivities, you dumb ass! missing : ";
					TextObject name = careerObject.Name;
					throw new Exception(text + ((name != null) ? name.ToString() : null));
				}
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0008629C File Offset: 0x0008449C
		public List<SkillObject> GetHirelingActivities(CareerObject careerObject)
		{
			List<SkillObject> list;
			bool flag = this._activitySets.TryGetValue(careerObject, out list);
			List<SkillObject> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				list2 = new List<SkillObject>();
			}
			return list2;
		}

		// Token: 0x04000916 RID: 2326
		private readonly Dictionary<CareerObject, List<SkillObject>> _activitySets;
	}
}
