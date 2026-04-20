using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Helpers;
using Ink;
using Ink.Runtime;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.Audio;
using TOR_Core.CampaignMechanics.CustomEvents;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Missions;
using TOR_Core.Quests;
using TOR_Core.Utilities;

namespace TOR_Core.Ink
{
	// Token: 0x020000EC RID: 236
	public class InkStory
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x0002F798 File Offset: 0x0002D998
		public InkStory(string id, string file)
		{
			bool flag = File.Exists(file);
			if (flag)
			{
				this.StringId = id;
				using (StreamReader streamReader = File.OpenText(file))
				{
					string text = streamReader.ReadToEnd();
					Compiler.Options options = new Compiler.Options
					{
						fileHandler = new InkFileHandler()
					};
					Compiler compiler = new Compiler(text, options);
					this._story = compiler.Compile();
					this._story.allowExternalFunctionFallbacks = true;
				}
				bool flag2 = this.Title == null;
				if (flag2)
				{
					this.Title = "Invalid title, bad tag settings";
				}
				bool flag3 = !Enum.TryParse<CustomEventFrequency>(this.GetValueOfGlobalTag("frequency"), out this.Frequency);
				if (flag3)
				{
					this.Frequency = CustomEventFrequency.Invalid;
				}
				bool flag4 = !bool.TryParse(this.GetValueOfGlobalTag("development"), out this.IsDevelopmentVersion);
				if (flag4)
				{
					this.IsDevelopmentVersion = true;
				}
				bool flag5 = !int.TryParse(this.GetValueOfGlobalTag("cooldown"), out this.Cooldown);
				if (flag5)
				{
					this.Cooldown = 300;
				}
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0002F8BC File Offset: 0x0002DABC
		public void CleanUp()
		{
			bool flag = this._currentAudio != null;
			if (flag)
			{
				this._currentAudio.Remove();
			}
			MBMusicManager.Current.UnpauseMusicManagerSystem();
			MBMusicManager.Current.ActivateCampaignMode();
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0002F8FC File Offset: 0x0002DAFC
		public void SetTitle()
		{
			TextObject empty = TextObject.GetEmpty();
			bool flag = GameTexts.TryGetText("tor_inky_" + this.StringId, out empty, "Title");
			if (flag)
			{
				bool flag2 = !empty.ToString().IsEmpty<char>();
				if (flag2)
				{
					this.Title = empty.ToString();
					return;
				}
			}
			this.Title = this.GetValueOfGlobalTag("title");
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0002F964 File Offset: 0x0002DB64
		private string GetValueOfGlobalTag(string tag)
		{
			bool flag = this._story == null || this._story.globalTags == null || this._story.globalTags.Count < 1;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				foreach (string text2 in this._story.globalTags)
				{
					bool flag2 = text2.ToLowerInvariant().Contains(tag.ToLowerInvariant());
					if (flag2)
					{
						return text2.Split(new char[] { ':' }).Last<string>();
					}
				}
				text = null;
			}
			return text;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0002FA2C File Offset: 0x0002DC2C
		public void ChooseChoice(int index)
		{
			this._story.ChooseChoiceIndex(index);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0002FA3C File Offset: 0x0002DC3C
		public string GetLine()
		{
			string text = this.RetrieveText();
			bool flag = string.IsNullOrWhiteSpace(text) && this._story.canContinue;
			if (flag)
			{
				this._story.Continue();
				text += this.RetrieveText();
			}
			return text;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0002FA8B File Offset: 0x0002DC8B
		public bool HasChoices()
		{
			return this._story.currentChoices.Count > 0;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0002FAA0 File Offset: 0x0002DCA0
		public List<Choice> GetChoices()
		{
			return this._story.currentChoices.ToList<Choice>();
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0002FAB2 File Offset: 0x0002DCB2
		public bool IsOver()
		{
			return !this._story.canContinue && !this.HasChoices();
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0002FACD File Offset: 0x0002DCCD
		public bool HasTag(string tag)
		{
			return this._story.currentTags.Contains(tag);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0002FAE0 File Offset: 0x0002DCE0
		public string RetrieveText()
		{
			string text = this._story.currentText;
			this._currentTags = this._story.currentTags;
			foreach (string text2 in this._currentTags)
			{
				bool flag = text2.StartsWith("STR_");
				if (flag)
				{
					TextObject empty = TextObject.GetEmpty();
					bool flag2 = GameTexts.TryGetText("tor_inky_" + this.StringId, out empty, text2);
					if (flag2)
					{
						bool flag3 = !empty.ToString().IsEmpty<char>();
						if (flag3)
						{
							text = empty.ToString();
							return text;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
		public bool Continue(out string line)
		{
			bool canContinue = this._story.canContinue;
			bool flag;
			if (canContinue)
			{
				this._story.Continue();
				line = this.GetLine();
				flag = true;
			}
			else
			{
				line = string.Empty;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0002FBF4 File Offset: 0x0002DDF4
		public string GetInitialIllustration()
		{
			string valueOfGlobalTag = this.GetValueOfGlobalTag("illustration");
			bool flag = valueOfGlobalTag != null;
			string text;
			if (flag)
			{
				text = "InkStories\\Illustrations\\" + valueOfGlobalTag.Trim();
			}
			else
			{
				text = "";
			}
			return text;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0002FC34 File Offset: 0x0002DE34
		public string GetCurrentIllustration()
		{
			List<string> currentTags = this._story.currentTags;
			foreach (string text in currentTags)
			{
				bool flag = text.Contains("illustration:");
				if (flag)
				{
					string[] array = text.Split(new char[] { ':' });
					string text2 = array[array.Length - 1].Trim();
					return "InkStories\\Illustrations\\" + text2;
				}
			}
			return null;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0002FCD8 File Offset: 0x0002DED8
		public string GetVariable(string varName)
		{
			bool flag = this._story.variablesState.GlobalVariableExistsWithName(varName);
			string text3;
			if (flag)
			{
				TextObject empty = TextObject.GetEmpty();
				string text = this._story.variablesState[varName].ToString();
				string text2 = varName + "_" + text;
				bool flag2 = GameTexts.TryGetText("tor_inky_" + this.StringId, out empty, text2);
				if (flag2)
				{
					bool flag3 = !empty.ToString().IsEmpty<char>();
					if (flag3)
					{
						return empty.ToString();
					}
				}
				text3 = text;
			}
			else
			{
				text3 = varName + " not found";
			}
			return text3;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0002FD7C File Offset: 0x0002DF7C
		public void SetVariable(string varName, object varValue)
		{
			bool flag = this._story.variablesState.GlobalVariableExistsWithName(varName);
			if (flag)
			{
				this._story.variablesState[varName] = varValue;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0002FDB4 File Offset: 0x0002DFB4
		public void Reset()
		{
			this._story.ResetState();
			Story.ExternalFunction externalFunction;
			bool flag = !this._story.TryGetExternalFunction("SetTextVariable", ref externalFunction);
			if (flag)
			{
				this._story.BindExternalFunction<string, string>("SetTextVariable", new Action<string, string>(this.SetTextVariable), false);
			}
			bool flag2 = !this._story.TryGetExternalFunction("SetPlayerSkillChance", ref externalFunction);
			if (flag2)
			{
				this._story.BindExternalFunction<string, string>("SetPlayerSkillChance", new Action<string, string>(this.SetPlayerSkillChance), true);
			}
			bool flag3 = !this._story.TryGetExternalFunction("SetPartySkillChance", ref externalFunction);
			if (flag3)
			{
				this._story.BindExternalFunction<string, string>("SetPartySkillChance", new Action<string, string>(this.SetPartySkillChance), true);
			}
			bool flag4 = !this._story.TryGetExternalFunction("SetPlayerAttributeChance", ref externalFunction);
			if (flag4)
			{
				this._story.BindExternalFunction<string, string>("SetPlayerAttributeChance", new Action<string, string>(this.SetPlayerAttributeChance), true);
			}
			bool flag5 = !this._story.TryGetExternalFunction("SetPartyAttributeChance", ref externalFunction);
			if (flag5)
			{
				this._story.BindExternalFunction<string, string>("SetPartyAttributeChance", new Action<string, string>(this.SetPartyAttributeChance), true);
			}
			bool flag6 = !this._story.TryGetExternalFunction("GiveWinds", ref externalFunction);
			if (flag6)
			{
				this._story.BindExternalFunction<int>("GiveWinds", (int number) => Hero.MainHero.AddWindsOfMagic((float)number), false);
			}
			bool flag7 = !this._story.TryGetExternalFunction("GiveGold", ref externalFunction);
			if (flag7)
			{
				this._story.BindExternalFunction<int>("GiveGold", delegate(int number)
				{
					Hero.MainHero.ChangeHeroGold(number);
				}, false);
			}
			bool flag8 = !this._story.TryGetExternalFunction("GetPlayerSkillValue", ref externalFunction);
			if (flag8)
			{
				this._story.BindExternalFunction<string>("GetPlayerSkillValue", new Func<string, object>(this.GetPlayerSkillValue), true);
			}
			bool flag9 = !this._story.TryGetExternalFunction("GetPartySkillValue", ref externalFunction);
			if (flag9)
			{
				this._story.BindExternalFunction<string>("GetPartySkillValue", new Func<string, object>(this.GetPartySkillValue), true);
			}
			bool flag10 = !this._story.TryGetExternalFunction("GetPlayerAttributeValue", ref externalFunction);
			if (flag10)
			{
				this._story.BindExternalFunction<string>("GetPlayerAttributeValue", new Func<string, object>(this.GetPlayerAttributeValue), true);
			}
			bool flag11 = !this._story.TryGetExternalFunction("GetPartyAttributeValue", ref externalFunction);
			if (flag11)
			{
				this._story.BindExternalFunction<string>("GetPartyAttributeValue", new Func<string, object>(this.GetPartyAttributeValue), true);
			}
			bool flag12 = !this._story.TryGetExternalFunction("GiveSkillExperience", ref externalFunction);
			if (flag12)
			{
				this._story.BindExternalFunction<string, int>("GiveSkillExperience", new Action<string, int>(this.GiveSkillExperience), false);
			}
			bool flag13 = !this._story.TryGetExternalFunction("GetPlayerPersonalityTraitValue", ref externalFunction);
			if (flag13)
			{
				this._story.BindExternalFunction<string>("GetPlayerPersonalityTraitValue", new Func<string, object>(this.GetPlayerPersonalityTraitValue), true);
			}
			bool flag14 = !this._story.TryGetExternalFunction("PartyHasVampire", ref externalFunction);
			if (flag14)
			{
				this._story.BindExternalFunction<bool>("PartyHasVampire", new Func<bool, object>(this.PartyHasVampire), true);
			}
			bool flag15 = !this._story.TryGetExternalFunction("PartyHasNecromancer", ref externalFunction);
			if (flag15)
			{
				this._story.BindExternalFunction<bool>("PartyHasNecromancer", new Func<bool, object>(this.PartyHasNecromancer), true);
			}
			bool flag16 = !this._story.TryGetExternalFunction("PartyHasSpellcaster", ref externalFunction);
			if (flag16)
			{
				this._story.BindExternalFunction<bool>("PartyHasSpellcaster", new Func<bool, object>(this.PartyHasSpellcaster), true);
			}
			bool flag17 = !this._story.TryGetExternalFunction("DoesPartyKnowSchoolOfMagic", ref externalFunction);
			if (flag17)
			{
				this._story.BindExternalFunction<bool, string>("DoesPartyKnowSchoolOfMagic", new Func<bool, string, object>(this.DoesPartyKnowSchoolOfMagic), true);
			}
			bool flag18 = !this._story.TryGetExternalFunction("GetNearestSettlement", ref externalFunction);
			if (flag18)
			{
				this._story.BindExternalFunction<string>("GetNearestSettlement", new Func<string, object>(this.GetNearestSettlement), true);
			}
			bool flag19 = !this._story.TryGetExternalFunction("GetRandomNotableFromNearestSettlement", ref externalFunction);
			if (flag19)
			{
				this._story.BindExternalFunction<string>("GetRandomNotableFromNearestSettlement", new Func<string, object>(this.GetRandomNotableFromNearestSettlement), true);
			}
			bool flag20 = !this._story.TryGetExternalFunction("GetRandomNotableFromSpecificSettlement", ref externalFunction);
			if (flag20)
			{
				this._story.BindExternalFunction<string>("GetRandomNotableFromSpecificSettlement", new Func<string, object>(this.GetRandomNotableFromSpecificSettlement), true);
			}
			bool flag21 = !this._story.TryGetExternalFunction("ChangePartyTroopCount", ref externalFunction);
			if (flag21)
			{
				this._story.BindExternalFunction<string, int>("ChangePartyTroopCount", new Action<string, int>(this.ChangePartyTroopCount), false);
			}
			bool flag22 = !this._story.TryGetExternalFunction("GiveItem", ref externalFunction);
			if (flag22)
			{
				this._story.BindExternalFunction<string, int>("GiveItem", new Action<string, int>(this.GiveItem), false);
			}
			bool flag23 = !this._story.TryGetExternalFunction("ChangeRelations", ref externalFunction);
			if (flag23)
			{
				this._story.BindExternalFunction<string, int>("ChangeRelations", new Action<string, int>(this.ChangeRelations), false);
			}
			bool flag24 = !this._story.TryGetExternalFunction("AddTraitInfluence", ref externalFunction);
			if (flag24)
			{
				this._story.BindExternalFunction<string, int>("AddTraitInfluence", new Action<string, int>(this.AddTraitInfluence), false);
			}
			bool flag25 = !this._story.TryGetExternalFunction("HealPartyToFull", ref externalFunction);
			if (flag25)
			{
				this._story.BindExternalFunction("HealPartyToFull", new Action(this.HealPartyToFull), false);
			}
			bool flag26 = !this._story.TryGetExternalFunction("GetTotalPartyMemberCount", ref externalFunction);
			if (flag26)
			{
				this._story.BindExternalFunction("GetTotalPartyMemberCount", new Func<object>(this.GetTotalPartyMemberCount), true);
			}
			bool flag27 = !this._story.TryGetExternalFunction("GetTotalPartyWoundedCount", ref externalFunction);
			if (flag27)
			{
				this._story.BindExternalFunction("GetTotalPartyWoundedCount", new Func<object>(this.GetTotalPartyWoundedCount), true);
			}
			bool flag28 = !this._story.TryGetExternalFunction("MakePartyDisorganized", ref externalFunction);
			if (flag28)
			{
				this._story.BindExternalFunction("MakePartyDisorganized", new Action(this.MakePartyDisorganized), false);
			}
			bool flag29 = !this._story.TryGetExternalFunction("OpenDuelMission", ref externalFunction);
			if (flag29)
			{
				this._story.BindExternalFunction("OpenDuelMission", new Action(this.OpenDuelMission), false);
			}
			bool flag30 = !this._story.TryGetExternalFunction("OpenCultistLairMission", ref externalFunction);
			if (flag30)
			{
				this._story.BindExternalFunction<string>("OpenCultistLairMission", new Action<string>(this.OpenCultistLairMission), false);
			}
			bool flag31 = !this._story.TryGetExternalFunction("GetPlayerHasCustomTag", ref externalFunction);
			if (flag31)
			{
				this._story.BindExternalFunction<string>("GetPlayerHasCustomTag", new Func<string, object>(this.GetPlayerHasCustomTag), true);
			}
			bool flag32 = !this._story.TryGetExternalFunction("SetPlayerCustomTag", ref externalFunction);
			if (flag32)
			{
				this._story.BindExternalFunction<string>("SetPlayerCustomTag", new Action<string>(this.SetPlayerCustomTag), false);
			}
			bool flag33 = !this._story.TryGetExternalFunction("OpenInventoryAsTrade", ref externalFunction);
			if (flag33)
			{
				this._story.BindExternalFunction("OpenInventoryAsTrade", new Action(this.OpenInventoryAsTrade), false);
			}
			bool flag34 = !this._story.TryGetExternalFunction("IsNight", ref externalFunction);
			if (flag34)
			{
				this._story.BindExternalFunction("IsNight", new Func<object>(this.IsNight), true);
			}
			bool flag35 = !this._story.TryGetExternalFunction("HasEnoughGold", ref externalFunction);
			if (flag35)
			{
				this._story.BindExternalFunction<int>("HasEnoughGold", new Func<int, object>(this.HasEnoughGold), true);
			}
			bool flag36 = !this._story.TryGetExternalFunction("PlayMusic", ref externalFunction);
			if (flag36)
			{
				this._story.BindExternalFunction<string>("PlayMusic", new Action<string>(this.PlayMusic), false);
			}
			bool flag37 = !this._story.TryGetExternalFunction("GiveMiracleItem", ref externalFunction);
			if (flag37)
			{
				this._story.BindExternalFunction("GiveMiracleItem", new Action(this.GiveMiracleItem), false);
			}
			bool flag38 = !this._story.TryGetExternalFunction("ResetRaiderSites", ref externalFunction);
			if (flag38)
			{
				this._story.BindExternalFunction("ResetRaiderSites", new Action(this.ResetRaiderSites), false);
			}
			bool flag39 = !this._story.TryGetExternalFunction("StartQuest", ref externalFunction);
			if (flag39)
			{
				this._story.BindExternalFunction<string>("StartQuest", new Action<string>(this.StartQuest), false);
			}
			bool flag40 = !this._story.TryGetExternalFunction("CloseStory", ref externalFunction);
			if (flag40)
			{
				this._story.BindExternalFunction("CloseStory", new Action(this.CloseStory), false);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00030728 File Offset: 0x0002E928
		private void SetTextVariable(string variableName, string variant)
		{
			string text = "tor_inky_" + this.StringId;
			string variable = this.GetVariable(variableName);
			string text2 = variableName + "_" + variant;
			TextObject textObject;
			bool flag = !GameTexts.TryGetText(text, out textObject, text2) && (textObject == null || textObject.Value == "");
			if (flag)
			{
				textObject = new TextObject("{=!}" + variable, null);
			}
			GameTexts.SetVariable("tor_inky_" + variableName, textObject);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000307B4 File Offset: 0x0002E9B4
		private void SetPlayerSkillChance(string skillname, string skillChance)
		{
			string text = "tor_inky_Player_skill_CheckChance";
			GameTexts.SetVariable(text, skillChance);
			TextObject textObjectOfSkillId = TORTextHelper.GetTextObjectOfSkillId(skillname);
			GameTexts.SetVariable("tor_inky_skill_check_skill_name", textObjectOfSkillId);
			TextObject textObject = GameTexts.FindText("tor_inky_player_skill_check_result_template", null);
			GameTexts.SetVariable("tor_inky_player_skill_check_result_" + skillname, skillChance);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00030804 File Offset: 0x0002EA04
		private void SetPartySkillChance(string skillname, string skillChance)
		{
			string text = "tor_inky_Party_skill_CheckChance";
			GameTexts.SetVariable(text, skillChance);
			TextObject textObjectOfSkillId = TORTextHelper.GetTextObjectOfSkillId(skillname);
			GameTexts.SetVariable("tor_inky_skill_check_skill_name", textObjectOfSkillId);
			TextObject textObject = GameTexts.FindText("tor_inky_party_skill_check_result_template", null);
			GameTexts.SetVariable("tor_inky_party_skill_check_result_" + skillname, textObject.ToString());
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00030858 File Offset: 0x0002EA58
		private void SetPlayerAttributeChance(string attribute, string attributeChance)
		{
			string text = "tor_inky_Player_attribute_CheckChance";
			GameTexts.SetVariable(text, attributeChance);
			TextObject textObjectOfAttribute = TORTextHelper.GetTextObjectOfAttribute(attribute);
			GameTexts.SetVariable("tor_inky_attribute_check_attribute_name", textObjectOfAttribute);
			TextObject textObject = GameTexts.FindText("tor_inky_player_attribute_check_result_template", null);
			GameTexts.SetVariable("tor_inky_player_attribute_skill_check_result_" + attribute, textObject);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000308A8 File Offset: 0x0002EAA8
		private void SetPartyAttributeChance(string attribute, string attributeChance)
		{
			string text = "tor_inky_Party_attribute_CheckChance";
			GameTexts.SetVariable(text, attributeChance);
			TextObject textObjectOfAttribute = TORTextHelper.GetTextObjectOfAttribute(attribute);
			GameTexts.SetVariable("tor_inky_attribute_check_attribute_name", textObjectOfAttribute);
			TextObject textObject = GameTexts.FindText("tor_inky_party_attribute_check_result_template", null);
			GameTexts.SetVariable("tor_inky_party_attribute_check_result_" + attribute, textObject);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000308F5 File Offset: 0x0002EAF5
		private void StartQuest(string questPath)
		{
			TORQuestHelper.StartCareerQuest(questPath);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000308FF File Offset: 0x0002EAFF
		private void CloseStory()
		{
			InkStoryManager.CloseCurrentStory();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00030908 File Offset: 0x0002EB08
		private void ResetRaiderSites()
		{
			foreach (Settlement settlement in TORCustomSettlementCampaignBehavior.AllCustomSettlements.Where((Settlement x) => x.SettlementComponent is BaseRaiderSpawnerComponent))
			{
				BaseRaiderSpawnerComponent baseRaiderSpawnerComponent = settlement.SettlementComponent as BaseRaiderSpawnerComponent;
				baseRaiderSpawnerComponent.IsActive = true;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0003098C File Offset: 0x0002EB8C
		private void GiveMiracleItem()
		{
			bool flag = false;
			ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
			ItemRoster itemRoster = MobileParty.MainParty.ItemRoster;
			foreach (ItemObject itemObject in dominantReligion.ReligiousArtifacts)
			{
				bool flag2 = false;
				for (int i = 0; i < itemRoster.Count; i++)
				{
					ItemObject itemAtIndex = itemRoster.GetItemAtIndex(i);
					bool flag3 = itemObject.StringId == itemAtIndex.StringId;
					if (flag3)
					{
						flag2 = true;
						break;
					}
				}
				bool flag4 = flag2;
				if (!flag4)
				{
					itemRoster.Add(new ItemRosterElement(itemObject, 1, null));
					flag = true;
					break;
				}
			}
			bool flag5 = !flag;
			if (flag5)
			{
				itemRoster.Add(new ItemRosterElement(dominantReligion.ReligiousArtifacts.TakeRandom(1).FirstOrDefault<ItemObject>(), 1, null));
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00030A88 File Offset: 0x0002EC88
		private void PlayMusic(string songName)
		{
			this._currentAudio = TORAudioManager.CreateSoundInstance(songName, false, 1f);
			bool flag = this._currentAudio != null;
			if (flag)
			{
				MBMusicManager.Current.DeactivateCurrentMode();
				MBMusicManager.Current.PauseMusicManagerSystem();
				this._currentAudio.Play();
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00030AD9 File Offset: 0x0002ECD9
		private object HasEnoughGold(int amount)
		{
			return Hero.MainHero.Gold >= amount;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00030AF0 File Offset: 0x0002ECF0
		private object IsNight()
		{
			return CampaignTime.Now.IsNightTime;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00030B10 File Offset: 0x0002ED10
		private void OpenCultistLairMission(string missionName)
		{
			PartyTemplateObject @object = MBObjectManager.Instance.GetObject<PartyTemplateObject>("chaos_cultists");
			TorMissionManager.OpenQuestMission(missionName, @object, 5, delegate(bool playerVictory)
			{
				this.SetVariable("DealtWithCultists", playerVictory);
			}, false);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00030B44 File Offset: 0x0002ED44
		private void OpenInventoryAsTrade()
		{
			InventoryState inventoryState = Game.Current.GameStateManager.CreateState<InventoryState>();
			inventoryState.InventoryMode = InventoryScreenHelper.InventoryMode.Trade;
			InventoryLogic inventoryLogic = new InventoryLogic(null);
			ItemRoster itemRoster = new ItemRoster();
			IEnumerable<ItemObject> enumerable = from x in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
				where (x.HasWeaponComponent || x.HasArmorComponent) && x.StringId.StartsWith("tor_") && !x.NotMerchandise && !x.IsCraftedByPlayer && !ExtendedItemObjectManager.IsRuntimeDuplicatedItem(x)
				select x;
			IEnumerable<ItemObject> enumerable2 = from x in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
				where x.HasFoodComponent
				select x;
			IEnumerable<ItemObject> enumerable3 = enumerable.TakeRandom(20);
			IEnumerable<ItemObject> enumerable4 = enumerable2.TakeRandom(5);
			foreach (ItemObject itemObject in enumerable3)
			{
				itemRoster.Add(new ItemRosterElement(itemObject, 1, null));
			}
			foreach (ItemObject itemObject2 in enumerable4)
			{
				itemRoster.Add(new ItemRosterElement(itemObject2, MBRandom.RandomInt(1, 10), null));
			}
			IMarketData marketData = null;
			bool flag = Campaign.Current.GameMode == CampaignGameMode.Campaign;
			if (flag)
			{
				Town town = SettlementHelper.FindNearestTownToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, null);
				Settlement settlement = ((town != null) ? town.Settlement : null);
				bool flag2 = settlement != null;
				if (flag2)
				{
					marketData = settlement.Town.MarketData;
				}
			}
			if (marketData == null)
			{
				marketData = new InkFakeMarketData();
			}
			inventoryLogic.Initialize(itemRoster, PartyBase.MainParty.ItemRoster, PartyBase.MainParty.MemberRoster, true, true, CharacterObject.PlayerCharacter, InventoryScreenHelper.InventoryCategoryType.All, marketData, true, inventoryState.InventoryMode, null, null, null);
			inventoryState.InventoryLogic = inventoryLogic;
			Game.Current.GameStateManager.PushState(inventoryState, 0);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00030D30 File Offset: 0x0002EF30
		private void SetPlayerCustomTag(string tag)
		{
			Hero.MainHero.AddAttribute(tag);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00030D3E File Offset: 0x0002EF3E
		private object GetPlayerHasCustomTag(string tag)
		{
			return Hero.MainHero.HasAttribute(tag);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00030D50 File Offset: 0x0002EF50
		private void OpenDuelMission()
		{
			TorMissionManager.OpenDuelMission(delegate(bool playerVictory)
			{
				this.SetVariable("PlayerWin", playerVictory);
			}, null, "TOR_duel_001", true);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00030D6C File Offset: 0x0002EF6C
		private void MakePartyDisorganized()
		{
			MobileParty.MainParty.SetDisorganized(true);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00030D7A File Offset: 0x0002EF7A
		private object GetTotalPartyMemberCount()
		{
			return MobileParty.MainParty.MemberRoster.TotalManCount;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00030D90 File Offset: 0x0002EF90
		private object GetTotalPartyWoundedCount()
		{
			return MobileParty.MainParty.MemberRoster.TotalWounded;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00030DA8 File Offset: 0x0002EFA8
		private void HealPartyToFull()
		{
			TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
			for (int i = 0; i < memberRoster.Count; i++)
			{
				CharacterObject characterAtIndex = memberRoster.GetCharacterAtIndex(i);
				bool flag = characterAtIndex.IsHero && characterAtIndex.HeroObject != null;
				if (flag)
				{
					characterAtIndex.HeroObject.HitPoints = characterAtIndex.HeroObject.MaxHitPoints;
				}
				else
				{
					bool isRegular = characterAtIndex.IsRegular;
					if (isRegular)
					{
						int elementWoundedNumber = memberRoster.GetElementWoundedNumber(i);
						bool flag2 = elementWoundedNumber > 0;
						if (flag2)
						{
							memberRoster.AddToCountsAtIndex(i, 0, -elementWoundedNumber, 0, true);
						}
					}
				}
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00030E4C File Offset: 0x0002F04C
		private object GetPartyAttributeValue(string attributeName)
		{
			CharacterAttribute @object = MBObjectManager.Instance.GetObject<CharacterAttribute>(attributeName.ToLowerInvariant());
			bool flag = @object != null;
			object obj;
			if (flag)
			{
				obj = (float)MobileParty.MainParty.GetHighestAttributeValue(@object);
			}
			else
			{
				obj = 0f;
			}
			return obj;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00030E98 File Offset: 0x0002F098
		private object GetPlayerAttributeValue(string attributeName)
		{
			CharacterAttribute @object = MBObjectManager.Instance.GetObject<CharacterAttribute>(attributeName.ToLowerInvariant());
			bool flag = @object != null;
			object obj;
			if (flag)
			{
				obj = (float)Hero.MainHero.GetAttributeValue(@object);
			}
			else
			{
				obj = 0f;
			}
			return obj;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00030EE4 File Offset: 0x0002F0E4
		private object GetRandomNotableFromSpecificSettlement(string settlementName)
		{
			Settlement settlement = Settlement.FindFirst((Settlement x) => x.Name.ToString() == settlementName);
			bool flag = settlement == null;
			object obj;
			if (flag)
			{
				obj = "ERROR: settlement with given name does not exist.";
			}
			else
			{
				bool flag2 = settlement.Notables != null && settlement.Notables.Count > 0;
				if (flag2)
				{
					obj = settlement.Notables.GetRandomElementInefficiently<Hero>().Name.ToString();
				}
				else
				{
					obj = "ERROR: settlement does not have any notables";
				}
			}
			return obj;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00030F64 File Offset: 0x0002F164
		private void AddTraitInfluence(string traitname, int amount)
		{
			TraitObject @object = MBObjectManager.Instance.GetObject<TraitObject>((TraitObject x) => x.StringId == traitname);
			bool flag = @object == null;
			if (flag)
			{
				TORCommon.Say(string.Format("ERROR, trait with id: {0} does not exist!", @object));
			}
			else
			{
				TraitLevelingHelper.OnIncidentResolved(@object, amount);
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00030FBC File Offset: 0x0002F1BC
		private void ChangeRelations(string heroName, int amount)
		{
			Hero hero = Hero.FindFirst((Hero x) => x.Name.ToString() == heroName);
			bool flag = hero == null;
			if (flag)
			{
				TORCommon.Say(string.Format("ERROR, hero with name: {0} does not exist!", hero));
			}
			else
			{
				ChangeRelationAction.ApplyPlayerRelation(hero, amount, true, true);
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00031014 File Offset: 0x0002F214
		private void GiveItem(string itemId, int amount)
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(itemId);
			bool flag = @object == null;
			if (flag)
			{
				TORCommon.Say(string.Format("ERROR, item with ID: {0} does not exist!", @object));
			}
			else
			{
				MobileParty.MainParty.Party.ItemRoster.AddToCounts(@object, amount);
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00031064 File Offset: 0x0002F264
		private void ChangePartyTroopCount(string troopId, int count)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(troopId);
			int partySizeLimit = MobileParty.MainParty.Party.PartySizeLimit;
			int count2 = MobileParty.MainParty.MemberRoster.Count;
			bool flag = @object == null;
			if (flag)
			{
				TORCommon.Say(string.Format("ERROR, troop with ID: {0} does not exist!", troopId));
			}
			else
			{
				bool flag2 = partySizeLimit >= count2 + count;
				if (flag2)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(@object, count, false, 0, 0, true, -1);
				}
				else
				{
					TORCommon.Say("ERROR, Party maximum size exceeded.");
				}
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000310F0 File Offset: 0x0002F2F0
		private object GetRandomNotableFromNearestSettlement(string settlementType)
		{
			Settlement settlement = null;
			bool flag = settlementType.ToLowerInvariant() == "town";
			if (flag)
			{
				settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 50f, (Settlement x) => x.IsTown);
			}
			else
			{
				bool flag2 = settlementType.ToLowerInvariant() == "village";
				if (flag2)
				{
					settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 50f, (Settlement x) => x.IsVillage);
				}
			}
			bool flag3 = settlement != null && settlement.Notables != null && settlement.Notables.Count > 0;
			object obj;
			if (flag3)
			{
				obj = settlement.Notables.GetRandomElementInefficiently<Hero>().Name.ToString();
			}
			else
			{
				obj = "ERROR: invalid settlement type";
			}
			return obj;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000311D0 File Offset: 0x0002F3D0
		private object GetNearestSettlement(string settlementType)
		{
			Settlement settlement = null;
			bool flag = settlementType.ToLowerInvariant() == "town";
			if (flag)
			{
				settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 150f, (Settlement x) => x.IsTown);
			}
			else
			{
				bool flag2 = settlementType.ToLowerInvariant() == "village";
				if (flag2)
				{
					settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 150f, (Settlement x) => x.IsVillage);
				}
				else
				{
					bool flag3 = settlementType.ToLowerInvariant() == "castle";
					if (flag3)
					{
						settlement = TORCommon.FindNearestSettlement(MobileParty.MainParty, 150f, (Settlement x) => x.IsCastle);
					}
				}
			}
			bool flag4 = settlement != null;
			object obj;
			if (flag4)
			{
				obj = settlement.Name.ToString();
			}
			else
			{
				obj = "ERROR: invalid settlement type";
			}
			return obj;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000312DC File Offset: 0x0002F4DC
		private object PartyHasVampire(bool playeronly)
		{
			return playeronly ? Hero.MainHero.IsVampire() : MobileParty.MainParty.HasVampire();
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0003130C File Offset: 0x0002F50C
		private object PartyHasNecromancer(bool playeronly)
		{
			return playeronly ? Hero.MainHero.IsNecromancer() : MobileParty.MainParty.HasNecromancer();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0003133C File Offset: 0x0002F53C
		private object PartyHasSpellcaster(bool playeronly)
		{
			return playeronly ? Hero.MainHero.IsSpellCaster() : MobileParty.MainParty.HasSpellcaster();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0003136C File Offset: 0x0002F56C
		private object DoesPartyKnowSchoolOfMagic(bool playeronly, string lorename)
		{
			return playeronly ? Hero.MainHero.HasKnownLore(lorename) : MobileParty.MainParty.HasKnownLore(lorename);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000313A0 File Offset: 0x0002F5A0
		private object GetPlayerPersonalityTraitValue(string traitname)
		{
			TraitObject traitObject = DefaultTraits.Personality.FirstOrDefault((TraitObject x) => x.StringId == traitname);
			bool flag = traitObject != null;
			object obj;
			if (flag)
			{
				obj = Hero.MainHero.GetTraitLevel(traitObject);
			}
			else
			{
				obj = 0;
			}
			return obj;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000313F8 File Offset: 0x0002F5F8
		private object GetPlayerSkillValue(string skillname)
		{
			SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillname);
			bool flag = skillObject != null;
			object obj;
			if (flag)
			{
				obj = (float)Hero.MainHero.GetSkillValue(skillObject);
			}
			else
			{
				obj = 0f;
			}
			return obj;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00031454 File Offset: 0x0002F654
		private object GetPartySkillValue(string skillname)
		{
			SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillname);
			bool flag = skillObject != null;
			object obj;
			if (flag)
			{
				obj = (float)MobileParty.MainParty.GetHighestSkillValue(skillObject);
			}
			else
			{
				obj = 0f;
			}
			return obj;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000314B0 File Offset: 0x0002F6B0
		private void GiveSkillExperience(string skillname, int amount)
		{
			SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillname);
			bool flag = skillObject != null;
			if (flag)
			{
				Hero.MainHero.AddSkillXp(skillObject, (float)amount);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000314F8 File Offset: 0x0002F6F8
		public string getChoiceText(Choice choice)
		{
			string text = "";
			string pathExitID = this.GetPathExitID(choice.targetPath);
			string text2 = choice.targetPath.ToString().Split(new char[] { '.' }).FirstOrDefault<string>() + "_c" + pathExitID;
			string text3 = string.Concat(new string[] { "{=tor_inky_", this.StringId, "_", text2, "}" });
			text3 = text3.ToLowerInvariant();
			string text4 = new TextObject(text3, null).ToString();
			bool flag = !text4.IsEmpty<char>();
			if (flag)
			{
				text = text4;
			}
			bool flag2 = text.IsEmpty<char>();
			if (flag2)
			{
				text = choice.text;
			}
			return text;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000315BC File Offset: 0x0002F7BC
		private string GetPathExitID(Path path)
		{
			string text = path.ToString().Split(new char[] { '.' }).FirstOrDefault((string x) => x.StartsWith("c-"));
			return (text != null) ? text.Replace("c-", "") : null;
		}

		// Token: 0x0400029A RID: 666
		private Story _story;

		// Token: 0x0400029B RID: 667
		private List<string> _currentTags;

		// Token: 0x0400029C RID: 668
		public string Title;

		// Token: 0x0400029D RID: 669
		public readonly CustomEventFrequency Frequency;

		// Token: 0x0400029E RID: 670
		public readonly bool IsDevelopmentVersion;

		// Token: 0x0400029F RID: 671
		public readonly string StringId;

		// Token: 0x040002A0 RID: 672
		public readonly int Cooldown;

		// Token: 0x040002A1 RID: 673
		private CachedSoundInstance _currentAudio;
	}
}
