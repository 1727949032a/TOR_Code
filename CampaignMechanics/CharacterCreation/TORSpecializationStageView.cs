using System;
using System.Collections.Generic;
using System.Reflection;
using NLog;
using SandBox.View.CharacterCreation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ScreenSystem;
using TOR_Core.Extensions;
using TOR_Core.HarmonyPatches;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x02000235 RID: 565
	[CharacterCreationStageView(typeof(TORSpecializationStage))]
	public class TORSpecializationStageView : CharacterCreationStageViewBase
	{
		// Token: 0x06001327 RID: 4903 RVA: 0x000AF704 File Offset: 0x000AD904
		public TORSpecializationStageView(CharacterCreationManager characterCreationManager, ControlCharacterCreationStage affirmativeAction, TextObject affirmativeActionText, ControlCharacterCreationStage negativeAction, TextObject negativeActionText, ControlCharacterCreationStage onRefresh, ControlCharacterCreationStageReturnInt getCurrentStageIndexAction, ControlCharacterCreationStageReturnInt getTotalStageCountAction, ControlCharacterCreationStageReturnInt getFurthestIndexAction, ControlCharacterCreationStageWithInt goToIndexAction)
			: base(affirmativeAction, negativeAction, onRefresh, getTotalStageCountAction, getCurrentStageIndexAction, getFurthestIndexAction, goToIndexAction)
		{
			this._characterCreationManager = characterCreationManager;
			this._affirmativeActionText = affirmativeActionText;
			this._negativeActionText = negativeActionText;
			TORCharacterCreationContentHandler handler = this.GetHandler();
			bool flag = handler == null;
			if (flag)
			{
				this._shouldAutoSkip = true;
			}
			else
			{
				string selectedProfessionId = handler.GetSelectedProfessionId();
				bool flag2 = handler.HasSpecializationOptions(selectedProfessionId);
				bool flag3 = !flag2;
				if (flag3)
				{
					this._shouldAutoSkip = true;
				}
				else
				{
					this._shouldAutoSkip = false;
					TORCharacterCreationContentHandler.IsPastNarrativeStages = true;
					handler.ClearSpecializationBonuses();
					this.InitializeUI(handler);
				}
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x000AF7A4 File Offset: 0x000AD9A4
		private void InitializeUI(TORCharacterCreationContentHandler handler)
		{
			string selectedProfessionId = handler.GetSelectedProfessionId();
			string text = TORTextHelper.GetText("tor_cc_specialization_title_generic", "Specialization", false);
			string text2 = TORTextHelper.GetText("tor_cc_specialization_desc_generic", "Choose your specialization", false);
			bool flag = this.IsSpellcaster(selectedProfessionId);
			if (flag)
			{
				text = TORTextHelper.GetText("tor_cc_specialization_title_lore", "Choose Your Lore of Magic…", false);
				text2 = TORTextHelper.GetText("tor_cc_specialization_desc_lore", "The gift of Witchsight allows you to channel one of the eight Winds of Magic:", false);
			}
			else
			{
				bool flag2 = selectedProfessionId == "option_3_vc_vampire" || selectedProfessionId == "option_3_mousillon_vampire";
				if (flag2)
				{
					text = TORTextHelper.GetText("tor_cc_specialization_title_bloodline", "Choose Your Bloodline", false);
					text2 = TORTextHelper.GetText("tor_cc_specialization_desc_bloodline", "As a vampire, you must choose your bloodline. This will determine your abilities and strengths.", false);
				}
				else
				{
					bool flag3 = selectedProfessionId == "option_3_empire_priest_acolyte";
					if (flag3)
					{
						text = TORTextHelper.GetText("tor_cc_specialization_title_god", "Choose Your Deity…", false);
						text2 = TORTextHelper.GetText("tor_cc_specialization_desc_god", "All Warrior Priests serve one particular god:", false);
					}
					else
					{
						bool flag4 = selectedProfessionId == "option_3_empire_knight";
						if (flag4)
						{
							text = TORTextHelper.GetText("tor_cc_specialization_title_order", "Choose Your Order", false);
							text2 = TORTextHelper.GetText("tor_cc_specialization_desc_order", "As a knight, you must choose which knightly order you belong to. This will determine your martial traditions and bonuses.", false);
						}
					}
				}
			}
			this._gauntletLayer = new GauntletLayer("GauntletLayer", 1, true);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			this._gauntletLayer.IsFocusLayer = true;
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			ScreenManager.TrySetFocus(this._gauntletLayer);
			this._dataSource = new TORSpecializationStageVM(this._characterCreationManager, text, text2, new Action(this.NextStage), this._affirmativeActionText, new Action(this.PreviousStage), this._negativeActionText, new Action<SpecializationOptionVM>(this.OnSpecializationOptionSelected));
			this.PopulateOptions(handler, selectedProfessionId);
			this._movie = this._gauntletLayer.LoadMovie("TORSpecializationStage", this._dataSource);
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x000AF988 File Offset: 0x000ADB88
		private void OnSpecializationOptionSelected(SpecializationOptionVM selectedOption)
		{
			bool flag = ((selectedOption != null) ? selectedOption.Data : null) == null;
			if (!flag)
			{
				Equipment equipmentForOption = this.GetEquipmentForOption(selectedOption.Data);
				this.ApplyEquipmentToPlayer(equipmentForOption);
				this._dataSource.UpdateCharacterEquipment(equipmentForOption);
				this.RefreshCharacterPreview();
				SpecializationOption specializationOption = selectedOption.Data as SpecializationOption;
				bool flag2 = specializationOption != null && !string.IsNullOrEmpty(specializationOption.RaceId);
				if (flag2)
				{
					this.ApplyRaceChangeImmediate(specializationOption.RaceId);
				}
				this.ApplyPreviewBonuses(selectedOption.Data as SpecializationOption);
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x000AFA1C File Offset: 0x000ADC1C
		private void PopulateOptions(TORCharacterCreationContentHandler handler, string professionId)
		{
			List<SpecializationOption> specializationOptions = handler.GetSpecializationOptions(professionId);
			bool flag = specializationOptions == null || specializationOptions.Count == 0;
			if (!flag)
			{
				foreach (SpecializationOption specializationOption in specializationOptions)
				{
					string text = new TextObject(specializationOption.Name, null).ToString();
					string text2 = new TextObject(specializationOption.Description, null).ToString();
					string text3 = new TextObject(specializationOption.PositiveEffect, null).ToString();
					string text4 = new TextObject(specializationOption.NegativeEffect, null).ToString();
					string text5 = (string.IsNullOrEmpty(specializationOption.IconSprite) ? "traits_magic_icon" : specializationOption.IconSprite);
					this._dataSource.AddOption(text, text2, specializationOption, text5, text3, text4);
				}
				this.RestorePreviousSelection(handler);
			}
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x000AFB18 File Offset: 0x000ADD18
		private void RestorePreviousSelection(TORCharacterCreationContentHandler handler)
		{
			string selectedSpecializationOptionId = handler.GetSelectedSpecializationOptionId();
			bool flag = string.IsNullOrEmpty(selectedSpecializationOptionId);
			if (!flag)
			{
				foreach (SpecializationOptionVM specializationOptionVM in this._dataSource.Options)
				{
					SpecializationOption specializationOption = specializationOptionVM.Data as SpecializationOption;
					bool flag2 = specializationOption != null && specializationOption.Id == selectedSpecializationOptionId;
					if (flag2)
					{
						specializationOptionVM.ExecuteSelect();
						break;
					}
				}
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x000AFBB0 File Offset: 0x000ADDB0
		private Equipment GetEquipmentForOption(object optionData)
		{
			bool flag = !(optionData is SpecializationOption);
			if (flag)
			{
				throw new TORCCInvalidOptionTypeException(typeof(SpecializationOption), (optionData != null) ? optionData.GetType() : null);
			}
			SpecializationOption specializationOption = (SpecializationOption)optionData;
			bool flag2 = string.IsNullOrEmpty(specializationOption.EquipmentSetId);
			Equipment equipment;
			if (flag2)
			{
				equipment = CharacterObject.PlayerCharacter.Equipment.Clone(false);
			}
			else
			{
				MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(specializationOption.EquipmentSetId);
				bool flag3 = @object != null && @object.AllEquipments.Count > 0;
				if (flag3)
				{
					equipment = @object.AllEquipments[0].Clone(false);
				}
				else
				{
					equipment = CharacterObject.PlayerCharacter.Equipment.Clone(false);
				}
			}
			return equipment;
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x000AFC74 File Offset: 0x000ADE74
		private TORCharacterCreationContentHandler GetHandler()
		{
			bool flag = this._cachedHandler != null;
			TORCharacterCreationContentHandler torcharacterCreationContentHandler;
			if (flag)
			{
				torcharacterCreationContentHandler = this._cachedHandler;
			}
			else
			{
				try
				{
					FieldInfo field = typeof(CharacterCreationManager).GetField("_handlers", BindingFlags.Instance | BindingFlags.NonPublic);
					bool flag2 = field != null;
					if (flag2)
					{
						SortedList<int, ICharacterCreationContentHandler> sortedList = field.GetValue(this._characterCreationManager) as SortedList<int, ICharacterCreationContentHandler>;
						bool flag3 = sortedList != null;
						if (flag3)
						{
							foreach (ICharacterCreationContentHandler characterCreationContentHandler in sortedList.Values)
							{
								TORCharacterCreationContentHandler torcharacterCreationContentHandler2 = characterCreationContentHandler as TORCharacterCreationContentHandler;
								bool flag4 = torcharacterCreationContentHandler2 != null;
								if (flag4)
								{
									this._cachedHandler = torcharacterCreationContentHandler2;
									return this._cachedHandler;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw new TORCCReflectionException("_handlers", ex);
				}
				torcharacterCreationContentHandler = null;
			}
			return torcharacterCreationContentHandler;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x000AFD70 File Offset: 0x000ADF70
		public override void Tick(float dt)
		{
			base.Tick(dt);
			bool shouldAutoSkip = this._shouldAutoSkip;
			if (shouldAutoSkip)
			{
				this._shouldAutoSkip = false;
				TORCharacterCreationContentHandler handler = this.GetHandler();
				int num = 3;
				int num2 = ((handler != null) ? handler.LastStageIndex : (-1));
				bool flag = num2 >= num;
				TORCommon.Log(string.Format("[TORCC] Auto-skip detected: currentIndex={0}, lastIndex={1}, comingFromLaterStage={2}", num, num2, flag), LogLevel.Info);
				bool flag2 = flag;
				if (flag2)
				{
					CharacterCreationPatches.ShouldJumpToProfessionStage = true;
					TORCommon.Log("[TORCC] Auto-skip backward: Setting flag to jump to Stage 3 (Profession)", LogLevel.Info);
					this.PreviousStage();
				}
				else
				{
					TORCommon.Log("[TORCC] Auto-skip forward: Skipping specialization stage", LogLevel.Info);
					this.NextStage();
				}
			}
			else
			{
				this.HandleLayerInput();
			}
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x000AFE30 File Offset: 0x000AE030
		private void HandleLayerInput()
		{
			bool flag = this._gauntletLayer == null || this._dataSource == null;
			if (!flag)
			{
				bool flag2 = this._gauntletLayer.Input.IsHotKeyReleased("Exit");
				if (flag2)
				{
					this.PreviousStage();
				}
				else
				{
					bool flag3 = this._gauntletLayer.Input.IsHotKeyReleased("Confirm") && this._dataSource.CanAdvance;
					if (flag3)
					{
						this.NextStage();
					}
				}
			}
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000AFEB0 File Offset: 0x000AE0B0
		public override void NextStage()
		{
			this.ClearCurrentPreviewBonuses();
			this.StoreSpecialization();
			TORCharacterCreationContentHandler handler = this.GetHandler();
			bool flag = handler != null;
			if (flag)
			{
				TORCommon.Log("[TORCC] TORSpecializationStageView.NextStage: Calling ApplySpecializationBonuses", LogLevel.Info);
				handler.ApplySpecializationBonuses();
			}
			this._currentPreviewOption = null;
			this._wasVisited = true;
			this._affirmativeAction();
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000AFF10 File Offset: 0x000AE110
		private void StoreSpecialization()
		{
			bool flag = this._dataSource == null;
			if (flag)
			{
				TORCommon.Log("[TORCC] StoreSpecialization: _dataSource is null", LogLevel.Warn);
			}
			else
			{
				object selectedData = this._dataSource.GetSelectedData();
				bool flag2 = selectedData == null;
				if (flag2)
				{
					TORCommon.Log("[TORCC] StoreSpecialization: No data selected", LogLevel.Warn);
				}
				else
				{
					TORCharacterCreationContentHandler handler = this.GetHandler();
					bool flag3 = handler == null;
					if (flag3)
					{
						TORCommon.Log("[TORCC] StoreSpecialization: Handler is null", LogLevel.Warn);
					}
					else
					{
						SpecializationOption specializationOption = selectedData as SpecializationOption;
						bool flag4 = specializationOption != null;
						if (flag4)
						{
							handler.SetSelectedSpecializationOptionId(specializationOption.Id);
							bool flag5 = !string.IsNullOrEmpty(specializationOption.EquipmentSetId);
							if (flag5)
							{
								this.ApplyEquipmentFromRoster(specializationOption.EquipmentSetId);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000AFFD4 File Offset: 0x000AE1D4
		public override void PreviousStage()
		{
			TORCharacterCreationContentHandler.IsPastNarrativeStages = false;
			this.ClearCurrentPreviewBonuses();
			TORCharacterCreationContentHandler handler = this.GetHandler();
			bool flag = handler != null;
			if (flag)
			{
				handler.ClearStoredSpecializations();
			}
			this._currentPreviewOption = null;
			this._wasVisited = false;
			CharacterCreationPatches.ShouldJumpToProfessionStage = true;
			TORCommon.Log("[TORCC] PreviousStage: Setting flag to jump to Stage 3 (Profession)", LogLevel.Info);
			this._negativeAction();
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000B0038 File Offset: 0x000AE238
		public override IEnumerable<ScreenLayer> GetLayers()
		{
			bool flag = this._gauntletLayer != null;
			IEnumerable<ScreenLayer> enumerable;
			if (flag)
			{
				enumerable = new List<ScreenLayer> { this._gauntletLayer };
			}
			else
			{
				enumerable = new List<ScreenLayer>();
			}
			return enumerable;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x000B0072 File Offset: 0x000AE272
		public override int GetVirtualStageCount()
		{
			return 1;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000B0075 File Offset: 0x000AE275
		public override void LoadEscapeMenuMovie()
		{
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x000B0078 File Offset: 0x000AE278
		public override void ReleaseEscapeMenuMovie()
		{
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000B007B File Offset: 0x000AE27B
		protected override void OnFinalize()
		{
			base.OnFinalize();
			TORSpecializationStageVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.OnFinalize();
			}
			this._dataSource = null;
			this._gauntletLayer = null;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000B00A8 File Offset: 0x000AE2A8
		private void ApplyEquipmentToPlayer(Equipment sourceEquipment)
		{
			bool flag = sourceEquipment == null;
			if (!flag)
			{
				Equipment equipment = CharacterObject.PlayerCharacter.Equipment;
				for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
				{
					equipment.AddEquipmentToSlotWithoutAgent(equipmentIndex, EquipmentElement.Invalid);
				}
				for (EquipmentIndex equipmentIndex2 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex2 < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex2++)
				{
					EquipmentElement equipmentFromSlot = sourceEquipment.GetEquipmentFromSlot(equipmentIndex2);
					bool flag2 = !equipmentFromSlot.IsEmpty;
					if (flag2)
					{
						equipment.AddEquipmentToSlotWithoutAgent(equipmentIndex2, equipmentFromSlot);
					}
				}
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x000B012C File Offset: 0x000AE32C
		private void ApplyEquipmentFromRoster(string rosterId)
		{
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(rosterId);
			bool flag = @object != null && @object.AllEquipments.Count > 0;
			if (flag)
			{
				Equipment equipment = @object.AllEquipments[0];
				Equipment equipment2 = CharacterObject.PlayerCharacter.Equipment;
				for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
				{
					equipment2.AddEquipmentToSlotWithoutAgent(equipmentIndex, EquipmentElement.Invalid);
				}
				for (EquipmentIndex equipmentIndex2 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex2 < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex2++)
				{
					EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(equipmentIndex2);
					bool flag2 = !equipmentFromSlot.IsEmpty;
					if (flag2)
					{
						equipment2.AddEquipmentToSlotWithoutAgent(equipmentIndex2, equipmentFromSlot);
					}
				}
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000B01E8 File Offset: 0x000AE3E8
		private void RefreshCharacterPreview()
		{
			TORSpecializationStageVM dataSource = this._dataSource;
			bool flag = ((dataSource != null) ? dataSource.CurrentCharacter : null) != null;
			if (flag)
			{
				CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
				this._dataSource.CurrentCharacter.FillFrom(playerCharacter, -1, null);
				BodyProperties bodyProperties = playerCharacter.GetBodyProperties(playerCharacter.Equipment, -1);
				this._dataSource.CurrentCharacter.OnPropertyChangedWithValue<string>(bodyProperties.ToString(), "BodyProperties");
			}
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000B025C File Offset: 0x000AE45C
		private void ApplyRaceChangeImmediate(string raceIdString)
		{
			TORCharacterCreationContentHandler handler = this.GetHandler();
			bool flag = handler == null;
			if (!flag)
			{
				int raceOrDefault = FaceGen.GetRaceOrDefault(raceIdString);
				CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
				playerCharacter.Race = raceOrDefault;
				Equipment equipment = playerCharacter.Equipment;
				BodyProperties bodyProperties = playerCharacter.GetBodyProperties(equipment, -1);
				playerCharacter.UpdatePlayerCharacterBodyProperties(bodyProperties, raceOrDefault, playerCharacter.IsFemale);
				this.RefreshCharacterPreview();
			}
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000B02BC File Offset: 0x000AE4BC
		private void ClearCurrentPreviewBonuses()
		{
			bool flag = this._currentPreviewOption == null;
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				bool flag2 = this._currentPreviewOption.SkillsToIncrease != null;
				if (flag2)
				{
					foreach (string text in this._currentPreviewOption.SkillsToIncrease)
					{
						bool flag3 = text.StartsWith("-");
						string text2 = (flag3 ? text.Substring(1) : text);
						int num = (flag3 ? 1 : (-1));
						SkillObject @object = Game.Current.ObjectManager.GetObject<SkillObject>(text2);
						bool flag4 = @object != null;
						if (flag4)
						{
							mainHero.HeroDeveloper.AddFocus(@object, num, false);
						}
					}
				}
				bool flag5 = this._currentPreviewOption.AttributesToIncrease != null && this._currentPreviewOption.AttributesToIncrease.Length != 0;
				if (flag5)
				{
					foreach (string text3 in this._currentPreviewOption.AttributesToIncrease)
					{
						bool flag6 = text3.StartsWith("-");
						string text4 = (flag6 ? text3.Substring(1) : text3);
						int num2 = (flag6 ? 1 : (-1));
						CharacterAttribute object2 = Game.Current.ObjectManager.GetObject<CharacterAttribute>(text4);
						bool flag7 = object2 != null;
						if (flag7)
						{
							mainHero.HeroDeveloper.AddAttribute(object2, num2, false);
						}
					}
				}
				this._currentPreviewOption = null;
				TORSpecializationGainedPropertiesVM gainedPropertiesController = this._dataSource.GainedPropertiesController;
				if (gainedPropertiesController != null)
				{
					gainedPropertiesController.UpdateFromOption(null);
				}
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x000B044C File Offset: 0x000AE64C
		private void ApplyPreviewBonuses(SpecializationOption option)
		{
			bool flag = option == null;
			if (!flag)
			{
				this.ClearCurrentPreviewBonuses();
				Hero mainHero = Hero.MainHero;
				bool flag2 = option.SkillsToIncrease != null;
				if (flag2)
				{
					foreach (string text in option.SkillsToIncrease)
					{
						bool flag3 = text.StartsWith("-");
						string text2 = (flag3 ? text.Substring(1) : text);
						int num = (flag3 ? (-1) : 1);
						SkillObject @object = Game.Current.ObjectManager.GetObject<SkillObject>(text2);
						bool flag4 = @object != null;
						if (flag4)
						{
							mainHero.HeroDeveloper.AddFocus(@object, num, false);
						}
					}
				}
				bool flag5 = option.AttributesToIncrease != null && option.AttributesToIncrease.Length != 0;
				if (flag5)
				{
					foreach (string text3 in option.AttributesToIncrease)
					{
						bool flag6 = text3.StartsWith("-");
						string text4 = (flag6 ? text3.Substring(1) : text3);
						int num2 = (flag6 ? (-1) : 1);
						CharacterAttribute object2 = Game.Current.ObjectManager.GetObject<CharacterAttribute>(text4);
						bool flag7 = object2 != null;
						if (flag7)
						{
							mainHero.HeroDeveloper.AddAttribute(object2, num2, false);
						}
					}
				}
				this._currentPreviewOption = option;
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x000B05A8 File Offset: 0x000AE7A8
		private bool IsSpellcaster(string professionId)
		{
			return professionId == "option_3_empire_magister_apprentice";
		}

		// Token: 0x04000AA9 RID: 2729
		private readonly CharacterCreationManager _characterCreationManager;

		// Token: 0x04000AAA RID: 2730
		private readonly TextObject _affirmativeActionText;

		// Token: 0x04000AAB RID: 2731
		private readonly TextObject _negativeActionText;

		// Token: 0x04000AAC RID: 2732
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000AAD RID: 2733
		private TORSpecializationStageVM _dataSource;

		// Token: 0x04000AAE RID: 2734
		private GauntletMovieIdentifier _movie;

		// Token: 0x04000AAF RID: 2735
		private bool _shouldAutoSkip;

		// Token: 0x04000AB0 RID: 2736
		private TORCharacterCreationContentHandler _cachedHandler;

		// Token: 0x04000AB1 RID: 2737
		private bool _wasVisited = false;

		// Token: 0x04000AB2 RID: 2738
		private SpecializationOption _currentPreviewOption = null;
	}
}
