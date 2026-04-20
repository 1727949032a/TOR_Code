using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D2 RID: 466
	[TorEncyclopediaModel(new Type[] { typeof(ReligionObject) })]
	public class ReligionEncyclopediaPage : EncyclopediaPage, IPublicEncyclopediaPage
	{
		// Token: 0x06000ED7 RID: 3799 RVA: 0x0008B0AE File Offset: 0x000892AE
		public ReligionEncyclopediaPage()
		{
			base.HomePageOrderIndex = 700;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0008B0C4 File Offset: 0x000892C4
		protected override IEnumerable<EncyclopediaFilterGroup> InitializeFilterItems()
		{
			List<EncyclopediaFilterGroup> list = new List<EncyclopediaFilterGroup>();
			List<EncyclopediaFilterItem> list2 = new List<EncyclopediaFilterItem>();
			List<CultureObject> list3 = new List<CultureObject>();
			foreach (ReligionObject religionObject in ReligionObject.All)
			{
				bool flag = !list3.Contains(religionObject.Culture);
				if (flag)
				{
					list3.Add(religionObject.Culture);
				}
			}
			using (List<CultureObject>.Enumerator enumerator2 = list3.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CultureObject culture = enumerator2.Current;
					list2.Add(new EncyclopediaFilterItem(culture.Name, (object c) => ((ReligionObject)c).Culture == culture));
				}
			}
			list.Add(new EncyclopediaFilterGroup(list2, GameTexts.FindText("str_culture", null)));
			return list;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0008B1D8 File Offset: 0x000893D8
		protected override IEnumerable<EncyclopediaListItem> InitializeListItems()
		{
			ReligionEncyclopediaPage.<InitializeListItems>d__2 <InitializeListItems>d__ = new ReligionEncyclopediaPage.<InitializeListItems>d__2(-2);
			<InitializeListItems>d__.<>4__this = this;
			return <InitializeListItems>d__;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0008B1E8 File Offset: 0x000893E8
		protected override IEnumerable<EncyclopediaSortController> InitializeSortControllers()
		{
			return new List<EncyclopediaSortController>();
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0008B1FF File Offset: 0x000893FF
		public override string GetViewFullyQualifiedName()
		{
			return "EncyclopediaReligionPage";
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0008B206 File Offset: 0x00089406
		public override TextObject GetName()
		{
			return GameTexts.FindText("str_religion", null);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0008B213 File Offset: 0x00089413
		public override TextObject GetDescriptionText()
		{
			return GameTexts.FindText("str_religion", null);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0008B220 File Offset: 0x00089420
		public override string GetStringID()
		{
			return "EncyclopediaReligionObject";
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0008B228 File Offset: 0x00089428
		public override bool IsValidEncyclopediaItem(object o)
		{
			ReligionObject religionObject = o as ReligionObject;
			return religionObject != null && religionObject.Name != null && religionObject.LoreText != null;
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0008B261 File Offset: 0x00089461
		public override MBObjectBase GetObject(string typeName, string stringID)
		{
			return MBObjectManager.Instance.GetObject<ReligionObject>(stringID);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0008B26E File Offset: 0x0008946E
		public IEnumerable<EncyclopediaFilterGroup> PublicInitializeFilterItems()
		{
			return this.InitializeFilterItems();
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0008B276 File Offset: 0x00089476
		public IEnumerable<EncyclopediaListItem> PublicInitializeListItems()
		{
			return this.InitializeListItems();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0008B27E File Offset: 0x0008947E
		public IEnumerable<EncyclopediaSortController> PublicInitializeSortControllers()
		{
			return this.InitializeSortControllers();
		}
	}
}
