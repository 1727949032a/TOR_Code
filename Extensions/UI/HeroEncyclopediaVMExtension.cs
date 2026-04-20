using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000198 RID: 408
	[ViewModelExtension(typeof(EncyclopediaHeroPageVM), "RefreshValues")]
	public class HeroEncyclopediaVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BEC RID: 3052 RVA: 0x00070DE0 File Offset: 0x0006EFE0
		public HeroEncyclopediaVMExtension(ViewModel vm)
			: base(vm)
		{
			bool flag = vm is EncyclopediaHeroPageVM;
			if (flag)
			{
				EncyclopediaHeroPageVM encyclopediaHeroPageVM = vm as EncyclopediaHeroPageVM;
				this._hero = encyclopediaHeroPageVM.Obj as Hero;
			}
			this.RefreshValues();
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00070E24 File Offset: 0x0006F024
		public override void RefreshValues()
		{
			bool flag = this._vm is EncyclopediaHeroPageVM;
			if (flag)
			{
				EncyclopediaHeroPageVM encyclopediaHeroPageVM = this._vm as EncyclopediaHeroPageVM;
				bool flag2 = this._hero == null;
				if (flag2)
				{
					this._hero = encyclopediaHeroPageVM.Obj as Hero;
				}
				bool flag3 = this._hero != null;
				if (flag3)
				{
					MBReadOnlyList<ReligionObject> all = ReligionObject.All;
					string text = TORTextHelper.GetText("tor_religion_follower_none", "Not a follower of any religion", false);
					bool flag4 = this._hero.HasAnyReligion();
					if (flag4)
					{
						TextObject textObject = GameTexts.FindText("tor_religion_devotionlevel", this._hero.GetDevotionLevelForReligion(this._hero.GetDominantReligion()).ToString());
						TextObject textObject2 = GameTexts.FindText("tor_religion_name_of_god", this._hero.GetDominantReligion().StringId);
						TextObject settlementHyperlinkText = HyperlinkTexts.GetSettlementHyperlinkText(this._hero.GetDominantReligion().EncyclopediaLink, textObject2);
						MBTextManager.SetTextVariable("TOR_DEVOTION_LEVEL", textObject, false);
						MBTextManager.SetTextVariable("TOR_RELIGION", settlementHyperlinkText, false);
						text = GameTexts.FindText("tor_religion_text_frame", null).ToString();
					}
					TextObject textObject3 = TORTextHelper.GetTextObject("tor_religion_label", "Religion", false);
					string text2 = ((textObject3 != null) ? textObject3.ToString() : null) + ": ";
					encyclopediaHeroPageVM.Stats.Add(new StringPairItemVM(text2, text, null));
				}
			}
		}

		// Token: 0x04000859 RID: 2137
		private Hero _hero;
	}
}
