using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002EB RID: 747
	public class SummonedAgentOrigin : IAgentOriginBase
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x000D5646 File Offset: 0x000D3846
		// (set) Token: 0x06001904 RID: 6404 RVA: 0x000D564E File Offset: 0x000D384E
		public bool IsUnderPlayersCommand { get; private set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x000D5657 File Offset: 0x000D3857
		// (set) Token: 0x06001906 RID: 6406 RVA: 0x000D565F File Offset: 0x000D385F
		public uint FactionColor { get; private set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x000D5668 File Offset: 0x000D3868
		// (set) Token: 0x06001908 RID: 6408 RVA: 0x000D5670 File Offset: 0x000D3870
		public uint FactionColor2 { get; private set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x000D5679 File Offset: 0x000D3879
		// (set) Token: 0x0600190A RID: 6410 RVA: 0x000D5681 File Offset: 0x000D3881
		public IBattleCombatant BattleCombatant { get; private set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x000D568A File Offset: 0x000D388A
		public int UniqueSeed
		{
			get
			{
				return this._uniqueTroopDescriptor.UniqueSeed;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x000D5697 File Offset: 0x000D3897
		public int Seed
		{
			get
			{
				return this.Troop.GetDefaultFaceSeed(this._rank);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x000D56AA File Offset: 0x000D38AA
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x000D56B2 File Offset: 0x000D38B2
		public Banner Banner { get; private set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x000D56BB File Offset: 0x000D38BB
		// (set) Token: 0x06001910 RID: 6416 RVA: 0x000D56C3 File Offset: 0x000D38C3
		public BasicCharacterObject Troop { get; private set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x000D56CC File Offset: 0x000D38CC
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x000D56D4 File Offset: 0x000D38D4
		public PartyBase OwnerParty { get; private set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x000D56DD File Offset: 0x000D38DD
		public bool HasThrownWeapon
		{
			get
			{
				return this.Troop.FirstBattleEquipment.HasWeaponOfClass(WeaponClass.ThrowingKnife) || this.Troop.FirstBattleEquipment.HasWeaponOfClass(WeaponClass.ThrowingAxe);
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x000D5708 File Offset: 0x000D3908
		public bool HasHeavyArmor
		{
			get
			{
				return this.Troop.FirstBattleEquipment.GetArmArmorSum() >= 24f;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x000D5724 File Offset: 0x000D3924
		public bool HasShield
		{
			get
			{
				return this.Troop.FirstBattleEquipment.HasWeaponOfClass(WeaponClass.LargeShield) || this.Troop.FirstBattleEquipment.HasWeaponOfClass(WeaponClass.SmallShield);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x000D574F File Offset: 0x000D394F
		public bool HasSpear
		{
			get
			{
				return this.Troop.FirstBattleEquipment.HasWeaponOfClass(WeaponClass.OneHandedPolearm);
			}
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000D5764 File Offset: 0x000D3964
		public SummonedAgentOrigin(Agent summoner, BasicCharacterObject summonedTroop)
		{
			this.Troop = summonedTroop;
			this.IsUnderPlayersCommand = summoner.Team.Leader == Agent.Main;
			this.FactionColor = summoner.Origin.FactionColor;
			this.FactionColor2 = summoner.Origin.FactionColor2;
			this._rank = MBRandom.RandomInt(10000);
			this._uniqueTroopDescriptor = new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed);
			this.Banner = summoner.Team.Banner;
			Agent leader = summoner.Team.Leader;
			this.OwnerParty = ((leader != null) ? leader.Origin.BattleCombatant : null) as PartyBase;
			AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			this.BattleCombatant = missionBehavior.GetSummoningCombatant(summoner.Team);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000D5842 File Offset: 0x000D3A42
		public void OnAgentRemoved(float agentHealth)
		{
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x000D5845 File Offset: 0x000D3A45
		public void OnScoreHit(BasicCharacterObject victim, BasicCharacterObject formationCaptain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x000D5848 File Offset: 0x000D3A48
		public void SetBanner(Banner banner)
		{
			this.Banner = banner;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000D5852 File Offset: 0x000D3A52
		public void SetKilled()
		{
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000D5855 File Offset: 0x000D3A55
		public void SetWounded()
		{
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000D5858 File Offset: 0x000D3A58
		public void SetRouted(bool isOrderRetreat)
		{
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000D585C File Offset: 0x000D3A5C
		public TroopTraitsMask GetTraitsMask()
		{
			TroopTraitsMask troopTraitsMask = TroopTraitsMask.None;
			bool isMounted = this.Troop.IsMounted;
			if (isMounted)
			{
				troopTraitsMask |= TroopTraitsMask.Mount;
			}
			bool isRanged = this.Troop.IsRanged;
			if (isRanged)
			{
				troopTraitsMask |= TroopTraitsMask.Ranged;
			}
			else
			{
				troopTraitsMask |= TroopTraitsMask.Melee;
			}
			bool hasShield = this.HasShield;
			if (hasShield)
			{
				troopTraitsMask |= TroopTraitsMask.Shield;
			}
			bool hasSpear = this.HasSpear;
			if (hasSpear)
			{
				troopTraitsMask |= TroopTraitsMask.Spear;
			}
			bool hasThrownWeapon = this.HasThrownWeapon;
			if (hasThrownWeapon)
			{
				troopTraitsMask |= TroopTraitsMask.Thrown;
			}
			bool hasHeavyArmor = this.HasHeavyArmor;
			if (hasHeavyArmor)
			{
				troopTraitsMask |= TroopTraitsMask.Armor;
			}
			return troopTraitsMask;
		}

		// Token: 0x04000D90 RID: 3472
		private int _rank = -1;

		// Token: 0x04000D91 RID: 3473
		private UniqueTroopDescriptor _uniqueTroopDescriptor;
	}
}
