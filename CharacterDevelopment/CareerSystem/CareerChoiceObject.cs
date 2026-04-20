using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x02000136 RID: 310
	public class CareerChoiceObject : PropertyObject
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00042A0C File Offset: 0x00040C0C
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00042A14 File Offset: 0x00040C14
		public CareerObject OwnerCareer { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00042A1D File Offset: 0x00040C1D
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00042A25 File Offset: 0x00040C25
		public CareerChoiceGroupObject BelongsToGroup { get; private set; }

		// Token: 0x060007F3 RID: 2035 RVA: 0x00042A2E File Offset: 0x00040C2E
		public CareerChoiceObject(string stringId)
			: base(stringId)
		{
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00042A44 File Offset: 0x00040C44
		public override string ToString()
		{
			return base.Name.ToString();
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x00042A51 File Offset: 0x00040C51
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x00042A59 File Offset: 0x00040C59
		public CareerChoiceObject.PassiveEffect Passive { get; private set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00042A62 File Offset: 0x00040C62
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00042A6A File Offset: 0x00040C6A
		public ChoiceType Type { get; private set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00042A73 File Offset: 0x00040C73
		public string IconSprite
		{
			get
			{
				return (this.Type == ChoiceType.Keystone) ? "CareerSystem\\keystone_icon" : "CareerSystem\\skull_icon";
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00042A8C File Offset: 0x00040C8C
		public void Initialize(CareerObject ownerCareer, string description, string belongsToGroup, bool isRootNode, ChoiceType type, List<CareerChoiceObject.MutationObject> mutations = null, CareerChoiceObject.PassiveEffect passiveEffect = null)
		{
			this.Type = type;
			this.Passive = passiveEffect;
			TextObject textObject = TORTextHelper.GetTextObject("tor_careerchoice_description", base.StringId, description, false);
			bool flag = this.Passive != null;
			if (flag)
			{
				bool flag2 = this.Passive.DamageProportionTuple != null;
				if (flag2)
				{
					DamageType damageType = this.Passive.DamageProportionTuple.DamageType;
					TextObject textObject2;
					GameTexts.TryGetText("tor_damagetype", out textObject2, damageType.ToString());
					GameTexts.SetVariable("EFFECT_DAMAGE_TYPE", textObject2);
					AttackTypeMask attackTypeMask = this.Passive.AttackTypeMask;
					TextObject textObject3;
					GameTexts.TryGetText("tor_attacktype", out textObject3, attackTypeMask.ToString());
					GameTexts.SetVariable("EFFECT_ATTACK_TYPE", textObject2);
					GameTexts.SetVariable("EFFECT_VALUE", this.Passive.DamageProportionTuple.Percent.ToString("R"));
				}
				else
				{
					bool interpretAsPercentage = this.Passive.InterpretAsPercentage;
					if (interpretAsPercentage)
					{
						bool flag3 = this.Passive.PassiveEffectType == PassiveEffectType.ArmorPenetration;
						if (flag3)
						{
							GameTexts.SetVariable("EFFECT_VALUE", (-this.Passive.EffectMagnitude).ToString("R"));
						}
						else
						{
							GameTexts.SetVariable("EFFECT_VALUE", this.Passive.EffectMagnitude.ToString("R"));
						}
					}
					else
					{
						GameTexts.SetVariable("EFFECT_VALUE", this.Passive.EffectMagnitude.ToString());
					}
				}
			}
			base.Initialize(new TextObject(base.StringId, null), textObject);
			this.OwnerCareer = ownerCareer;
			bool flag4 = !string.IsNullOrEmpty(belongsToGroup);
			if (flag4)
			{
				this.BelongsToGroup = MBObjectManager.Instance.GetObject<CareerChoiceGroupObject>((CareerChoiceGroupObject x) => x.StringId == belongsToGroup);
			}
			else
			{
				this.BelongsToGroup = null;
			}
			bool flag5 = this.BelongsToGroup != null;
			if (flag5)
			{
				this.BelongsToGroup.Choices.Add(this);
			}
			bool flag6 = mutations != null;
			if (flag6)
			{
				this._mutations.AddRange(mutations);
			}
			if (isRootNode)
			{
				this.OwnerCareer.RootNode = this;
			}
			base.AfterInitialized();
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00042CD2 File Offset: 0x00040ED2
		public void MutateAbility(AbilityTemplate ability, Agent agent)
		{
			this.MutateObject(ability, agent);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00042CDD File Offset: 0x00040EDD
		public void MutateTriggeredEffect(TriggeredEffectTemplate effect, Agent agent)
		{
			this.MutateObject(effect, agent);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00042CE8 File Offset: 0x00040EE8
		public void MutateStatusEffect(StatusEffectTemplate effect, Agent agent)
		{
			this.MutateObject(effect, agent);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00042CF4 File Offset: 0x00040EF4
		private void MutateObject(ITemplate target, Agent agent)
		{
			Type type = target.GetType();
			foreach (CareerChoiceObject.MutationObject mutationObject in this._mutations)
			{
				bool flag = mutationObject != null && mutationObject.MutationTargetType == type && mutationObject.MutationType != OperationType.None && !string.IsNullOrEmpty(mutationObject.MutationTargetOriginalId) && !string.IsNullOrEmpty(mutationObject.PropertyName) && mutationObject.PropertyValue != null;
				if (flag)
				{
					string text = target.StringID.Split(new char[] { '*' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault<string>();
					bool flag2 = text == null || text != mutationObject.MutationTargetOriginalId;
					if (!flag2)
					{
						Traverse traverse = Traverse.Create(target);
						bool flag3 = traverse.Property(mutationObject.PropertyName, null).PropertyExists();
						if (flag3)
						{
							object obj = mutationObject.PropertyValue(this, traverse.Property(mutationObject.PropertyName, null).GetValue(), agent);
							Type valueType = traverse.Property(mutationObject.PropertyName, null).GetValueType();
							switch (mutationObject.MutationType)
							{
							case OperationType.Add:
							{
								bool flag4 = valueType == typeof(float);
								if (flag4)
								{
									float value = traverse.Property(mutationObject.PropertyName, null).GetValue<float>();
									traverse.Property(mutationObject.PropertyName, null).SetValue(value + Convert.ToSingle(obj));
								}
								else
								{
									bool flag5 = valueType == typeof(int);
									if (flag5)
									{
										int value2 = traverse.Property(mutationObject.PropertyName, null).GetValue<int>();
										traverse.Property(mutationObject.PropertyName, null).SetValue(value2 + Convert.ToInt32(obj));
									}
								}
								break;
							}
							case OperationType.Multiply:
							{
								bool flag6 = valueType == typeof(float);
								if (flag6)
								{
									float value3 = traverse.Property(mutationObject.PropertyName, null).GetValue<float>();
									traverse.Property(mutationObject.PropertyName, null).SetValue(value3 * (1f + Convert.ToSingle(obj)));
								}
								else
								{
									bool flag7 = valueType == typeof(int);
									if (flag7)
									{
										int value4 = traverse.Property(mutationObject.PropertyName, null).GetValue<int>();
										traverse.Property(mutationObject.PropertyName, null).SetValue(value4 * (1 + Convert.ToInt32(obj)));
									}
								}
								break;
							}
							case OperationType.Replace:
							{
								bool flag8 = obj.GetType() == valueType;
								if (flag8)
								{
									traverse.Property(mutationObject.PropertyName, null).SetValue(obj);
								}
								break;
							}
							}
						}
					}
				}
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00042FF0 File Offset: 0x000411F0
		public float GetPassiveValue()
		{
			bool flag = this.Passive == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = (this.Passive.InterpretAsPercentage ? (this.Passive.EffectMagnitude / 100f) : this.Passive.EffectMagnitude);
			}
			return num;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00043044 File Offset: 0x00041244
		public bool HasMutations()
		{
			return !this._mutations.IsEmpty<CareerChoiceObject.MutationObject>();
		}

		// Token: 0x04000412 RID: 1042
		private List<CareerChoiceObject.MutationObject> _mutations = new List<CareerChoiceObject.MutationObject>();

		// Token: 0x02000400 RID: 1024
		public class MutationObject
		{
			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000E66CE File Offset: 0x000E48CE
			// (set) Token: 0x06001E26 RID: 7718 RVA: 0x000E66D6 File Offset: 0x000E48D6
			public Type MutationTargetType { get; set; }

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000E66DF File Offset: 0x000E48DF
			// (set) Token: 0x06001E28 RID: 7720 RVA: 0x000E66E7 File Offset: 0x000E48E7
			public string MutationTargetOriginalId { get; set; } = string.Empty;

			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x06001E29 RID: 7721 RVA: 0x000E66F0 File Offset: 0x000E48F0
			// (set) Token: 0x06001E2A RID: 7722 RVA: 0x000E66F8 File Offset: 0x000E48F8
			public string PropertyName { get; set; } = string.Empty;

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000E6701 File Offset: 0x000E4901
			// (set) Token: 0x06001E2C RID: 7724 RVA: 0x000E6709 File Offset: 0x000E4909
			public Func<CareerChoiceObject, object, Agent, object> PropertyValue { get; set; } = null;

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000E6712 File Offset: 0x000E4912
			// (set) Token: 0x06001E2E RID: 7726 RVA: 0x000E671A File Offset: 0x000E491A
			public OperationType MutationType { get; set; } = OperationType.None;
		}

		// Token: 0x02000401 RID: 1025
		public class PassiveEffect
		{
			// Token: 0x06001E30 RID: 7728 RVA: 0x000E6750 File Offset: 0x000E4950
			public bool IsValidCombatInteraction(Agent attacker, Agent victim, AttackTypeMask mask)
			{
				return this._specialCombatInteractionFunction == null || this._specialCombatInteractionFunction(attacker, victim, mask);
			}

			// Token: 0x06001E31 RID: 7729 RVA: 0x000E676B File Offset: 0x000E496B
			public bool IsValidCharacterObject(CharacterObject characterObject)
			{
				return this._specialCharacterEvaluationFunction == null || this._specialCharacterEvaluationFunction(characterObject);
			}

			// Token: 0x06001E32 RID: 7730 RVA: 0x000E6784 File Offset: 0x000E4984
			public PassiveEffect(float effectValue, PassiveEffectType type, AttackTypeMask mask)
			{
				this.EffectMagnitude = effectValue;
				this.Operation = OperationType.Add;
				this.InterpretAsPercentage = true;
				this.PassiveEffectType = type;
				this.AttackTypeMask = mask;
			}

			// Token: 0x06001E33 RID: 7731 RVA: 0x000E67F0 File Offset: 0x000E49F0
			public PassiveEffect(PassiveEffectType type, DamageProportionTuple damageProportionTuple, AttackTypeMask mask, CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction function = null)
			{
				this.InterpretAsPercentage = true;
				this.EffectMagnitude = 0f;
				this.Operation = OperationType.Add;
				this.InterpretAsPercentage = true;
				this.PassiveEffectType = type;
				this.DamageProportionTuple = damageProportionTuple;
				this.AttackTypeMask = mask;
				this._specialCombatInteractionFunction = function;
			}

			// Token: 0x06001E34 RID: 7732 RVA: 0x000E6874 File Offset: 0x000E4A74
			public PassiveEffect(float effectValue = 0f, PassiveEffectType type = PassiveEffectType.Special, bool asPercent = false, CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction function = null, bool withFactorFlatSwitch = false)
			{
				this.EffectMagnitude = effectValue;
				this.Operation = OperationType.Add;
				this.InterpretAsPercentage = asPercent;
				this.PassiveEffectType = type;
				this._specialCharacterEvaluationFunction = function;
				this.WithFactorFlatSwitch = withFactorFlatSwitch;
			}

			// Token: 0x06001E35 RID: 7733 RVA: 0x000E68E8 File Offset: 0x000E4AE8
			public PassiveEffect(float effectValue, string skillId, CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction function = null)
			{
				this.TargetEffect = skillId;
				this.EffectMagnitude = effectValue;
				this.PassiveEffectType = PassiveEffectType.TroopSkill;
				this._specialCharacterEvaluationFunction = function;
			}

			// Token: 0x06001E36 RID: 7734 RVA: 0x000E694C File Offset: 0x000E4B4C
			public PassiveEffect(float effectValue, List<string> skillObjectIDs, CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction function = null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in skillObjectIDs)
				{
					stringBuilder.Append(text);
				}
				this.TargetEffect = stringBuilder.ToString();
				this.EffectMagnitude = effectValue;
				this.PassiveEffectType = PassiveEffectType.TroopSkill;
				this._specialCharacterEvaluationFunction = function;
			}

			// Token: 0x0400116D RID: 4461
			public float EffectMagnitude = 0f;

			// Token: 0x0400116E RID: 4462
			public string TargetEffect = "";

			// Token: 0x0400116F RID: 4463
			public OperationType Operation = OperationType.None;

			// Token: 0x04001170 RID: 4464
			public PassiveEffectType PassiveEffectType = PassiveEffectType.Special;

			// Token: 0x04001171 RID: 4465
			public bool InterpretAsPercentage = true;

			// Token: 0x04001172 RID: 4466
			public bool WithFactorFlatSwitch;

			// Token: 0x04001173 RID: 4467
			public DamageProportionTuple DamageProportionTuple;

			// Token: 0x04001174 RID: 4468
			public AttackTypeMask AttackTypeMask = AttackTypeMask.Melee;

			// Token: 0x04001175 RID: 4469
			private readonly CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction _specialCombatInteractionFunction;

			// Token: 0x04001176 RID: 4470
			private readonly CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction _specialCharacterEvaluationFunction;

			// Token: 0x020005B0 RID: 1456
			// (Invoke) Token: 0x06002649 RID: 9801
			public delegate bool SpecialCombatInteractionFunction(Agent attacker, Agent victim, AttackTypeMask mask);

			// Token: 0x020005B1 RID: 1457
			// (Invoke) Token: 0x0600264D RID: 9805
			public delegate bool SpecialCharacterEvaluationFunction(CharacterObject characterObject);
		}
	}
}
