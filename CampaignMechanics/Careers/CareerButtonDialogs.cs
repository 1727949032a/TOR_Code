using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem.Button;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Careers
{
	// Token: 0x0200023E RID: 574
	public static class CareerButtonDialogs
	{
		// Token: 0x060013B1 RID: 5041 RVA: 0x000B27C4 File Offset: 0x000B09C4
		public static void OnSessionLaunched(CampaignGameStarter starter)
		{
			CareerButtonDialogs.MercenaryButtonDialog(starter);
			CareerButtonDialogs.GrailKnightButtonDialog(starter);
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000B27D8 File Offset: 0x000B09D8
		private static void GrailKnightButtonDialog(CampaignGameStarter starter)
		{
			string text = "grailKnightCompanionHonoring_start1";
			string text2 = "start";
			string text3 = "grailKnightCompanionHonoring_vow1";
			string text4 = TORTextHelper.GetText("tor_grail_companion_vow_start", "Greetings my lord, how may I be of service?", false);
			ConversationSentence.OnConditionDelegate onConditionDelegate = () => CareerButtonDialogs.buttonDialogCondition() && Hero.MainHero.HasCareer(TORCareers.GrailKnight);
			ConversationSentence.OnConsequenceDelegate onConsequenceDelegate;
			if ((onConsequenceDelegate = CareerButtonDialogs.<>O.<0>__DeactivateDialog) == null)
			{
				onConsequenceDelegate = (CareerButtonDialogs.<>O.<0>__DeactivateDialog = new ConversationSentence.OnConsequenceDelegate(CareerButtonDialogs.DeactivateDialog));
			}
			starter.AddDialogLine(text, text2, text3, text4, onConditionDelegate, onConsequenceDelegate, 200, null);
			starter.AddPlayerLine("grailKnightCompanionHonoring_vow1", "grailKnightCompanionHonoring_vow1", "grailKnightCompanionHonoring_vow2", TORTextHelper.GetText("tor_grail_companion_vow_1", "It has been some time since you have come into my service, you have repeatedly proven to be a most capable and chivalrous Knight.", false), null, null, 200, null, null);
			starter.AddDialogLine("grailKnightCompanionHonoring_vow2", "grailKnightCompanionHonoring_vow2", "grailKnightCompanionHonoring_vow3", TORTextHelper.GetText("tor_grail_companion_vow_2", "You honour me with your words my lord, it is my pride and pleasure to serve and fight alongside you.", false), null, null, 200, null);
			starter.AddPlayerLine("grailKnightCompanionHonoring_vow3", "grailKnightCompanionHonoring_vow3", "grailKnightCompanionHonoring_vow4", TORTextHelper.GetText("tor_grail_companion_vow_3", "I wish to bring you into my inner circle, to make you a leader and a trusted companion amongst my men; more than just a Knight in my service. What say you?", false), null, null, 200, null, null);
			starter.AddPlayerLine("grailKnightCompanionHonoring_vow3_end", "grailKnightCompanionHonoring_vow3", "close_window", TORTextHelper.GetText("tor_grail_companion_vow_3_end", "I look forward to our future battles together.", false), null, null, 200, null, null);
			starter.AddDialogLine("grailKnightCompanionHonoring_vow4", "grailKnightCompanionHonoring_vow4", "grailKnightCompanionHonoring_vow5", TORTextHelper.GetText("tor_grail_companion_vow_4", "It would be my honour and in the name of the Lady I swear this; to serve you until my dying breath.", false), null, new ConversationSentence.OnConsequenceDelegate(CareerButtonDialogs.<GrailKnightButtonDialog>g__MakeGrailKnightCompanion|1_1), 200, null);
			starter.AddDialogLine("grailKnightCompanionHonoring_vow5", "grailKnightCompanionHonoring_vow5", "close_window", TORTextHelper.GetText("tor_grail_companion_vow_5", "I look forward to our future battles together.", false), null, null, 200, null);
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000B2970 File Offset: 0x000B0B70
		private static void MercenaryButtonDialog(CampaignGameStarter starter)
		{
			string text = "mercenaryCompanion_bodyguard_start";
			string text2 = "start";
			string text3 = "mercenaryCompanion_bodyguard_1";
			string text4 = TORTextHelper.GetText("tor_mercenary_companion_start_text", "Aye what can I do for you?", false);
			ConversationSentence.OnConditionDelegate onConditionDelegate = () => CareerButtonDialogs.buttonDialogCondition() && Hero.MainHero.HasCareer(TORCareers.Mercenary);
			ConversationSentence.OnConsequenceDelegate onConsequenceDelegate;
			if ((onConsequenceDelegate = CareerButtonDialogs.<>O.<0>__DeactivateDialog) == null)
			{
				onConsequenceDelegate = (CareerButtonDialogs.<>O.<0>__DeactivateDialog = new ConversationSentence.OnConsequenceDelegate(CareerButtonDialogs.DeactivateDialog));
			}
			starter.AddDialogLine(text, text2, text3, text4, onConditionDelegate, onConsequenceDelegate, 200, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_1", "mercenaryCompanion_bodyguard_1", "mercenaryCompanion_bodyguard_2", TORTextHelper.GetText("tor_mercenary_companion_partner_offer_text", "Your employment has gone quite well and I want to bring you on as a partner.", false), null, null, 200, null, null);
			starter.AddDialogLine("mercenaryCompanion_bodyguard_2", "mercenaryCompanion_bodyguard_2", "mercenaryCompanion_bodyguard_3", TORTextHelper.GetText("tor_mercenary_companion_partner_question_text", "As a partner?", false), null, null, 200, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_3", "mercenaryCompanion_bodyguard_3", "mercenaryCompanion_bodyguard_4", TORTextHelper.GetText("tor_mercenary_companion_partner_terms_text", "You get part of the share and need to accomplish a few advanced organisational matters. I will however not pay your wage anymore.", false), null, null, 200, null, null);
			starter.AddDialogLine("mercenaryCompanion_bodyguard_4", "mercenaryCompanion_bodyguard_4", "mercenaryCompanion_bodyguard_5", TORTextHelper.GetText("tor_mercenary_companion_demand_payment_text", "First I want to see some hard coin. I am not playing Babysitter or 'Partner' without seeing some money first. You pay me {MERCCOMPANIONPRICE}{GOLD_ICON}", false), null, null, 100, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_5", "mercenaryCompanion_bodyguard_5", "mercenaryCompanion_bodyguard_paymentSuccess", TORTextHelper.GetText("tor_mercenary_companion_accept_payment_text", "Of course, consider this a forward on your upcoming shares.", false), new ConversationSentence.OnConditionDelegate(CareerButtonDialogs.<MercenaryButtonDialog>g__MercenaryButtonSucessCondition|2_1), null, 200, null, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_5", "mercenaryCompanion_bodyguard_5", "mercenaryCompanion_bodyguard_paymentFail", TORTextHelper.GetText("tor_mercenary_companion_no_money_text", "I don't have that in hand right now.", false), null, null, 100, null, null);
			starter.AddDialogLine("mercenaryCompanion_bodyguard_paymentSuccess", "mercenaryCompanion_bodyguard_paymentSuccess", "mercenaryCompanion_bodyguard_end_success", TORTextHelper.GetText("tor_mercenary_companion_partnership_accepted_text", "Thats a good deal, I am looking foward to this partnership.", false), null, new ConversationSentence.OnConsequenceDelegate(CareerButtonDialogs.<MercenaryButtonDialog>g__MakeMercenaryCompanion|2_2), 100, null);
			starter.AddDialogLine("mercenaryCompanion_bodyguard_paymentSuccess", "mercenaryCompanion_bodyguard_paymentFail", "mercenaryCompanion_bodyguard_end_fail", TORTextHelper.GetText("tor_mercenary_companion_keep_wage_text", "Well then I stay with my current wage.", false), null, null, 100, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_end_success", "mercenaryCompanion_bodyguard_end_success", "close_window", TORTextHelper.GetText("tor_mercenary_companion_wise_decision_text", "What a wise decision!", false), null, null, 100, null, null);
			starter.AddPlayerLine("mercenaryCompanion_bodyguard_end_fail", "mercenaryCompanion_bodyguard_end_fail", "close_window", TORTextHelper.GetText("tor_mercenary_companion_fine_text", "Fine.", false), null, null, 100, null, null);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000B2BBC File Offset: 0x000B0DBC
		private static bool buttonDialogCondition()
		{
			CareerButtonBehaviorBase careerButton = CareerButtons.Instance.GetCareerButton(Hero.MainHero.GetCareer());
			bool flag = careerButton != null;
			return flag && careerButton.isDialogStart;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000B2BF8 File Offset: 0x000B0DF8
		private static void DeactivateDialog()
		{
			CareerButtonBehaviorBase careerButton = CareerButtons.Instance.GetCareerButton(Hero.MainHero.GetCareer());
			careerButton.DeactivateDialog();
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x000B2C24 File Offset: 0x000B0E24
		[CompilerGenerated]
		internal static void <GrailKnightButtonDialog>g__MakeGrailKnightCompanion|1_1()
		{
			GrailKnightCareerButtonBehavior grailKnightCareerButtonBehavior = (GrailKnightCareerButtonBehavior)CareerButtons.Instance.GetCareerButton(Hero.MainHero.GetCareer());
			bool flag = grailKnightCareerButtonBehavior != null;
			if (flag)
			{
				grailKnightCareerButtonBehavior.MakeGrailKnightCompanion();
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000B2C60 File Offset: 0x000B0E60
		[CompilerGenerated]
		internal static bool <MercenaryButtonDialog>g__MercenaryButtonSucessCondition|2_1()
		{
			MercenaryCareerButtonBehavior mercenaryCareerButtonBehavior = (MercenaryCareerButtonBehavior)CareerButtons.Instance.GetCareerButton(Hero.MainHero.GetCareer());
			bool flag = mercenaryCareerButtonBehavior != null;
			return flag && mercenaryCareerButtonBehavior.PlayerHasMoney();
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x000B2CA0 File Offset: 0x000B0EA0
		[CompilerGenerated]
		internal static void <MercenaryButtonDialog>g__MakeMercenaryCompanion|2_2()
		{
			MercenaryCareerButtonBehavior mercenaryCareerButtonBehavior = (MercenaryCareerButtonBehavior)CareerButtons.Instance.GetCareerButton(Hero.MainHero.GetCareer());
			bool flag = mercenaryCareerButtonBehavior != null;
			if (flag)
			{
				mercenaryCareerButtonBehavior.MakeMercenaryCompanion();
			}
		}

		// Token: 0x0200052D RID: 1325
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001699 RID: 5785
			public static ConversationSentence.OnConsequenceDelegate <0>__DeactivateDialog;
		}
	}
}
