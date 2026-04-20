using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000238 RID: 568
	public class TORSpecializationGainedPropertiesVM : ViewModel
	{
		// Token: 0x06001376 RID: 4982 RVA: 0x000B0E98 File Offset: 0x000AF098
		public TORSpecializationGainedPropertiesVM(CharacterCreationManager manager)
		{
			this._manager = manager;
			this._gainGroups = new MBBindingList<SpecializationAttributeGroupVM>();
			this.InitializeAttributeGroups();
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x000B0EBB File Offset: 0x000AF0BB
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x000B0EC4 File Offset: 0x000AF0C4
		[DataSourceProperty]
		public MBBindingList<SpecializationAttributeGroupVM> GainGroups
		{
			get
			{
				return this._gainGroups;
			}
			set
			{
				bool flag = this._gainGroups != value;
				if (flag)
				{
					this._gainGroups = value;
					base.OnPropertyChangedWithValue<MBBindingList<SpecializationAttributeGroupVM>>(value, "GainGroups");
				}
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x000B0EF8 File Offset: 0x000AF0F8
		private void InitializeAttributeGroups()
		{
			Dictionary<SkillObject, int> dictionary = new Dictionary<SkillObject, int>();
			Dictionary<CharacterAttribute, int> dictionary2 = new Dictionary<CharacterAttribute, int>();
			foreach (KeyValuePair<NarrativeMenu, NarrativeMenuOption> keyValuePair in this._manager.SelectedOptions)
			{
				NarrativeMenuOption value = keyValuePair.Value;
				bool flag = value.Args.FocusToAdd > 0;
				if (flag)
				{
					foreach (SkillObject skillObject in value.Args.AffectedSkills)
					{
						int num;
						bool flag2 = dictionary.TryGetValue(skillObject, out num);
						if (flag2)
						{
							dictionary[skillObject] = num + value.Args.FocusToAdd;
						}
						else
						{
							dictionary[skillObject] = value.Args.FocusToAdd;
						}
					}
				}
				bool flag3 = value.Args.EffectedAttribute != null && value.Args.AttributeLevelToAdd > 0;
				if (flag3)
				{
					CharacterAttribute effectedAttribute = value.Args.EffectedAttribute;
					int num2;
					bool flag4 = dictionary2.TryGetValue(effectedAttribute, out num2);
					if (flag4)
					{
						dictionary2[effectedAttribute] = num2 + value.Args.AttributeLevelToAdd;
					}
					else
					{
						dictionary2[effectedAttribute] = value.Args.AttributeLevelToAdd;
					}
				}
			}
			foreach (CharacterAttribute characterAttribute in Attributes.All)
			{
				int num3 = (dictionary2.ContainsKey(characterAttribute) ? dictionary2[characterAttribute] : 0);
				this._gainGroups.Add(new SpecializationAttributeGroupVM(characterAttribute, num3, dictionary));
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000B1118 File Offset: 0x000AF318
		public void UpdateFromOption(SpecializationOption option)
		{
			foreach (SpecializationAttributeGroupVM specializationAttributeGroupVM in this._gainGroups)
			{
				specializationAttributeGroupVM.ResetChanges();
			}
			bool flag = option == null;
			if (!flag)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				bool flag2 = option.SkillsToIncrease != null;
				if (flag2)
				{
					foreach (string text in option.SkillsToIncrease)
					{
						bool flag3 = text.StartsWith("-");
						string text2 = (flag3 ? text.Substring(1) : text);
						int num = (flag3 ? (-1) : 1);
						int num2;
						bool flag4 = dictionary.TryGetValue(text2, out num2);
						if (flag4)
						{
							dictionary[text2] = num2 + num;
						}
						else
						{
							dictionary[text2] = num;
						}
					}
				}
				bool flag5 = option.AttributesToIncrease != null && option.AttributesToIncrease.Length != 0;
				if (flag5)
				{
					Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					foreach (string text3 in option.AttributesToIncrease)
					{
						bool flag6 = text3.StartsWith("-");
						string text4 = (flag6 ? text3.Substring(1) : text3);
						int num3 = (flag6 ? (-1) : 1);
						bool flag7 = dictionary2.ContainsKey(text4);
						if (flag7)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text5 = text4;
							dictionary3[text5] += num3;
						}
						else
						{
							dictionary2[text4] = num3;
						}
					}
					using (Dictionary<string, int>.Enumerator enumerator2 = dictionary2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<string, int> kvp2 = enumerator2.Current;
							SpecializationAttributeGroupVM specializationAttributeGroupVM2 = this._gainGroups.FirstOrDefault((SpecializationAttributeGroupVM g) => g.Attribute.StringId.Equals(kvp2.Key, StringComparison.OrdinalIgnoreCase));
							bool flag8 = specializationAttributeGroupVM2 != null;
							if (flag8)
							{
								specializationAttributeGroupVM2.SetAttributeChange(kvp2.Value);
							}
							else
							{
								TORCommon.Log("[UpdateFromOption]   ERROR: Could not find attribute group for '" + kvp2.Key + "'", LogLevel.Error);
							}
						}
					}
				}
				using (Dictionary<string, int>.Enumerator enumerator3 = dictionary.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<string, int> kvp = enumerator3.Current;
						SkillObject skill = Skills.All.FirstOrDefault((SkillObject s) => s.StringId == kvp.Key);
						bool flag9 = skill != null;
						if (flag9)
						{
							Func<SpecializationSkillItemVM, bool> <>9__3;
							SpecializationAttributeGroupVM specializationAttributeGroupVM3 = this._gainGroups.FirstOrDefault(delegate(SpecializationAttributeGroupVM g)
							{
								IEnumerable<SpecializationSkillItemVM> skills = g.Skills;
								Func<SpecializationSkillItemVM, bool> func;
								if ((func = <>9__3) == null)
								{
									func = (<>9__3 = (SpecializationSkillItemVM s) => s.SkillId == skill.StringId);
								}
								return skills.Any(func);
							});
							bool flag10 = specializationAttributeGroupVM3 != null;
							if (flag10)
							{
								specializationAttributeGroupVM3.SetSkillChange(skill, kvp.Value);
							}
							else
							{
								TORCommon.Log("[UpdateFromOption]   ERROR: Could not find group for skill " + kvp.Key, LogLevel.Error);
							}
						}
						else
						{
							TORCommon.Log("[UpdateFromOption]   ERROR: Could not find skill object for " + kvp.Key, LogLevel.Error);
						}
					}
				}
			}
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x000B1488 File Offset: 0x000AF688
		public override void OnFinalize()
		{
			base.OnFinalize();
			foreach (SpecializationAttributeGroupVM specializationAttributeGroupVM in this._gainGroups)
			{
				specializationAttributeGroupVM.OnFinalize();
			}
			MBBindingList<SpecializationAttributeGroupVM> gainGroups = this._gainGroups;
			if (gainGroups != null)
			{
				gainGroups.Clear();
			}
		}

		// Token: 0x04000ACD RID: 2765
		public const int BaseAttributeValue = 2;

		// Token: 0x04000ACE RID: 2766
		private MBBindingList<SpecializationAttributeGroupVM> _gainGroups;

		// Token: 0x04000ACF RID: 2767
		private CharacterCreationManager _manager;
	}
}
