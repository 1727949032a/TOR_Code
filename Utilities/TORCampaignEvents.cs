using System;
using System.Collections.Generic;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.Utilities
{
	// Token: 0x02000031 RID: 49
	public class TORCampaignEvents
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000C0 RID: 192 RVA: 0x00003860 File Offset: 0x00001A60
		// (remove) Token: 0x060000C1 RID: 193 RVA: 0x00003898 File Offset: 0x00001A98
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<HeroExtendedInfoCreatedEventArgs> HeroExtendedInfoCreated;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000C2 RID: 194 RVA: 0x000038D0 File Offset: 0x00001AD0
		// (remove) Token: 0x060000C3 RID: 195 RVA: 0x00003908 File Offset: 0x00001B08
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<DevotionLevelChangedEventArgs> DevotionLevelChanged;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000C4 RID: 196 RVA: 0x00003940 File Offset: 0x00001B40
		// (remove) Token: 0x060000C5 RID: 197 RVA: 0x00003978 File Offset: 0x00001B78
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ChaosUprisingStartedEventArgs> ChaosUprisingStarted;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000C6 RID: 198 RVA: 0x000039B0 File Offset: 0x00001BB0
		// (remove) Token: 0x060000C7 RID: 199 RVA: 0x000039E8 File Offset: 0x00001BE8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ItemDuplicatedEventArgs> ItemDuplicated;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000C8 RID: 200 RVA: 0x00003A20 File Offset: 0x00001C20
		// (remove) Token: 0x060000C9 RID: 201 RVA: 0x00003A58 File Offset: 0x00001C58
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<EnchantmentLearnedEventArgs> EnchantmentLearned;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000CA RID: 202 RVA: 0x00003A90 File Offset: 0x00001C90
		// (remove) Token: 0x060000CB RID: 203 RVA: 0x00003AC8 File Offset: 0x00001CC8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<AbilitylearnedEventArgs> AbilityLearned;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000CC RID: 204 RVA: 0x00003B00 File Offset: 0x00001D00
		// (remove) Token: 0x060000CD RID: 205 RVA: 0x00003B38 File Offset: 0x00001D38
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<OathLevelChangedEventArgs> OathLevelChanged;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000CE RID: 206 RVA: 0x00003B70 File Offset: 0x00001D70
		// (remove) Token: 0x060000CF RID: 207 RVA: 0x00003BA8 File Offset: 0x00001DA8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<OnUseInventoryScriptActivatedEventArgs> OnUseInventoryScriptActivated;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060000D0 RID: 208 RVA: 0x00003BE0 File Offset: 0x00001DE0
		// (remove) Token: 0x060000D1 RID: 209 RVA: 0x00003C18 File Offset: 0x00001E18
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<BrawlWonEventArgs> BrawlWon;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060000D2 RID: 210 RVA: 0x00003C50 File Offset: 0x00001E50
		// (remove) Token: 0x060000D3 RID: 211 RVA: 0x00003C88 File Offset: 0x00001E88
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<TournamentWonEventArgs> TournamentWon;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060000D4 RID: 212 RVA: 0x00003CC0 File Offset: 0x00001EC0
		// (remove) Token: 0x060000D5 RID: 213 RVA: 0x00003CF8 File Offset: 0x00001EF8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<TeefTransferredEventArgs> TeefTransferred;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060000D6 RID: 214 RVA: 0x00003D30 File Offset: 0x00001F30
		// (remove) Token: 0x060000D7 RID: 215 RVA: 0x00003D68 File Offset: 0x00001F68
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<LordDuelWonEventArgs> LordDuelWon;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060000D8 RID: 216 RVA: 0x00003DA0 File Offset: 0x00001FA0
		// (remove) Token: 0x060000D9 RID: 217 RVA: 0x00003DD8 File Offset: 0x00001FD8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ShrinePrayerEventArgs> ShrinePrayer;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060000DA RID: 218 RVA: 0x00003E10 File Offset: 0x00002010
		// (remove) Token: 0x060000DB RID: 219 RVA: 0x00003E48 File Offset: 0x00002048
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ShrineLootedEventArgs> ShrineLooted;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060000DC RID: 220 RVA: 0x00003E80 File Offset: 0x00002080
		// (remove) Token: 0x060000DD RID: 221 RVA: 0x00003EB8 File Offset: 0x000020B8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<PracticeFightWonEventArgs> PracticeFightWon;

		// Token: 0x060000DE RID: 222 RVA: 0x00003EED File Offset: 0x000020ED
		public TORCampaignEvents()
		{
			TORCampaignEvents.Instance = this;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003F00 File Offset: 0x00002100
		public void OnHeroExtendedInfoCreated(Hero hero)
		{
			HeroExtendedInfoCreatedEventArgs heroExtendedInfoCreatedEventArgs = new HeroExtendedInfoCreatedEventArgs(hero);
			EventHandler<HeroExtendedInfoCreatedEventArgs> heroExtendedInfoCreated = this.HeroExtendedInfoCreated;
			bool flag = heroExtendedInfoCreated != null;
			if (flag)
			{
				heroExtendedInfoCreated(this, heroExtendedInfoCreatedEventArgs);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003F30 File Offset: 0x00002130
		public void OnDevotionLevelChanged(Hero hero, ReligionObject religion, DevotionLevel oldDevotionLevel, DevotionLevel newDevotionLevel)
		{
			DevotionLevelChangedEventArgs devotionLevelChangedEventArgs = new DevotionLevelChangedEventArgs(hero, religion, oldDevotionLevel, newDevotionLevel);
			EventHandler<DevotionLevelChangedEventArgs> devotionLevelChanged = this.DevotionLevelChanged;
			bool flag = devotionLevelChanged != null;
			if (flag)
			{
				devotionLevelChanged(this, devotionLevelChangedEventArgs);
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003F64 File Offset: 0x00002164
		public void OnChaosUprisingStarted(Settlement settlement)
		{
			ChaosUprisingStartedEventArgs chaosUprisingStartedEventArgs = new ChaosUprisingStartedEventArgs(settlement);
			EventHandler<ChaosUprisingStartedEventArgs> chaosUprisingStarted = this.ChaosUprisingStarted;
			bool flag = chaosUprisingStarted != null;
			if (flag)
			{
				chaosUprisingStarted(this, chaosUprisingStartedEventArgs);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003F94 File Offset: 0x00002194
		public void OnItemDuplicated(ItemObject newItem, ItemObject oldItem, List<string> traits)
		{
			ItemDuplicatedEventArgs itemDuplicatedEventArgs = new ItemDuplicatedEventArgs(newItem, oldItem, traits);
			EventHandler<ItemDuplicatedEventArgs> itemDuplicated = this.ItemDuplicated;
			bool flag = itemDuplicated != null;
			if (flag)
			{
				itemDuplicated(this, itemDuplicatedEventArgs);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003FC8 File Offset: 0x000021C8
		public void OnEnchantmentLearned(Hero hero, string blueprintId)
		{
			EnchantmentLearnedEventArgs enchantmentLearnedEventArgs = new EnchantmentLearnedEventArgs(hero, blueprintId);
			EventHandler<EnchantmentLearnedEventArgs> enchantmentLearned = this.EnchantmentLearned;
			bool flag = enchantmentLearned != null;
			if (flag)
			{
				enchantmentLearned(this, enchantmentLearnedEventArgs);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003FF8 File Offset: 0x000021F8
		public void OnAbilityLearned(Hero hero, string blueprintId)
		{
			AbilitylearnedEventArgs abilitylearnedEventArgs = new AbilitylearnedEventArgs(hero, blueprintId);
			EventHandler<AbilitylearnedEventArgs> abilityLearned = this.AbilityLearned;
			bool flag = abilityLearned != null;
			if (flag)
			{
				abilityLearned(this, abilitylearnedEventArgs);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004028 File Offset: 0x00002228
		public void OnGuildOathLevelChanged(int newValue, string guild)
		{
			OathLevelChangedEventArgs oathLevelChangedEventArgs = new OathLevelChangedEventArgs(newValue, guild);
			EventHandler<OathLevelChangedEventArgs> oathLevelChanged = this.OathLevelChanged;
			bool flag = oathLevelChanged != null;
			if (flag)
			{
				oathLevelChanged(this, oathLevelChangedEventArgs);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004058 File Offset: 0x00002258
		public void OnUseInventoryUseScriptObject(ItemObject item, string scriptType, MobileParty party, string[] arguments)
		{
			OnUseInventoryScriptActivatedEventArgs onUseInventoryScriptActivatedEventArgs = new OnUseInventoryScriptActivatedEventArgs(item, scriptType, party, arguments);
			EventHandler<OnUseInventoryScriptActivatedEventArgs> onUseInventoryScriptActivated = this.OnUseInventoryScriptActivated;
			bool flag = onUseInventoryScriptActivated != null;
			if (flag)
			{
				onUseInventoryScriptActivated(this, onUseInventoryScriptActivatedEventArgs);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000408C File Offset: 0x0000228C
		public void OnBrawlWon(Hero hero)
		{
			BrawlWonEventArgs brawlWonEventArgs = new BrawlWonEventArgs(hero);
			EventHandler<BrawlWonEventArgs> brawlWon = this.BrawlWon;
			bool flag = brawlWon != null;
			if (flag)
			{
				brawlWon(this, brawlWonEventArgs);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000040BC File Offset: 0x000022BC
		public void OnTournamentWon(Hero hero)
		{
			TournamentWonEventArgs tournamentWonEventArgs = new TournamentWonEventArgs(hero);
			EventHandler<TournamentWonEventArgs> tournamentWon = this.TournamentWon;
			bool flag = tournamentWon != null;
			if (flag)
			{
				tournamentWon(this, tournamentWonEventArgs);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000040EC File Offset: 0x000022EC
		public void OnTeefTransferred(Hero hero, int amount)
		{
			TeefTransferredEventArgs teefTransferredEventArgs = new TeefTransferredEventArgs(hero, amount);
			EventHandler<TeefTransferredEventArgs> teefTransferred = this.TeefTransferred;
			bool flag = teefTransferred != null;
			if (flag)
			{
				teefTransferred(this, teefTransferredEventArgs);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000411C File Offset: 0x0000231C
		public void OnLordDuelWon(Hero hero, Hero opponent)
		{
			LordDuelWonEventArgs lordDuelWonEventArgs = new LordDuelWonEventArgs(hero, opponent);
			EventHandler<LordDuelWonEventArgs> lordDuelWon = this.LordDuelWon;
			bool flag = lordDuelWon != null;
			if (flag)
			{
				lordDuelWon(this, lordDuelWonEventArgs);
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000414C File Offset: 0x0000234C
		public void OnShrinePrayer(Hero hero, ReligionObject religion, Settlement shrine)
		{
			ShrinePrayerEventArgs shrinePrayerEventArgs = new ShrinePrayerEventArgs(hero, religion, shrine);
			EventHandler<ShrinePrayerEventArgs> shrinePrayer = this.ShrinePrayer;
			bool flag = shrinePrayer != null;
			if (flag)
			{
				shrinePrayer(this, shrinePrayerEventArgs);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004180 File Offset: 0x00002380
		public void OnShrineLooted(Hero hero, ReligionObject religion, Settlement shrine)
		{
			ShrineLootedEventArgs shrineLootedEventArgs = new ShrineLootedEventArgs(hero, religion, shrine);
			EventHandler<ShrineLootedEventArgs> shrineLooted = this.ShrineLooted;
			bool flag = shrineLooted != null;
			if (flag)
			{
				shrineLooted(this, shrineLootedEventArgs);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000041B4 File Offset: 0x000023B4
		public void OnPracticeFightWon(Hero hero, int opponentsDefeated)
		{
			PracticeFightWonEventArgs practiceFightWonEventArgs = new PracticeFightWonEventArgs(hero, opponentsDefeated);
			EventHandler<PracticeFightWonEventArgs> practiceFightWon = this.PracticeFightWon;
			bool flag = practiceFightWon != null;
			if (flag)
			{
				practiceFightWon(this, practiceFightWonEventArgs);
			}
		}

		// Token: 0x0400003F RID: 63
		public static TORCampaignEvents Instance;
	}
}
