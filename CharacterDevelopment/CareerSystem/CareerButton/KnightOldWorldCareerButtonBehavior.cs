using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000164 RID: 356
	public class KnightOldWorldCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x000606EC File Offset: 0x0005E8EC
		public override string CareerButtonIcon
		{
			get
			{
				List<KnightPuritySeal> currentActiveSeals = this.GetCurrentActiveSeals(this._setCharacter);
				bool flag = currentActiveSeals == null || !currentActiveSeals.Any<KnightPuritySeal>();
				string text;
				if (flag)
				{
					text = this._secularSealIcon;
				}
				else
				{
					text = currentActiveSeals.First<KnightPuritySeal>().SealIcon;
				}
				return text;
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00060734 File Offset: 0x0005E934
		public KnightOldWorldCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			MBTextManager.SetTextVariable("SECULAR_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._secularSealIcon), false);
			MBTextManager.SetTextVariable("SIGMAR_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._sigmarSealIcon), false);
			MBTextManager.SetTextVariable("TAAL_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._taalSealIcon), false);
			MBTextManager.SetTextVariable("ULRIC_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._ulricSealIcon), false);
			MBTextManager.SetTextVariable("SHALLYA_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._shallyaSealIcon), false);
			MBTextManager.SetTextVariable("MANAAN_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._manaanSealIcon), false);
			MBTextManager.SetTextVariable("MYRMIDIA_SEAL_ICON", string.Format("<img src=\"{0}\"/>", this._myrmidiaSealIcon), false);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0006085C File Offset: 0x0005EA5C
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner = false, bool shiftClick = false)
		{
			this._setCharacter = characterObject;
			List<KnightPuritySeal> list = new List<KnightPuritySeal>();
			bool flag = false;
			ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
			bool flag2 = dominantReligion == null || Hero.MainHero.GetDevotionLevelForReligion(dominantReligion) < DevotionLevel.Fanatic;
			if (flag2)
			{
				list = this.GetSecularSeals();
				flag = true;
			}
			else
			{
				list = this.GetTemplarPuritySeals();
			}
			List<InquiryElement> list2 = new List<InquiryElement>();
			for (int i = 0; i < list.Count; i++)
			{
				KnightPuritySeal knightPuritySeal = list[i];
				string sealIcon = this.GetSealIcon(knightPuritySeal.DeityCultId);
				int price = knightPuritySeal.Price;
				TextObject name = knightPuritySeal.Name;
				TextObject description = knightPuritySeal.Description;
				bool flag3 = (float)price > Hero.MainHero.GetCultureSpecificCustomResourceValue();
				if (!flag3)
				{
					bool flag4 = !flag;
					if (flag4)
					{
						bool flag5 = Hero.MainHero.GetDominantReligion().StringId != knightPuritySeal.DeityCultId;
						if (flag5)
						{
							goto IL_012F;
						}
					}
					bool flag6 = !Hero.MainHero.HasUnlockedCareerChoiceTier(knightPuritySeal.Tier);
					if (!flag6)
					{
						string text = string.Format("{{{0}}} {1}", sealIcon, name);
						InquiryElement inquiryElement = new InquiryElement(knightPuritySeal, new TextObject(text, null).ToString(), null, true, description.ToString());
						list2.Add(inquiryElement);
					}
				}
				IL_012F:;
			}
			List<KnightPuritySeal> currentActiveSeals = this.GetCurrentActiveSeals(characterObject);
			bool flag7 = currentActiveSeals != null && currentActiveSeals.Any<KnightPuritySeal>();
			if (flag7)
			{
				string text2 = string.Join(", ", currentActiveSeals.Select((KnightPuritySeal s) => s.Name.ToString()));
				list2.Add(CareerButtonHelper.CreateRemoveOption(text2, "tor_purity_seal_remove_hint", "Remove all purity seals from this unit."));
			}
			int num = 1;
			bool flag8 = Hero.MainHero.HasCareerChoice("PathOfGloryPassive4");
			if (flag8)
			{
				num = 2;
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_purity_seal_choose_title_text", "Choose Purity Seal", false), TORTextHelper.GetText("tor_purity_seal_choose_description_text", "Empower your knight units with powerful seals.", false), list2, true, 1, num, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.OnSelectedOption), new Action<List<InquiryElement>>(this.OnCancel), "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00060AAB File Offset: 0x0005ECAB
		private void OnCancel(List<InquiryElement> obj)
		{
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00060AB0 File Offset: 0x0005ECB0
		private void OnSelectedOption(List<InquiryElement> elements)
		{
			List<KnightPuritySeal> currentActiveSeals = this.GetCurrentActiveSeals(this._setCharacter);
			CareerButtonHelper.ProcessSelection<KnightPuritySeal>(this._setCharacter, elements, currentActiveSeals, (KnightPuritySeal seal) => seal.SealId, null, null);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00060AFC File Offset: 0x0005ECFC
		private List<KnightPuritySeal> GetCurrentActiveSeals(CharacterObject setCharacter)
		{
			return CareerButtonHelper.GetCurrentActiveItems<KnightPuritySeal>(setCharacter, this.GetAllPuritySeals(), (KnightPuritySeal s) => s.SealId);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00060B3C File Offset: 0x0005ED3C
		public List<KnightPuritySeal> GetAllPuritySeals()
		{
			List<KnightPuritySeal> list = new List<KnightPuritySeal>();
			list.AddRange(this.GetSecularSeals());
			list.AddRange(this.GetTemplarPuritySeals());
			return list;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00060B70 File Offset: 0x0005ED70
		private List<KnightPuritySeal> GetSecularSeals()
		{
			return new List<KnightPuritySeal>
			{
				new KnightPuritySeal("SecularSeal1", "apply_secular_seal_trait1", null, 10, this._secularSealIcon, 1),
				new KnightPuritySeal("SecularSeal2", null, null, 10, this._secularSealIcon, 2),
				new KnightPuritySeal("SecularSeal3", "apply_secular_seal_trait2", null, 10, this._secularSealIcon, 3)
			};
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00060BE4 File Offset: 0x0005EDE4
		private string GetSealIcon(string cultId)
		{
			if (!true)
			{
			}
			string text;
			if (!(cultId == "cult_of_sigmar"))
			{
				if (!(cultId == "cult_of_ulric"))
				{
					if (!(cultId == "cult_of_taal"))
					{
						if (!(cultId == "cult_of_manaan"))
						{
							if (!(cultId == "cult_of_shallya"))
							{
								if (!(cultId == "cult_of_myrmidia"))
								{
									text = "SECULAR_SEAL_ICON";
								}
								else
								{
									text = "MYRMIDIA_SEAL_ICON";
								}
							}
							else
							{
								text = "SHALLYA_SEAL_ICON";
							}
						}
						else
						{
							text = "MANAAN_SEAL_ICON";
						}
					}
					else
					{
						text = "TAAL_SEAL_ICON";
					}
				}
				else
				{
					text = "ULRIC_SEAL_ICON";
				}
			}
			else
			{
				text = "SIGMAR_SEAL_ICON";
			}
			if (!true)
			{
			}
			return text;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00060C88 File Offset: 0x0005EE88
		private List<KnightPuritySeal> GetTemplarPuritySeals()
		{
			return new List<KnightPuritySeal>
			{
				new KnightPuritySeal("SigmarSeal1", "apply_sigmar_seal_trait1", "cult_of_sigmar", 10, this._sigmarSealIcon, 1),
				new KnightPuritySeal("SigmarSeal2", "apply_sigmar_seal_trait2", "cult_of_sigmar", 10, this._sigmarSealIcon, 2),
				new KnightPuritySeal("SigmarSeal3", null, "cult_of_sigmar", 10, this._sigmarSealIcon, 3),
				new KnightPuritySeal("UlricSeal1", "apply_ulric_seal_trait1", "cult_of_ulric", 10, this._ulricSealIcon, 1),
				new KnightPuritySeal("UlricSeal2", "apply_ulric_seal_trait2", "cult_of_ulric", 10, this._ulricSealIcon, 2),
				new KnightPuritySeal("UlricSeal3", "apply_ulric_seal_trait3", "cult_of_ulric", 10, this._ulricSealIcon, 3),
				new KnightPuritySeal("TaalSeal1", "apply_taal_seal_trait1", "cult_of_taal", 10, this._taalSealIcon, 1),
				new KnightPuritySeal("TaalSeal2", "apply_taal_seal_trait2", "cult_of_taal", 10, this._taalSealIcon, 2),
				new KnightPuritySeal("TaalSeal3", null, "cult_of_taal", 10, this._taalSealIcon, 3),
				new KnightPuritySeal("ManaanSeal1", "apply_manaan_seal_trait1", "cult_of_manaan", 10, this._manaanSealIcon, 1),
				new KnightPuritySeal("ManaanSeal2", "apply_manaan_seal_trait2", "cult_of_manaan", 10, this._manaanSealIcon, 2),
				new KnightPuritySeal("ManaanSeal3", "apply_manaan_seal_trait3", "cult_of_manaan", 10, this._manaanSealIcon, 3),
				new KnightPuritySeal("ShallyaSeal1", null, "cult_of_shallya", 10, this._shallyaSealIcon, 1),
				new KnightPuritySeal("ShallyaSeal2", "apply_shallya_seal_trait1", "cult_of_shallya", 10, this._shallyaSealIcon, 2),
				new KnightPuritySeal("ShallyaSeal3", null, "cult_of_shallya", 10, this._shallyaSealIcon, 3),
				new KnightPuritySeal("MyrmidiaSeal1", null, "cult_of_myrmidia", 10, this._myrmidiaSealIcon, 1),
				new KnightPuritySeal("MyrmidiaSeal2", null, "cult_of_myrmidia", 10, this._myrmidiaSealIcon, 2),
				new KnightPuritySeal("MyrmidiaSeal3", "apply_myrmidia_seal_trait3", "cult_of_myrmidia", 10, this._myrmidiaSealIcon, 3)
			};
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00060F10 File Offset: 0x0005F110
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner = false)
		{
			bool flag = characterObject.Race != 0;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isRanged = characterObject.IsRanged;
				if (isRanged)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = characterObject.IsKnightUnit() && characterObject.Culture.StringId != "vlandia";
					if (flag3)
					{
						flag2 = true;
					}
					else
					{
						bool flag4 = characterObject.HasAttribute("Knightly");
						flag2 = flag4;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00060F80 File Offset: 0x0005F180
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner = false)
		{
			this._setCharacter = characterObject;
			displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_accept", "default", "Add a Purity Seal to this knight.", false);
			List<KnightPuritySeal> currentActiveSeals = this.GetCurrentActiveSeals(characterObject);
			bool flag = currentActiveSeals != null && !currentActiveSeals.IsEmpty<KnightPuritySeal>();
			bool flag2;
			if (flag)
			{
				displayText = TextObject.GetEmpty();
				foreach (KnightPuritySeal knightPuritySeal in currentActiveSeals)
				{
					string text = displayText.ToString();
					string text2 = text;
					TextObject description = knightPuritySeal.Description;
					text = text2 + ((description != null) ? description.ToString() : null);
					text += "\n";
					displayText = new TextObject(text, null);
				}
				flag2 = true;
			}
			else
			{
				ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
				bool flag3 = dominantReligion != null && Hero.MainHero.GetDevotionLevelForReligion(dominantReligion) >= DevotionLevel.Fanatic;
				bool flag4 = characterObject.IsKnightUnit() && characterObject.Tier >= 5 && !characterObject.IsRanged;
				if (flag4)
				{
					bool flag5 = characterObject.IsReligiousEliteUnit();
					if (flag5)
					{
						ReligionObject religionForReligiousEliteUnit = characterObject.GetReligionForReligiousEliteUnit();
						bool flag6 = flag3;
						if (flag6)
						{
							bool flag7 = religionForReligiousEliteUnit.StringId != dominantReligion.StringId;
							if (flag7)
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_decline", "templar_religion_no_match", "Your religion does not match this unit's religion.", false);
								flag2 = false;
							}
							else
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_accept", "templar_seal", "Apply Templar Seal.", false);
								flag2 = true;
							}
						}
						else
						{
							bool flag8 = !Hero.MainHero.HasCareerChoice("SecularOrdersPassive4");
							if (flag8)
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_decline", "secular_no_perk_for_templar", "You need the Secular Orders perk to apply seals to templar knights.", false);
								flag2 = false;
							}
							else
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_accept", "secular_seal", "Apply Secular Seal.", false);
								flag2 = true;
							}
						}
					}
					else
					{
						bool flag9 = flag3;
						if (flag9)
						{
							bool flag10 = Hero.MainHero.HasCareerChoice("SecularOrdersPassive4");
							if (flag10)
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_accept", "templar_seal", "Apply Templar Seal.", false);
								flag2 = true;
							}
							else
							{
								displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_decline", "devout_no_perk_for_secular", "You need the Secular Orders perk to apply Templar seals to secular knights.", false);
								flag2 = false;
							}
						}
						else
						{
							displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_accept", "secular_seal", "Apply Secular Seal.", false);
							flag2 = true;
						}
					}
				}
				else
				{
					displayText = TORTextHelper.GetTextObject("tor_career_button_knightoldworld_seal_decline", "not_eligible", "Not eligible for seal.", false);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x040007B7 RID: 1975
		private const int MINIMUMLEVELFORSEAL = 5;

		// Token: 0x040007B8 RID: 1976
		private readonly string _secularSealIcon = "reiksguard_icon";

		// Token: 0x040007B9 RID: 1977
		private readonly string _sigmarSealIcon = "sigmar_comet_icon";

		// Token: 0x040007BA RID: 1978
		private readonly string _taalSealIcon = "taal_icon";

		// Token: 0x040007BB RID: 1979
		private readonly string _ulricSealIcon = "whitewolf_icon";

		// Token: 0x040007BC RID: 1980
		private readonly string _shallyaSealIcon = "shallya_dove_icon";

		// Token: 0x040007BD RID: 1981
		private readonly string _manaanSealIcon = "manann_icon";

		// Token: 0x040007BE RID: 1982
		private readonly string _myrmidiaSealIcon = "blazingsun_icon";

		// Token: 0x040007BF RID: 1983
		private CharacterObject _setCharacter;
	}
}
