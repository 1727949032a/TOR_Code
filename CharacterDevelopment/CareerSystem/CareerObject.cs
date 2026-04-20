using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x0200013C RID: 316
	public class CareerObject : PropertyObject
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0004481C File Offset: 0x00042A1C
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00044824 File Offset: 0x00042A24
		public ChargeType ChargeType { get; private set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x0004482D File Offset: 0x00042A2D
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00044835 File Offset: 0x00042A35
		public int MaxCharge { get; private set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0004483E File Offset: 0x00042A3E
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00044846 File Offset: 0x00042A46
		public string AbilityTemplateID { get; private set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0004484F File Offset: 0x00042A4F
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00044857 File Offset: 0x00042A57
		public Type AbilityScriptType { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00044860 File Offset: 0x00042A60
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x00044868 File Offset: 0x00042A68
		public CareerChoiceObject RootNode { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00044871 File Offset: 0x00042A71
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00044879 File Offset: 0x00042A79
		public List<CareerChoiceGroupObject> ChoiceGroups { get; private set; } = new List<CareerChoiceGroupObject>();

		// Token: 0x0600083D RID: 2109 RVA: 0x00044884 File Offset: 0x00042A84
		public float GetCalculatedCareerAbilityCharge(Agent affector, Agent affected, ChargeType chargeType, int chargeValue, AttackTypeMask mask, CareerHelper.ChargeCollisionFlag collisionFlag)
		{
			float num = 0f;
			bool flag = this._chargeFunction != null;
			float num2;
			if (flag)
			{
				num2 = this._chargeFunction(affector, affected, chargeType, chargeValue, mask, collisionFlag);
			}
			else
			{
				num2 = num;
			}
			return num2;
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x000448C4 File Offset: 0x00042AC4
		public List<CareerChoiceObject> AllChoices
		{
			get
			{
				List<CareerChoiceObject> result = new List<CareerChoiceObject>();
				Action<CareerChoiceObject> <>9__1;
				this.ChoiceGroups.ForEach(delegate(CareerChoiceGroupObject x)
				{
					List<CareerChoiceObject> choices = x.Choices;
					Action<CareerChoiceObject> action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate(CareerChoiceObject y)
						{
							result.Add(y);
						});
					}
					choices.ForEach(action);
				});
				return result;
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00044905 File Offset: 0x00042B05
		public CareerObject(string stringId)
			: base(stringId)
		{
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0004491B File Offset: 0x00042B1B
		public override string ToString()
		{
			return base.Name.ToString();
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00044928 File Offset: 0x00042B28
		public void Initialize(string name, Predicate<Hero> condition, string abilityID, CareerObject.ChargeFunction function = null, int maxCharge = 100, Type abilityScriptType = null)
		{
			TextObject textObject = GameTexts.FindText("tor_career_description", base.StringId);
			base.Initialize(new TextObject(name, null), textObject);
			this._condition = condition;
			this.MaxCharge = maxCharge;
			this.AbilityTemplateID = abilityID;
			this.AbilityScriptType = abilityScriptType;
			this._chargeFunction = function;
			bool flag = this._chargeFunction == null;
			if (flag)
			{
				this.ChargeType = ChargeType.CooldownOnly;
			}
			else
			{
				this.ChargeType = ChargeType.Custom;
			}
			base.AfterInitialized();
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000449A8 File Offset: 0x00042BA8
		public bool IsConditionsMet(Hero hero)
		{
			return this._condition != null && this._condition(hero);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000449D4 File Offset: 0x00042BD4
		public void MutateAbility(AbilityTemplate ability, Agent casterAgent)
		{
			bool flag;
			if (casterAgent != null)
			{
				Hero hero = casterAgent.GetHero();
				flag = ((hero != null) ? hero.GetExtendedInfo() : null) != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				HeroExtendedInfo info = casterAgent.GetHero().GetExtendedInfo();
				CareerChoiceObject rootNode = casterAgent.GetHero().GetCareer().RootNode;
				IEnumerable<CareerChoiceObject> enumerable = this.AllChoices.Where((CareerChoiceObject x) => info.CareerChoices.Contains(x.StringId));
				List<CareerChoiceObject> list = new List<CareerChoiceObject> { rootNode };
				list.AddRange(enumerable);
				foreach (CareerChoiceObject careerChoiceObject in list.Where((CareerChoiceObject choice) => choice.HasMutations()))
				{
					careerChoiceObject.MutateAbility(ability, casterAgent);
				}
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00044ACC File Offset: 0x00042CCC
		public void MutateTriggeredEffect(TriggeredEffectTemplate effect, Agent triggererAgent)
		{
			bool flag;
			if (triggererAgent != null)
			{
				Hero hero = triggererAgent.GetHero();
				flag = ((hero != null) ? hero.GetExtendedInfo() : null) != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				CareerChoiceObject rootNode = triggererAgent.GetHero().GetCareer().RootNode;
				HeroExtendedInfo info = triggererAgent.GetHero().GetExtendedInfo();
				bool flag3 = info.CareerID == base.StringId;
				if (flag3)
				{
					List<CareerChoiceObject> list = new List<CareerChoiceObject> { rootNode };
					list.AddRange(this.AllChoices.Where((CareerChoiceObject x) => info.CareerChoices.Contains(x.StringId)));
					foreach (CareerChoiceObject careerChoiceObject in list)
					{
						bool flag4 = careerChoiceObject.HasMutations();
						if (flag4)
						{
							careerChoiceObject.MutateTriggeredEffect(effect, triggererAgent);
						}
					}
				}
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00044BC8 File Offset: 0x00042DC8
		public void MutateStatusEffect(StatusEffectTemplate effect, Agent applierAgent)
		{
			CareerObject.<>c__DisplayClass36_0 CS$<>8__locals1 = new CareerObject.<>c__DisplayClass36_0();
			CareerObject.<>c__DisplayClass36_0 CS$<>8__locals2 = CS$<>8__locals1;
			HeroExtendedInfo heroExtendedInfo;
			if (applierAgent == null)
			{
				heroExtendedInfo = null;
			}
			else
			{
				Hero hero = applierAgent.GetHero();
				heroExtendedInfo = ((hero != null) ? hero.GetExtendedInfo() : null);
			}
			CS$<>8__locals2.info = heroExtendedInfo;
			bool flag = CS$<>8__locals1.info != null;
			if (flag)
			{
				bool flag2 = CS$<>8__locals1.info.CareerID != base.StringId;
				if (!flag2)
				{
					List<CareerChoiceObject> list = new List<CareerChoiceObject>();
					list.Add(this.RootNode);
					list.AddRange(this.AllChoices.Where((CareerChoiceObject x) => CS$<>8__locals1.info.CareerChoices.Contains(x.StringId)));
					foreach (CareerChoiceObject careerChoiceObject in list.Where((CareerChoiceObject choice) => choice.HasMutations()))
					{
						careerChoiceObject.MutateStatusEffect(effect, applierAgent);
					}
				}
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00044CC8 File Offset: 0x00042EC8
		public AbilityTemplate GetAbilityTemplate()
		{
			return AbilityFactory.GetTemplate(this.AbilityTemplateID);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00044CD8 File Offset: 0x00042ED8
		public List<TextObject> GetAbilityEffectLines()
		{
			List<TextObject> list = new List<TextObject>();
			string[] array = this.RootNode.Description.ToString().Split(new string[] { "\\n" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				list.Add(new TextObject(text.Trim(), null));
			}
			return list;
		}

		// Token: 0x04000454 RID: 1108
		private Predicate<Hero> _condition;

		// Token: 0x0400045B RID: 1115
		private CareerObject.ChargeFunction _chargeFunction;

		// Token: 0x02000408 RID: 1032
		// (Invoke) Token: 0x06001E49 RID: 7753
		public delegate float ChargeFunction(Agent affectorAgent, Agent affectedAgent, ChargeType chargeType, int chargeValue, AttackTypeMask mask, CareerHelper.ChargeCollisionFlag collisionFlag);
	}
}
