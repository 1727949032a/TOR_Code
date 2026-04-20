using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x0200018D RID: 397
	public class HeroExtendedInfo
	{
		// Token: 0x06000B6F RID: 2927 RVA: 0x0006DD18 File Offset: 0x0006BF18
		public HeroExtendedInfo(CharacterObject character)
		{
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0006DD9D File Offset: 0x0006BF9D
		public CharacterObject BaseCharacter
		{
			get
			{
				return this._baseCharacter;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0006DDA8 File Offset: 0x0006BFA8
		public void AddCustomResource(string id, float amount)
		{
			bool flag = !CustomResourceManager.DoesResourceObjectExist(id);
			if (!flag)
			{
				bool flag2 = this.CustomResources.ContainsKey(id);
				if (flag2)
				{
					this.CustomResources[id] = Math.Max(0f, this.CustomResources[id] + amount);
					bool flag3 = id == "WindsOfMagic";
					if (flag3)
					{
						this.CustomResources[id] = Math.Min(this.MaxWindsOfMagic, this.CustomResources[id]);
					}
					else
					{
						this.CustomResources[id] = Math.Min((float)TORConfig.MaximumCustomResourceValue, this.CustomResources[id]);
					}
				}
				else
				{
					this.CustomResources.Add(id, amount);
					bool flag4 = id == "WindsOfMagic";
					if (flag4)
					{
						this.CustomResources[id] = Math.Min(this.MaxWindsOfMagic, this.CustomResources[id]);
					}
					else
					{
						this.CustomResources[id] = Math.Min((float)TORConfig.MaximumCustomResourceValue, this.CustomResources[id]);
					}
				}
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0006DECC File Offset: 0x0006C0CC
		public void SetCustomResourceValue(string id, float amount)
		{
			bool flag = !CustomResourceManager.DoesResourceObjectExist(id);
			if (!flag)
			{
				bool flag2 = this.CustomResources.ContainsKey(id);
				if (flag2)
				{
					this.CustomResources[id] = Math.Max(0f, amount);
					bool flag3 = id == "WindsOfMagic";
					if (flag3)
					{
						this.CustomResources[id] = Math.Min(this.MaxWindsOfMagic, this.CustomResources[id]);
					}
					else
					{
						this.CustomResources[id] = Math.Min((float)TORConfig.MaximumCustomResourceValue, this.CustomResources[id]);
					}
				}
				else
				{
					this.CustomResources.Add(id, amount);
					bool flag4 = id == "WindsOfMagic";
					if (flag4)
					{
						this.CustomResources[id] = Math.Min(this.MaxWindsOfMagic, this.CustomResources[id]);
					}
					else
					{
						this.CustomResources[id] = Math.Min((float)TORConfig.MaximumCustomResourceValue, this.CustomResources[id]);
					}
				}
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0006DFE0 File Offset: 0x0006C1E0
		public float GetCustomResourceValue(string id)
		{
			bool flag = this.CustomResources.ContainsKey(id);
			float num;
			if (flag)
			{
				num = this.CustomResources[id];
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0006E018 File Offset: 0x0006C218
		public Dictionary<CustomResource, float> GetCustomResources()
		{
			return this.CustomResources.ToDictionary((KeyValuePair<string, float> x) => CustomResourceManager.GetResourceObject(x.Key), (KeyValuePair<string, float> x) => x.Value);
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0006E074 File Offset: 0x0006C274
		public float MaxWindsOfMagic
		{
			get
			{
				bool flag = !(Game.Current.GameType is Campaign);
				float num;
				if (flag)
				{
					num = 50f;
				}
				else
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					num = abilityModel.GetMaximumWindsOfMagic(this.BaseCharacter);
				}
				return num;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0006E0C4 File Offset: 0x0006C2C4
		public float WindsOfMagicRechargeRate
		{
			get
			{
				bool flag = !(Game.Current.GameType is Campaign);
				float num;
				if (flag)
				{
					num = 0.2f;
				}
				else
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					num = abilityModel.GetWindsRechargeRate(this.BaseCharacter);
				}
				return num;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0006E114 File Offset: 0x0006C314
		public List<LoreObject> KnownLores
		{
			get
			{
				List<LoreObject> list = new List<LoreObject>();
				this.EnsureKnownLores();
				foreach (string text in this._knownLores)
				{
					list.Add(LoreObject.GetLore(text));
				}
				return list;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0006E184 File Offset: 0x0006C384
		public List<string> AllAbilities
		{
			get
			{
				List<string> list = new List<string>();
				bool flag = this._baseCharacter != null;
				if (flag)
				{
					list.AddRange(this._baseCharacter.GetAbilities());
					bool flag2 = list.Count <= 0 && this._baseCharacter.OriginalCharacter != null && this._baseCharacter.OriginalCharacter.IsTemplate;
					if (flag2)
					{
						list.AddRange(this._baseCharacter.OriginalCharacter.GetAbilities());
					}
				}
				list.AddRange(this.AcquiredAbilities);
				return list;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0006E214 File Offset: 0x0006C414
		public List<string> AllAttributes
		{
			get
			{
				List<string> list = new List<string>();
				bool flag = this._baseCharacter != null;
				if (flag)
				{
					list.AddRange(this._baseCharacter.GetAttributes());
					bool flag2 = list.Count <= 0 && this._baseCharacter.OriginalCharacter != null && this._baseCharacter.OriginalCharacter.IsTemplate;
					if (flag2)
					{
						list.AddRange(this._baseCharacter.OriginalCharacter.GetAttributes());
					}
				}
				list.AddRange(this.AcquiredAttributes);
				return list;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0006E2A4 File Offset: 0x0006C4A4
		public List<string> SelectedAbilities
		{
			get
			{
				bool flag = this._selectedAbilities.Count > 0;
				List<string> list;
				if (flag)
				{
					list = this._selectedAbilities;
				}
				else
				{
					list = this.AllAbilities;
				}
				return list;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0006E2D8 File Offset: 0x0006C4D8
		public ReligionObject DominantReligion
		{
			get
			{
				bool flag = this.ReligionDevotionLevels.Count == 0 || this.ReligionDevotionLevels.Values.Sum() == 0;
				ReligionObject religionObject;
				if (flag)
				{
					religionObject = null;
				}
				else
				{
					KeyValuePair<string, int> dominantTuple = this.ReligionDevotionLevels.MaxBy((KeyValuePair<string, int> x) => x.Value);
					religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == dominantTuple.Key);
				}
				return religionObject;
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0006E364 File Offset: 0x0006C564
		public void AddSelectedAbility(string abilityId)
		{
			bool flag = !this._selectedAbilities.Contains(abilityId);
			if (flag)
			{
				this._selectedAbilities.Add(abilityId);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0006E394 File Offset: 0x0006C594
		public void RemoveSelectedAbility(string abilityId)
		{
			bool flag = this._selectedAbilities.Contains(abilityId);
			if (flag)
			{
				this._selectedAbilities.Remove(abilityId);
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0006E3C0 File Offset: 0x0006C5C0
		public void ToggleSelectedAbility(string abilityId)
		{
			bool flag = this.IsAbilitySelected(abilityId);
			if (flag)
			{
				this.RemoveSelectedAbility(abilityId);
			}
			else
			{
				bool flag2 = this.AllAbilities.Contains(abilityId);
				if (flag2)
				{
					this.AddSelectedAbility(abilityId);
				}
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0006E3FC File Offset: 0x0006C5FC
		public bool IsAbilitySelected(string abilityId)
		{
			return this._selectedAbilities.Contains(abilityId);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0006E41C File Offset: 0x0006C61C
		public void AddKnownLore(string loreId)
		{
			bool flag = LoreObject.GetLore(loreId) != null && !this._knownLores.Contains(loreId);
			if (flag)
			{
				this._knownLores.Add(loreId);
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0006E458 File Offset: 0x0006C658
		public void AddKnownEnchantmentBlueprint(string blueprintId)
		{
			bool flag = !this.KnownEnchantmentBlueprints.Contains(blueprintId);
			if (flag)
			{
				this.KnownEnchantmentBlueprints.Add(blueprintId);
				TORCampaignEvents.Instance.OnEnchantmentLearned(this._baseCharacter.HeroObject, blueprintId);
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0006E4A0 File Offset: 0x0006C6A0
		public bool HasKnownEnchantmentBlueprint(string blueprintId)
		{
			return this.KnownEnchantmentBlueprints.Contains(blueprintId);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0006E4C0 File Offset: 0x0006C6C0
		public void RemoveAbility(string abilityID)
		{
			bool flag = this.AcquiredAbilities.Contains(abilityID);
			if (flag)
			{
				this.AcquiredAbilities.Remove(abilityID);
			}
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0006E4F0 File Offset: 0x0006C6F0
		public void RemoveAllPrayers()
		{
			IEnumerable<string> enumerable = this.AllAbilities.Where((string x) => AbilityFactory.GetTemplate(x).AbilityType == AbilityType.Prayer);
			foreach (string text in enumerable)
			{
				this.AcquiredAbilities.Remove(text);
			}
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0006E570 File Offset: 0x0006C770
		public void RemoveKnownLore(string loreId)
		{
			bool flag = LoreObject.GetLore(loreId) != null && this._knownLores.Contains(loreId);
			if (flag)
			{
				foreach (string text in this.AllAbilities)
				{
					AbilityTemplate template = AbilityFactory.GetTemplate(text);
					bool flag2 = template.BelongsToLoreID != loreId;
					if (!flag2)
					{
						this._selectedAbilities.Remove(text);
					}
				}
				this._knownLores.Remove(loreId);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0006E614 File Offset: 0x0006C814
		public void RemoveAllSpells()
		{
			List<string> allSpellNamesAsList = AbilityFactory.GetAllSpellNamesAsList();
			foreach (string text in allSpellNamesAsList)
			{
				this.AcquiredAbilities.Remove(text);
			}
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0006E674 File Offset: 0x0006C874
		public bool HasAnyKnownLore()
		{
			return !this._knownLores.IsEmpty<string>();
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0006E694 File Offset: 0x0006C894
		public bool HasKnownLore(string loreId)
		{
			return this._knownLores.Contains(loreId);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0006E6B4 File Offset: 0x0006C8B4
		public int GetKnownLoreCount()
		{
			return this._knownLores.Count;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0006E6D4 File Offset: 0x0006C8D4
		private void EnsureKnownLores()
		{
			List<AbilityTemplate> list = new List<AbilityTemplate>();
			foreach (string text in this.AllAbilities)
			{
				AbilityTemplate template = AbilityFactory.GetTemplate(text);
				bool flag = template != null && template.IsSpell;
				if (flag)
				{
					list.Add(template);
				}
			}
			foreach (AbilityTemplate abilityTemplate in list)
			{
				bool flag2 = !this._knownLores.Contains(abilityTemplate.BelongsToLoreID);
				if (flag2)
				{
					this.AddKnownLore(abilityTemplate.BelongsToLoreID);
				}
			}
		}

		// Token: 0x0400081D RID: 2077
		[SaveableField(0)]
		public List<string> AcquiredAbilities = new List<string>();

		// Token: 0x0400081E RID: 2078
		[SaveableField(1)]
		public List<string> AcquiredAttributes = new List<string>();

		// Token: 0x0400081F RID: 2079
		[SaveableField(2)]
		public Dictionary<string, float> CustomResources = new Dictionary<string, float>();

		// Token: 0x04000820 RID: 2080
		[SaveableField(3)]
		public Dictionary<string, int> ReligionDevotionLevels = new Dictionary<string, int>();

		// Token: 0x04000821 RID: 2081
		[SaveableField(4)]
		public SpellCastingLevel SpellCastingLevel = SpellCastingLevel.None;

		// Token: 0x04000822 RID: 2082
		[SaveableField(5)]
		private CharacterObject _baseCharacter = character;

		// Token: 0x04000823 RID: 2083
		[SaveableField(6)]
		private List<string> _knownLores = new List<string>();

		// Token: 0x04000824 RID: 2084
		[SaveableField(7)]
		private List<string> _selectedAbilities = new List<string>();

		// Token: 0x04000825 RID: 2085
		[SaveableField(8)]
		public string CareerID = string.Empty;

		// Token: 0x04000826 RID: 2086
		[SaveableField(9)]
		public List<string> CareerChoices = new List<string>();

		// Token: 0x04000827 RID: 2087
		[SaveableField(10)]
		public List<string> KnownEnchantmentBlueprints = new List<string>();
	}
}
