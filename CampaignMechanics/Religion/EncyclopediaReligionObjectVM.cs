using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D0 RID: 464
	[EncyclopediaViewModel(typeof(ReligionObject))]
	public class EncyclopediaReligionObjectVM : EncyclopediaContentPageVM
	{
		// Token: 0x06000EB9 RID: 3769 RVA: 0x0008A1DC File Offset: 0x000883DC
		public EncyclopediaReligionObjectVM(EncyclopediaPageArgs args)
			: base(args)
		{
			bool flag = args.Obj != null && args.Obj is ReligionObject;
			if (flag)
			{
				this._religionObject = args.Obj as ReligionObject;
			}
			this.RefreshValues();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0008A240 File Offset: 0x00088440
		public override void RefreshValues()
		{
			bool flag = this._religionObject != null;
			if (flag)
			{
				this.TitleText = this._religionObject.Name.ToString();
				this.DescriptionText = this._religionObject.LoreText.ToString();
				foreach (Hero hero in this._religionObject.CurrentFollowers)
				{
					this.Followers.Add(new HeroVM(hero, false));
				}
				foreach (CharacterObject characterObject in this._religionObject.ReligiousTroops)
				{
					this.ReligiousTroops.Add(new EncyclopediaUnitVM(characterObject, false));
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0008A344 File Offset: 0x00088544
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x0008A35C File Offset: 0x0008855C
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				bool flag = value != this._titleText;
				if (flag)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0008A390 File Offset: 0x00088590
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0008A3A8 File Offset: 0x000885A8
		[DataSourceProperty]
		public string DescriptionText
		{
			get
			{
				return this._descriptionText;
			}
			set
			{
				bool flag = value != this._descriptionText;
				if (flag)
				{
					this._descriptionText = value;
					base.OnPropertyChangedWithValue<string>(value, "DescriptionText");
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0008A3DC File Offset: 0x000885DC
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x0008A3F4 File Offset: 0x000885F4
		[DataSourceProperty]
		public MBBindingList<HeroVM> Followers
		{
			get
			{
				return this._followers;
			}
			set
			{
				bool flag = value != this._followers;
				if (flag)
				{
					this._followers = value;
					base.OnPropertyChangedWithValue<MBBindingList<HeroVM>>(value, "Followers");
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0008A428 File Offset: 0x00088628
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x0008A440 File Offset: 0x00088640
		[DataSourceProperty]
		public MBBindingList<EncyclopediaUnitVM> ReligiousTroops
		{
			get
			{
				return this._troops;
			}
			set
			{
				bool flag = value != this._troops;
				if (flag)
				{
					this._troops = value;
					base.OnPropertyChangedWithValue<MBBindingList<EncyclopediaUnitVM>>(value, "ReligiousTroops");
				}
			}
		}

		// Token: 0x0400092D RID: 2349
		private string _titleText;

		// Token: 0x0400092E RID: 2350
		private string _descriptionText;

		// Token: 0x0400092F RID: 2351
		private ReligionObject _religionObject;

		// Token: 0x04000930 RID: 2352
		private MBBindingList<HeroVM> _followers = new MBBindingList<HeroVM>();

		// Token: 0x04000931 RID: 2353
		private MBBindingList<EncyclopediaUnitVM> _troops = new MBBindingList<EncyclopediaUnitVM>();
	}
}
