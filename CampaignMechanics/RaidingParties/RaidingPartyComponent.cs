using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.RaidingParties
{
	// Token: 0x020001E5 RID: 485
	public class RaidingPartyComponent : WarPartyComponent, IRaidingParty
	{
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0008DBF9 File Offset: 0x0008BDF9
		// (set) Token: 0x06000F5F RID: 3935 RVA: 0x0008DC01 File Offset: 0x0008BE01
		[SaveableProperty(1)]
		public Settlement Target { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0008DC0A File Offset: 0x0008BE0A
		public override Hero PartyOwner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0008DC12 File Offset: 0x0008BE12
		public override Settlement HomeSettlement
		{
			get
			{
				return this._home;
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0008DC1A File Offset: 0x0008BE1A
		private RaidingPartyComponent(Settlement home, string name, Clan ownerClan, PartyTemplateObject template, int partySize)
		{
			this._home = home;
			this._name = name;
			this._owner = ownerClan.Leader;
			this._template = template;
			this._partySize = partySize;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x0008DC4E File Offset: 0x0008BE4E
		protected override void OnMobilePartySetOnCreation()
		{
			this.InitializeRaidingParty();
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0008DC58 File Offset: 0x0008BE58
		private void InitializeRaidingParty()
		{
			bool flag = this._owner.Clan != null && this._template != null;
			if (flag)
			{
				base.MobileParty.InitializeMobilePartyAroundPosition(this._template, this.HomeSettlement.Position, 20f, 0f);
				base.MobileParty.ActualClan = this._owner.Clan;
				base.MobileParty.Aggressiveness = 2f;
				base.MobileParty.Party.SetVisualAsDirty();
				base.MobileParty.ItemRoster.Add(new ItemRosterElement(DefaultItems.Meat, MBRandom.RandomInt(this._partySize, this._partySize * 2), null));
				return;
			}
			throw new MBNullParameterException("PartyTemplateObject or owner Clan is null.");
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x0008DD28 File Offset: 0x0008BF28
		public static MobileParty CreateRaidingParty(string stringId, Settlement home, string name, PartyTemplateObject template, Clan owner, int partySize)
		{
			return MobileParty.CreateParty(stringId, new RaidingPartyComponent(home, name, owner, template, partySize));
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x0008DD4C File Offset: 0x0008BF4C
		public override TextObject Name
		{
			get
			{
				return new TextObject(this._name, null);
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x0008DD5C File Offset: 0x0008BF5C
		public void HourlyTickAI(PartyThinkParams thinkParams)
		{
			bool flag = !this.TargetIsValid();
			if (flag)
			{
				this.FindNewTarget();
			}
			bool flag2 = this.Target != null;
			if (flag2)
			{
				AIBehaviorData aibehaviorData = new AIBehaviorData(this.Target, AiBehavior.RaidSettlement, MobileParty.NavigationType.Default, false, false, false);
				float num;
				bool flag3 = thinkParams.TryGetBehaviorScore(in aibehaviorData, out num);
				if (flag3)
				{
					thinkParams.SetBehaviorScore(in aibehaviorData, num + 1f);
				}
				else
				{
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(aibehaviorData, 9999f);
					thinkParams.AddBehaviorScore(in valueTuple);
					Clan clan = base.Clan;
					bool? flag4;
					if (clan == null)
					{
						flag4 = null;
					}
					else
					{
						Settlement target = this.Target;
						flag4 = new bool?(!clan.IsAtWarWith((target != null) ? target.MapFaction : null));
					}
					bool? flag5 = flag4;
					bool value = flag5.Value;
					if (value)
					{
						DeclareWarAction.ApplyByDefault(base.Clan, this.Target.MapFaction);
					}
				}
			}
			else
			{
				AIBehaviorData aibehaviorData2 = new AIBehaviorData(this.Target, AiBehavior.PatrolAroundPoint, MobileParty.NavigationType.Default, false, false, false);
				float num2;
				bool flag6 = thinkParams.TryGetBehaviorScore(in aibehaviorData2, out num2);
				if (flag6)
				{
					thinkParams.SetBehaviorScore(in aibehaviorData2, num2 + 1f);
				}
				else
				{
					ValueTuple<AIBehaviorData, float> valueTuple2 = new ValueTuple<AIBehaviorData, float>(aibehaviorData2, 9999f);
					thinkParams.AddBehaviorScore(in valueTuple2);
				}
			}
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0008DE94 File Offset: 0x0008C094
		private bool TargetIsValid()
		{
			return this.Target != null && !this.Target.IsRaided && this.Target != this.HomeSettlement && this.Target.IsVillage && (!this.Target.IsUnderRaid || this.Target.LastAttackerParty == base.MobileParty);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0008DEF8 File Offset: 0x0008C0F8
		private void FindNewTarget()
		{
			this.Target = TORCommon.FindSettlementsAroundPosition(base.Party.Position.ToVec2(), 100f, (Settlement x) => !x.IsRaided && !x.IsUnderRaid && x.IsVillage).GetRandomElementInefficiently<Settlement>();
		}

		// Token: 0x0400096C RID: 2412
		[SaveableField(2)]
		private Hero _owner;

		// Token: 0x0400096D RID: 2413
		[SaveableField(3)]
		private Settlement _home;

		// Token: 0x0400096E RID: 2414
		[SaveableField(4)]
		private string _name;

		// Token: 0x0400096F RID: 2415
		[SaveableField(5)]
		private PartyTemplateObject _template;

		// Token: 0x04000970 RID: 2416
		[SaveableField(6)]
		public int _partySize;
	}
}
