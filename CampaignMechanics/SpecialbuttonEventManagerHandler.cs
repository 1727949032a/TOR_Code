using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001AE RID: 430
	public class SpecialbuttonEventManagerHandler
	{
		// Token: 0x06000CB4 RID: 3252 RVA: 0x00078113 File Offset: 0x00076313
		public void RegisterNewButton(CareerButtonBehaviorBase buttonBehavior)
		{
			this._shouldButtonBeActive = new CareerButtonBehaviorBase.OnShouldButtonBeActive(buttonBehavior.ShouldButtonBeActive);
			this._shouldButtonBeVisible = new CareerButtonBehaviorBase.OnShouldButtonBeVisible(buttonBehavior.ShouldButtonBeVisible);
			this._clickEvent = new CareerButtonBehaviorBase.OnCareerButtonClickedEvent(buttonBehavior.ButtonClickedEvent);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0007814F File Offset: 0x0007634F
		public void Disable()
		{
			this._shouldButtonBeActive = null;
			this._shouldButtonBeVisible = null;
			this._clickEvent = null;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00078168 File Offset: 0x00076368
		public static SpecialbuttonEventManagerHandler Instance
		{
			get
			{
				bool flag = SpecialbuttonEventManagerHandler._instance == null;
				if (flag)
				{
					SpecialbuttonEventManagerHandler._instance = new SpecialbuttonEventManagerHandler();
				}
				return SpecialbuttonEventManagerHandler._instance;
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00078198 File Offset: 0x00076398
		public void OnButtonClicked(CharacterObject troopID, bool isPrisoner, bool shiftPress)
		{
			bool flag = this._clickEvent != null;
			if (flag)
			{
				this._clickEvent(troopID, isPrisoner, shiftPress);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x000781C4 File Offset: 0x000763C4
		public bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			bool flag = this._shouldButtonBeVisible == null;
			return !flag && this._shouldButtonBeVisible(characterObject, isPrisoner);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000781F4 File Offset: 0x000763F4
		public bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrsioner)
		{
			displayText = TextObject.GetEmpty();
			bool flag = this._shouldButtonBeActive == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this._shouldButtonBeActive(characterObject, out displayText, isPrsioner);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x040008AA RID: 2218
		private CareerButtonBehaviorBase.OnCareerButtonClickedEvent _clickEvent;

		// Token: 0x040008AB RID: 2219
		private CareerButtonBehaviorBase.OnShouldButtonBeVisible _shouldButtonBeVisible;

		// Token: 0x040008AC RID: 2220
		private CareerButtonBehaviorBase.OnShouldButtonBeActive _shouldButtonBeActive;

		// Token: 0x040008AD RID: 2221
		private PartyVM _partyVm;

		// Token: 0x040008AE RID: 2222
		private static SpecialbuttonEventManagerHandler _instance;

		// Token: 0x040008AF RID: 2223
		public bool IsInit;
	}
}
