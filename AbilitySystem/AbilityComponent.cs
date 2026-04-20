using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.Scripts;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D3 RID: 723
	public class AbilityComponent : AgentComponent
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060017E9 RID: 6121 RVA: 0x000CFD18 File Offset: 0x000CDF18
		// (remove) Token: 0x060017EA RID: 6122 RVA: 0x000CFD50 File Offset: 0x000CDF50
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event AbilityComponent.CurrentAbilityChangedHandler CurrentAbilityChanged;

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x000CFD85 File Offset: 0x000CDF85
		// (set) Token: 0x060017EC RID: 6124 RVA: 0x000CFD8D File Offset: 0x000CDF8D
		public CareerAbility CareerAbility { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x000CFD96 File Offset: 0x000CDF96
		public List<Ability> KnownAbilitySystem
		{
			get
			{
				return this._knownAbilitySystem;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x000CFD9E File Offset: 0x000CDF9E
		// (set) Token: 0x060017EF RID: 6127 RVA: 0x000CFDA6 File Offset: 0x000CDFA6
		public Vec3 AnvilOfDoomPosition { get; set; } = Vec3.Invalid;

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x000CFDAF File Offset: 0x000CDFAF
		// (set) Token: 0x060017F1 RID: 6129 RVA: 0x000CFDB7 File Offset: 0x000CDFB7
		public bool IsAnvilPlaced { get; set; } = false;

		// Token: 0x060017F2 RID: 6130 RVA: 0x000CFDC0 File Offset: 0x000CDFC0
		public AbilityComponent(Agent agent)
			: base(agent)
		{
			bool flag = Game.Current.GameType is Campaign && ((agent != null) ? agent.GetHero() : null) != null && agent.GetHero() == Hero.MainHero;
			if (flag)
			{
				CareerObject career = Hero.MainHero.GetCareer();
				bool flag2 = career != null;
				if (flag2)
				{
					Ability ability = AbilityFactory.CreateNew(career.AbilityTemplateID, agent);
					bool flag3 = ability != null && ability is CareerAbility;
					if (flag3)
					{
						this.CareerAbility = (CareerAbility)ability;
						this.CareerAbility.OnCastStart += this.OnCastStart;
						this.CareerAbility.OnCastComplete += this.OnCastComplete;
						this._knownAbilitySystem.Add(this.CareerAbility);
					}
				}
			}
			List<string> selectedAbilities = agent.GetSelectedAbilities();
			bool flag4 = selectedAbilities.Count > 0;
			if (flag4)
			{
				foreach (string text in selectedAbilities)
				{
					try
					{
						Ability ability2 = AbilityFactory.CreateNew(text, agent);
						bool flag5 = ability2 != null;
						if (flag5)
						{
							ability2.OnCastStart += this.OnCastStart;
							ability2.OnCastComplete += this.OnCastComplete;
							bool flag6 = ability2.Template.AbilityType != AbilityType.ItemBound;
							if (flag6)
							{
								this._knownAbilitySystem.Add(ability2);
							}
						}
						else
						{
							TORCommon.Log(string.Concat(new string[]
							{
								"Attempted to add an ability to agent: ",
								agent.Character.StringId,
								", but it wasn't of type BaseAbility. Item was ",
								text,
								"."
							}), LogLevel.Warn);
						}
					}
					catch (Exception)
					{
						TORCommon.Log("Failed instantiating ability class: " + text, LogLevel.Error);
					}
				}
			}
			bool flag7 = this.Agent.CanPlaceArtillery() && this.CanUseDeployableArtilleryAbilities();
			if (flag7)
			{
				Hero hero = ((agent != null) ? agent.GetHero() : null);
				bool flag8 = hero != null;
				if (flag8)
				{
					bool flag9 = hero == Hero.MainHero;
					if (flag9)
					{
						List<ItemRosterElement> artilleryItems = hero.PartyBelongedTo.GetArtilleryItems();
						bool flag10 = MobileParty.MainParty.GetMaxNumberOfArtillery() > 0 && artilleryItems.Count > 0;
						if (flag10)
						{
							for (int i = 0; i < artilleryItems.Count; i++)
							{
								ItemRosterElement itemRosterElement = artilleryItems[i];
								ItemBoundAbility itemBoundAbility = (ItemBoundAbility)AbilityFactory.CreateNew(itemRosterElement.EquipmentElement.Item.PrefabName, agent);
								bool flag11 = itemBoundAbility != null;
								if (flag11)
								{
									itemBoundAbility.OnCastStart += this.OnCastStart;
									itemBoundAbility.OnCastComplete += this.OnCastComplete;
									itemBoundAbility.SetChargeNum(itemRosterElement.Amount);
									this._knownAbilitySystem.Add(itemBoundAbility);
								}
							}
						}
					}
					else
					{
						CultureObject culture = hero.Culture;
						bool flag12 = ((culture != null) ? culture.StringId : null) == "empire";
						if (flag12)
						{
							ItemBoundAbility itemBoundAbility2 = (ItemBoundAbility)AbilityFactory.CreateNew("GreatCannonSpawner", agent);
							bool flag13 = itemBoundAbility2 != null;
							if (flag13)
							{
								itemBoundAbility2.OnCastStart += this.OnCastStart;
								itemBoundAbility2.OnCastComplete += this.OnCastComplete;
								itemBoundAbility2.SetChargeNum(1);
								this._knownAbilitySystem.Add(itemBoundAbility2);
							}
							ItemBoundAbility itemBoundAbility3 = (ItemBoundAbility)AbilityFactory.CreateNew("MortarSpawner", agent);
							bool flag14 = itemBoundAbility3 != null;
							if (flag14)
							{
								itemBoundAbility3.OnCastStart += this.OnCastStart;
								itemBoundAbility3.OnCastComplete += this.OnCastComplete;
								itemBoundAbility3.SetChargeNum(2);
								this._knownAbilitySystem.Add(itemBoundAbility3);
							}
						}
						else
						{
							CultureObject culture2 = hero.Culture;
							bool flag15 = ((culture2 != null) ? culture2.StringId : null) == "vlandia";
							if (flag15)
							{
								ItemBoundAbility itemBoundAbility4 = (ItemBoundAbility)AbilityFactory.CreateNew("FieldTrebuchetSpawner", agent);
								bool flag16 = itemBoundAbility4 != null;
								if (flag16)
								{
									itemBoundAbility4.OnCastStart += this.OnCastStart;
									itemBoundAbility4.OnCastComplete += this.OnCastComplete;
									itemBoundAbility4.SetChargeNum(2);
									this._knownAbilitySystem.Add(itemBoundAbility4);
								}
							}
							else
							{
								CultureObject culture3 = hero.Culture;
								bool flag17 = ((culture3 != null) ? culture3.StringId : null) == "sturgia";
								if (flag17)
								{
									ItemBoundAbility itemBoundAbility5 = (ItemBoundAbility)AbilityFactory.CreateNew("DwarfCannonSpawner", agent);
									bool flag18 = itemBoundAbility5 != null;
									if (flag18)
									{
										itemBoundAbility5.OnCastStart += this.OnCastStart;
										itemBoundAbility5.OnCastComplete += this.OnCastComplete;
										itemBoundAbility5.SetChargeNum(1);
										this._knownAbilitySystem.Add(itemBoundAbility5);
									}
								}
							}
						}
					}
				}
				else
				{
					bool flag19 = Game.Current.GameType is CustomGame;
					if (flag19)
					{
						BasicCharacterObject character = this.Agent.Character;
						BasicCultureObject culture4 = character.Culture;
						bool flag20 = ((culture4 != null) ? culture4.StringId : null) == "empire";
						if (flag20)
						{
							ItemBoundAbility itemBoundAbility6 = (ItemBoundAbility)AbilityFactory.CreateNew("GreatCannonSpawner", agent);
							bool flag21 = itemBoundAbility6 != null;
							if (flag21)
							{
								itemBoundAbility6.OnCastStart += this.OnCastStart;
								itemBoundAbility6.OnCastComplete += this.OnCastComplete;
								itemBoundAbility6.SetChargeNum(1);
								this._knownAbilitySystem.Add(itemBoundAbility6);
							}
							ItemBoundAbility itemBoundAbility7 = (ItemBoundAbility)AbilityFactory.CreateNew("MortarSpawner", agent);
							bool flag22 = itemBoundAbility7 != null;
							if (flag22)
							{
								itemBoundAbility7.OnCastStart += this.OnCastStart;
								itemBoundAbility7.OnCastComplete += this.OnCastComplete;
								itemBoundAbility7.SetChargeNum(2);
								this._knownAbilitySystem.Add(itemBoundAbility7);
							}
						}
						else
						{
							BasicCultureObject culture5 = character.Culture;
							bool flag23 = ((culture5 != null) ? culture5.StringId : null) == "vlandia";
							if (flag23)
							{
								ItemBoundAbility itemBoundAbility8 = (ItemBoundAbility)AbilityFactory.CreateNew("FieldTrebuchetSpawner", agent);
								bool flag24 = itemBoundAbility8 != null;
								if (flag24)
								{
									itemBoundAbility8.OnCastStart += this.OnCastStart;
									itemBoundAbility8.OnCastComplete += this.OnCastComplete;
									itemBoundAbility8.SetChargeNum(2);
									this._knownAbilitySystem.Add(itemBoundAbility8);
								}
							}
							else
							{
								BasicCultureObject culture6 = character.Culture;
								bool flag25 = ((culture6 != null) ? culture6.StringId : null) == "sturgia";
								if (flag25)
								{
									ItemBoundAbility itemBoundAbility9 = (ItemBoundAbility)AbilityFactory.CreateNew("DwarfCannonSpawner", agent);
									bool flag26 = itemBoundAbility9 != null;
									if (flag26)
									{
										itemBoundAbility9.OnCastStart += this.OnCastStart;
										itemBoundAbility9.OnCastComplete += this.OnCastComplete;
										itemBoundAbility9.SetChargeNum(1);
										this._knownAbilitySystem.Add(itemBoundAbility9);
									}
								}
							}
						}
					}
				}
			}
			bool flag27 = agent.HasPartyAnvilOfDoom();
			if (flag27)
			{
				Hero hero2 = agent.GetHero();
				bool flag28 = hero2 != null;
				if (flag28)
				{
					bool flag29 = hero2.HasCareer(TORCareers.Runelord);
					if (flag29)
					{
						ItemBoundAbility itemBoundAbility10 = (ItemBoundAbility)AbilityFactory.CreateNew("AnvilOfDoomSpawner", agent);
						bool flag30 = itemBoundAbility10 != null;
						if (flag30)
						{
							itemBoundAbility10.OnCastStart += this.OnCastStart;
							itemBoundAbility10.OnCastComplete += this.OnCastComplete;
							itemBoundAbility10.SetChargeNum(1);
							this._knownAbilitySystem.Add(itemBoundAbility10);
						}
					}
				}
			}
			bool flag31 = this._knownAbilitySystem.Count > 0;
			if (flag31)
			{
				this.SelectAbility(0);
			}
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000D05F0 File Offset: 0x000CE7F0
		~AbilityComponent()
		{
			this.IsAnvilPlaced = false;
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000D0624 File Offset: 0x000CE824
		private bool CanUseDeployableArtilleryAbilities()
		{
			return !this.Agent.Mission.IsSiegeBattle;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x000D064C File Offset: 0x000CE84C
		private void OnCastStart(Ability ability)
		{
			AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				missionBehavior.OnCastStart(ability, this.Agent);
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000D0680 File Offset: 0x000CE880
		private void OnCastComplete(Ability ability)
		{
			AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				missionBehavior.OnCastComplete(ability, this.Agent);
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x000D06B4 File Offset: 0x000CE8B4
		public void InitializeCrosshairs()
		{
			foreach (Ability ability in this.KnownAbilitySystem)
			{
				AbilityCrosshair abilityCrosshair = AbilityFactory.InitializeCrosshair(ability.Template);
				ability.SetCrosshair(abilityCrosshair);
			}
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x000D071C File Offset: 0x000CE91C
		public void SelectAbility(Ability ability)
		{
			bool flag = this.KnownAbilitySystem.Contains(ability);
			if (flag)
			{
				this.CurrentAbility = ability;
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x000D0744 File Offset: 0x000CE944
		public void SelectAbility(int index)
		{
			bool flag = this._knownAbilitySystem.Count > 0;
			if (flag)
			{
				this.CurrentAbility = this._knownAbilitySystem[index];
			}
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x000D077C File Offset: 0x000CE97C
		public void OnInterrupt()
		{
			CareerAbility careerAbility = this.CareerAbility;
			ShadowStepScript shadowStepScript = ((careerAbility != null) ? careerAbility.AbilityScript : null) as ShadowStepScript;
			bool flag = shadowStepScript != null;
			if (flag)
			{
				shadowStepScript.Stop();
			}
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x000D07B4 File Offset: 0x000CE9B4
		public List<AbilityTemplate> GetKnownAbilityTemplates()
		{
			return this._knownAbilitySystem.ConvertAll<AbilityTemplate>((Ability ability) => ability.Template);
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000D07F0 File Offset: 0x000CE9F0
		public Ability GetAbility(int index)
		{
			bool flag = this._knownAbilitySystem.Count > 0 && index >= 0;
			Ability ability;
			if (flag)
			{
				ability = this._knownAbilitySystem[index % this._knownAbilitySystem.Count];
			}
			else
			{
				ability = null;
			}
			return ability;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x000D083C File Offset: 0x000CEA3C
		public int GetCurrentAbilityIndex()
		{
			for (int i = 0; i < this._knownAbilitySystem.Count; i++)
			{
				Ability ability = this._knownAbilitySystem[i];
				bool flag = ability == this.CurrentAbility;
				if (flag)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000D088C File Offset: 0x000CEA8C
		public override void OnTick(float dt)
		{
			foreach (Ability ability in this._knownAbilitySystem)
			{
				ability.TickCastingState();
				bool isActivationPending = ability.IsActivationPending;
				if (isActivationPending)
				{
					ability.ActivateAbility(this.Agent);
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x000D08FC File Offset: 0x000CEAFC
		// (set) Token: 0x06001800 RID: 6144 RVA: 0x000D0904 File Offset: 0x000CEB04
		public Ability CurrentAbility
		{
			get
			{
				return this._currentAbility;
			}
			set
			{
				this._currentAbility = value;
				AbilityComponent.CurrentAbilityChangedHandler currentAbilityChanged = this.CurrentAbilityChanged;
				if (currentAbilityChanged != null)
				{
					currentAbilityChanged(this._currentAbility.Crosshair);
				}
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x000D092C File Offset: 0x000CEB2C
		public void SetIntialPrayerCoolDown()
		{
			foreach (Ability ability2 in this._knownAbilitySystem.Where((Ability ability) => ability.Template.AbilityType == AbilityType.Prayer || ability.Template.BelongsToLoreID == "RuneMagic"))
			{
				ExplainedNumber explainedNumber = new ExplainedNumber((float)ability2.Template.CoolDown, false, null);
				bool isMainAgent = this.Agent.IsMainAgent;
				if (isMainAgent)
				{
					bool flag = Game.Current.GameType is Campaign;
					if (flag)
					{
						CareerHelper.ApplyBasicCareerPassives(this.Agent.GetHero(), ref explainedNumber, PassiveEffectType.PrayerCoolDownReduction, true, null);
						bool flag2 = Hero.MainHero.HasCareerChoice("CrusherOfTheWeakPassive4") || Hero.MainHero.HasCareerChoice("ArchLectorPassive1");
						if (flag2)
						{
							ability2.SetCoolDown(0);
							break;
						}
					}
				}
				ability2.SetCoolDown((int)explainedNumber.ResultNumber - 15);
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x000D0A40 File Offset: 0x000CEC40
		public void SetPrayerCoolDown(int time)
		{
			foreach (Ability ability in this._knownAbilitySystem)
			{
				bool flag = ability.Template.AbilityType == AbilityType.Prayer;
				if (flag)
				{
					bool flag2 = !ability.IsOnCooldown() || ability.GetCoolDownLeft() < time;
					if (flag2)
					{
						ability.SetCoolDown(time);
					}
				}
			}
		}

		// Token: 0x04000CC7 RID: 3271
		private Ability _currentAbility = null;

		// Token: 0x04000CC8 RID: 3272
		private readonly List<Ability> _knownAbilitySystem = new List<Ability>();

		// Token: 0x04000CC9 RID: 3273
		public bool LastCastWasQuickCast;

		// Token: 0x04000CCE RID: 3278
		public const float AnvilProximityRadius = 15f;

		// Token: 0x02000592 RID: 1426
		// (Invoke) Token: 0x060025E0 RID: 9696
		public delegate void CurrentAbilityChangedHandler(AbilityCrosshair crosshair);
	}
}
