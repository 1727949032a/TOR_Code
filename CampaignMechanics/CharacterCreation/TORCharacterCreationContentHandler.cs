using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.HarmonyPatches;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022D RID: 557
	public class TORCharacterCreationContentHandler : ICharacterCreationContentHandler
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x000ABF74 File Offset: 0x000AA174
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x000ABF7B File Offset: 0x000AA17B
		public static TORCharacterCreationContentHandler Instance { get; private set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x000ABF83 File Offset: 0x000AA183
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x000ABF8A File Offset: 0x000AA18A
		public static bool IsPastNarrativeStages { get; set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x000ABF92 File Offset: 0x000AA192
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x000ABF9A File Offset: 0x000AA19A
		public int LastStageIndex { get; set; } = -1;

		// Token: 0x060012F0 RID: 4848 RVA: 0x000ABFA4 File Offset: 0x000AA1A4
		private static CampaignVec2 PickSpawn(params Vec2[] candidates)
		{
			int num = ((candidates.Length == 1) ? 0 : MBRandom.RandomInt(candidates.Length));
			return new CampaignVec2(candidates[num], true);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000ABFD8 File Offset: 0x000AA1D8
		public TORCharacterCreationContentHandler()
		{
			TORCharacterCreationContentHandler.Instance = this;
			TORCharacterCreationContentHandler.IsPastNarrativeStages = false;
			try
			{
				string text = TORPaths.TORCoreModuleExtendedDataPath + "tor_cc_options.xml";
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<CharacterCreationOption>));
				this._options = xmlSerializer.Deserialize(File.OpenRead(text)) as List<CharacterCreationOption>;
				bool flag = this._options == null;
				if (flag)
				{
					throw new TORCCXmlLoadException(text, new InvalidOperationException("XML deserialization returned null - file may be empty or invalid"));
				}
			}
			catch (Exception ex) when (!(ex is TORCCXmlLoadException))
			{
				string text2 = TORPaths.TORCoreModuleExtendedDataPath + "tor_cc_options.xml";
				throw new TORCCXmlLoadException(text2, ex);
			}
			try
			{
				string text3 = TORPaths.TORCoreModuleExtendedDataPath + "tor_specialization_options.xml";
				XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(List<SpecializationOption>));
				this._specializationOptions = xmlSerializer2.Deserialize(File.OpenRead(text3)) as List<SpecializationOption>;
				bool flag2 = this._specializationOptions == null;
				if (flag2)
				{
					throw new TORCCXmlLoadException(text3, new InvalidOperationException("XML deserialization returned null - file may be empty or invalid"));
				}
			}
			catch (Exception ex2) when (!(ex2 is TORCCXmlLoadException))
			{
				string text4 = TORPaths.TORCoreModuleExtendedDataPath + "tor_specialization_options.xml";
				throw new TORCCXmlLoadException(text4, ex2);
			}
			ExtendedInfoManager.Instance.ClearInfo(Hero.MainHero);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000AC1C8 File Offset: 0x000AA3C8
		private void AddMenus(CharacterCreationManager characterCreation)
		{
			this.SetMenuLabelTexts();
			this._narrativePlayerCharacter = new NarrativeMenuCharacter("player_character", CharacterObject.PlayerCharacter.GetBodyProperties(CharacterObject.PlayerCharacter.Equipment, -1), CharacterObject.PlayerCharacter.Race, CharacterObject.PlayerCharacter.IsFemale);
			List<NarrativeMenuCharacter> list = new List<NarrativeMenuCharacter> { this._narrativePlayerCharacter };
			NarrativeMenu narrativeMenu = new NarrativeMenu("tor_origin_menu", "start", "tor_growth_menu", TORTextHelper.GetTextObject("tor_cc_origin_summary", "Origin", false), new TextObject("{TOR_CC_ORIGIN}", null), list, (CultureObject culture, string occupationType, CharacterCreationManager manager) => this.GetPlayerMenuCharacterArgs("player_character", manager));
			NarrativeMenu narrativeMenu2 = new NarrativeMenu("tor_growth_menu", "tor_origin_menu", "tor_profession_menu", TORTextHelper.GetTextObject("tor_cc_growth_summary", "Growth", false), new TextObject("{TOR_CC_GROWTH}", null), list, (CultureObject culture, string occupationType, CharacterCreationManager manager) => this.GetPlayerMenuCharacterArgs("player_character", manager));
			NarrativeMenu narrativeMenu3 = new NarrativeMenu("tor_profession_menu", "tor_growth_menu", "narrative_face_generator_menu", TORTextHelper.GetTextObject("tor_cc_profession_summary", "Profession", false), new TextObject("{TOR_CC_PROFESSION}", null), list, (CultureObject culture, string occupationType, CharacterCreationManager manager) => this.GetPlayerMenuCharacterArgs("player_character", manager));
			using (List<CharacterCreationOption>.Enumerator enumerator = this._options.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CharacterCreationOption option = enumerator.Current;
					int stageNumber = option.StageNumber;
					if (!true)
					{
					}
					NarrativeMenu narrativeMenu4;
					switch (stageNumber)
					{
					case 1:
						narrativeMenu4 = narrativeMenu;
						break;
					case 2:
						narrativeMenu4 = narrativeMenu2;
						break;
					case 3:
						narrativeMenu4 = narrativeMenu3;
						break;
					default:
						narrativeMenu4 = null;
						break;
					}
					if (!true)
					{
					}
					NarrativeMenu narrativeMenu5 = narrativeMenu4;
					bool flag = narrativeMenu5 == null;
					if (!flag)
					{
						NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption(option.Id, new TextObject(option.OptionText, null), new TextObject(option.OptionFlavourText, null), delegate(NarrativeMenuOptionArgs args)
						{
							this.GetOptionArgs(args, option);
						}, (CharacterCreationManager manager) => this.OptionCondition(manager, option), delegate(CharacterCreationManager manager)
						{
							this.OnOptionSelected(manager, option.Id);
						}, null);
						narrativeMenu5.AddNarrativeMenuOption(narrativeMenuOption);
					}
				}
			}
			characterCreation.AddNewMenu(narrativeMenu);
			characterCreation.AddNewMenu(narrativeMenu2);
			characterCreation.AddNewMenu(narrativeMenu3);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000AC414 File Offset: 0x000AA614
		private List<NarrativeMenuCharacterArgs> GetPlayerMenuCharacterArgs(string characterId, CharacterCreationManager manager)
		{
			return new List<NarrativeMenuCharacterArgs>(1)
			{
				new NarrativeMenuCharacterArgs(characterId, 25, this._currentEquipmentRosterId, "act_childhood_schooled", "spawnpoint_player_1", "", "", null, true, CharacterObject.PlayerCharacter.IsFemale)
			};
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000AC464 File Offset: 0x000AA664
		private void GetOptionArgs(NarrativeMenuOptionArgs args, CharacterCreationOption option)
		{
			bool flag = !string.IsNullOrEmpty(option.PositiveEffectText);
			if (flag)
			{
				CharacterCreationPatches.CustomPositiveEffects[args] = new TextObject(option.PositiveEffectText, null);
			}
			else
			{
				CharacterCreationPatches.CustomPositiveEffects.Remove(args);
			}
			MBList<SkillObject> mblist = new MBList<SkillObject>();
			bool flag2 = option.SkillsToIncrease != null;
			if (flag2)
			{
				string[] skillsToIncrease = option.SkillsToIncrease;
				for (int i = 0; i < skillsToIncrease.Length; i++)
				{
					string skillId = skillsToIncrease[i];
					SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId);
					bool flag3 = skillObject != null;
					if (flag3)
					{
						mblist.Add(skillObject);
					}
				}
			}
			CharacterAttribute characterAttribute = Attributes.All.FirstOrDefault(delegate(CharacterAttribute x)
			{
				string stringId = x.StringId;
				string attributeToIncrease = option.AttributeToIncrease;
				return stringId == ((attributeToIncrease != null) ? attributeToIncrease.ToLower() : null);
			});
			bool flag4 = mblist.Count > 0;
			if (flag4)
			{
				args.SetAffectedSkills(mblist.ToArray());
				args.SetFocusToSkills(1);
				args.SetLevelToSkills(10);
			}
			bool flag5 = characterAttribute != null;
			if (flag5)
			{
				args.SetLevelToAttribute(characterAttribute, 1);
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x000AC5A4 File Offset: 0x000AA7A4
		private bool OptionCondition(CharacterCreationManager manager, CharacterCreationOption option)
		{
			CultureObject selectedCulture = manager.CharacterCreationContent.SelectedCulture;
			return selectedCulture != null && selectedCulture.StringId == option.Culture;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x000AC5DC File Offset: 0x000AA7DC
		private void OnFinalizeFaceCreation()
		{
			this._isFemale = CharacterObject.PlayerCharacter.IsFemale;
			this._originalRace = CharacterObject.PlayerCharacter.Race;
			BodyProperties bodyProperties = CharacterObject.PlayerCharacter.GetBodyProperties(CharacterObject.PlayerCharacter.Equipment, -1);
			bool flag = this._narrativePlayerCharacter != null;
			if (flag)
			{
				this._narrativePlayerCharacter.UpdateBodyProperties(bodyProperties, CharacterObject.PlayerCharacter.Race, CharacterObject.PlayerCharacter.IsFemale);
			}
			this.SetMenuLabelTexts();
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000AC658 File Offset: 0x000AA858
		private void SetMenuLabelTexts()
		{
			TextObject textObject;
			bool flag = GameTexts.TryGetText("tor_cc_origin", out textObject, CharacterObject.PlayerCharacter.Culture.StringId);
			TextObject textObject2;
			if (flag)
			{
				textObject2 = textObject;
			}
			else
			{
				textObject2 = TORTextHelper.GetTextObject("tor_cc_origin_fallback_text", "Choose your family's background...", false);
			}
			MBTextManager.SetTextVariable("TOR_CC_ORIGIN", textObject2, false);
			TextObject textObject3;
			bool flag2 = GameTexts.TryGetText("tor_cc_growth", out textObject3, CharacterObject.PlayerCharacter.Culture.StringId);
			TextObject textObject4;
			if (flag2)
			{
				textObject4 = textObject3;
			}
			else
			{
				textObject4 = TORTextHelper.GetTextObject("tor_cc_growth_fallback_text", "Teenage years...", false);
			}
			MBTextManager.SetTextVariable("TOR_CC_GROWTH", textObject4, false);
			TextObject textObject5;
			bool flag3 = GameTexts.TryGetText("tor_cc_profession", out textObject5, CharacterObject.PlayerCharacter.Culture.StringId);
			TextObject textObject6;
			if (flag3)
			{
				textObject6 = textObject5;
			}
			else
			{
				textObject6 = TORTextHelper.GetTextObject("tor_cc_profession_fallback_text", "Your starting profession...", false);
			}
			MBTextManager.SetTextVariable("TOR_CC_PROFESSION", textObject6, false);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000AC73F File Offset: 0x000AA93F
		public string GetSelectedProfessionId()
		{
			return this._selectedProfessionId;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000AC747 File Offset: 0x000AA947
		public void ClearStoredSpecializations()
		{
			this.ClearSpecializationBonuses();
			this._selectedSpecializationOptionId = null;
			this._storedSpawnPosition = null;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000AC764 File Offset: 0x000AA964
		public void ClearSpecializationBonuses()
		{
			bool flag = string.IsNullOrEmpty(this._selectedSpecializationOptionId);
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				List<SpecializationOption> specializationOptions = this._specializationOptions;
				SpecializationOption specializationOption = ((specializationOptions != null) ? specializationOptions.FirstOrDefault((SpecializationOption opt) => opt.Id == this._selectedSpecializationOptionId) : null);
				bool flag2 = specializationOption == null;
				if (flag2)
				{
					TORCommon.Log("[TORCC] ClearSpecializationBonuses: Option not found for ID '" + this._selectedSpecializationOptionId + "'", LogLevel.Warn);
				}
				else
				{
					foreach (KeyValuePair<string, int> keyValuePair in this._originalSkillLevels)
					{
						string skillId = keyValuePair.Key;
						int value = keyValuePair.Value;
						int num = (this._originalSkillFocus.ContainsKey(skillId) ? this._originalSkillFocus[skillId] : 0);
						SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId);
						bool flag3 = skillObject != null;
						if (flag3)
						{
							int focus = mainHero.HeroDeveloper.GetFocus(skillObject);
							int num2 = num - focus;
							bool flag4 = num2 != 0;
							if (flag4)
							{
								mainHero.HeroDeveloper.AddFocus(skillObject, num2, false);
							}
							mainHero.HeroDeveloper.SetInitialSkillLevel(skillObject, value);
						}
					}
					this._originalSkillLevels.Clear();
					this._originalSkillFocus.Clear();
					bool flag5 = specializationOption.AttributesToIncrease != null && specializationOption.AttributesToIncrease.Length != 0;
					if (flag5)
					{
						string[] attributesToIncrease = specializationOption.AttributesToIncrease;
						for (int i = 0; i < attributesToIncrease.Length; i++)
						{
							string text = attributesToIncrease[i];
							bool flag6 = text.StartsWith("-");
							string attributeName = (flag6 ? text.Substring(1) : text);
							CharacterAttribute characterAttribute = Attributes.All.FirstOrDefault((CharacterAttribute x) => x.StringId == attributeName.ToLower());
							bool flag7 = characterAttribute != null;
							if (flag7)
							{
								int num3 = (flag6 ? 1 : (-1));
								mainHero.HeroDeveloper.AddAttribute(characterAttribute, num3, false);
							}
						}
					}
				}
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000AC9A8 File Offset: 0x000AABA8
		[return: TupleElementNames(new string[] { "skillChanges", "attributeChange" })]
		private ValueTuple<Dictionary<string, int>, string> CalculateFinalBonuses()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			string text = null;
			List<CharacterCreationOption> options = this._options;
			CharacterCreationOption characterCreationOption = ((options != null) ? options.FirstOrDefault((CharacterCreationOption opt) => opt.Id == this._selectedProfessionId) : null);
			bool flag = characterCreationOption != null;
			if (flag)
			{
				bool flag2 = characterCreationOption.SkillsToIncrease != null;
				if (flag2)
				{
					foreach (string text2 in characterCreationOption.SkillsToIncrease)
					{
						bool flag3 = !dictionary.ContainsKey(text2);
						if (flag3)
						{
							dictionary[text2] = 0;
						}
						Dictionary<string, int> dictionary2 = dictionary;
						string text3 = text2;
						dictionary2[text3]++;
					}
				}
				text = characterCreationOption.AttributeToIncrease;
			}
			bool flag4 = !string.IsNullOrEmpty(this._selectedSpecializationOptionId);
			if (flag4)
			{
				List<SpecializationOption> specializationOptions = this._specializationOptions;
				SpecializationOption specializationOption = ((specializationOptions != null) ? specializationOptions.FirstOrDefault((SpecializationOption opt) => opt.Id == this._selectedSpecializationOptionId) : null);
				bool flag5 = specializationOption != null;
				if (flag5)
				{
					bool flag6 = specializationOption.SkillsToIncrease != null;
					if (flag6)
					{
						foreach (string text4 in specializationOption.SkillsToIncrease)
						{
							bool flag7 = text4.StartsWith("-");
							string text5 = (flag7 ? text4.Substring(1) : text4);
							bool flag8 = !dictionary.ContainsKey(text5);
							if (flag8)
							{
								dictionary[text5] = 0;
							}
							Dictionary<string, int> dictionary2 = dictionary;
							string text3 = text5;
							dictionary2[text3] += (flag7 ? (-1) : 1);
						}
					}
					bool flag9 = specializationOption.AttributesToIncrease != null && specializationOption.AttributesToIncrease.Length != 0;
					if (flag9)
					{
						text = specializationOption.AttributesToIncrease[0];
					}
				}
			}
			return new ValueTuple<Dictionary<string, int>, string>(dictionary, text);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000ACB78 File Offset: 0x000AAD78
		public bool HasSpecializationOptions(string professionId)
		{
			bool flag = string.IsNullOrEmpty(professionId) || this._specializationOptions == null;
			return !flag && this._specializationOptions.Any((SpecializationOption opt) => opt.ProfessionRequirement == professionId);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000ACBD0 File Offset: 0x000AADD0
		public List<SpecializationOption> GetSpecializationOptions(string professionId)
		{
			bool flag = string.IsNullOrEmpty(professionId);
			List<SpecializationOption> list;
			if (flag)
			{
				list = new List<SpecializationOption>();
			}
			else
			{
				List<SpecializationOption> specializationOptions = this._specializationOptions;
				list = ((specializationOptions != null) ? specializationOptions.Where((SpecializationOption opt) => opt.ProfessionRequirement == professionId).ToList<SpecializationOption>() : null) ?? new List<SpecializationOption>();
			}
			return list;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x000ACC33 File Offset: 0x000AAE33
		public void SetSelectedSpecializationOptionId(string optionId)
		{
			this._selectedSpecializationOptionId = optionId;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000ACC3D File Offset: 0x000AAE3D
		public string GetSelectedSpecializationOptionId()
		{
			return this._selectedSpecializationOptionId;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000ACC48 File Offset: 0x000AAE48
		public SpecializationOption GetSelectedSpecializationOption()
		{
			bool flag = string.IsNullOrEmpty(this._selectedSpecializationOptionId);
			SpecializationOption specializationOption;
			if (flag)
			{
				specializationOption = null;
			}
			else
			{
				List<SpecializationOption> specializationOptions = this._specializationOptions;
				specializationOption = ((specializationOptions != null) ? specializationOptions.FirstOrDefault((SpecializationOption opt) => opt.Id == this._selectedSpecializationOptionId) : null);
			}
			return specializationOption;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000ACC8C File Offset: 0x000AAE8C
		private void OnOptionSelected(CharacterCreationManager manager, string optionId)
		{
			CharacterCreationOption characterCreationOption = this._options.Find((CharacterCreationOption x) => x.Id == optionId);
			int num = this._originalRace;
			bool flag = this._isFemale;
			bool flag2 = characterCreationOption != null && characterCreationOption.StageNumber == 2;
			if (flag2)
			{
				this._selectedStage2OptionId = optionId;
			}
			bool flag3 = characterCreationOption != null && characterCreationOption.StageNumber == 3;
			if (flag3)
			{
				this._selectedProfessionId = optionId;
			}
			bool flag4 = optionId == "option_3_vc_vampire" || optionId == "option_3_mousillon_vampire";
			if (flag4)
			{
				num = FaceGen.GetRaceOrDefault("vampire");
			}
			else
			{
				bool flag5 = optionId == "option_3_bretonnia_damsel" && !CharacterObject.PlayerCharacter.IsFemale;
				if (flag5)
				{
					flag = true;
				}
				else
				{
					bool flag6 = optionId == "option_3_bretonnia_knight_errant" && CharacterObject.PlayerCharacter.IsFemale;
					if (flag6)
					{
						flag = false;
					}
				}
			}
			this.UpdateVisuals(num);
			this.UpdateEquipment(manager, characterCreationOption, flag);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000ACDB6 File Offset: 0x000AAFB6
		private void UpdateVisuals(int race)
		{
			CharacterObject.PlayerCharacter.Race = race;
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x000ACDC8 File Offset: 0x000AAFC8
		private void UpdateEquipment(CharacterCreationManager manager, CharacterCreationOption selectedOption, bool isFemale)
		{
			MBEquipmentRoster mbequipmentRoster = null;
			try
			{
				mbequipmentRoster = MBObjectManager.Instance.GetObject<MBEquipmentRoster>(selectedOption.EquipmentSetId);
				bool flag = mbequipmentRoster == null;
				if (!flag)
				{
					this._currentEquipmentRosterId = selectedOption.EquipmentSetId;
				}
			}
			catch (NullReferenceException ex)
			{
				throw new TORCCEquipmentUpdateException(((selectedOption != null) ? selectedOption.EquipmentSetId : null) ?? "unknown", ex);
			}
			bool flag2 = mbequipmentRoster != null && !mbequipmentRoster.DefaultEquipment.IsEmpty();
			if (flag2)
			{
				NarrativeMenuCharacter narrativeMenuCharacter = manager.CurrentMenu.Characters[0];
				Equipment defaultEquipment = mbequipmentRoster.DefaultEquipment;
				BodyProperties bodyProperties = CharacterObject.PlayerCharacter.GetBodyProperties(defaultEquipment, -1);
				narrativeMenuCharacter.SetEquipment(mbequipmentRoster);
				CharacterObject.PlayerCharacter.UpdatePlayerCharacterBodyProperties(bodyProperties, CharacterObject.PlayerCharacter.Race, isFemale);
				narrativeMenuCharacter.IsFemale = isFemale;
				CharacterObject.PlayerCharacter.Equipment.FillFrom(mbequipmentRoster.DefaultEquipment, true);
				CharacterObject.PlayerCharacter.FirstCivilianEquipment.FillFrom(defaultEquipment, true);
			}
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x000ACED0 File Offset: 0x000AB0D0
		public void OnCharacterCreationFinalize(CharacterCreationManager manager)
		{
			this.ApplyStage2Bonuses();
			this.ApplyProfessionBonuses();
			this.ApplyStoredSpecializations();
			Hero.MainHero.AddAttribute("AbilityUser");
			Hero.MainHero.AddAttribute("CanPlaceArtillery");
			CultureObject culture = CharacterObject.PlayerCharacter.Culture;
			Hero.MainHero.AddCultureSpecificCustomResource(0f);
			CampaignVec2 spawnLocation = this.GetSpawnLocation(culture);
			MobileParty.MainParty.Position = spawnLocation;
			MapState mapState;
			bool flag = (mapState = GameStateManager.Current.ActiveState as MapState) != null;
			if (flag)
			{
				mapState.Handler.ResetCamera(true, true);
				mapState.Handler.TeleportCameraToMainParty();
			}
			Hero.MainHero.HeroDeveloper.ClearUnspentPoints();
			this.SetHeroAge(25f);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x000ACF94 File Offset: 0x000AB194
		private CampaignVec2 GetSpawnLocation(CultureObject culture)
		{
			bool flag = this._storedSpawnPosition != null;
			CampaignVec2 campaignVec;
			if (flag)
			{
				campaignVec = this._storedSpawnPosition.Value;
			}
			else
			{
				CampaignVec2 startingPoint = culture.StartingPoint;
				campaignVec = startingPoint;
			}
			return campaignVec;
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000ACFCC File Offset: 0x000AB1CC
		private void ApplyStage2Bonuses()
		{
			Hero mainHero = Hero.MainHero;
			string selectedStage2OptionId = this._selectedStage2OptionId;
			bool flag = string.IsNullOrEmpty(selectedStage2OptionId);
			if (!flag)
			{
				bool flag2 = mainHero.Culture.StringId == "battania";
				if (flag2)
				{
					TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
					string text = null;
					ReligionObject religionObject = null;
					string text2 = selectedStage2OptionId;
					string text3 = text2;
					if (!(text3 == "option_2_we_kurnous"))
					{
						if (!(text3 == "option_2_we_isha"))
						{
							if (!(text3 == "option_2_we_loec"))
							{
								if (!(text3 == "option_2_we_vaul"))
								{
									if (text3 == "option_2_we_khaine")
									{
										text = "WEKithbandSymbol";
										religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_anath_raema");
									}
								}
								else
								{
									text = "WEKithbandSymbol";
									religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_vaul");
								}
							}
							else
							{
								text = "WEWardancerSymbol";
								religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_loec");
							}
						}
						else
						{
							text = "WETreekinSymbol";
							religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_isha");
						}
					}
					else
					{
						text = "WEKithbandSymbol";
						religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_kurnous");
					}
					bool flag3 = text != null && religionObject != null;
					if (flag3)
					{
						mainHero.AddAttribute(text);
						bool flag4 = campaignBehavior != null;
						if (flag4)
						{
							campaignBehavior.UnlockOakUpgrade(text);
						}
						mainHero.AddReligiousInfluence(religionObject, 40, true);
					}
				}
				bool flag5 = mainHero.Culture.StringId == "sturgia";
				if (flag5)
				{
					string text4 = null;
					string text5 = selectedStage2OptionId;
					string text6 = text5;
					if (!(text6 == "option_2_dw_umgi"))
					{
						if (!(text6 == "option_2_dw_elgi"))
						{
							if (!(text6 == "option_2_dw_urks"))
							{
								if (!(text6 == "option_2_dw_zanguzaz"))
								{
									if (text6 == "option_2_dw_thaggoraki")
									{
										text4 = "SkavenGrudge";
									}
								}
								else
								{
									text4 = "UndeadGrudge";
								}
							}
							else
							{
								text4 = "GreenskinGrudge";
							}
						}
						else
						{
							text4 = "ElfGrudge";
						}
					}
					else
					{
						text4 = "HumanGrudge";
					}
					bool flag6 = text4 != null;
					if (flag6)
					{
						mainHero.AddAttribute(text4);
					}
				}
			}
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000AD284 File Offset: 0x000AB484
		private void ApplyProfessionBonuses()
		{
			Hero mainHero = Hero.MainHero;
			string selectedProfessionId = this._selectedProfessionId;
			string text = selectedProfessionId;
			string text2 = text;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
			if (num <= 1795570549U)
			{
				if (num <= 1029468693U)
				{
					if (num <= 617265943U)
					{
						if (num != 15711981U)
						{
							if (num != 617265943U)
							{
								goto IL_0B50;
							}
							if (!(text2 == "option_3_mousillon_necromancer"))
							{
								goto IL_0B50;
							}
							mainHero.AddAttribute("SpellCaster");
							mainHero.AddAttribute("Necromancer");
							mainHero.AddAbility("SummonSkeleton");
							mainHero.AddKnownLore("MinorMagic");
							mainHero.AddKnownLore("Necromancy");
							mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
							mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
							mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
							mainHero.AddCareer(TORCareers.Necromancer);
							mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash"), 25, true);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(894.7675f, 1050.645f), true));
							goto IL_0B50;
						}
						else
						{
							if (!(text2 == "option_3_empire_knight"))
							{
								goto IL_0B50;
							}
							mainHero.AddCareer(TORCareers.KnightOldWorld);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1434.869f, 917.6942f), true));
							goto IL_0B50;
						}
					}
					else if (num != 844005585U)
					{
						if (num != 1004603130U)
						{
							if (num != 1029468693U)
							{
								goto IL_0B50;
							}
							if (!(text2 == "option_3_dw_shield_breaker"))
							{
								goto IL_0B50;
							}
							mainHero.AddCareer(TORCareers.Ironbreaker);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1306.575f, 838.3152f), true));
							goto IL_0B50;
						}
						else
						{
							if (!(text2 == "option_3_mousillon_vampire"))
							{
								goto IL_0B50;
							}
							mainHero.AddAttribute("Vampire");
							mainHero.AddAttribute("Necromancer");
							mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash"), 60, true);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(918.8679f, 1025.561f), true));
							goto IL_0B50;
						}
					}
					else if (!(text2 == "option_3_gs_path_of_boss"))
					{
						goto IL_0B50;
					}
				}
				else if (num <= 1308258886U)
				{
					if (num != 1058193444U)
					{
						if (num != 1298420769U)
						{
							if (num != 1308258886U)
							{
								goto IL_0B50;
							}
							if (!(text2 == "option_3_gs_path_of_boar_boys"))
							{
								goto IL_0B50;
							}
						}
						else
						{
							if (!(text2 == "option_3_empire_priest_acolyte"))
							{
								goto IL_0B50;
							}
							mainHero.AddAttribute("Priest");
							goto IL_0B50;
						}
					}
					else
					{
						if (!(text2 == "option_3_bretonnia_damsel"))
						{
							goto IL_0B50;
						}
						mainHero.AddAttribute("SpellCaster");
						mainHero.AddAttribute("PriestLady");
						mainHero.AddAbility("Dart");
						mainHero.AddAbility("AuraOfTheLady");
						mainHero.AddKnownLore("MinorMagic");
						mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
						mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
						mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Faith, 25);
						mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
						mainHero.AddCareer(TORCareers.GrailDamsel);
						mainHero.AddKnownLore("LoreOfBeasts");
						mainHero.AddAbility("AmberSpear");
						this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
						{
							new Vec2(1009.691f, 800.1613f),
							new Vec2(1039.543f, 1066.16f),
							new Vec2(965.3187f, 1159.331f),
							new Vec2(851.0214f, 1169.646f),
							new Vec2(1060.879f, 1256.079f)
						}));
						CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_br_realm_knight");
						bool flag = @object != null;
						if (flag)
						{
							mainHero.PartyBelongedTo.Party.AddMember(@object, 1, 0);
						}
						goto IL_0B50;
					}
				}
				else if (num != 1340590650U)
				{
					if (num != 1401971602U)
					{
						if (num != 1795570549U)
						{
							goto IL_0B50;
						}
						if (!(text2 == "option_3_eo_ghost_strider"))
						{
							goto IL_0B50;
						}
						mainHero.AddCareer(TORCareers.Waywatcher);
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1252.19f, 1280.544f), true));
						goto IL_0B50;
					}
					else
					{
						if (!(text2 == "option_3_empire_witch_hunter"))
						{
							goto IL_0B50;
						}
						mainHero.AddCareer(TORCareers.WitchHunter);
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1560.23f, 974.5349f), true));
						goto IL_0B50;
					}
				}
				else
				{
					if (!(text2 == "option_3_we_spellsinger"))
					{
						goto IL_0B50;
					}
					mainHero.AddAttribute("SpellCaster");
					mainHero.AddKnownLore("LoreOfLife");
					mainHero.AddKnownLore("LoreOfBeasts");
					mainHero.AddAbility("SummerHeat");
					mainHero.AddAbility("AmberSpear");
					mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
					mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
					mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
					mainHero.AddCareer(TORCareers.Spellsinger);
					this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1233.78f, 781.862f), true));
					goto IL_0B50;
				}
			}
			else if (num <= 2732053445U)
			{
				if (num <= 2229834673U)
				{
					if (num != 1973040672U)
					{
						if (num != 2161390302U)
						{
							if (num != 2229834673U)
							{
								goto IL_0B50;
							}
							if (!(text2 == "option_3_vc_vampire"))
							{
								goto IL_0B50;
							}
							mainHero.AddAttribute("Vampire");
							mainHero.AddAttribute("Necromancer");
							mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash"), 60, true);
							goto IL_0B50;
						}
						else
						{
							if (!(text2 == "option_3_mousillon_knight_errant"))
							{
								goto IL_0B50;
							}
							mainHero.AddCareer(TORCareers.BlackGrailKnight);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(958.4354f, 1044.788f), true));
							goto IL_0B50;
						}
					}
					else if (!(text2 == "option_3_gs_path_of_bully"))
					{
						goto IL_0B50;
					}
				}
				else if (num != 2363783130U)
				{
					if (num != 2647565025U)
					{
						if (num != 2732053445U)
						{
							goto IL_0B50;
						}
						if (!(text2 == "option_3_we_waywatcher"))
						{
							goto IL_0B50;
						}
						mainHero.AddCareer(TORCareers.Waywatcher);
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1243.44f, 910.1643f), true));
						goto IL_0B50;
					}
					else if (!(text2 == "option_3_gs_path_of_savage_boys"))
					{
						goto IL_0B50;
					}
				}
				else
				{
					if (!(text2 == "option_3_gs_path_of_shaman"))
					{
						goto IL_0B50;
					}
					mainHero.AddAttribute("SpellCaster");
					mainHero.AddAbility("GazeUvMork");
					mainHero.AddKnownLore("BigWaaagh");
					mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
					mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
					mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
					mainHero.AddCareer(TORCareers.OrcShaman);
					goto IL_0B50;
				}
			}
			else if (num <= 3767406391U)
			{
				if (num != 3507332676U)
				{
					if (num != 3530648564U)
					{
						if (num != 3767406391U)
						{
							goto IL_0B50;
						}
						if (!(text2 == "option_3_dw_rune_smith"))
						{
							goto IL_0B50;
						}
						mainHero.AddCareer(TORCareers.Runelord);
						mainHero.AddAttribute("RuneCraft");
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1222.444f, 692.9744f), true));
						goto IL_0B50;
					}
					else
					{
						if (!(text2 == "option_3_vc_necromancer"))
						{
							goto IL_0B50;
						}
						mainHero.AddAttribute("SpellCaster");
						mainHero.AddAttribute("Necromancer");
						mainHero.AddAbility("SummonSkeleton");
						mainHero.AddKnownLore("MinorMagic");
						mainHero.AddKnownLore("Necromancy");
						mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
						mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
						mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
						mainHero.AddCareer(TORCareers.Necromancer);
						mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash"), 25, true);
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1666.918f, 1019.001f), true));
						goto IL_0B50;
					}
				}
				else
				{
					if (!(text2 == "option_3_empire_magister_apprentice"))
					{
						goto IL_0B50;
					}
					mainHero.AddAttribute("SpellCaster");
					mainHero.AddAbility("Dart");
					mainHero.AddKnownLore("MinorMagic");
					mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
					mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
					mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
					mainHero.AddCareer(TORCareers.ImperialMagister);
					this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1278.084f, 1056.505f), true));
					goto IL_0B50;
				}
			}
			else if (num != 3852755794U)
			{
				if (num != 4074915029U)
				{
					if (num != 4274925260U)
					{
						goto IL_0B50;
					}
					if (!(text2 == "option_3_bretonnia_knight_errant"))
					{
						goto IL_0B50;
					}
					mainHero.AddCareer(TORCareers.GrailKnight);
					this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(941.8889f, 1249.213f), true));
					goto IL_0B50;
				}
				else
				{
					if (!(text2 == "option_3_dw_slayer"))
					{
						goto IL_0B50;
					}
					mainHero.AddCareer(TORCareers.Slayer);
					mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_grimnir"), 30, true);
					this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1787.716f, 1021.437f), true));
					goto IL_0B50;
				}
			}
			else
			{
				if (!(text2 == "option_3_eo_greylord_apprentice"))
				{
					goto IL_0B50;
				}
				mainHero.AddAttribute("SpellCaster");
				mainHero.AddKnownLore("LoreOfFire");
				mainHero.AddAbility("BoltOfAqshy");
				mainHero.SetSpellCastingLevel(SpellCastingLevel.Entry);
				mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, 25);
				mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
				mainHero.AddCareer(TORCareers.GreyLord);
				this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1216.198f, 1345.101f), true));
				goto IL_0B50;
			}
			mainHero.AddCareer(TORCareers.OrcBoss);
			IL_0B50:
			bool flag2 = mainHero.GetCareer() == null;
			if (flag2)
			{
				bool flag3 = mainHero.Culture.StringId == "battania";
				if (flag3)
				{
					mainHero.AddCareer(TORCareers.Warden);
					bool flag4 = this._storedSpawnPosition == null;
					if (flag4)
					{
						this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
						{
							new Vec2(1187.113f, 864.41f)
						}));
					}
				}
				else
				{
					mainHero.AddCareer(TORCareers.Mercenary);
					bool flag5 = this._storedSpawnPosition == null;
					if (flag5)
					{
						string stringId = mainHero.Culture.StringId;
						string text3 = stringId;
						if (!(text3 == "empire"))
						{
							if (!(text3 == "khuzait"))
							{
								if (!(text3 == "mousillon"))
								{
									if (!(text3 == "eonir"))
									{
										if (!(text3 == "sturgia"))
										{
											if (text3 == "vlandia")
											{
												this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
												{
													new Vec2(1070.923f, 1116.021f)
												}));
											}
										}
										else
										{
											this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
											{
												new Vec2(1485.11f, 809.4648f)
											}));
										}
									}
									else
									{
										this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
										{
											new Vec2(1295.974f, 1336.11f)
										}));
									}
								}
								else
								{
									this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
									{
										new Vec2(918.8679f, 1025.561f)
									}));
								}
							}
							else
							{
								this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
								{
									new Vec2(1655.133f, 1059.423f)
								}));
							}
						}
						else
						{
							this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
							{
								new Vec2(1135.848f, 1176.32f)
							}));
						}
					}
				}
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x000AE020 File Offset: 0x000AC220
		private void ApplyStoredSpecializations()
		{
			Hero mainHero = Hero.MainHero;
			bool flag = string.IsNullOrEmpty(this._selectedSpecializationOptionId);
			if (!flag)
			{
				string selectedSpecializationOptionId = this._selectedSpecializationOptionId;
				string text = selectedSpecializationOptionId;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1792098935U)
				{
					if (num <= 1023233754U)
					{
						if (num <= 370975308U)
						{
							if (num != 184556426U)
							{
								if (num == 370975308U)
								{
									if (text == "bloodline_blood_dragon")
									{
										mainHero.AddCareer(TORCareers.BloodKnight);
										Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom x) => x.StringId == "blooddragons");
										bool flag2 = kingdom != null;
										if (flag2)
										{
											ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, kingdom, default(CampaignTime), true);
										}
										this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1277.776f, 942.5178f), true));
									}
								}
							}
							else if (text == "bloodline_von_carstein_mous")
							{
								mainHero.AddAttribute("SpellCaster");
								mainHero.AddAbility("NagashGaze");
								mainHero.AddKnownLore("MinorMagic");
								mainHero.AddKnownLore("Necromancy");
								int skillValue = mainHero.GetSkillValue(TORSkills.Spellcraft);
								mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue, 25));
								mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
								mainHero.AddCareer(TORCareers.MinorVampire);
								this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(918.8679f, 1025.561f), true));
								MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_cc_learned_necromancy_text", "Successfully learned Necromancy", false), 0, CharacterObject.PlayerCharacter, null, "");
							}
						}
						else if (num != 763017044U)
						{
							if (num != 801209660U)
							{
								if (num == 1023233754U)
								{
									if (text == "lore_of_life")
									{
										mainHero.AddKnownLore("LoreOfLife");
										mainHero.AddAbility("DrainLife");
									}
								}
							}
							else if (text == "lore_of_light")
							{
								mainHero.AddKnownLore("LoreOfLight");
								mainHero.AddAbility("ShemsBurningGaze");
							}
						}
						else if (text == "priest_ulric")
						{
							mainHero.AddCareer(TORCareers.WarriorPriestUlric);
							mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_ulric"), 60, true);
							mainHero.AddAttribute("PriestUlric");
							int skillValue2 = mainHero.GetSkillValue(TORSkills.Faith);
							mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Faith, Math.Max(skillValue2, 25));
							mainHero.HeroDeveloper.AddPerk(TORPerks.Faith.NovicePrayers);
							this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
							{
								new Vec2(1244.913f, 1189.293f),
								new Vec2(1355.957f, 1284.822f),
								new Vec2(1365.743f, 1175.629f),
								new Vec2(1553.345f, 1252.731f),
								new Vec2(1496.961f, 1175.854f)
							}));
						}
					}
					else if (num <= 1273498651U)
					{
						if (num != 1157556826U)
						{
							if (num == 1273498651U)
							{
								if (text == "bloodline_necrarch_mous")
								{
									mainHero.AddAttribute("SpellCaster");
									mainHero.AddAbility("NagashGaze");
									mainHero.AddKnownLore("MinorMagic");
									mainHero.AddKnownLore("Necromancy");
									mainHero.AddCareer(TORCareers.Necrarch);
									int skillValue3 = mainHero.GetSkillValue(TORSkills.Spellcraft);
									mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue3, 25));
									mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
									this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(918.8679f, 1025.561f), true));
									MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_cc_learned_necromancy_text", "Successfully learned Necromancy", false), 0, CharacterObject.PlayerCharacter, null, "");
								}
							}
						}
						else if (text == "bloodline_necrarch")
						{
							mainHero.AddAttribute("SpellCaster");
							mainHero.AddAbility("NagashGaze");
							mainHero.AddKnownLore("MinorMagic");
							mainHero.AddKnownLore("Necromancy");
							mainHero.AddCareer(TORCareers.Necrarch);
							int skillValue4 = mainHero.GetSkillValue(TORSkills.Spellcraft);
							mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue4, 25));
							mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1565.885f, 1095.13f), true));
							MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_cc_learned_necromancy_text", "Successfully learned Necromancy", false), 0, CharacterObject.PlayerCharacter, null, "");
						}
					}
					else if (num != 1397617245U)
					{
						if (num != 1598889446U)
						{
							if (num == 1792098935U)
							{
								if (text == "knight_white_wolf")
								{
									mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_ulric"), 30, true);
									this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1346.493f, 1244.102f), true));
								}
							}
						}
						else if (text == "knight_reiksguard")
						{
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1306.128f, 1044.178f), true));
						}
					}
					else if (text == "bloodline_von_carstein")
					{
						mainHero.AddAttribute("SpellCaster");
						mainHero.AddAbility("NagashGaze");
						mainHero.AddKnownLore("MinorMagic");
						mainHero.AddKnownLore("Necromancy");
						int skillValue5 = mainHero.GetSkillValue(TORSkills.Spellcraft);
						mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue5, 25));
						mainHero.HeroDeveloper.AddPerk(TORPerks.Spellcraft.EntrySpells);
						mainHero.AddCareer(TORCareers.MinorVampire);
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1594.974f, 988.7784f), true));
						MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_cc_learned_necromancy_text", "Successfully learned Necromancy", false), 0, CharacterObject.PlayerCharacter, null, "");
					}
				}
				else if (num <= 3162168681U)
				{
					if (num <= 2400599612U)
					{
						if (num != 2008570698U)
						{
							if (num == 2400599612U)
							{
								if (text == "lore_of_beasts")
								{
									mainHero.AddKnownLore("LoreOfBeasts");
									mainHero.AddAbility("AmberSpear");
								}
							}
						}
						else if (text == "lore_of_death")
						{
							mainHero.AddKnownLore("LoreOfDeath");
							mainHero.AddAbility("AshesAndDust");
						}
					}
					else if (num != 2511640344U)
					{
						if (num != 3020507966U)
						{
							if (num == 3162168681U)
							{
								if (text == "knight_blazing_sun")
								{
									mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_myrmidia"), 30, true);
									this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1428.939f, 1114.684f), true));
								}
							}
						}
						else if (text == "knight_gryphon")
						{
							mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_sigmar"), 30, true);
							this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1283.261f, 1067.676f), true));
						}
					}
					else if (text == "knight_panthers")
					{
						this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(1232.193f, 1105.359f), true));
					}
				}
				else if (num <= 3329210140U)
				{
					if (num != 3171671107U)
					{
						if (num == 3329210140U)
						{
							if (text == "lore_of_heavens")
							{
								mainHero.AddKnownLore("LoreOfHeavens");
								mainHero.AddAbility("LightningBolt");
							}
						}
					}
					else if (text == "lore_of_metal")
					{
						mainHero.AddKnownLore("LoreOfMetal");
						mainHero.AddAbility("GleamingArrow");
					}
				}
				else if (num != 3331229141U)
				{
					if (num != 3500914656U)
					{
						if (num == 3781073084U)
						{
							if (text == "lore_of_fire")
							{
								mainHero.AddKnownLore("LoreOfFire");
								mainHero.AddAbility("CinderBlast");
							}
						}
					}
					else if (text == "priest_sigmar")
					{
						mainHero.AddCareer(TORCareers.WarriorPriest);
						mainHero.AddReligiousInfluence(ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_sigmar"), 60, true);
						mainHero.AddAttribute("PriestSigmar");
						int skillValue6 = mainHero.GetSkillValue(TORSkills.Faith);
						mainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Faith, Math.Max(skillValue6, 25));
						mainHero.HeroDeveloper.AddPerk(TORPerks.Faith.NovicePrayers);
						this._storedSpawnPosition = new CampaignVec2?(TORCharacterCreationContentHandler.PickSpawn(new Vec2[]
						{
							new Vec2(1289.739f, 1037.714f),
							new Vec2(1469.832f, 1305.994f),
							new Vec2(1469.479f, 1203.471f),
							new Vec2(1624.668f, 1119.038f),
							new Vec2(1502.115f, 868.7839f),
							new Vec2(1462.291f, 993.9441f)
						}));
					}
				}
				else if (text == "bloodline_blood_dragon_mous")
				{
					mainHero.AddCareer(TORCareers.BloodKnight);
					this._storedSpawnPosition = new CampaignVec2?(new CampaignVec2(new Vec2(918.8679f, 1025.561f), true));
				}
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x000AEB51 File Offset: 0x000ACD51
		private void SetHeroAge(float age)
		{
			Hero.MainHero.SetBirthDay(CampaignTime.YearsFromNow(-age));
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000AEB68 File Offset: 0x000ACD68
		public void InitializeContent(CharacterCreationManager manager)
		{
			foreach (string text in TORConstants.Cultures.All)
			{
				CultureObject @object = MBObjectManager.Instance.GetObject<CultureObject>(text);
				bool flag = @object != null;
				if (flag)
				{
					manager.CharacterCreationContent.AddCharacterCreationCulture(@object, 1, 10);
				}
			}
			this.AddMenus(manager);
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x000AEBE8 File Offset: 0x000ACDE8
		public void AfterInitializeContent(CharacterCreationManager manager)
		{
			manager.CharacterCreationContent.ChangeReviewPageDescription(TORTextHelper.GetTextObject("tor_cc_review_description", "You prepare to set off for a grand adventure in the Old World! Here is your character. Continue if you are ready, or go back to make changes.", false));
			try
			{
				FieldInfo field = typeof(CharacterCreationManager).GetField("_stages", BindingFlags.Instance | BindingFlags.NonPublic);
				bool flag = field != null;
				if (flag)
				{
					MBList<CharacterCreationStageBase> mblist = field.GetValue(manager) as MBList<CharacterCreationStageBase>;
					bool flag2 = mblist == null;
					if (!flag2)
					{
						int num = -1;
						for (int i = 0; i < mblist.Count; i++)
						{
							bool flag3 = mblist[i].GetType().Name == "CharacterCreationNarrativeStage";
							if (flag3)
							{
								num = i;
								break;
							}
						}
						bool flag4 = num >= 0;
						if (flag4)
						{
							mblist.Insert(num + 1, new TORSpecializationStage());
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new TORCCSpecializationStageLoadException("Failed to inject specialization stage into character creation flow", ex);
			}
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x000AECE0 File Offset: 0x000ACEE0
		public void OnStageCompleted(CharacterCreationStageBase stage)
		{
			bool flag = stage.GetType() == typeof(CharacterCreationFaceGeneratorStage);
			if (flag)
			{
				this.OnFinalizeFaceCreation();
			}
			bool flag2 = stage.GetType() == typeof(CharacterCreationCultureStage);
			if (flag2)
			{
				this.OnCultureSelected();
			}
			bool flag3 = stage.GetType() == typeof(CharacterCreationNarrativeStage);
			if (flag3)
			{
				this.OnNarrativeStageFinalized();
			}
			bool flag4 = stage.GetType() == typeof(TORSpecializationStage);
			if (flag4)
			{
				this.OnSpecializationFinalized();
			}
			bool flag5 = stage.GetType() == typeof(BannerEditorState);
			if (flag5)
			{
				this.LastStageIndex = 4;
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x000AED9F File Offset: 0x000ACF9F
		private void OnNarrativeStageFinalized()
		{
			this.LastStageIndex = 2;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x000AEDAA File Offset: 0x000ACFAA
		private void OnSpecializationFinalized()
		{
			this.LastStageIndex = 3;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000AEDB8 File Offset: 0x000ACFB8
		public void ApplySpecializationBonuses()
		{
			bool flag = string.IsNullOrEmpty(this._selectedSpecializationOptionId);
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				List<SpecializationOption> specializationOptions = this._specializationOptions;
				SpecializationOption specializationOption = ((specializationOptions != null) ? specializationOptions.FirstOrDefault((SpecializationOption opt) => opt.Id == this._selectedSpecializationOptionId) : null);
				bool flag2 = specializationOption == null;
				if (flag2)
				{
					TORCommon.Log("[TORCC] ApplySpecializationBonuses: Option not found", LogLevel.Warn);
				}
				else
				{
					this._originalSkillLevels.Clear();
					this._originalSkillFocus.Clear();
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					bool flag3 = specializationOption.SkillsToIncrease != null;
					if (flag3)
					{
						foreach (string text in specializationOption.SkillsToIncrease)
						{
							bool flag4 = text.StartsWith("-");
							string text2 = (flag4 ? text.Substring(1) : text);
							bool flag5 = !dictionary.ContainsKey(text2);
							if (flag5)
							{
								dictionary[text2] = 0;
							}
							Dictionary<string, int> dictionary2 = dictionary;
							string text3 = text2;
							dictionary2[text3] += (flag4 ? (-1) : 1);
						}
					}
					foreach (KeyValuePair<string, int> keyValuePair in dictionary)
					{
						string skillId2 = keyValuePair.Key;
						SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId2);
						bool flag6 = skillObject != null;
						if (flag6)
						{
							this._originalSkillLevels[skillId2] = mainHero.GetSkillValue(skillObject);
							this._originalSkillFocus[skillId2] = mainHero.HeroDeveloper.GetFocus(skillObject);
						}
					}
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						string skillId = keyValuePair2.Key;
						int value = keyValuePair2.Value;
						bool flag7 = value == 0;
						if (!flag7)
						{
							SkillObject skillObject2 = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId);
							bool flag8 = skillObject2 != null;
							if (flag8)
							{
								int skillValue = mainHero.GetSkillValue(skillObject2);
								int num = value;
								mainHero.HeroDeveloper.AddFocus(skillObject2, num, false);
								int num2 = value * 10;
								bool flag9 = value > 0;
								if (flag9)
								{
									mainHero.HeroDeveloper.ChangeSkillLevel(skillObject2, num2, false);
								}
								else
								{
									int num3 = Math.Max(0, skillValue + num2);
									mainHero.HeroDeveloper.SetInitialSkillLevel(skillObject2, num3);
								}
							}
						}
					}
					bool flag10 = specializationOption.AttributesToIncrease != null && specializationOption.AttributesToIncrease.Length != 0;
					if (flag10)
					{
						List<CharacterCreationOption> options = this._options;
						CharacterCreationOption characterCreationOption = ((options != null) ? options.FirstOrDefault((CharacterCreationOption opt) => opt.Id == this._selectedProfessionId) : null);
						string text4 = ((characterCreationOption != null) ? characterCreationOption.AttributeToIncrease : null);
						string[] attributesToIncrease = specializationOption.AttributesToIncrease;
						int j = 0;
						while (j < attributesToIncrease.Length)
						{
							string text5 = attributesToIncrease[j];
							bool flag11 = text5.StartsWith("-");
							string attributeName = (flag11 ? text5.Substring(1) : text5);
							bool flag12 = !string.IsNullOrEmpty(text4) && attributeName.Equals(text4, StringComparison.OrdinalIgnoreCase);
							bool flag13 = flag12;
							if (flag13)
							{
								CharacterAttribute characterAttribute = Attributes.All.FirstOrDefault((CharacterAttribute x) => x.StringId == attributeName.ToLower());
								bool flag14 = characterAttribute != null;
								if (flag14)
								{
									int attributeValue = mainHero.GetAttributeValue(characterAttribute);
									bool flag15 = attributeValue > 2;
									bool flag16 = flag15 && !flag11;
									if (flag16)
									{
										goto IL_041C;
									}
								}
								goto IL_03B5;
							}
							goto IL_03B5;
							IL_041C:
							j++;
							continue;
							IL_03B5:
							CharacterAttribute characterAttribute2 = Attributes.All.FirstOrDefault((CharacterAttribute x) => x.StringId == attributeName.ToLower());
							bool flag17 = characterAttribute2 != null;
							if (flag17)
							{
								int num4 = (flag11 ? (-1) : 1);
								mainHero.HeroDeveloper.AddAttribute(characterAttribute2, num4, false);
							}
							else
							{
								TORCommon.Log("[TORCC]     ERROR: Could not find attribute '" + attributeName + "'", LogLevel.Error);
							}
							goto IL_041C;
						}
					}
				}
			}
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x000AF210 File Offset: 0x000AD410
		private void OnCultureSelected()
		{
			string text = "<BodyProperties version='4' age='25.84' weight='0.0015' build='0.4228'  key='000AAC0800001007B97634CE6774B835537D86629511323BDCB177278A84020300A606030A48B49500000000000000000000000000000000000000003F4C1000'/>";
			string text2 = "<BodyProperties version='4' age='25.84' weight='0.5000' build='0.5000'  key='000500000000000D797664884754DCBAA35E866295A0967774414A498C8336860F7776F20BA7B7A500000000000000000000000000000000000000003CFC2000'/>";
			string text3 = "<BodyProperties version='4' age='25.84' weight='0.5000' build='0.5000'  key='001BB80D0000308C7C7664876753888A7577866254C69643C4B647398C95A0370077760307A7497300000000000000000000000000000000000000003AF47000'/>";
			string text4 = "<BodyProperties version='4' age='25.84' weight='0.2639' build='0.5000'  key='0010D40D000032856C766488675088887577866254C69612C4B647398C95A0370077460307A74973000000000000000000000000000000000000000002F43007'/>";
			string text5 = "<BodyProperties version='4' age='25.84' weight='0.1991' build='0.5000'  key='0000540FC000100DBA756448533077853CD1833B3101B44A21C3C5347CA32C260077360307BC35E800000000000000000000000000000000000000003CF41007'/>";
			string text6 = "<BodyProperties version='4' age='25' weight='0.4182' build='0.1898' key='0005000F00000280F77664884754DCBAFF9E566095F09F1F74414A49893F81FE0F77760307A7B7A536000000000000000000000000000007000000003CFC0000'/>";
			string text7 = "<BodyProperties version='4' age='25' weight='0.3657' build='0.2978'  key='0005100000CC00005C12429361532471D9656C584FA9A47724B588AAD7B53C5DDACBA6130657877845CCBADBCCBCBABC0000000000000016000000002ECC0000'/>";
			CultureObject culture = CharacterObject.PlayerCharacter.Culture;
			string stringId = culture.StringId;
			string text8 = stringId;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text8);
			string text9;
			if (num <= 3015521580U)
			{
				if (num <= 1759932477U)
				{
					if (num != 744444005U)
					{
						if (num != 1759932477U)
						{
							goto IL_024D;
						}
						if (!(text8 == "battania"))
						{
							goto IL_024D;
						}
					}
					else
					{
						if (!(text8 == "empire"))
						{
							goto IL_024D;
						}
						text9 = text2;
						CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("human");
						goto IL_0267;
					}
				}
				else if (num != 2848701557U)
				{
					if (num != 3015521580U)
					{
						goto IL_024D;
					}
					if (!(text8 == "aserai"))
					{
						goto IL_024D;
					}
					text9 = text7;
					CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("orc");
					goto IL_0267;
				}
				else
				{
					if (!(text8 == "khuzait"))
					{
						goto IL_024D;
					}
					text9 = text5;
					CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("human");
					goto IL_0267;
				}
			}
			else if (num <= 3311783860U)
			{
				if (num != 3158024214U)
				{
					if (num != 3311783860U)
					{
						goto IL_024D;
					}
					if (!(text8 == "sturgia"))
					{
						goto IL_024D;
					}
					text9 = text6;
					CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("dwarf");
					goto IL_0267;
				}
				else if (!(text8 == "eonir"))
				{
					goto IL_024D;
				}
			}
			else if (num != 3619923809U)
			{
				if (num != 4214512470U)
				{
					goto IL_024D;
				}
				if (!(text8 == "vlandia"))
				{
					goto IL_024D;
				}
				text9 = text3;
				CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("bretonnian");
				goto IL_0267;
			}
			else
			{
				if (!(text8 == "mousillon"))
				{
					goto IL_024D;
				}
				text9 = text4;
				CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("human");
				goto IL_0267;
			}
			text9 = text;
			CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("elf");
			goto IL_0267;
			IL_024D:
			text9 = text2;
			CharacterObject.PlayerCharacter.Race = FaceGen.GetRaceOrDefault("human");
			IL_0267:
			BodyProperties bodyProperties;
			bool flag = BodyProperties.FromString(text9, out bodyProperties);
			if (flag)
			{
				CharacterObject.PlayerCharacter.UpdatePlayerCharacterBodyProperties(bodyProperties, CharacterObject.PlayerCharacter.Race, CharacterObject.PlayerCharacter.IsFemale);
			}
			CharacterObject.PlayerCharacter.Equipment.FillFrom(culture.DefaultBattleEquipmentRoster.DefaultEquipment, true);
			CharacterObject.PlayerCharacter.FirstCivilianEquipment.FillFrom(culture.DefaultCivilianEquipmentRoster.DefaultEquipment, true);
			Equipment equipment = new Equipment();
			CharacterObject.PlayerCharacter.FirstStealthEquipment.FillFrom(equipment, false);
		}

		// Token: 0x04000A95 RID: 2709
		private readonly List<CharacterCreationOption> _options;

		// Token: 0x04000A96 RID: 2710
		private readonly List<SpecializationOption> _specializationOptions;

		// Token: 0x04000A97 RID: 2711
		private bool _isFemale = false;

		// Token: 0x04000A98 RID: 2712
		private int _originalRace = 0;

		// Token: 0x04000A99 RID: 2713
		private string _currentEquipmentRosterId = "player_char_creation_childhood_age_empire_default_m";

		// Token: 0x04000A9A RID: 2714
		private string _selectedStage2OptionId = "";

		// Token: 0x04000A9B RID: 2715
		private string _selectedProfessionId = "";

		// Token: 0x04000A9C RID: 2716
		private string _selectedSpecializationOptionId = null;

		// Token: 0x04000A9D RID: 2717
		private NarrativeMenuCharacter _narrativePlayerCharacter = null;

		// Token: 0x04000A9E RID: 2718
		private CampaignVec2? _storedSpawnPosition = null;

		// Token: 0x04000A9F RID: 2719
		private const int FocusToAdd = 1;

		// Token: 0x04000AA0 RID: 2720
		private const int SkillLevelToAdd = 10;

		// Token: 0x04000AA1 RID: 2721
		private const int AttributeLevelToAdd = 1;

		// Token: 0x04000AA2 RID: 2722
		private Dictionary<string, int> _originalSkillLevels = new Dictionary<string, int>();

		// Token: 0x04000AA3 RID: 2723
		private Dictionary<string, int> _originalSkillFocus = new Dictionary<string, int>();
	}
}
