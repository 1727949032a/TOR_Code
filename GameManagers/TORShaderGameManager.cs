using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.GameManagers
{
	// Token: 0x02000127 RID: 295
	public class TORShaderGameManager : CustomGameManager
	{
		// Token: 0x0600076B RID: 1899 RVA: 0x0003B3B8 File Offset: 0x000395B8
		public override void OnLoadFinished()
		{
			base.IsLoaded = true;
			this.LoadScene();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0003B3CC File Offset: 0x000395CC
		private void LoadScene()
		{
			CustomBattleData customBattleData = default(CustomBattleData);
			customBattleData.GameTypeStringId = "Battle";
			customBattleData.SceneId = "battle_terrain_a";
			customBattleData.PlayerCharacter = this.SelectPlayer();
			customBattleData.PlayerParty = this.GetPlayerParty(customBattleData.PlayerCharacter);
			customBattleData.EnemyParty = this.GetEnemyParty();
			customBattleData.IsPlayerGeneral = true;
			customBattleData.PlayerSideGeneralCharacter = null;
			customBattleData.SeasonId = "summer";
			customBattleData.SceneLevel = "";
			customBattleData.TimeOfDay = 12f;
			CustomBattleHelper.StartGame(customBattleData);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0003B464 File Offset: 0x00039664
		private CustomBattleCombatant GetEnemyParty()
		{
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>("empire");
			BasicCharacterObject object2 = MBObjectManager.Instance.GetObject<BasicCharacterObject>("tor_empire_recruit");
			CustomBattleCombatant customBattleCombatant = new CustomBattleCombatant(new TextObject("{=0xC75dN6}Enemy Party", null), @object, Banner.CreateRandomBanner());
			customBattleCombatant.AddCharacter(object2, 1);
			customBattleCombatant.Side = BattleSideEnum.Attacker;
			return customBattleCombatant;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0003B4C0 File Offset: 0x000396C0
		private CustomBattleCombatant GetPlayerParty(BasicCharacterObject playerCharacter)
		{
			MBReadOnlyList<BasicCharacterObject> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<BasicCharacterObject>();
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>("empire");
			IEnumerable<BasicCharacterObject> enumerable = objectTypeList.Where((BasicCharacterObject x) => x.IsTORTemplate() && x != playerCharacter && (x.IsSoldier || x.IsHero));
			CustomBattleCombatant customBattleCombatant = new CustomBattleCombatant(new TextObject("{=!}Player Party", null), @object, Banner.CreateRandomBanner());
			customBattleCombatant.AddCharacter(playerCharacter, 1);
			customBattleCombatant.SetGeneral(playerCharacter);
			customBattleCombatant.Side = BattleSideEnum.Defender;
			bool flag = enumerable.Count<BasicCharacterObject>() > 1999;
			if (flag)
			{
				enumerable = enumerable.Take(1999);
				TORCommon.Log("Too many characters for custom battle, truncating to 1999.", LogLevel.Warn);
			}
			foreach (BasicCharacterObject basicCharacterObject in enumerable)
			{
				int num = 1;
				bool isSoldier = basicCharacterObject.IsSoldier;
				if (isSoldier)
				{
					num = 4;
				}
				customBattleCombatant.AddCharacter(basicCharacterObject, num);
			}
			return customBattleCombatant;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0003B5E0 File Offset: 0x000397E0
		private BasicCharacterObject SelectPlayer()
		{
			return MBObjectManager.Instance.GetObject<BasicCharacterObject>("tor_emp_lord");
		}
	}
}
