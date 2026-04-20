using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000167 RID: 359
	public class OrcBossCareerButton : GreenskinCareerButton
	{
		// Token: 0x06000972 RID: 2418 RVA: 0x000614F6 File Offset: 0x0005F6F6
		public OrcBossCareerButton(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00061518 File Offset: 0x0005F718
		public override string CareerButtonIcon
		{
			get
			{
				bool setCharacterIsPrisoner = this._setCharacterIsPrisoner;
				string text;
				if (setCharacterIsPrisoner)
				{
					text = base.CareerButtonIcon;
				}
				else
				{
					bool flag = this._setCharacter == null;
					if (flag)
					{
						text = null;
					}
					else
					{
						text = (this.SuffersFromExtorsion(this._setCharacter) ? this._extorsionIcon : this._regularIcon);
					}
				}
				return text;
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0006156C File Offset: 0x0005F76C
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			this._setCharacter = characterObject;
			this._setCharacterIsPrisoner = isPrisoner;
			bool flag = characterObject.Culture.StringId == "aserai";
			return flag || base.ShouldButtonBeVisible(characterObject, isPrisoner);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000615B4 File Offset: 0x0005F7B4
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner)
		{
			bool flag;
			if (isPrisoner)
			{
				flag = base.ShouldButtonBeActive(characterObject, out displayText, true);
			}
			else
			{
				displayText = new TextObject("", null);
				bool flag2 = characterObject.Culture.StringId == "aserai";
				if (flag2)
				{
					displayText = TORTextHelper.GetTextObject("tor_orc_boss_extort_teef_text", "Extort Teef but damage party morale.", false);
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00061618 File Offset: 0x0005F818
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick)
		{
			if (isPrisoner)
			{
				base.ButtonClickedEvent(characterObject, isPrisoner, shiftClick);
			}
			else
			{
				bool flag = this.SuffersFromExtorsion(characterObject);
				if (flag)
				{
					this.RemoveExtorsion(characterObject);
				}
				else
				{
					this.AddExtorsion(characterObject);
				}
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00061658 File Offset: 0x0005F858
		private void RemoveExtorsion(CharacterObject characterObject)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			partyInfoFor.RemoveTroopAttribute(characterObject.StringId, "Extorsion");
			ExtendedInfoManager.Instance.ValidatePartyInfos(MobileParty.MainParty);
			bool flag = PartyVMExtension.ViewModelInstance != null;
			if (flag)
			{
				PartyVMExtension.ViewModelInstance.RefreshValues();
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000616BC File Offset: 0x0005F8BC
		private void AddExtorsion(CharacterObject characterObject)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			partyInfoFor.AddTroopAttribute(characterObject, "Extorsion");
			ExtendedInfoManager.Instance.ValidatePartyInfos(MobileParty.MainParty);
			bool flag = PartyVMExtension.ViewModelInstance != null;
			if (flag)
			{
				PartyVMExtension.ViewModelInstance.RefreshValues();
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0006171C File Offset: 0x0005F91C
		private bool SuffersFromExtorsion(CharacterObject characterObject)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			List<string> value = partyInfoFor.TroopAttributes.FirstOrDefault((KeyValuePair<string, List<string>> x) => x.Key == characterObject.StringId).Value;
			return value != null && value.Contains("Extorsion");
		}

		// Token: 0x040007CA RID: 1994
		private string _regularIcon = "teef_icon_100";

		// Token: 0x040007CB RID: 1995
		private string _extorsionIcon = "CareerSystem\\teef_extorsion";

		// Token: 0x040007CC RID: 1996
		private CharacterObject _setCharacter;

		// Token: 0x040007CD RID: 1997
		private bool _setCharacterIsPrisoner;
	}
}
