using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x02000134 RID: 308
	public class CareerChoiceGroupObject : PropertyObject
	{
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0004259C File Offset: 0x0004079C
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x000425A4 File Offset: 0x000407A4
		public CareerObject OwnerCareer { get; private set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x000425AD File Offset: 0x000407AD
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000425B5 File Offset: 0x000407B5
		public int Tier { get; private set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x000425BE File Offset: 0x000407BE
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x000425C6 File Offset: 0x000407C6
		public List<CareerChoiceObject> Choices { get; private set; } = new List<CareerChoiceObject>();

		// Token: 0x060007DB RID: 2011 RVA: 0x000425CF File Offset: 0x000407CF
		public override string ToString()
		{
			return base.Name.ToString();
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x000425DC File Offset: 0x000407DC
		public CareerChoiceGroupObject(string stringId)
			: base(stringId)
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x000425F4 File Offset: 0x000407F4
		public void Initialize(string name, CareerObject ownerCareer, int tier, CareerChoiceGroupObject.ConditionDelegate conditionDelegate, CareerChoiceGroupObject.UnlockDelegate unlockDelegate = null)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_career_choicegroup_name", base.StringId, name, false);
			base.Initialize(textObject, new TextObject("Choice group for " + name, null));
			this.OwnerCareer = ownerCareer;
			this.Tier = tier;
			this._conditionDelegate = conditionDelegate;
			this._unlockDelegate = unlockDelegate;
			this.OwnerCareer.ChoiceGroups.Add(this);
			base.AfterInitialized();
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00042668 File Offset: 0x00040868
		public bool IsActiveForHero(Hero hero)
		{
			bool flag = false;
			bool flag2 = this._conditionDelegate != null;
			if (flag2)
			{
				string text;
				flag = this._conditionDelegate(hero, out text);
			}
			bool flag3 = this._unlockDelegate != null;
			if (flag3)
			{
				string text;
				flag = this._unlockDelegate(hero, out text);
			}
			bool flag4 = flag;
			if (flag4)
			{
				TORCareerChoices.Instance.GetCareerChoices(this.OwnerCareer).UnlockCareerBenefits(this.Tier);
			}
			return flag;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x000426E0 File Offset: 0x000408E0
		public string GetConditionText(Hero hero)
		{
			string text = "Condition not found.";
			bool flag = this._conditionDelegate != null;
			if (flag)
			{
				this._conditionDelegate(hero, out text);
			}
			return text;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00042718 File Offset: 0x00040918
		public string GetUnlockText(Hero hero)
		{
			string text = "";
			bool flag = this._unlockDelegate != null;
			if (flag)
			{
				this._unlockDelegate(hero, out text);
			}
			return text;
		}

		// Token: 0x04000407 RID: 1031
		private CareerChoiceGroupObject.ConditionDelegate _conditionDelegate;

		// Token: 0x04000408 RID: 1032
		private CareerChoiceGroupObject.UnlockDelegate _unlockDelegate;

		// Token: 0x020003FE RID: 1022
		// (Invoke) Token: 0x06001E1E RID: 7710
		public delegate bool ConditionDelegate(Hero hero, out string text);

		// Token: 0x020003FF RID: 1023
		// (Invoke) Token: 0x06001E22 RID: 7714
		public delegate bool UnlockDelegate(Hero hero, out string text);
	}
}
