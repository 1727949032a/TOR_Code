using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.CharacterDevelopment;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000239 RID: 569
	public class SpecializationAttributeGroupVM : ViewModel
	{
		// Token: 0x0600137C RID: 4988 RVA: 0x000B14F4 File Offset: 0x000AF6F4
		public SpecializationAttributeGroupVM(CharacterAttribute attribute, int attributeBonus, Dictionary<SkillObject, int> skillBonuses)
		{
			this._attribute = attribute;
			this._attributeVM = new SpecializationAttributeVM(attribute, attributeBonus);
			this._skills = new MBBindingList<SpecializationSkillItemVM>();
			List<SkillObject> skillsForAttribute = this.GetSkillsForAttribute(attribute);
			foreach (SkillObject skillObject in skillsForAttribute)
			{
				int num = (skillBonuses.ContainsKey(skillObject) ? skillBonuses[skillObject] : 0);
				this._skills.Add(new SpecializationSkillItemVM(skillObject, num));
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000B1598 File Offset: 0x000AF798
		private List<SkillObject> GetSkillsForAttribute(CharacterAttribute attribute)
		{
			List<SkillObject> list = new List<SkillObject>();
			bool flag = attribute == DefaultCharacterAttributes.Vigor;
			if (flag)
			{
				list.Add(DefaultSkills.OneHanded);
				list.Add(DefaultSkills.TwoHanded);
				list.Add(DefaultSkills.Polearm);
			}
			else
			{
				bool flag2 = attribute == DefaultCharacterAttributes.Control;
				if (flag2)
				{
					list.Add(DefaultSkills.Bow);
					list.Add(DefaultSkills.Crossbow);
					list.Add(DefaultSkills.Throwing);
				}
				else
				{
					bool flag3 = attribute == DefaultCharacterAttributes.Endurance;
					if (flag3)
					{
						list.Add(DefaultSkills.Riding);
						list.Add(DefaultSkills.Athletics);
						list.Add(DefaultSkills.Crafting);
					}
					else
					{
						bool flag4 = attribute == DefaultCharacterAttributes.Cunning;
						if (flag4)
						{
							list.Add(DefaultSkills.Scouting);
							list.Add(DefaultSkills.Tactics);
							list.Add(DefaultSkills.Roguery);
						}
						else
						{
							bool flag5 = attribute == DefaultCharacterAttributes.Social;
							if (flag5)
							{
								list.Add(DefaultSkills.Charm);
								list.Add(DefaultSkills.Leadership);
								list.Add(DefaultSkills.Trade);
							}
							else
							{
								bool flag6 = attribute == DefaultCharacterAttributes.Intelligence;
								if (flag6)
								{
									list.Add(DefaultSkills.Steward);
									list.Add(DefaultSkills.Medicine);
									list.Add(DefaultSkills.Engineering);
								}
								else
								{
									bool flag7 = attribute == TORAttributes.Discipline;
									if (flag7)
									{
										list.Add(TORSkills.Faith);
										list.Add(TORSkills.GunPowder);
										list.Add(TORSkills.Spellcraft);
									}
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x000B1731 File Offset: 0x000AF931
		[DataSourceProperty]
		public CharacterAttribute Attribute
		{
			get
			{
				return this._attribute;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x000B1739 File Offset: 0x000AF939
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x000B1744 File Offset: 0x000AF944
		[DataSourceProperty]
		public SpecializationAttributeVM AttributeVM
		{
			get
			{
				return this._attributeVM;
			}
			set
			{
				bool flag = this._attributeVM != value;
				if (flag)
				{
					this._attributeVM = value;
					base.OnPropertyChangedWithValue<SpecializationAttributeVM>(value, "AttributeVM");
				}
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x000B1778 File Offset: 0x000AF978
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x000B1780 File Offset: 0x000AF980
		[DataSourceProperty]
		public MBBindingList<SpecializationSkillItemVM> Skills
		{
			get
			{
				return this._skills;
			}
			set
			{
				bool flag = this._skills != value;
				if (flag)
				{
					this._skills = value;
					base.OnPropertyChangedWithValue<MBBindingList<SpecializationSkillItemVM>>(value, "Skills");
				}
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000B17B4 File Offset: 0x000AF9B4
		public void SetAttributeChange(int amount)
		{
			this._attributeVM.SetChange(amount);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000B17C4 File Offset: 0x000AF9C4
		public void SetSkillChange(SkillObject skill, int amount)
		{
			SpecializationSkillItemVM specializationSkillItemVM = this._skills.FirstOrDefault((SpecializationSkillItemVM s) => s.SkillId == skill.StringId);
			if (specializationSkillItemVM != null)
			{
				specializationSkillItemVM.SetChange(amount);
			}
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x000B1804 File Offset: 0x000AFA04
		public void ResetChanges()
		{
			this._attributeVM.SetChange(0);
			foreach (SpecializationSkillItemVM specializationSkillItemVM in this._skills)
			{
				specializationSkillItemVM.SetChange(0);
			}
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x000B1864 File Offset: 0x000AFA64
		public override void OnFinalize()
		{
			base.OnFinalize();
			MBBindingList<SpecializationSkillItemVM> skills = this._skills;
			if (skills != null)
			{
				skills.Clear();
			}
		}

		// Token: 0x04000AD0 RID: 2768
		private CharacterAttribute _attribute;

		// Token: 0x04000AD1 RID: 2769
		private SpecializationAttributeVM _attributeVM;

		// Token: 0x04000AD2 RID: 2770
		private MBBindingList<SpecializationSkillItemVM> _skills;
	}
}
