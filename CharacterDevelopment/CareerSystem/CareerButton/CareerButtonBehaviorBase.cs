using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015A RID: 346
	public abstract class CareerButtonBehaviorBase
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0005DAB3 File Offset: 0x0005BCB3
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0005DABB File Offset: 0x0005BCBB
		public virtual bool isDialogStart { get; protected set; }

		// Token: 0x0600091C RID: 2332 RVA: 0x0005DAC4 File Offset: 0x0005BCC4
		public virtual void DeactivateDialog()
		{
			this.isDialogStart = false;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0005DACF File Offset: 0x0005BCCF
		protected CareerButtonBehaviorBase(CareerObject career)
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0005DAD9 File Offset: 0x0005BCD9
		public virtual string CareerButtonIcon
		{
			get
			{
				return "General\\Icons\\Coin@2x";
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0005DAE0 File Offset: 0x0005BCE0
		public void Register()
		{
			SpecialbuttonEventManagerHandler.Instance.RegisterNewButton(this);
		}

		// Token: 0x06000920 RID: 2336
		public abstract void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick);

		// Token: 0x06000921 RID: 2337
		public abstract bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner);

		// Token: 0x06000922 RID: 2338
		public abstract bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner);

		// Token: 0x02000429 RID: 1065
		// (Invoke) Token: 0x06002000 RID: 8192
		public delegate void OnCareerButtonClickedEvent(CharacterObject troopID, bool isPrisoner, bool isShiftClick);

		// Token: 0x0200042A RID: 1066
		// (Invoke) Token: 0x06002004 RID: 8196
		public delegate bool OnShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner);

		// Token: 0x0200042B RID: 1067
		// (Invoke) Token: 0x06002008 RID: 8200
		public delegate bool OnShouldButtonBeActive(CharacterObject characterObject, out TextObject deactivateCondition, bool isPrsioner);
	}
}
