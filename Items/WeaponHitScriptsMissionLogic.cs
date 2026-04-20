using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Items.WeaponHitScripts;
using TOR_Core.Utilities;

namespace TOR_Core.Items
{
	// Token: 0x020000C4 RID: 196
	public class WeaponHitScriptsMissionLogic : MissionLogic
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0002D048 File Offset: 0x0002B248
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				ItemTraitAgentComponent itemTraitAgentComponent = new ItemTraitAgentComponent(agent);
				agent.AddComponent(itemTraitAgentComponent);
				agent.OnAgentWieldedItemChange = (Action)Delegate.Combine(agent.OnAgentWieldedItemChange, new Action(itemTraitAgentComponent.OnWieldedItemChanged));
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002D094 File Offset: 0x0002B294
		public override void OnMissionTick(float dt)
		{
			bool flag = Agent.Main != null && Agent.Main.GetComponent<ItemTraitAgentComponent>() != null;
			if (flag)
			{
				Agent.Main.GetComponent<ItemTraitAgentComponent>().OnTickAsMainAgent(dt);
			}
			this._deltaTime += dt;
			bool flag2 = this._deltaTime > WeaponHitScriptsMissionLogic._triggerCooldown;
			if (flag2)
			{
				bool flag3 = this._traitCoolDownMap.AnyQ<KeyValuePair<int, Queue<string>>>();
				if (flag3)
				{
					foreach (KeyValuePair<int, Queue<string>> keyValuePair in this._traitCoolDownMap.WhereQ((KeyValuePair<int, Queue<string>> entry) => entry.Value.AnyQ<string>()))
					{
						keyValuePair.Value.Dequeue();
					}
				}
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0002D174 File Offset: 0x0002B374
		public override void OnBattleEnded()
		{
			base.OnBattleEnded();
			this._traitCoolDownMap.Clear();
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0002D18C File Offset: 0x0002B38C
		public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
			bool flag = affectedAgent == affectorAgent;
			if (!flag)
			{
				MissionWeapon missionWeapon = affectorWeapon;
				bool flag2;
				if (missionWeapon.Item != null)
				{
					missionWeapon = affectorWeapon;
					flag2 = missionWeapon.Item.HasAnyTrait(affectorAgent);
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					missionWeapon = affectorWeapon;
					IEnumerable<ItemTrait> enumerable = from x in missionWeapon.Item.GetTraits(affectorAgent)
						where x.ImbuedStatusEffectId != "none" && x.ImbuedStatusEffectId != null
						select x;
					bool flag4 = enumerable != null && enumerable.Count<ItemTrait>() > 0;
					if (flag4)
					{
						foreach (ItemTrait itemTrait in enumerable)
						{
							bool flag5 = MBRandom.RandomFloat <= itemTrait.ImbuedEffectChance;
							if (flag5)
							{
								affectedAgent.ApplyStatusEffect(itemTrait.ImbuedStatusEffectId, affectorAgent, 5f, false, false, false, -1);
							}
						}
					}
					missionWeapon = affectorWeapon;
					IEnumerable<ItemTrait> enumerable2 = missionWeapon.Item.GetTraits(affectorAgent).WhereQ((ItemTrait x) => x.OnWeaponHitScript != null && !string.IsNullOrWhiteSpace(x.OnWeaponHitScript.WeaponScriptName) && x.OnWeaponHitScript.WeaponScriptName != "invalid");
					bool flag6 = enumerable2 != null && enumerable2.Count<ItemTrait>() > 0;
					if (flag6)
					{
						foreach (ItemTrait itemTrait2 in enumerable2)
						{
							this.ApplySpecialTrait(itemTrait2, affectorAgent, affectedAgent, true, blow, affectorWeapon, attackCollisionData);
						}
					}
				}
				bool isHero = affectedAgent.IsHero;
				if (isHero)
				{
					List<ItemObject> list = new List<ItemObject>();
					AttackCollisionData attackCollisionData2 = attackCollisionData;
					bool flag7;
					if (!attackCollisionData2.CollidedWithShieldOnBack)
					{
						attackCollisionData2 = attackCollisionData;
						if (!attackCollisionData2.AttackBlockedWithShield)
						{
							flag7 = attackCollisionData.IsShieldBroken;
							goto IL_01D4;
						}
					}
					flag7 = true;
					IL_01D4:
					bool flag8 = flag7;
					if (flag8)
					{
						bool isShieldBroken = attackCollisionData.IsShieldBroken;
						if (isShieldBroken)
						{
							ItemObject itemObject = this.FindBrokenShield(affectedAgent);
							bool flag9 = itemObject != null;
							if (flag9)
							{
								list.Add(itemObject);
							}
						}
						else
						{
							bool flag10 = affectedAgent.WieldedOffhandWeapon.Item != null;
							if (flag10)
							{
								list.Add(affectedAgent.WieldedOffhandWeapon.Item);
							}
						}
					}
					else
					{
						list = affectedAgent.Character.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.ArmorItemEndSlot);
					}
					List<ItemTrait> list2 = new List<ItemTrait>();
					foreach (ItemObject itemObject2 in list)
					{
						list2.AddRange((from x in itemObject2.GetTraits()
							where x.OnWeaponHitScript != null
							select x).ToList<ItemTrait>());
					}
					IEnumerable<ItemTrait> enumerable3 = list2.Where((ItemTrait x) => x.ImbuedStatusEffectId != "none" && x.ImbuedStatusEffectId != null);
					bool flag11 = enumerable3 != null && enumerable3.Count<ItemTrait>() > 0;
					if (flag11)
					{
						foreach (ItemTrait itemTrait3 in enumerable3)
						{
							bool flag12 = MBRandom.RandomFloatNormal > itemTrait3.ImbuedEffectChance;
							if (!flag12)
							{
								affectedAgent.ApplyStatusEffect(itemTrait3.ImbuedStatusEffectId, affectedAgent, 5f, false, false, false, -1);
							}
						}
					}
					IEnumerable<ItemTrait> enumerable4 = list2.WhereQ((ItemTrait x) => x.OnWeaponHitScript != null && !string.IsNullOrWhiteSpace(x.OnWeaponHitScript.WeaponScriptName) && x.OnWeaponHitScript.WeaponScriptName != "invalid");
					bool flag13 = enumerable4 != null && enumerable4.Count<ItemTrait>() > 0;
					if (flag13)
					{
						foreach (ItemTrait itemTrait4 in enumerable4)
						{
							this.ApplySpecialTrait(itemTrait4, affectorAgent, affectedAgent, true, blow, affectorWeapon, attackCollisionData);
						}
					}
				}
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0002D5CC File Offset: 0x0002B7CC
		private ItemObject FindBrokenShield(Agent agent)
		{
			Hero hero = agent.GetHero();
			IEnumerable<ItemObject> enumerable;
			if (hero == null)
			{
				enumerable = null;
			}
			else
			{
				enumerable = from x in hero.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3)
					where x.IsShield() && x.HasAnyTrait()
					select x;
			}
			IEnumerable<ItemObject> enumerable2 = enumerable;
			ItemObject itemObject = null;
			foreach (ItemObject itemObject2 in enumerable2)
			{
				itemObject = itemObject2;
				for (int i = 0; i < 3; i++)
				{
					bool flag = agent.Equipment[i].Item == itemObject2;
					if (flag)
					{
						itemObject = null;
						break;
					}
				}
			}
			return itemObject;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0002D698 File Offset: 0x0002B898
		private void ApplySpecialTrait(ItemTrait trait, Agent affectorAgent, Agent affectedAgent, bool isDefenceTrait, Blow blow, MissionWeapon affectorWeapon, AttackCollisionData attackCollisionData)
		{
			Agent agent = (isDefenceTrait ? affectedAgent : affectorAgent);
			bool flag = MBRandom.RandomFloatRanged(0f, 1f) > trait.ImbuedEffectChance;
			if (!flag)
			{
				Queue<string> queue;
				bool flag2 = this._traitCoolDownMap.TryGetValue(agent.Index, out queue);
				if (flag2)
				{
					bool flag3 = queue.Contains(trait.ItemTraitStringId);
					if (flag3)
					{
						return;
					}
					this._traitCoolDownMap[agent.Index] = queue;
				}
				else
				{
					this._traitCoolDownMap.Add(agent.Index, new Queue<string>(new <>z__ReadOnlySingleElementList<string>(trait.ItemTraitStringId)));
				}
				try
				{
					bool flag4 = trait.OnWeaponHitScript.WeaponScriptArguments != null && trait.OnWeaponHitScript.WeaponScriptArguments.Count > 0;
					object obj;
					if (flag4)
					{
						obj = Activator.CreateInstance(Type.GetType(trait.OnWeaponHitScript.WeaponScriptName), new object[] { trait.OnWeaponHitScript.WeaponScriptArguments.ToArray() });
					}
					else
					{
						Type type = Type.GetType(trait.OnWeaponHitScript.WeaponScriptName);
						obj = Activator.CreateInstance(type);
					}
					BaseWeaponHitScript baseWeaponHitScript = obj as BaseWeaponHitScript;
					bool flag5 = baseWeaponHitScript != null;
					if (flag5)
					{
						baseWeaponHitScript.OnHit(affectorAgent, affectedAgent, blow, affectorWeapon, attackCollisionData);
					}
				}
				catch (Exception)
				{
					TORCommon.Log("Tried to create magicweapon onhitscript: " + trait.OnWeaponHitScript.WeaponScriptName + ", but failed.", LogLevel.Error);
				}
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0002D81C File Offset: 0x0002BA1C
		public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
		{
			bool flag = attacker == victim;
			if (!flag)
			{
				bool flag2 = attacker != null;
				if (flag2)
				{
					List<ItemTrait> list;
					bool flag3 = this.HasWeaponWithTrait(attacker, out list);
					if (flag3)
					{
						bool flag4 = list != null && list.Count<ItemTrait>() > 0 && victim != null && !collisionData.MissileBlockedWithWeapon && !collisionData.AttackBlockedWithShield;
						if (flag4)
						{
							foreach (ItemTrait itemTrait in list)
							{
								bool flag5 = itemTrait.ImbuedStatusEffectId != "none";
								if (flag5)
								{
									float randomFloat = MBRandom.RandomFloat;
									bool flag6 = randomFloat <= itemTrait.ImbuedEffectChance;
									if (flag6)
									{
										victim.ApplyStatusEffect(itemTrait.ImbuedStatusEffectId, attacker, 5f, false, false, false, -1);
									}
								}
								bool flag7 = Campaign.Current != null && itemTrait.ItemTraitStringId == "ca_starfire_shards" && !attacker.IsMainAgent && attacker.BelongsToMainParty() && Hero.MainHero.HasCareerChoice("StarfireEssencePassive3");
								if (flag7)
								{
									victim.ApplyStatusEffect("starfire_fire_vulnerability", attacker, 6f, false, false, false, -1);
								}
							}
						}
						IEnumerable<ItemTrait> enumerable = list.WhereQ((ItemTrait x) => x.OnWeaponHitScript != null && !string.IsNullOrWhiteSpace(x.OnWeaponHitScript.WeaponScriptName) && x.OnWeaponHitScript.WeaponScriptName != "invalid");
						bool flag8 = enumerable != null && enumerable.Any<ItemTrait>();
						if (flag8)
						{
							foreach (ItemTrait itemTrait2 in enumerable)
							{
								this.ApplySpecialTrait(itemTrait2, attacker, victim, false, default(Blow), attacker.WieldedWeapon, collisionData);
							}
						}
						int missileIndex = collisionData.AffectorWeaponSlotOrMissileIndex;
						Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == missileIndex);
						if (missile != null)
						{
							missile.Entity.RemoveAllParticleSystems();
						}
					}
				}
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0002DA54 File Offset: 0x0002BC54
		public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
		{
			WeaponComponentData currentUsageItem = shooterAgent.WieldedWeapon.CurrentUsageItem;
			bool flag = currentUsageItem != null && shooterAgent != null;
			if (flag)
			{
				Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile X) => X.ShooterAgent == shooterAgent);
				bool flag2 = missile != null;
				if (flag2)
				{
					List<ItemTrait> list;
					bool flag3 = this.HasWeaponWithTrait(shooterAgent, out list);
					if (flag3)
					{
						foreach (ItemTrait itemTrait in list)
						{
							bool flag4 = itemTrait.WeaponParticlePreset != null;
							if (flag4)
							{
								missile.Entity.AddParticleSystemComponent(itemTrait.WeaponParticlePreset.ParticlePrefab);
							}
						}
					}
					bool flag5 = shooterAgent.IsMainAgent && Campaign.Current != null && Hero.MainHero.HasCareer(TORCareers.Waywatcher);
					if (flag5)
					{
						MissionWeapon wieldedWeapon = shooterAgent.WieldedWeapon;
						bool flag6 = !wieldedWeapon.IsEmpty && wieldedWeapon.Item != null;
						if (flag6)
						{
							List<ItemTrait> traits = wieldedWeapon.Item.GetTraits(shooterAgent);
							bool flag7;
							if (traits != null)
							{
								flag7 = traits.Any((ItemTrait t) => t.ItemTraitStringId.StartsWith("ca_lethal_shot"));
							}
							else
							{
								flag7 = false;
							}
							bool flag8 = flag7;
							if (flag8)
							{
								this.HandleLethalShotConsumption(shooterAgent);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0002DC00 File Offset: 0x0002BE00
		private bool HasWeaponWithTrait(Agent agent, out List<ItemTrait> list)
		{
			list = new List<ItemTrait>();
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				MissionWeapon wieldedWeapon = agent.WieldedWeapon;
				bool flag = !wieldedWeapon.IsEmpty;
				if (flag)
				{
					bool flag2 = wieldedWeapon.Item != null;
					if (flag2)
					{
						List<ItemTrait> traits = wieldedWeapon.Item.GetTraits(agent);
						bool flag3 = traits != null && !traits.IsEmpty<ItemTrait>();
						if (flag3)
						{
							list = traits;
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0002DC80 File Offset: 0x0002BE80
		private void HandleLethalShotConsumption(Agent shooterAgent)
		{
			StatusEffectComponent component = shooterAgent.GetComponent<StatusEffectComponent>();
			bool flag = component == null;
			if (!flag)
			{
				List<string> list = (from x in component.GetTemporaryAttributes(true)
					where x == "LethalShot"
					select x).ToList<string>();
				bool flag2 = list.Count == 0;
				if (!flag2)
				{
					component.RemoveStatusEffect("lethal_shot", StatusEffectComponent.EffectFlag.Single);
					list = (from x in component.GetTemporaryAttributes(true)
						where x == "LethalShot"
						select x).ToList<string>();
					bool flag3 = list.Count > 0;
					if (!flag3)
					{
						ItemTraitAgentComponent component2 = shooterAgent.GetComponent<ItemTraitAgentComponent>();
						bool flag4 = component2 != null;
						if (flag4)
						{
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_hagbane");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_loec");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_scatter");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_reload");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_pierce");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_swiftshiver");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_speed");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_starfire");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_starfire_shield");
							component2.RemoveTraitFromWieldedWeapon("ca_lethal_shot_moonfire");
						}
					}
				}
			}
		}

		// Token: 0x04000286 RID: 646
		private static readonly float _triggerCooldown = 2f;

		// Token: 0x04000287 RID: 647
		private Dictionary<int, Queue<string>> _traitCoolDownMap = new Dictionary<int, Queue<string>>();

		// Token: 0x04000288 RID: 648
		private float _deltaTime;
	}
}
