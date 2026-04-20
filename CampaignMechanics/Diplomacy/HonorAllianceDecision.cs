using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B2 RID: 434
	public class HonorAllianceDecision : KingdomDecision
	{
		// Token: 0x06000CDC RID: 3292 RVA: 0x00078E30 File Offset: 0x00077030
		public HonorAllianceDecision(Clan proposerClan, Kingdom attackedAlly, Kingdom attacker)
			: base(proposerClan)
		{
			this.AttackedAlly = attackedAlly;
			this.Attacker = attacker;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00078E49 File Offset: 0x00077049
		protected override int HoursToWait
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00078E50 File Offset: 0x00077050
		public override bool IsAllowed()
		{
			return base.Kingdom.IsAllyWith(this.AttackedAlly) && this.AttackedAlly.IsAtWarWith(this.Attacker) && !base.Kingdom.IsAtWarWith(this.Attacker) && !this.AttackedAlly.IsEliminated && !this.Attacker.IsEliminated;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00078EB9 File Offset: 0x000770B9
		public override int GetProposalInfluenceCost()
		{
			return 0;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00078EBC File Offset: 0x000770BC
		public override TextObject GetGeneralTitle()
		{
			TextObject textObject = new TextObject("{=TOR_Honor_Alliance_Title}Honor your alliance with {ALLY} against {ATTACKER}", null);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00078F0C File Offset: 0x0007710C
		public override TextObject GetSupportTitle()
		{
			TextObject textObject = new TextObject("{=TOR_Honor_Alliance_Support}Vote on whether to honor the alliance with {ALLY} by joining the war against {ATTACKER}, or to break the alliance.", null);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00078F5C File Offset: 0x0007715C
		public override TextObject GetChooseTitle()
		{
			TextObject textObject = new TextObject("{=TOR_Honor_Alliance_Choose}Honor Alliance with {ALLY} Against {ATTACKER}", null);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00078FAC File Offset: 0x000771AC
		public override TextObject GetSupportDescription()
		{
			TextObject textObject = new TextObject("{=TOR_Honor_Alliance_Support_Desc}{KINGDOM_LEADER} must decide: Will your realm honor its alliance with {ALLY} by joining the war against {ATTACKER}, or will the alliance be dissolved?", null);
			textObject.SetTextVariable("KINGDOM_LEADER", this.DetermineChooser().Leader.Name);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00079018 File Offset: 0x00077218
		public override TextObject GetChooseDescription()
		{
			TextObject textObject = new TextObject("{=TOR_Honor_Alliance_Choose_Desc}Your ally {ALLY} has been attacked by {ATTACKER}. As a true ally, you must choose: Join the war to defend your ally, or dissolve the alliance and stay out of the conflict.", null);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00079065 File Offset: 0x00077265
		public override IEnumerable<DecisionOutcome> DetermineInitialCandidates()
		{
			HonorAllianceDecision.<DetermineInitialCandidates>d__12 <DetermineInitialCandidates>d__ = new HonorAllianceDecision.<DetermineInitialCandidates>d__12(-2);
			<DetermineInitialCandidates>d__.<>4__this = this;
			return <DetermineInitialCandidates>d__;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00079075 File Offset: 0x00077275
		public override Clan DetermineChooser()
		{
			return base.Kingdom.RulingClan;
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00079084 File Offset: 0x00077284
		protected override bool ShouldBeCancelledInternal()
		{
			TextObject textObject;
			return !this.CanMakeDecision(out textObject, false);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000790A2 File Offset: 0x000772A2
		protected override bool CanProposerClanChangeOpinion()
		{
			return true;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000790A8 File Offset: 0x000772A8
		public override void DetermineSponsors(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			foreach (DecisionOutcome decisionOutcome in possibleOutcomes)
			{
				HonorAllianceDecision.HonorAllianceOutcome honorAllianceOutcome = (HonorAllianceDecision.HonorAllianceOutcome)decisionOutcome;
				bool shouldJoinWar = honorAllianceOutcome.ShouldJoinWar;
				if (shouldJoinWar)
				{
					decisionOutcome.SetSponsor(base.ProposerClan);
				}
				else
				{
					base.AssignDefaultSponsor(decisionOutcome);
				}
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00079120 File Offset: 0x00077320
		public override float DetermineSupport(Clan clan, DecisionOutcome possibleOutcome)
		{
			HonorAllianceDecision.HonorAllianceOutcome honorAllianceOutcome = (HonorAllianceDecision.HonorAllianceOutcome)possibleOutcome;
			float num = this.CalculateJoinWarSupport(clan);
			return honorAllianceOutcome.ShouldJoinWar ? num : (-num);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0007914E File Offset: 0x0007734E
		public float CalculateJoinWarSupportPublic(Clan clan)
		{
			return this.CalculateJoinWarSupport(clan);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00079158 File Offset: 0x00077358
		private float CalculateJoinWarSupport(Clan clan)
		{
			Campaign campaign = Campaign.Current;
			object obj;
			if (campaign == null)
			{
				obj = null;
			}
			else
			{
				GameModels models = campaign.Models;
				obj = ((models != null) ? models.AllianceModel : null);
			}
			TORAllianceModel torallianceModel = obj as TORAllianceModel;
			bool flag = torallianceModel != null;
			float num;
			if (flag)
			{
				num = torallianceModel.CalculateHonorAllianceSupport(clan, base.Kingdom, this.AttackedAlly, this.Attacker);
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000791B8 File Offset: 0x000773B8
		public override void ApplyChosenOutcome(DecisionOutcome chosenOutcome)
		{
			HonorAllianceDecision.HonorAllianceOutcome honorAllianceOutcome = (HonorAllianceDecision.HonorAllianceOutcome)chosenOutcome;
			bool shouldJoinWar = honorAllianceOutcome.ShouldJoinWar;
			if (shouldJoinWar)
			{
				TORAllianceWarBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORAllianceWarBehavior>();
				if (campaignBehavior != null)
				{
					campaignBehavior.MarkAsAllianceWar(base.Kingdom, this.Attacker, this.AttackedAlly);
				}
				DeclareWarAction.ApplyByCallToWarAgreement(base.Kingdom, this.Attacker);
				Kingdom kingdom = base.Kingdom;
				Clan playerClan = Clan.PlayerClan;
				bool flag = kingdom == ((playerClan != null) ? playerClan.Kingdom : null);
				if (flag)
				{
					TextObject textObject = new TextObject("{=TOR_Alliance_War_Joined}Your kingdom has joined the war against {ATTACKER} to honor your alliance with {ALLY}.", null);
					textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
					textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
					InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), Colors.Yellow));
				}
			}
			else
			{
				IAllianceCampaignBehavior campaignBehavior2 = Campaign.Current.GetCampaignBehavior<IAllianceCampaignBehavior>();
				if (campaignBehavior2 != null)
				{
					campaignBehavior2.EndAlliance(base.Kingdom, this.AttackedAlly);
				}
				this.ApplyBrokenAllianceRelationPenalty();
				Kingdom kingdom2 = base.Kingdom;
				Clan playerClan2 = Clan.PlayerClan;
				bool flag2 = kingdom2 == ((playerClan2 != null) ? playerClan2.Kingdom : null);
				if (flag2)
				{
					TextObject textObject2 = new TextObject("{=TOR_Alliance_Broken}Your alliance with {ALLY} has been dissolved - your kingdom refused to join the war against {ATTACKER}. This betrayal will not be forgotten.", null);
					textObject2.SetTextVariable("ALLY", this.AttackedAlly.Name);
					textObject2.SetTextVariable("ATTACKER", this.Attacker.Name);
					InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString(), Colors.Red));
				}
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00079334 File Offset: 0x00077534
		private void ApplyBrokenAllianceRelationPenalty()
		{
			bool flag = base.Kingdom.Leader != null && this.AttackedAlly.Leader != null;
			if (flag)
			{
				ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.Kingdom.Leader, this.AttackedAlly.Leader, -40, true);
			}
			foreach (Clan clan in this.AttackedAlly.Clans)
			{
				bool flag2 = clan.Leader != null && clan.Leader != this.AttackedAlly.Leader && base.Kingdom.Leader != null;
				if (flag2)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.Kingdom.Leader, clan.Leader, -20, false);
				}
			}
			foreach (Clan clan2 in base.Kingdom.Clans)
			{
				bool flag3 = clan2 != base.Kingdom.RulingClan && clan2.Leader != null && base.Kingdom.Leader != null;
				if (flag3)
				{
					int traitLevel = clan2.Leader.GetTraitLevel(DefaultTraits.Honor);
					bool flag4 = traitLevel > 0;
					if (flag4)
					{
						int num = -10 * traitLevel;
						ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.Kingdom.Leader, clan2.Leader, num, false);
					}
				}
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000794D8 File Offset: 0x000776D8
		public override void ApplySecondaryEffects(MBReadOnlyList<DecisionOutcome> possibleOutcomes, DecisionOutcome chosenOutcome)
		{
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000794DC File Offset: 0x000776DC
		public override TextObject GetSecondaryEffects()
		{
			return new TextObject("{=TOR_Honor_Alliance_Effects}Breaking the alliance may damage your realm's reputation.", null);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000794FC File Offset: 0x000776FC
		public override TextObject GetChosenOutcomeText(DecisionOutcome chosenOutcome, KingdomDecision.SupportStatus supportStatus, bool isShortVersion = false)
		{
			HonorAllianceDecision.HonorAllianceOutcome honorAllianceOutcome = (HonorAllianceDecision.HonorAllianceOutcome)chosenOutcome;
			bool shouldJoinWar = honorAllianceOutcome.ShouldJoinWar;
			TextObject textObject;
			if (shouldJoinWar)
			{
				textObject = new TextObject("{=TOR_Honor_Alliance_Joined}{KINGDOM} has honored its alliance with {ALLY} and joined the war against {ATTACKER}.", null);
			}
			else
			{
				textObject = new TextObject("{=TOR_Honor_Alliance_Dissolved}{KINGDOM} has dissolved its alliance with {ALLY} rather than join the war against {ATTACKER}.", null);
			}
			textObject.SetTextVariable("KINGDOM", base.Kingdom.Name);
			textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
			textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
			return textObject;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00079584 File Offset: 0x00077784
		public override DecisionOutcome GetQueriedDecisionOutcome(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			return possibleOutcomes.FirstOrDefault((DecisionOutcome t) => ((HonorAllianceDecision.HonorAllianceOutcome)t).ShouldJoinWar);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000795BC File Offset: 0x000777BC
		public override bool CanMakeDecision(out TextObject reason, bool includeReason = false)
		{
			reason = (includeReason ? TextObject.GetEmpty() : null);
			bool flag = this.AttackedAlly.IsEliminated || base.Kingdom.IsEliminated || this.Attacker.IsEliminated;
			bool flag2;
			if (flag)
			{
				if (includeReason)
				{
					reason = new TextObject("{=TOR_Realm_Eliminated}That realm has been eliminated.", null);
				}
				flag2 = false;
			}
			else
			{
				bool flag3 = base.Kingdom.IsAtWarWith(this.Attacker);
				if (flag3)
				{
					if (includeReason)
					{
						reason = new TextObject("{=TOR_Already_At_War}Your realm is already at war with {KINGDOM}.", null);
						reason.SetTextVariable("KINGDOM", this.Attacker.Name);
					}
					flag2 = false;
				}
				else
				{
					bool flag4 = !this.AttackedAlly.IsAtWarWith(this.Attacker);
					if (flag4)
					{
						if (includeReason)
						{
							reason = new TextObject("{=TOR_War_Ended}{ALLY} is no longer at war with {ATTACKER}.", null);
							reason.SetTextVariable("ALLY", this.AttackedAlly.Name);
							reason.SetTextVariable("ATTACKER", this.Attacker.Name);
						}
						flag2 = false;
					}
					else
					{
						bool flag5 = !base.Kingdom.IsAllyWith(this.AttackedAlly);
						if (flag5)
						{
							if (includeReason)
							{
								reason = new TextObject("{=TOR_No_Alliance}Your realm is no longer allied with {ALLY}.", null);
								reason.SetTextVariable("ALLY", this.AttackedAlly.Name);
							}
							flag2 = false;
						}
						else
						{
							flag2 = true;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x040008B2 RID: 2226
		[SaveableField(101)]
		public readonly Kingdom AttackedAlly;

		// Token: 0x040008B3 RID: 2227
		[SaveableField(102)]
		public readonly Kingdom Attacker;

		// Token: 0x02000493 RID: 1171
		public class HonorAllianceOutcome : DecisionOutcome
		{
			// Token: 0x06002146 RID: 8518 RVA: 0x000EB670 File Offset: 0x000E9870
			public HonorAllianceOutcome(bool shouldJoinWar, Kingdom kingdom, Kingdom attackedAlly, Kingdom attacker)
			{
				this.ShouldJoinWar = shouldJoinWar;
				this.Kingdom = kingdom;
				this.AttackedAlly = attackedAlly;
				this.Attacker = attacker;
			}

			// Token: 0x06002147 RID: 8519 RVA: 0x000EB698 File Offset: 0x000E9898
			public override TextObject GetDecisionTitle()
			{
				bool shouldJoinWar = this.ShouldJoinWar;
				TextObject textObject;
				if (shouldJoinWar)
				{
					textObject = new TextObject("{=TOR_Join_War}Join the War", null);
				}
				else
				{
					textObject = new TextObject("{=TOR_Break_Alliance}Break the Alliance", null);
				}
				return textObject;
			}

			// Token: 0x06002148 RID: 8520 RVA: 0x000EB6D0 File Offset: 0x000E98D0
			public override TextObject GetDecisionDescription()
			{
				bool shouldJoinWar = this.ShouldJoinWar;
				TextObject textObject2;
				if (shouldJoinWar)
				{
					TextObject textObject = new TextObject("{=TOR_Join_War_Desc}Honor our alliance with {ALLY} and declare war on {ATTACKER}.", null);
					textObject.SetTextVariable("ALLY", this.AttackedAlly.Name);
					textObject.SetTextVariable("ATTACKER", this.Attacker.Name);
					textObject2 = textObject;
				}
				else
				{
					TextObject textObject3 = new TextObject("{=TOR_Break_Alliance_Desc}Dissolve our alliance with {ALLY} rather than join this war.", null);
					textObject3.SetTextVariable("ALLY", this.AttackedAlly.Name);
					textObject2 = textObject3;
				}
				return textObject2;
			}

			// Token: 0x06002149 RID: 8521 RVA: 0x000EB750 File Offset: 0x000E9950
			public override string GetDecisionLink()
			{
				return null;
			}

			// Token: 0x0600214A RID: 8522 RVA: 0x000EB753 File Offset: 0x000E9953
			public override ImageIdentifier GetDecisionImageIdentifier()
			{
				return null;
			}

			// Token: 0x04001422 RID: 5154
			[SaveableField(100)]
			public readonly bool ShouldJoinWar;

			// Token: 0x04001423 RID: 5155
			[SaveableField(101)]
			public readonly Kingdom Kingdom;

			// Token: 0x04001424 RID: 5156
			[SaveableField(102)]
			public readonly Kingdom AttackedAlly;

			// Token: 0x04001425 RID: 5157
			[SaveableField(103)]
			public readonly Kingdom Attacker;
		}
	}
}
