using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015E RID: 350
	public abstract class GreenskinCareerButton : CareerButtonBehaviorBase
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x0005E831 File Offset: 0x0005CA31
		protected GreenskinCareerButton(CareerObject career)
			: base(career)
		{
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0005E83C File Offset: 0x0005CA3C
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick)
		{
			bool flag = !isPrisoner || !GreenskinCareerButton.IsChoppablePrisoner(characterObject);
			if (!flag)
			{
				CustomResource resourceObject = CustomResourceManager.GetResourceObject("Meat");
				int chopMeatAmount = GreenskinCareerButton.GetChopMeatAmount(characterObject);
				if (shiftClick)
				{
					int maximumExchangeTroops = CareerButtonHelper.GetMaximumExchangeTroops(characterObject, isPrisoner, 5, 0, 0);
					for (int i = 0; i < maximumExchangeTroops; i++)
					{
						CustomResourceManager.AddResourceChanges(resourceObject, -chopMeatAmount);
						this.ChopPrisoner(characterObject);
					}
				}
				else
				{
					CustomResourceManager.AddResourceChanges(resourceObject, -chopMeatAmount);
					this.ChopPrisoner(characterObject);
				}
				PartyVMExtension.ViewModelInstance.GetExtensionInstance().RefreshValues();
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0005E8D4 File Offset: 0x0005CAD4
		public static int GetChopMeatAmount(CharacterObject characterObject)
		{
			int num = ((characterObject.Level / 3 == 0) ? 1 : (characterObject.Level / 3));
			bool flag = characterObject.HasMount();
			if (flag)
			{
				num = (int)((float)num * 1.5f);
			}
			bool flag2 = characterObject.IsMinotaur();
			if (flag2)
			{
				num *= 3;
			}
			return num;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0005E924 File Offset: 0x0005CB24
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			bool flag = !isPrisoner;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !GreenskinCareerButton.IsChoppablePrisoner(characterObject);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = Hero.MainHero.Culture.StringId != "aserai";
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0005E978 File Offset: 0x0005CB78
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner)
		{
			displayText = TextObject.GetEmpty();
			bool flag = !isPrisoner;
			bool flag2;
			if (flag)
			{
				displayText = TORTextHelper.GetTextObject("tor_greenskin_not_a_prisoner_text", "Not a prisoner", false);
				flag2 = false;
			}
			else
			{
				bool flag3 = !GreenskinCareerButton.IsChoppablePrisoner(characterObject);
				if (flag3)
				{
					displayText = TORTextHelper.GetTextObject("tor_greenskin_cant_chop_text", "This can't  be chopped", false);
					flag2 = false;
				}
				else
				{
					int elementNumber = Hero.MainHero.PartyBelongedTo.PrisonRoster.GetElementNumber(characterObject);
					bool flag4 = elementNumber <= 0;
					if (flag4)
					{
						displayText = TORTextHelper.GetTextObject("tor_greenskin_no_prisoners_text", "No prisoners of this type", false);
						flag2 = false;
					}
					else
					{
						displayText = TORTextHelper.GetTextObject("tor_greenskin_chop_text", "Chop", false);
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x0005EA21 File Offset: 0x0005CC21
		public override string CareerButtonIcon
		{
			get
			{
				return CustomResourceManager.GetResourceObject("Meat").LargeIconName;
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0005EA32 File Offset: 0x0005CC32
		private void ChopPrisoner(CharacterObject prisoner)
		{
			CareerButtonHelper.RemoveUnit(prisoner, true, true);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0005EA40 File Offset: 0x0005CC40
		public static bool IsChoppablePrisoner(CharacterObject character)
		{
			bool isHero = character.IsHero;
			return !isHero && (character.Race == FaceGen.GetRaceOrDefault("dwarf") || character.IsHuman() || character.Race == FaceGen.GetRaceOrDefault("elf") || character.Race == FaceGen.GetRaceOrDefault("ungor") || character.Race == FaceGen.GetRaceOrDefault("chaos_ud_cultist"));
		}
	}
}
