using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Banners
{
	// Token: 0x02000298 RID: 664
	public class CustomBannerMissionLogic : MissionLogic
	{
		// Token: 0x06001604 RID: 5636 RVA: 0x000C2710 File Offset: 0x000C0910
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			bool flag = !Mission.Current.HasMissionBehavior<BattleSpawnLogic>() && Game.Current.GameType is Campaign;
			if (!flag)
			{
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					this._hasUnprocessedAgents = true;
					this._unprocessedAgents.Enqueue(agent);
				}
			}
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000C2768 File Offset: 0x000C0968
		public override void OnMissionTick(float dt)
		{
			bool flag = !Mission.Current.HasMissionBehavior<BattleSpawnLogic>() && Game.Current.GameType is Campaign;
			if (!flag)
			{
				bool hasUnprocessedAgents = this._hasUnprocessedAgents;
				if (hasUnprocessedAgents)
				{
					while (this._unprocessedAgents.Count > 0)
					{
						Agent agent = this._unprocessedAgents.Dequeue();
						Banner banner = this.DetermineBanner(agent);
						bool flag2 = agent == null || agent.State != AgentState.Active || agent.IsFadingOut();
						if (!flag2)
						{
							bool flag3 = banner == null;
							if (flag3)
							{
								TORCommon.Log("CustomBannerMissionLogic : Tried to assign null shield pattern to agent : " + agent.ToString() + ".", LogLevel.Warn);
							}
							else
							{
								try
								{
									this.SwitchTableauPatterns(agent, banner);
									bool flag4 = this._indexOfCurrentAgent > TORConfig.FakeBannerFrequency;
									if (flag4)
									{
										bool flag5 = this.CheckEligibleAndAddBanner(agent, banner);
										if (flag5)
										{
											this._indexOfCurrentAgent = 0;
										}
									}
									this._indexOfCurrentAgent++;
								}
								catch (Exception ex)
								{
									TORCommon.Log("CustomBannerMissionLogic : Tried to assign shield pattern to agent but failed. Error: " + ex.Message, LogLevel.Warn);
								}
							}
						}
					}
					this._hasUnprocessedAgents = false;
				}
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000C28B0 File Offset: 0x000C0AB0
		public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = this._agentsWithBanners.ContainsKey(affectedAgent.Index);
			if (flag)
			{
				EquipmentIndex equipmentIndex = this._agentsWithBanners[affectedAgent.Index];
				bool flag2 = agentState != AgentState.Routed && affectedAgent.Equipment != null && !affectedAgent.Equipment[equipmentIndex].IsEmpty;
				if (flag2)
				{
					affectedAgent.RemoveEquippedWeapon(equipmentIndex);
				}
				this._agentsWithBanners.Remove(affectedAgent.Index);
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000C2930 File Offset: 0x000C0B30
		private void SwitchTableauPatterns(Agent agent, Banner banner)
		{
			bool flag = agent.State != AgentState.Active || agent.IsFadingOut();
			if (!flag)
			{
				bool flag2 = banner != null;
				if (flag2)
				{
					for (int i = 0; i < 5; i++)
					{
						MissionWeapon missionWeapon = agent.Equipment[i];
						bool flag3 = !missionWeapon.IsEmpty && missionWeapon.Item != null;
						if (flag3)
						{
							bool flag4 = missionWeapon.Item.ItemType == ItemObject.ItemTypeEnum.Shield;
							if (flag4)
							{
								bool isUsingTableau = missionWeapon.Item.IsUsingTableau;
								if (isUsingTableau)
								{
									agent.RemoveEquippedWeapon((EquipmentIndex)i);
									MissionWeapon missionWeapon2 = new MissionWeapon(missionWeapon.Item, missionWeapon.ItemModifier, banner);
									agent.EquipWeaponWithNewEntity((EquipmentIndex)i, ref missionWeapon2);
									agent.TryToWieldWeaponInSlot((EquipmentIndex)i, Agent.WeaponWieldActionType.WithAnimation, false);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000C2A08 File Offset: 0x000C0C08
		private bool CheckEligibleAndAddBanner(Agent agent, Banner banner)
		{
			bool isHero = agent.IsHero;
			bool flag;
			if (isHero)
			{
				flag = false;
			}
			else
			{
				bool flag2 = agent.IsSummoned();
				if (flag2)
				{
					flag = false;
				}
				else
				{
					bool flag3 = agent.IsTreeSpirit();
					if (flag3)
					{
						flag = false;
					}
					else
					{
						bool flag4 = agent.IsTroll();
						if (flag4)
						{
							flag = false;
						}
						else
						{
							bool flag5 = Game.Current.GameType is Campaign && Campaign.Current != null;
							if (flag5)
							{
								PartyAgentOrigin partyAgentOrigin = agent.Origin as PartyAgentOrigin;
								bool flag6 = partyAgentOrigin != null;
								if (flag6)
								{
									PartyBase party = partyAgentOrigin.Party;
									bool flag7 = !party.IsMobile;
									if (flag7)
									{
										return false;
									}
									bool flag8 = !party.MobileParty.IsLordParty;
									if (flag8)
									{
										return false;
									}
								}
								else
								{
									PartyGroupAgentOrigin partyGroupAgentOrigin = agent.Origin as PartyGroupAgentOrigin;
									bool flag9 = partyGroupAgentOrigin != null;
									if (!flag9)
									{
										return false;
									}
									PartyBase party2 = partyGroupAgentOrigin.Party;
									bool flag10 = !party2.IsMobile;
									if (flag10)
									{
										return false;
									}
									bool flag11 = !party2.MobileParty.IsLordParty;
									if (flag11)
									{
										return false;
									}
								}
							}
							MissionEquipment equipment = agent.Equipment;
							bool flag12 = equipment.HasAnyWeaponWithFlags(WeaponFlags.NotUsableWithOneHand);
							if (flag12)
							{
								flag = false;
							}
							else
							{
								List<MissionWeapon> list = this.GetWeaponItems(equipment).ToList<MissionWeapon>();
								bool flag13 = list.Any((MissionWeapon x) => !x.IsEmpty && x.Item != null && x.Item.ItemType == ItemObject.ItemTypeEnum.TwoHandedWeapon);
								if (flag13)
								{
									flag = false;
								}
								else
								{
									int firstFreeSlot = this.GetFirstFreeSlot(equipment);
									bool flag14 = firstFreeSlot >= 0;
									if (flag14)
									{
										ItemObject fakeBannerObject = this.GetFakeBannerObject(agent.Character.GetBattleTier());
										MissionWeapon missionWeapon = new MissionWeapon(fakeBannerObject, null, banner);
										agent.EquipWeaponWithNewEntity((EquipmentIndex)firstFreeSlot, ref missionWeapon);
										this._agentsWithBanners.Add(agent.Index, (EquipmentIndex)firstFreeSlot);
										flag = true;
									}
									else
									{
										TORCommon.Log("CustomBannerLogic : free slot index < 0", LogLevel.Info);
										flag = false;
									}
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x000C2C10 File Offset: 0x000C0E10
		private ItemObject GetFakeBannerObject(int agentTier)
		{
			bool flag = agentTier > 6;
			ItemObject itemObject;
			if (flag)
			{
				itemObject = MBObjectManager.Instance.GetObject<ItemObject>("tor_fake_faction_banner_001_t3");
			}
			else
			{
				bool flag2 = agentTier > 3;
				if (flag2)
				{
					itemObject = MBObjectManager.Instance.GetObject<ItemObject>("tor_fake_faction_banner_001_t2");
				}
				else
				{
					itemObject = MBObjectManager.Instance.GetObject<ItemObject>("tor_fake_faction_banner_001_t1");
				}
			}
			return itemObject;
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x000C2C65 File Offset: 0x000C0E65
		private IEnumerable<MissionWeapon> GetWeaponItems(MissionEquipment equipment)
		{
			CustomBannerMissionLogic.<GetWeaponItems>d__10 <GetWeaponItems>d__ = new CustomBannerMissionLogic.<GetWeaponItems>d__10(-2);
			<GetWeaponItems>d__.<>4__this = this;
			<GetWeaponItems>d__.<>3__equipment = equipment;
			return <GetWeaponItems>d__;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x000C2C7C File Offset: 0x000C0E7C
		private int GetFirstFreeSlot(MissionEquipment equipment)
		{
			for (int i = 0; i < 5; i++)
			{
				bool isEmpty = equipment[i].IsEmpty;
				if (isEmpty)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x000C2CBC File Offset: 0x000C0EBC
		private void ApplyTextureToMesh(Texture t, Mesh currentMesh)
		{
			bool flag = currentMesh != null;
			if (flag)
			{
				Material material = currentMesh.GetMaterial();
				Material material2 = ((material != null) ? material.CreateCopy() : null);
				bool flag2 = material2 != null;
				if (flag2)
				{
					material2.SetTexture(Material.MBTextureType.DiffuseMap2, t);
					uint num = (uint)material2.GetShader().GetMaterialShaderFlagMask("use_tableau_blending", true);
					ulong shaderFlags = material2.GetShaderFlags();
					material2.SetShaderFlags(shaderFlags | (ulong)num);
					currentMesh.SetMaterial(material2);
				}
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000C2D30 File Offset: 0x000C0F30
		private Banner DetermineBanner(Agent agent)
		{
			string text = "";
			bool flag = Game.Current.GameType is Campaign;
			if (flag)
			{
				PartyAgentOrigin partyAgentOrigin = agent.Origin as PartyAgentOrigin;
				bool flag2 = partyAgentOrigin != null;
				if (flag2)
				{
					text = partyAgentOrigin.Party.MapFaction.StringId;
					bool flag3 = partyAgentOrigin.Party.MapFaction.Leader == Hero.MainHero;
					if (flag3)
					{
						return Hero.MainHero.ClanBanner;
					}
				}
				PartyGroupAgentOrigin partyGroupAgentOrigin = agent.Origin as PartyGroupAgentOrigin;
				bool flag4 = partyGroupAgentOrigin != null;
				if (flag4)
				{
					text = partyGroupAgentOrigin.Party.MapFaction.StringId;
					bool flag5 = partyGroupAgentOrigin.Party.MapFaction.Leader == Hero.MainHero;
					if (flag5)
					{
						return Hero.MainHero.ClanBanner;
					}
				}
			}
			return CustomBannerManager.GetRandomBannerFor(agent.Character.Culture.StringId, text);
		}

		// Token: 0x04000BD3 RID: 3027
		private readonly Queue<Agent> _unprocessedAgents = new Queue<Agent>();

		// Token: 0x04000BD4 RID: 3028
		private bool _hasUnprocessedAgents;

		// Token: 0x04000BD5 RID: 3029
		private int _indexOfCurrentAgent = 0;

		// Token: 0x04000BD6 RID: 3030
		private readonly Dictionary<int, EquipmentIndex> _agentsWithBanners = new Dictionary<int, EquipmentIndex>();
	}
}
