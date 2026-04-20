using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items
{
	// Token: 0x020000BB RID: 187
	public class ItemTraitAgentComponent : AgentComponent
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x0002A858 File Offset: 0x00028A58
		public ItemTraitAgentComponent(Agent agent)
			: base(agent)
		{
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0002A8A5 File Offset: 0x00028AA5
		internal void OnTickAsMainAgent(float dt)
		{
			this.UpdateLifeTime(dt);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0002A8B0 File Offset: 0x00028AB0
		public override void OnTick(float dt)
		{
			this.UpdateLifeTime(dt);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002A8BC File Offset: 0x00028ABC
		private void UpdateLifeTime(float dt)
		{
			bool flag = this._missionTimer.ElapsedTime > this._tickInterval;
			if (flag)
			{
				this._missionTimer.Reset();
				bool flag2 = false;
				for (int i = this._dynamicTraits.Count - 1; i >= 0; i--)
				{
					Tuple<MissionWeapon, ItemTrait, float> tuple = this._dynamicTraits[i];
					float num = tuple.Item3 - this._tickInterval;
					bool flag3 = num <= 0f;
					if (flag3)
					{
						this._dynamicTraits.RemoveAt(i);
						flag2 = true;
					}
					else
					{
						this._dynamicTraits[i] = new Tuple<MissionWeapon, ItemTrait, float>(tuple.Item1, tuple.Item2, num);
					}
				}
				for (int j = this._wieldedSlotTraits.Count - 1; j >= 0; j--)
				{
					Tuple<ItemTrait, float> tuple2 = this._wieldedSlotTraits[j];
					float num2 = tuple2.Item2 - this._tickInterval;
					bool flag4 = num2 <= 0f;
					if (flag4)
					{
						this._wieldedSlotTraits.RemoveAt(j);
						flag2 = true;
					}
					else
					{
						this._wieldedSlotTraits[j] = new Tuple<ItemTrait, float>(tuple2.Item1, num2);
					}
				}
				bool flag5 = flag2;
				if (flag5)
				{
					this.UpdatePresets();
				}
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002AA0E File Offset: 0x00028C0E
		public void OnWieldedItemChanged()
		{
			this.UpdatePresets();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0002AA18 File Offset: 0x00028C18
		private static float GetStartOffsetPercentage(WeaponClass weaponClass)
		{
			float num;
			if (weaponClass - WeaponClass.OneHandedSword > 1)
			{
				if (weaponClass - WeaponClass.OneHandedPolearm > 2)
				{
					num = 0.85f;
				}
				else
				{
					num = 0.7f;
				}
			}
			else
			{
				num = 0.3f;
			}
			return num;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0002AA54 File Offset: 0x00028C54
		private void CreatePresetVisuals(WeaponParticlePreset preset, MissionWeapon weapon, out List<ParticleSystem> particles, out List<GameEntity> childEntities)
		{
			particles = new List<ParticleSystem>();
			childEntities = new List<GameEntity>();
			float realWeaponLength = weapon.CurrentUsageItem.GetRealWeaponLength();
			WeaponClass weaponClass = weapon.CurrentUsageItem.WeaponClass;
			float startOffsetPercentage = ItemTraitAgentComponent.GetStartOffsetPercentage(weaponClass);
			float num = realWeaponLength * startOffsetPercentage;
			float num2 = realWeaponLength - num;
			int num3 = (int)(num2 / 0.1f);
			bool flag = num3 <= 0;
			if (flag)
			{
				num3 = 1;
			}
			bool isUniqueSingleCopy = preset.IsUniqueSingleCopy;
			if (isUniqueSingleCopy)
			{
				GameEntity gameEntity;
				ParticleSystem particleSystem = TORParticleSystem.ApplyParticleToAgentBone(this.Agent, preset.ParticlePrefab, Game.Current.DefaultMonster.MainHandItemBoneIndex, out gameEntity, 0f, default(Vec3));
				bool flag2 = particleSystem != null;
				if (flag2)
				{
					particleSystem.SetEnable(false);
					particles.Add(particleSystem);
					childEntities.Add(gameEntity);
				}
			}
			else
			{
				for (int i = 0; i < num3; i++)
				{
					GameEntity gameEntity2;
					ParticleSystem particleSystem2 = TORParticleSystem.ApplyParticleToAgentBone(this.Agent, preset.ParticlePrefab, Game.Current.DefaultMonster.MainHandItemBoneIndex, out gameEntity2, num + (float)i * 0.1f, default(Vec3));
					bool flag3 = particleSystem2 != null;
					if (flag3)
					{
						particleSystem2.SetEnable(false);
						particles.Add(particleSystem2);
						childEntities.Add(gameEntity2);
					}
				}
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002ABB0 File Offset: 0x00028DB0
		private void RemovePresetVisuals(ItemTraitAgentComponent.WeaponParticlePresetState presetState)
		{
			foreach (ParticleSystem particleSystem in presetState.Particles)
			{
				if (particleSystem != null)
				{
					particleSystem.SetEnable(false);
				}
			}
			foreach (GameEntity gameEntity in presetState.ChildEntities)
			{
				Agent agent = this.Agent;
				if (agent != null)
				{
					MBAgentVisuals agentVisuals = agent.AgentVisuals;
					if (agentVisuals != null)
					{
						agentVisuals.RemoveChildEntity(gameEntity, 0);
					}
				}
				gameEntity.RemoveAllParticleSystems();
				gameEntity.FadeOut(1f, true);
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0002AC80 File Offset: 0x00028E80
		private void SetPresetEnabled(ItemTraitAgentComponent.WeaponParticlePresetState presetState, bool enable)
		{
			presetState.IsEnabled = enable;
			foreach (ParticleSystem particleSystem in presetState.Particles)
			{
				if (particleSystem != null)
				{
					particleSystem.SetEnable(enable);
				}
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0002ACE8 File Offset: 0x00028EE8
		public void ApplyParticlePreset(WeaponParticlePreset preset, MissionWeapon weapon)
		{
			float realWeaponLength = weapon.CurrentUsageItem.GetRealWeaponLength();
			WeaponClass weaponClass = weapon.CurrentUsageItem.WeaponClass;
			ItemTraitAgentComponent.WeaponParticlePresetState weaponParticlePresetState = this._currentPresets.FirstOrDefault((ItemTraitAgentComponent.WeaponParticlePresetState x) => x.Preset == preset);
			bool flag = weaponParticlePresetState != null;
			if (flag)
			{
				bool flag2 = weaponParticlePresetState.CachedWeaponClass != weaponClass || Math.Abs(weaponParticlePresetState.CachedWeaponLength - realWeaponLength) > 0.01f;
				bool flag3 = !flag2;
				if (flag3)
				{
					this.SetPresetEnabled(weaponParticlePresetState, true);
				}
				else
				{
					List<ParticleSystem> list;
					List<GameEntity> list2;
					this.CreatePresetVisuals(preset, weapon, out list, out list2);
					this.RemovePresetVisuals(weaponParticlePresetState);
					ItemTraitAgentComponent.WeaponParticlePresetState weaponParticlePresetState2 = new ItemTraitAgentComponent.WeaponParticlePresetState(preset, list, list2, realWeaponLength, weaponClass, true);
					this._currentPresets.Remove(weaponParticlePresetState);
					this._currentPresets.Add(weaponParticlePresetState2);
					this.SetPresetEnabled(weaponParticlePresetState2, true);
				}
			}
			else
			{
				List<ParticleSystem> list3;
				List<GameEntity> list4;
				this.CreatePresetVisuals(preset, weapon, out list3, out list4);
				ItemTraitAgentComponent.WeaponParticlePresetState weaponParticlePresetState3 = new ItemTraitAgentComponent.WeaponParticlePresetState(preset, list3, list4, realWeaponLength, weaponClass, true);
				this._currentPresets.Add(weaponParticlePresetState3);
				this.SetPresetEnabled(weaponParticlePresetState3, true);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0002AE14 File Offset: 0x00029014
		public void AddTraitToWeapon(MissionWeapon weapon, ItemTrait trait, float duration)
		{
			bool flag = trait != null && duration > 0f;
			if (flag)
			{
				bool flag2 = weapon.CurrentUsageItem != null;
				if (flag2)
				{
					bool flag3 = this._dynamicTraits.Any((Tuple<MissionWeapon, ItemTrait, float> x) => x.Item1.Item == weapon.Item && x.Item2.Equals(trait));
					if (flag3)
					{
						Tuple<MissionWeapon, ItemTrait, float> tuple = this._dynamicTraits.FirstOrDefault((Tuple<MissionWeapon, ItemTrait, float> x) => x.Item1.Item == weapon.Item && x.Item2.Equals(trait));
						bool flag4 = tuple != null;
						if (flag4)
						{
							Tuple<MissionWeapon, ItemTrait, float> tuple2 = new Tuple<MissionWeapon, ItemTrait, float>(tuple.Item1, tuple.Item2, tuple.Item3 + duration);
							this._dynamicTraits.Remove(tuple);
							this._dynamicTraits.Add(tuple2);
						}
					}
					else
					{
						this._dynamicTraits.Add(new Tuple<MissionWeapon, ItemTrait, float>(weapon, trait, duration));
						this.UpdatePresets();
					}
				}
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002AF18 File Offset: 0x00029118
		public void AddTraitToWieldedWeapon(ItemTrait trait, float duration)
		{
			bool flag = trait != null && duration > 0f;
			if (flag)
			{
				Tuple<ItemTrait, float> tuple = this._wieldedSlotTraits.FirstOrDefault((Tuple<ItemTrait, float> x) => x.Item1.Equals(trait));
				bool flag2 = tuple != null;
				if (flag2)
				{
					this._wieldedSlotTraits.Remove(tuple);
					this._wieldedSlotTraits.Add(new Tuple<ItemTrait, float>(trait, tuple.Item2 + duration));
				}
				else
				{
					this._wieldedSlotTraits.Add(new Tuple<ItemTrait, float>(trait, duration));
					this.UpdatePresets();
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002AFC4 File Offset: 0x000291C4
		public void RemoveTraitFromWieldedWeapon(string traitName)
		{
			Tuple<ItemTrait, float> tuple = this._wieldedSlotTraits.FirstOrDefault((Tuple<ItemTrait, float> x) => x.Item1.ItemTraitStringId == traitName);
			bool flag = tuple != null;
			if (flag)
			{
				this._wieldedSlotTraits.Remove(tuple);
				this.UpdatePresets();
			}
			else
			{
				bool flag2 = traitName != null;
				if (flag2)
				{
					MissionWeapon weapon = this.Agent.WieldedWeapon;
					bool flag3 = weapon.CurrentUsageItem != null;
					if (flag3)
					{
						Tuple<MissionWeapon, ItemTrait, float> tuple2 = this._dynamicTraits.FirstOrDefault((Tuple<MissionWeapon, ItemTrait, float> x) => x.Item1.Item == weapon.Item && x.Item2.ItemTraitStringId == traitName);
						bool flag4 = tuple2 != null;
						if (flag4)
						{
							this._dynamicTraits.Remove(tuple2);
							this.UpdatePresets();
						}
					}
				}
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002B09C File Offset: 0x0002929C
		private void UpdatePresets()
		{
			EquipmentIndex primaryWieldedItemIndex = this.Agent.GetPrimaryWieldedItemIndex();
			bool flag = primaryWieldedItemIndex == EquipmentIndex.None;
			if (flag)
			{
				for (int i = 0; i < this._currentPresets.Count; i++)
				{
					this.SetPresetEnabled(this._currentPresets[i], false);
				}
			}
			else
			{
				for (int j = 0; j < this._currentPresets.Count; j++)
				{
					this._currentPresets[j].IsEnabled = false;
				}
				MissionWeapon wieldedWeapon = this.Agent.WieldedWeapon;
				bool flag2 = wieldedWeapon.Item != null && wieldedWeapon.Item.HasAnyTrait(this.Agent) && !wieldedWeapon.CurrentUsageItem.IsRangedWeapon;
				if (flag2)
				{
					List<ItemTrait> traits = wieldedWeapon.Item.GetTraits(this.Agent);
					bool flag3 = traits.Count > 0;
					if (flag3)
					{
						List<ItemTrait> list = traits.FindAll((ItemTrait x) => x.WeaponParticlePreset != null && x.WeaponParticlePreset.ParticlePrefab != "invalid" && x.WeaponParticlePreset.ParticlePrefab != "none" && !string.IsNullOrEmpty(x.WeaponParticlePreset.ParticlePrefab));
						foreach (ItemTrait itemTrait in list)
						{
							this.ApplyParticlePreset(itemTrait.WeaponParticlePreset, wieldedWeapon);
						}
					}
				}
				this.RefreshVisuals();
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0002B218 File Offset: 0x00029418
		public void EnableAllParticles(bool enable)
		{
			for (int i = 0; i < this._currentPresets.Count; i++)
			{
				this._currentPresets[i].IsEnabled = enable;
			}
			this.RefreshVisuals();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002B25C File Offset: 0x0002945C
		private void RefreshVisuals()
		{
			foreach (ItemTraitAgentComponent.WeaponParticlePresetState weaponParticlePresetState in this._currentPresets)
			{
				bool isEnabled = weaponParticlePresetState.IsEnabled;
				foreach (ParticleSystem particleSystem in weaponParticlePresetState.Particles)
				{
					if (particleSystem != null)
					{
						particleSystem.SetEnable(isEnabled);
					}
				}
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002B304 File Offset: 0x00029504
		public List<ItemTrait> GetDynamicTraits(ItemObject itemObject)
		{
			List<ItemTrait> list = new List<ItemTrait>();
			foreach (Tuple<MissionWeapon, ItemTrait, float> tuple in this._dynamicTraits)
			{
				bool flag = tuple.Item1.Item == itemObject;
				if (flag)
				{
					list.Add(tuple.Item2);
				}
			}
			bool flag2 = this.Agent.WieldedWeapon.Item == itemObject && this._wieldedSlotTraits.Count > 0;
			if (flag2)
			{
				foreach (Tuple<ItemTrait, float> tuple2 in this._wieldedSlotTraits)
				{
					list.Add(tuple2.Item1);
				}
			}
			return list;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0002B404 File Offset: 0x00029604
		public List<string> GetDynamicTraitIds(ItemObject itemObject)
		{
			List<string> list = new List<string>();
			foreach (Tuple<MissionWeapon, ItemTrait, float> tuple in this._dynamicTraits)
			{
				bool flag = tuple.Item1.Item == itemObject;
				if (flag)
				{
					list.Add(tuple.Item2.ItemTraitStringId);
				}
			}
			return list;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0002B48C File Offset: 0x0002968C
		internal bool HasDynamicTraits(ItemObject itemObject)
		{
			for (int i = 0; i < this._dynamicTraits.Count; i++)
			{
				Tuple<MissionWeapon, ItemTrait, float> tuple = this._dynamicTraits[i];
				bool flag = tuple.Item1.Item == itemObject;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400025F RID: 607
		private readonly List<Tuple<MissionWeapon, ItemTrait, float>> _dynamicTraits = new List<Tuple<MissionWeapon, ItemTrait, float>>();

		// Token: 0x04000260 RID: 608
		private readonly List<Tuple<ItemTrait, float>> _wieldedSlotTraits = new List<Tuple<ItemTrait, float>>();

		// Token: 0x04000261 RID: 609
		private readonly List<ItemTraitAgentComponent.WeaponParticlePresetState> _currentPresets = new List<ItemTraitAgentComponent.WeaponParticlePresetState>();

		// Token: 0x04000262 RID: 610
		private const float WeaponLengthRebuildThreshold = 0.01f;

		// Token: 0x04000263 RID: 611
		private readonly BasicMissionTimer _missionTimer = new BasicMissionTimer();

		// Token: 0x04000264 RID: 612
		private readonly float _tickInterval = 1f;

		// Token: 0x020003A6 RID: 934
		private sealed class WeaponParticlePresetState
		{
			// Token: 0x170003E0 RID: 992
			// (get) Token: 0x06001C6E RID: 7278 RVA: 0x000E1F07 File Offset: 0x000E0107
			public WeaponParticlePreset Preset { get; }

			// Token: 0x170003E1 RID: 993
			// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000E1F0F File Offset: 0x000E010F
			public List<ParticleSystem> Particles { get; }

			// Token: 0x170003E2 RID: 994
			// (get) Token: 0x06001C70 RID: 7280 RVA: 0x000E1F17 File Offset: 0x000E0117
			public List<GameEntity> ChildEntities { get; }

			// Token: 0x170003E3 RID: 995
			// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000E1F1F File Offset: 0x000E011F
			// (set) Token: 0x06001C72 RID: 7282 RVA: 0x000E1F27 File Offset: 0x000E0127
			public bool IsEnabled { get; set; }

			// Token: 0x170003E4 RID: 996
			// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000E1F30 File Offset: 0x000E0130
			public float CachedWeaponLength { get; }

			// Token: 0x170003E5 RID: 997
			// (get) Token: 0x06001C74 RID: 7284 RVA: 0x000E1F38 File Offset: 0x000E0138
			public WeaponClass CachedWeaponClass { get; }

			// Token: 0x06001C75 RID: 7285 RVA: 0x000E1F40 File Offset: 0x000E0140
			public WeaponParticlePresetState(WeaponParticlePreset preset, List<ParticleSystem> particles, List<GameEntity> childEntities, float cachedWeaponLength, WeaponClass cachedWeaponClass, bool isEnabled)
			{
				this.Preset = preset;
				this.Particles = particles;
				this.ChildEntities = childEntities;
				this.CachedWeaponLength = cachedWeaponLength;
				this.CachedWeaponClass = cachedWeaponClass;
				this.IsEnabled = isEnabled;
			}
		}
	}
}
