using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.BattleMechanics.AI.CivilianMissionAI;

namespace TOR_Core.Missions
{
	// Token: 0x020000A9 RID: 169
	public class TORMissionAgentHandler : MissionLogic
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00027E73 File Offset: 0x00026073
		public TORMissionAgentHandler(string playerSpecialSpawnTag = null)
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00027E8E File Offset: 0x0002608E
		public override void EarlyStart()
		{
			this.CollectUsablePoints();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00027E98 File Offset: 0x00026098
		private void CollectUsablePoints()
		{
			this._usablePoints.Clear();
			foreach (UsableMachine usableMachine in base.Mission.MissionObjects.FindAllWithType<UsableMachine>())
			{
				bool isDeactivated = usableMachine.IsDeactivated;
				if (!isDeactivated)
				{
					foreach (string text in usableMachine.GameEntity.Tags)
					{
						bool flag = !this._usablePoints.ContainsKey(text);
						if (flag)
						{
							this._usablePoints.Add(text, new List<UsableMachine>());
						}
						this._usablePoints[text].Add(usableMachine);
					}
				}
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00027F74 File Offset: 0x00026174
		public void SpawnPlayer(bool civilianEquipment = false, bool noHorses = false, bool noWeapon = false, bool wieldInitialWeapons = false, bool isStealth = false, bool isDuelMode = false, string spawnTag = "")
		{
			bool flag = Campaign.Current.GameMode != CampaignGameMode.Campaign;
			if (flag)
			{
				civilianEquipment = false;
			}
			MatrixFrame matrixFrame = MatrixFrame.Identity;
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("spawnpoint_player");
			bool flag2 = gameEntity != null;
			if (flag2)
			{
				matrixFrame = gameEntity.GetGlobalFrame();
				matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			bool flag3 = this._playerSpecialSpawnTag != null;
			if (flag3)
			{
				GameEntity gameEntity2 = null;
				UsableMachine usableMachine = this.GetAllUsablePointsWithTag(this._playerSpecialSpawnTag).FirstOrDefault<UsableMachine>();
				bool flag4 = usableMachine != null;
				if (flag4)
				{
					StandingPoint standingPoint = usableMachine.StandingPoints.FirstOrDefault<StandingPoint>();
					gameEntity2 = ((standingPoint != null) ? GameEntity.CreateFromWeakEntity(standingPoint.GameEntity) : null);
				}
				bool flag5 = gameEntity2 == null;
				if (flag5)
				{
					gameEntity2 = base.Mission.Scene.FindEntityWithTag(this._playerSpecialSpawnTag);
				}
				bool flag6 = gameEntity2 != null;
				if (flag6)
				{
					matrixFrame = gameEntity2.GetGlobalFrame();
					matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				}
			}
			CharacterObject playerCharacter = this.GetPlayerCharacter();
			AgentBuildData agentBuildData = new AgentBuildData(playerCharacter).Team(base.Mission.PlayerTeam).InitialPosition(in matrixFrame.origin);
			Vec2 vec = matrixFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).CivilianEquipment(civilianEquipment).NoHorses(noHorses)
				.NoWeapons(noWeapon)
				.ClothingColor1(base.Mission.PlayerTeam.Color)
				.ClothingColor2(base.Mission.PlayerTeam.Color2)
				.TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, this.GetPlayerCharacter(), -1, default(UniqueTroopDescriptor), false, false))
				.MountKey(MountCreationKey.GetRandomMountKeyString(playerCharacter.Equipment[EquipmentIndex.ArmorItemEndSlot].Item, playerCharacter.GetMountKeySeed()))
				.Controller(AgentControllerType.Player);
			if (isDuelMode)
			{
				agentBuildData2.Equipment(this.GetRapierReplacement(playerCharacter));
			}
			Hero heroObject = playerCharacter.HeroObject;
			bool flag7 = ((heroObject != null) ? heroObject.ClanBanner : null) != null;
			if (flag7)
			{
				agentBuildData2.Banner(playerCharacter.HeroObject.ClanBanner);
			}
			Agent agent = base.Mission.SpawnAgent(agentBuildData2, false);
			if (wieldInitialWeapons)
			{
				agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			}
			for (int i = 0; i < 3; i++)
			{
				Agent.Main.AgentVisuals.GetSkeleton().TickAnimations(0.1f, Agent.Main.AgentVisuals.GetGlobalFrame(), true);
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00028210 File Offset: 0x00026410
		private Equipment GetRapierReplacement(CharacterObject playerCharacter)
		{
			Equipment equipment = new Equipment();
			for (EquipmentIndex equipmentIndex = EquipmentIndex.NumAllWeaponSlots; equipmentIndex <= EquipmentIndex.ArmorItemEndSlot; equipmentIndex++)
			{
				EquipmentElement equipmentFromSlot = playerCharacter.Equipment.GetEquipmentFromSlot(equipmentIndex);
				bool flag = equipmentFromSlot.Item != null;
				if (flag)
				{
					equipment.AddEquipmentToSlotWithoutAgent(equipmentIndex, new EquipmentElement(equipmentFromSlot.Item, null, null, false));
				}
			}
			ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("tor_empire_weapon_rapier_001");
			bool flag2 = @object != null;
			if (flag2)
			{
				equipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.WeaponItemBeginSlot, new EquipmentElement(@object, null, null, false));
			}
			return equipment;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000282AC File Offset: 0x000264AC
		public void SpawnEnemies(PartyTemplateObject template, int enemyCount)
		{
			int i = 0;
			bool flag = template == null;
			if (!flag)
			{
				int count = this.GetAllUsablePointsWithTag("npc_common").Count;
				bool flag2 = count < enemyCount;
				if (flag2)
				{
					enemyCount = count;
				}
				List<CharacterObject> list = new List<CharacterObject>();
				foreach (PartyTemplateStack partyTemplateStack in template.Stacks)
				{
					list.Add(partyTemplateStack.Character);
				}
				while (i < enemyCount)
				{
					this.SpawnEnemy(list.GetRandomElementInefficiently<CharacterObject>(), null, false);
					i++;
				}
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00028364 File Offset: 0x00026564
		public void SpawnEnemies(TroopRoster roster, int enemyCount)
		{
			int i = 0;
			bool flag = roster == null;
			if (!flag)
			{
				int count = this.GetAllUsablePointsWithTag("npc_common").Count;
				bool flag2 = count < i;
				if (flag2)
				{
					i = count;
				}
				List<CharacterObject> list = new List<CharacterObject>();
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in roster.ToFlattenedRoster())
				{
					list.Add(flattenedTroopRosterElement.Troop);
				}
				while (i < enemyCount)
				{
					this.SpawnEnemy(list.GetRandomElementInefficiently<CharacterObject>(), null, false);
					i++;
				}
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00028418 File Offset: 0x00026618
		public Agent SpawnEnemyDuelist(Hero hero)
		{
			bool flag = hero != null;
			CharacterObject characterObject;
			if (flag)
			{
				characterObject = hero.CharacterObject;
			}
			else
			{
				characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_ti_vittorio");
			}
			bool flag2 = characterObject != null;
			if (flag2)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				List<UsableMachine> allUsablePointsWithTag = this.GetAllUsablePointsWithTag("npc_duel_enemy");
				bool flag3 = allUsablePointsWithTag.Count > 0;
				if (flag3)
				{
					UsableMachine randomElementInefficiently = allUsablePointsWithTag.GetRandomElementInefficiently<UsableMachine>();
					bool flag4 = randomElementInefficiently != null;
					if (flag4)
					{
						this.GetSpawnFrameFromUsableMachine(randomElementInefficiently, out identity);
					}
					MatrixFrame identity2 = MatrixFrame.Identity;
					bool flag5 = (in identity) != (in identity2);
					if (flag5)
					{
						identity.rotation.f.z = 0f;
						identity.rotation.f.Normalize();
						identity.rotation.u = Vec3.Up;
						identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
						identity.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
						using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
						{
							identity.origin.z = base.Mission.Scene.GetGroundHeightAtPosition(identity.origin, BodyFlags.CommonCollisionExcludeFlags);
						}
						AgentBuildData agentBuildData = this.GetAgentBuildData(characterObject, identity);
						Agent agent = base.Mission.SpawnAgent(agentBuildData, false);
						agent.SetWatchState(Agent.WatchState.Alarmed);
						agent.Defensiveness = 1f;
						agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
						return agent;
					}
				}
			}
			return null;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000285C4 File Offset: 0x000267C4
		private Agent SpawnEnemy(CharacterObject character, string specialTag = null, bool turnHostile = false)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			List<UsableMachine> list = this.GetAllUsablePointsWithTag("npc_common");
			bool flag = !string.IsNullOrWhiteSpace(specialTag);
			if (flag)
			{
				list = this.GetAllUsablePointsWithTag(specialTag);
			}
			bool flag2 = list.Count > 0;
			if (flag2)
			{
				UsableMachine randomElementInefficiently = list.GetRandomElementInefficiently<UsableMachine>();
				bool flag3 = randomElementInefficiently != null;
				if (flag3)
				{
					this.GetSpawnFrameFromUsableMachine(randomElementInefficiently, out identity);
				}
				MatrixFrame identity2 = MatrixFrame.Identity;
				bool flag4 = (in identity) != (in identity2);
				if (flag4)
				{
					identity.rotation.f.z = 0f;
					identity.rotation.f.Normalize();
					identity.rotation.u = Vec3.Up;
					identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
					identity.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
					{
						identity.origin.z = base.Mission.Scene.GetGroundHeightAtPosition(identity.origin, BodyFlags.CommonCollisionExcludeFlags);
					}
					AgentBuildData agentBuildData = this.GetAgentBuildData(character, identity);
					Agent agent = base.Mission.SpawnAgent(agentBuildData, false);
					AnimationSystemData animationSystemData = agentBuildData.AgentMonster.FillAnimationSystemData(MBGlobals.GetActionSetWithSuffix(agentBuildData.AgentMonster, agentBuildData.AgentIsFemale, "_hideout_bandit"), character.GetStepSize(), false);
					agent.SetActionSet(ref animationSystemData);
					AgentNavigator agentNavigator = agent.GetComponent<CampaignAgentComponent>().CreateAgentNavigator();
					TORDailyBehaviorGroup tordailyBehaviorGroup = agentNavigator.AddBehaviorGroup<TORDailyBehaviorGroup>();
					tordailyBehaviorGroup.AddBehavior<TORWalkingBehavior>().SetIndoorWandering(false);
					agentNavigator.AddBehaviorGroup<InterruptingBehaviorGroup>();
					TORAlarmedBehaviorGroup toralarmedBehaviorGroup = agentNavigator.AddBehaviorGroup<TORAlarmedBehaviorGroup>();
					toralarmedBehaviorGroup.AddBehavior<TORFightBehavior>();
					if (turnHostile)
					{
						agent.SetWatchState(Agent.WatchState.Alarmed);
					}
					return agent;
				}
			}
			return null;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000287B4 File Offset: 0x000269B4
		public IEnumerable<string> GetAllSpawnTags()
		{
			return this._usablePoints.Keys.ToList<string>();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000287D8 File Offset: 0x000269D8
		public UsableMachine FindUnusedPointWithTagForAgent(Agent agent, string tag)
		{
			return this.FindUnusedPointForAgent(agent, this._usablePoints, tag);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000287F8 File Offset: 0x000269F8
		private UsableMachine FindUnusedPointForAgent(Agent agent, Dictionary<string, List<UsableMachine>> usableMachinesList, string primaryTag)
		{
			List<UsableMachine> list;
			bool flag = usableMachinesList.TryGetValue(primaryTag, out list) && list.Count > 0;
			UsableMachine usableMachine;
			if (flag)
			{
				usableMachine = list.GetRandomElementWithPredicate((UsableMachine x) => !x.IsDisabled && !x.IsDestroyed && x.IsStandingPointAvailableForAgent(agent));
			}
			else
			{
				usableMachine = null;
			}
			return usableMachine;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0002884C File Offset: 0x00026A4C
		private AgentBuildData GetAgentBuildData(CharacterObject character, MatrixFrame spawnFrame)
		{
			IAgentOriginBase agentOriginBase = new SimpleAgentOrigin(character, -1, null, default(UniqueTroopDescriptor));
			AgentBuildData agentBuildData = new AgentBuildData(character).Team(base.Mission.PlayerEnemyTeam).Equipment(character.FirstBattleEquipment).TroopOrigin(agentOriginBase)
				.InitialPosition(in spawnFrame.origin);
			Vec2 vec = spawnFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			return agentBuildData.InitialDirection(in vec).NoHorses(true).CivilianEquipment(false);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000288D8 File Offset: 0x00026AD8
		public List<UsableMachine> GetAllUsablePointsWithTag(string tag)
		{
			List<UsableMachine> list = new List<UsableMachine>();
			List<UsableMachine> list2 = new List<UsableMachine>();
			bool flag = this._usablePoints.TryGetValue(tag, out list2);
			if (flag)
			{
				list.AddRange(list2);
			}
			return list;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00028914 File Offset: 0x00026B14
		private CharacterObject GetPlayerCharacter()
		{
			CharacterObject characterObject = CharacterObject.PlayerCharacter;
			bool flag = characterObject == null;
			if (flag)
			{
				characterObject = Game.Current.ObjectManager.GetObject<CharacterObject>("main_hero_for_perf");
			}
			return characterObject;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0002894C File Offset: 0x00026B4C
		private bool GetSpawnFrameFromUsableMachine(UsableMachine usableMachine, out MatrixFrame frame)
		{
			frame = MatrixFrame.Identity;
			StandingPoint randomElementWithPredicate = usableMachine.StandingPoints.GetRandomElementWithPredicate((StandingPoint x) => !x.IsDeactivated && !x.IsDisabled);
			bool flag = randomElementWithPredicate != null;
			bool flag2;
			if (flag)
			{
				frame = randomElementWithPredicate.GameEntity.GetGlobalFrame();
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x04000218 RID: 536
		private string _playerSpecialSpawnTag = playerSpecialSpawnTag;

		// Token: 0x04000219 RID: 537
		private Dictionary<string, List<UsableMachine>> _usablePoints = new Dictionary<string, List<UsableMachine>>();
	}
}
