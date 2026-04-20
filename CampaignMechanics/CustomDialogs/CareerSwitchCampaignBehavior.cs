using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs
{
	// Token: 0x02000200 RID: 512
	public class CareerSwitchCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600114A RID: 4426 RVA: 0x0009EEE5 File Offset: 0x0009D0E5
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnStart));
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0009EF00 File Offset: 0x0009D100
		private void OnStart(CampaignGameStarter starter)
		{
			this.BloodKnightLines(starter);
			this.VampireCountDialogLines(starter);
			this.BlackGrailKnightDialogLines(starter);
			this.NecrachDialogLines(starter);
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0009EF24 File Offset: 0x0009D124
		private void BlackGrailKnightDialogLines(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("request_blackGrail", "lord_talk_speak_diplomacy_2", "black_grail_root", TORTextHelper.GetText("tor_blackgrail_request", "You keep saying the Lady is not real. What exactly do you mean?", false), new ConversationSentence.OnConditionDelegate(CareerSwitchCampaignBehavior.<BlackGrailKnightDialogLines>g__IsEligibleForBlackGrailKnight|3_3), null, 100, null, null);
			starter.AddDialogLine("black_grail_request_answer1", "black_grail_root", "black_grail_request_answer_line2", TORTextHelper.GetText("tor_blackgrail_answer_line1", "Not every Bretonne is ready for the truth. Are you willing to cleanse yourself from the Lie that we Bretonnes dogmatically follow?", false), null, null, 100, null);
			starter.AddDialogLine("black_grail_request_answer2", "black_grail_request_answer_line2", "black_grail_request_answer_line3", TORTextHelper.GetText("tor_blackgrail_answer_line2", "I can tell you once you take the path I am wandering on, there is no salvation, and before we open the eyes of all Bretonnes, you will be an enemy of the King.", false), null, null, 100, null);
			starter.AddDialogLine("black_grail_request_answer3", "black_grail_request_answer_line3", "black_grail_request_answer_areyouready", TORTextHelper.GetText("tor_blackgrail_answer_ready", "So I ask you again, are you really willing to to know the truth about the lady?", false), null, null, 100, null);
			starter.AddPlayerLine("blackgrail_iamready", "black_grail_request_answer_areyouready", "black_grail_player_prompt", TORTextHelper.GetText("tor_blackgrail_answer_player_ready", "I am ready, mylord.", false), null, delegate
			{
				this.DisplayPrompt(TORCareers.BlackGrailKnight, new Action(CareerSwitchCampaignBehavior.<BlackGrailKnightDialogLines>g__OnBlackGrailReceived|3_4));
			}, 100, null, null);
			starter.AddPlayerLine("blackgrail_iamnotready", "black_grail_request_answer_areyouready", "black_grail_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "BlackGrailKnight", "On second thought, I need to think about it.", true), null, null, 100, null, null);
			starter.AddDialogLine("black_grail_player_prompt", "black_grail_player_prompt", "black_grail_player_ready", TORTextHelper.GetText("tor_career_switch_ellipsis", "...", false), null, null, 100, null);
			starter.AddPlayerLine("bloodkiss_inqury_declined", "black_grail_player_ready", "black_grail_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "BlackGrailKnight", "On second thought, I need to think about it.", true), () => this.inquiryDeclined, null, 100, null, null);
			starter.AddDialogLine("blackgrail_receive", "black_grail_player_ready", "black_grail_player_playcutscene", TORTextHelper.GetText("tor_blackgrail_receive", "The truth is: The Bretonnes, proud humans follow the whisperings of an Elf. The Lady is nothing more than a Elven Witch, not a goddess or saint. Our whole Kingdom is build upon the Lie of Lady. I will clean you from these lies, drink from this grail, and gain the true powers of Bretonnia!", false), () => !this.inquiryDeclined, null, 100, null);
			starter.AddDialogLine("bloodkiss_cutscene", "black_grail_player_playcutscene", "close_window", TORTextHelper.GetText("tor_blackgrail_receive_end", "Rise my young Knight. Let us clean this world from this non sense.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_dontbotherme", "black_grail_player_notready", "close_window", TORTextHelper.GetText("tor_blackgrail_dontbotherme", "Then think about it someplace else. We are done here.", false), null, null, 100, null);
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0009F148 File Offset: 0x0009D348
		private void BloodKnightLines(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("request_bloodkiss", "lord_talk_speak_diplomacy_2", "bloodkiss_blooddragon_root", TORTextHelper.GetText("tor_bloodkiss_request_blooddragon", "Grandmaster, I wish to join your ranks of the Blood dragons as a Blood Knight.", false), new ConversationSentence.OnConditionDelegate(this.<BloodKnightLines>g__IsEligibleForBloodKissBloodDragon|4_4), null, 100, null, null);
			starter.AddDialogLine("bloodkiss_request_answer", "bloodkiss_blooddragon_root", "bloodkiss_blooddragon_answer_line2", TORTextHelper.GetText("tor_bloodkiss_blooddragon_answer_line2", "Ah, indeed, a Warrior of incredible prowess stands before me, daring to seek the Blood Kiss from none other than Walach Harkon. While you are besmirched by your mortality, your valor and devotion to the ideals of knighthood are truly commendable, and I find myself intrigued by your unwavering pursuit of perfection.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_request_answer2", "bloodkiss_blooddragon_answer_line2", "bloodkiss_blooddragon_answer_line3", TORTextHelper.GetText("tor_bloodkiss_blooddragon_answer_line3", "To be worthy of the Blood Kiss is no small feat, and yet, I sense in you a rare dedication to the principles that guide the Order of the Blood Dragons. Your thirst for excellence and your unwavering discipline resonate strongly. The vows you have sworn, the code of chivalry you uphold – they mirror the very foundations upon which the Blood Dragons stand.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_request_answer3", "bloodkiss_blooddragon_answer_line3", "bloodkiss_blooddragon_areyouready", TORTextHelper.GetText("tor_bloodkiss_blooddragon_answer_ready", "Know this, knight, the Blood Kiss is not a gift to be granted lightly. It is an eternal bond, a oath of fealty to kindred and I. All pathetic mortal senses of mercy and weakness will be purged from you (MAGIC ABILITIES WILL BE REMOVED!). Your desires for power and dominance shall be sated forevermore.", false), null, null, 100, null);
			starter.AddPlayerLine("bloodkiss_iamready", "bloodkiss_blooddragon_areyouready", "bloodkiss_blooddragon_player_prompt", TORTextHelper.GetText("tor_bloodkiss_blooddragon_player_ready", "I am ready, Grandmaster.", false), null, null, 100, null, null);
			starter.AddPlayerLine("bloodkiss_iamnotready", "bloodkiss_blooddragon_areyouready", "bloodkiss_blooddragon_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "BloodKnight", "On second thought, I need to think about it.", true), null, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_blooddragon_player_prompt", "bloodkiss_blooddragon_player_prompt", "bloodkiss_blooddragon_player_ready", TORTextHelper.GetText("tor_career_switch_ellipsis", "...", false), null, delegate
			{
				this.DisplayPrompt(TORCareers.BloodKnight, new Action(CareerSwitchCampaignBehavior.<BloodKnightLines>g__OnBloodKissBloodDragonRecieved|4_3));
			}, 100, null);
			starter.AddPlayerLine("bloodkiss_inqury_declined2", "bloodkiss_blooddragon_player_ready", "bloodkiss_blooddragon_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "BloodKnight", "On second thought, I need to think about it.", true), () => this.inquiryDeclined, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_recieve", "bloodkiss_blooddragon_player_ready", "bloodkiss_blooddragon_playcutscene", TORTextHelper.GetText("tor_bloodkiss_blooddragon_receive", "Embrace the Bloodkiss, become one with the night, and ascend to greatness alongside the Blood Dragons.", false), () => !this.inquiryDeclined, null, 100, null);
			starter.AddDialogLine("bloodkiss_cutscene", "bloodkiss_blooddragon_playcutscene", "close_window", TORTextHelper.GetText("tor_bloodkiss_blooddragon_player_receive_end", "Rise, young blood dragon.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_dontbotherme", "bloodkiss_blooddragon_player_notready", "close_window", TORTextHelper.GetText("tor_bloodkiss_player_dontbotherme", "Then think about it someplace else, thou disturbeth mine plans. ", false), null, null, 100, null);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0009F36C File Offset: 0x0009D56C
		private void VampireCountDialogLines(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("request_bloodkiss", "lord_talk_speak_diplomacy_2", "bloodkiss_root", TORTextHelper.GetText("tor_bloodkiss_request", "My lord von Carstein, I wish to shed my mortal shell and serve you eternally.", false), new ConversationSentence.OnConditionDelegate(this.<VampireCountDialogLines>g__IsEligibleForBloodKissCarstein|5_3), null, 100, null, null);
			starter.AddDialogLine("bloodkiss_request_answer", "bloodkiss_root", "bloodkiss_answer_line2", TORTextHelper.GetText("tor_bloodkiss_answer_line2", "Thou hast served me and mine loyally, I shall grant thee the Blood kiss if thou so desireth.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_request_answer2", "bloodkiss_answer_line2", "bloodkiss_areyouready", TORTextHelper.GetText("tor_bloodkiss_answer_line3", "However, this gift does not come without cost, to be granted the blood kiss thou canst never go back. Art thou sure?", false), null, null, 100, null);
			starter.AddPlayerLine("bloodkiss_iamready", "bloodkiss_areyouready", "bloodkiss_player_prompt", TORTextHelper.GetText("tor_bloodkiss_player_ready", "I am ready my lord.", false), null, null, 100, null, null);
			starter.AddPlayerLine("bloodkiss_iamnotready", "bloodkiss_areyouready", "bloodkiss_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "MinorVampire", "On second thought, I need to think about it.", true), null, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_player_prompt", "bloodkiss_player_prompt", "bloodkiss_player_ready", TORTextHelper.GetText("tor_career_switch_ellipsis", "...", false), null, delegate
			{
				this.DisplayPrompt(TORCareers.MinorVampire, new Action(CareerSwitchCampaignBehavior.<VampireCountDialogLines>g__OnBloodKissRecieved|5_4));
			}, 100, null);
			starter.AddPlayerLine("bloodkiss_inqury_declined2", "bloodkiss_player_ready", "bloodkiss_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "MinorVampire", "On second thought, I need to think about it.", true), () => this.inquiryDeclined, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_recieve", "bloodkiss_player_ready", "bloodkiss_playcutscene", TORTextHelper.GetText("tor_bloodkiss_receive", "Prepare thine self for thine dark awakening.", false), () => !this.inquiryDeclined, null, 100, null);
			starter.AddDialogLine("bloodkiss_cutscene", "bloodkiss_playcutscene", "close_window", TORTextHelper.GetText("tor_bloodkiss_player_receive_end_carstein", "Rise, von Carstein scion.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_dontbotherme", "bloodkiss_player_notready", "close_window", TORTextHelper.GetText("tor_bloodkiss_player_dontbotherme", "Then think about it someplace else, thou disturbeth mine plans. ", false), null, null, 100, null);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0009F564 File Offset: 0x0009D764
		private void NecrachDialogLines(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("request_bloodkiss", "lord_talk_speak_diplomacy_2", "bloodkiss_necrach_root", TORTextHelper.GetText("tor_bloodkiss_necrach_request", "My lord. Zacharias. The Everliving. The disciple of Melkihor the Ancient. The most powerful of necrarchs. I wish to shed my mortal shell and serve you eternally.", false), new ConversationSentence.OnConditionDelegate(this.<NecrachDialogLines>g__IsEligibleForBloodKissNecrach|6_3), null, 100, null, null);
			starter.AddDialogLine("bloodkiss_request_answer", "bloodkiss_necrach_root", "bloodkiss_necrach_answer_line2", TORTextHelper.GetText("tor_bloodkiss_necrach_answer_line2", "You has served me and mine loyally, as my teacher did with me long ago. I will share the gift of immortality with you", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_request_answer2", "bloodkiss_necrach_answer_line2", "bloodkiss_necrach_areyouready", TORTextHelper.GetText("tor_bloodkiss_necrach_answer_line3", "Are you sure you are ready to leave your entire mortal life behind and enter forever into the lap of eternal night?", false), null, null, 100, null);
			starter.AddPlayerLine("bloodkiss_iamready", "bloodkiss_necrach_areyouready", "bloodkiss_necrach_player_prompt", TORTextHelper.GetText("tor_bloodkiss_player_ready", "I am ready my lord.", false), null, null, 100, null, null);
			starter.AddPlayerLine("bloodkiss_iamnotready", "bloodkiss_necrach_areyouready", "bloodkiss_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "Necrarch", "On second thought, I need to think about it.", true), null, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_necrach_player_prompt", "bloodkiss_necrach_player_prompt", "bloodkiss_nechrach_player_ready", TORTextHelper.GetText("tor_career_switch_ellipsis", "...", false), null, delegate
			{
				this.DisplayPrompt(TORCareers.Necrarch, new Action(CareerSwitchCampaignBehavior.<NecrachDialogLines>g__OnNecrachBloodKissRecieved|6_4));
			}, 100, null);
			starter.AddPlayerLine("bloodkiss_inqury_declined2", "bloodkiss_player_ready", "bloodkiss_player_notready", TORTextHelper.GetText("tor_career_decline_reconsider", "Necrarch", "On second thought, I need to think about it.", true), () => this.inquiryDeclined, null, 100, null, null);
			starter.AddDialogLine("bloodkiss_recieve", "bloodkiss_nechrach_player_ready", "bloodkiss_playcutscene", TORTextHelper.GetText("tor_bloodkiss_receive", "Prepare thine self for thine dark awakening.", false), () => !this.inquiryDeclined, null, 100, null);
			starter.AddDialogLine("bloodkiss_cutscene", "bloodkiss_playcutscene", "close_window", TORTextHelper.GetText("tor_bloodkiss_player_receive_end_necrarch", "Behold! The new addition to the brotherhood of the necrarchs.", false), null, null, 100, null);
			starter.AddDialogLine("bloodkiss_dontbotherme", "bloodkiss_player_notready", "close_window", TORTextHelper.GetText("tor_bloodkiss_player_dontbotherme", "Then think about it someplace else, thou disturbeth mine plans. ", false), null, null, 100, null);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0009F75C File Offset: 0x0009D95C
		private void DisplayPrompt(CareerObject careerObject, Action switchCareer)
		{
			string text = "tor_career_switch_title";
			string stringId = careerObject.StringId;
			string text2 = "Career Switch: ";
			TextObject name = careerObject.Name;
			string text3 = TORTextHelper.GetText(text, stringId, text2 + ((name != null) ? name.ToString() : null), false);
			string text4 = "tor_career_switch_explanation";
			string stringId2 = careerObject.StringId;
			string text5 = "Are you sure you want to switch to ";
			TextObject name2 = careerObject.Name;
			string text6 = TORTextHelper.GetText(text4, stringId2, text5 + ((name2 != null) ? name2.ToString() : null) + "? This decision cannot be undone.", false);
			this.inquiryDeclined = false;
			InquiryData inquiryData = new InquiryData(text3, text6, true, true, TORTextHelper.GetText("tor_career_switch_accept", "Accept", false), TORTextHelper.GetText("tor_career_switch_decline", "Decline", false), switchCareer, delegate
			{
				this.inquiryDeclined = true;
			}, "", 0f, null, null, null);
			InformationManager.ShowInquiry(inquiryData, false, false);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0009F820 File Offset: 0x0009DA20
		private bool CanBeVampire()
		{
			bool flag = !Hero.MainHero.CharacterObject.IsHuman();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CareerObject career = Hero.MainHero.GetCareer();
				bool flag3 = CareerHelper.IsPriestCareer(career);
				flag2 = !flag3;
			}
			return flag2;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0009F867 File Offset: 0x0009DA67
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0009F8A0 File Offset: 0x0009DAA0
		[CompilerGenerated]
		internal static bool <BlackGrailKnightDialogLines>g__IsEligibleForBlackGrailKnight|3_3()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero.MapFaction.IsKingdomFaction && oneToOneConversationHero.MapFaction.StringId == "mousillon" && Clan.PlayerClan.Kingdom == oneToOneConversationHero.MapFaction && !Clan.PlayerClan.IsUnderMercenaryService && Clan.PlayerClan.Tier >= 2;
			return flag && Hero.MainHero.GetCareer() == TORCareers.GrailKnight;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0009F927 File Offset: 0x0009DB27
		[CompilerGenerated]
		internal static void <BlackGrailKnightDialogLines>g__OnBlackGrailReceived|3_4()
		{
			Hero.MainHero.AddCareer(TORCareers.BlackGrailKnight);
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0009F967 File Offset: 0x0009DB67
		[CompilerGenerated]
		internal static void <BloodKnightLines>g__OnBloodKissBloodDragonRecieved|4_3()
		{
			MBInformationManager.ShowSceneNotification(new BloodKissSceneNotificationItem());
			Hero.MainHero.CharacterObject.Race = FaceGen.GetRaceOrDefault("vampire");
			Hero.MainHero.AddCareer(TORCareers.BloodKnight);
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0009F9A0 File Offset: 0x0009DBA0
		[CompilerGenerated]
		private bool <BloodKnightLines>g__IsEligibleForBloodKissBloodDragon|4_4()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero.MapFaction.IsKingdomFaction && oneToOneConversationHero.MapFaction.StringId == "blooddragons" && Clan.PlayerClan.Kingdom == oneToOneConversationHero.MapFaction && !Clan.PlayerClan.IsUnderMercenaryService && Clan.PlayerClan.Tier >= 2;
			return flag && this.CanBeVampire();
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0009FA4C File Offset: 0x0009DC4C
		[CompilerGenerated]
		private bool <VampireCountDialogLines>g__IsEligibleForBloodKissCarstein|5_3()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero.MapFaction.IsKingdomFaction && oneToOneConversationHero.MapFaction.StringId == "sylvania" && Clan.PlayerClan.Kingdom == oneToOneConversationHero.MapFaction && !Clan.PlayerClan.IsUnderMercenaryService && Clan.PlayerClan.Tier >= 4;
			return flag && this.CanBeVampire();
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0009FAC8 File Offset: 0x0009DCC8
		[CompilerGenerated]
		internal static void <VampireCountDialogLines>g__OnBloodKissRecieved|5_4()
		{
			MBInformationManager.ShowSceneNotification(new BloodKissSceneNotificationItem());
			Hero.MainHero.CharacterObject.Race = FaceGen.GetRaceOrDefault("vampire");
			Hero.MainHero.AddCareer(TORCareers.MinorVampire);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0009FB30 File Offset: 0x0009DD30
		[CompilerGenerated]
		private bool <NecrachDialogLines>g__IsEligibleForBloodKissNecrach|6_3()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero.MapFaction.IsKingdomFaction && oneToOneConversationHero.MapFaction.StringId == "necrachs" && Clan.PlayerClan.Kingdom == oneToOneConversationHero.MapFaction && !Clan.PlayerClan.IsUnderMercenaryService && Clan.PlayerClan.Tier >= 4;
			return flag && this.CanBeVampire();
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0009FBAC File Offset: 0x0009DDAC
		[CompilerGenerated]
		internal static void <NecrachDialogLines>g__OnNecrachBloodKissRecieved|6_4()
		{
			MBInformationManager.ShowSceneNotification(new BloodKissSceneNotificationItem());
			Hero.MainHero.AddCareer(TORCareers.Necrarch);
		}

		// Token: 0x04000A1C RID: 2588
		private bool inquiryDeclined;
	}
}
