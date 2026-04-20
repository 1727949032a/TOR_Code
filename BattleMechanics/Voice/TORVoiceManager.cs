using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Voice
{
	// Token: 0x02000288 RID: 648
	public class TORVoiceManager
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000BF33B File Offset: 0x000BD53B
		public static TORVoiceManager Instance
		{
			get
			{
				TORVoiceManager torvoiceManager;
				if ((torvoiceManager = TORVoiceManager._instance) == null)
				{
					torvoiceManager = (TORVoiceManager._instance = new TORVoiceManager());
				}
				return torvoiceManager;
			}
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x000BF351 File Offset: 0x000BD551
		private TORVoiceManager()
		{
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x000BF37B File Offset: 0x000BD57B
		public static void Initialize()
		{
			TORVoiceManager.Instance.LoadVoiceDefinitions();
			TORCommon.Log(string.Format("VoiceManager initialized. Loaded {0} voice definitions.", TORVoiceManager.Instance._voiceDefinitions.Count), LogLevel.Info);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x000BF3B4 File Offset: 0x000BD5B4
		public string GetVoiceToPlay(Agent agent, SkinVoiceManager.SkinVoiceType voiceType)
		{
			BasicCharacterObject character;
			bool flag;
			if (agent.Character != null)
			{
				character = agent.Character;
				flag = character != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				string text = TaleWorlds.Core.FaceGen.GetRaceNames()[character.Race];
				if (!true)
				{
				}
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				string text2;
				if (num <= 1442723309U)
				{
					if (num <= 936399230U)
					{
						if (num <= 304690430U)
						{
							if (num != 196508721U)
							{
								if (num == 304690430U)
								{
									if (text == "ungor")
									{
										text2 = "beastmen_01";
										goto IL_0387;
									}
								}
							}
							else if (text == "medium_humanoid_monster")
							{
								text2 = "beastmen_01";
								goto IL_0387;
							}
						}
						else if (num != 891715809U)
						{
							if (num == 936399230U)
							{
								if (text == "goblin")
								{
									text2 = "orc_male_01";
									goto IL_0387;
								}
							}
						}
						else if (text == "necrarch")
						{
							text2 = "vampire_male_01";
							goto IL_0387;
						}
					}
					else if (num <= 1080223798U)
					{
						if (num != 985320452U)
						{
							if (num == 1080223798U)
							{
								if (text == "chaos_ud_cultist")
								{
									text2 = "empire_male_01";
									goto IL_0387;
								}
							}
						}
						else if (text == "marauder")
						{
							text2 = "empire_male_01";
							goto IL_0387;
						}
					}
					else if (num != 1377545915U)
					{
						if (num == 1442723309U)
						{
							if (text == "vampire")
							{
								text2 = "vampire_male_01";
								goto IL_0387;
							}
						}
					}
					else if (text == "gor")
					{
						text2 = "beastmen_01";
						goto IL_0387;
					}
				}
				else if (num <= 1861216923U)
				{
					if (num <= 1633970086U)
					{
						if (num != 1485326630U)
						{
							if (num == 1633970086U)
							{
								if (text == "wraith")
								{
									text2 = "skeleton_01";
									goto IL_0387;
								}
							}
						}
						else if (text == "elf")
						{
							text2 = "elf_male_01";
							goto IL_0387;
						}
					}
					else if (num != 1805259059U)
					{
						if (num == 1861216923U)
						{
							if (text == "dwarf")
							{
								text2 = "empire_male_01";
								goto IL_0387;
							}
						}
					}
					else if (text == "large_humanoid_monster")
					{
						text2 = "tree_spirit_01";
						goto IL_0387;
					}
				}
				else if (num <= 2686318245U)
				{
					if (num != 1900915322U)
					{
						if (num == 2686318245U)
						{
							if (text == "orc")
							{
								text2 = "orc_male_01";
								goto IL_0387;
							}
						}
					}
					else if (text == "human")
					{
						text2 = "empire_male_01";
						goto IL_0387;
					}
				}
				else if (num != 2868053055U)
				{
					if (num != 2974586734U)
					{
						if (num == 3062501564U)
						{
							if (text == "troll")
							{
								text2 = "beastmen_01";
								goto IL_0387;
							}
						}
					}
					else if (text == "skeleton")
					{
						text2 = "skeleton_01";
						goto IL_0387;
					}
				}
				else if (text == "spirit_host")
				{
					text2 = "skeleton_01";
					goto IL_0387;
				}
				text2 = "empire_male_01";
				IL_0387:
				if (!true)
				{
				}
				string text3 = text2;
				bool flag3 = character.Culture.StringId == "vlandia";
				if (flag3)
				{
					text3 = "bretonnia_male_01";
				}
				VoiceDefinition voiceDefinition;
				bool flag4 = this._voiceDefinitions.TryGetValue(text3, out voiceDefinition);
				if (flag4)
				{
					string soundPathForVoiceType = voiceDefinition.GetSoundPathForVoiceType(voiceType.TypeID);
					bool flag5 = !string.IsNullOrEmpty(soundPathForVoiceType);
					if (flag5)
					{
						return soundPathForVoiceType;
					}
				}
			}
			return "event:/voice/combat/male/01/grunt";
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x000BF7BC File Offset: 0x000BD9BC
		private void LoadVoiceDefinitions()
		{
			bool flag = !File.Exists(this._voiceDefPath);
			if (flag)
			{
				TORCommon.Log("VoiceManager: Voice definitions file not found at " + this._voiceDefPath, LogLevel.Error);
			}
			else
			{
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(this._voiceDefPath);
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//voice_definition");
					bool flag2 = xmlNodeList == null;
					if (!flag2)
					{
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							VoiceDefinition voiceDefinition = this.ParseVoiceDefinitionNode(xmlNode);
							bool flag3 = voiceDefinition != null;
							if (flag3)
							{
								this._voiceDefinitions[voiceDefinition.Name] = voiceDefinition;
							}
						}
					}
				}
				catch (Exception ex)
				{
					TORCommon.Log("VoiceManager: Error loading voice definitions: " + ex.Message, LogLevel.Error);
				}
			}
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x000BF8D4 File Offset: 0x000BDAD4
		private VoiceDefinition ParseVoiceDefinitionNode(XmlNode node)
		{
			XmlAttributeCollection attributes = node.Attributes;
			XmlAttribute xmlAttribute = ((attributes != null) ? attributes["name"] : null);
			bool flag = xmlAttribute == null;
			VoiceDefinition voiceDefinition;
			if (flag)
			{
				voiceDefinition = null;
			}
			else
			{
				VoiceDefinition voiceDefinition2 = new VoiceDefinition
				{
					Name = xmlAttribute.Value
				};
				XmlNodeList xmlNodeList = node.SelectNodes("voice");
				bool flag2 = xmlNodeList != null;
				if (flag2)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttributeCollection attributes2 = xmlNode.Attributes;
						XmlAttribute xmlAttribute2 = ((attributes2 != null) ? attributes2["type"] : null);
						XmlAttributeCollection attributes3 = xmlNode.Attributes;
						XmlAttribute xmlAttribute3 = ((attributes3 != null) ? attributes3["path"] : null);
						bool flag3 = xmlAttribute2 != null && xmlAttribute3 != null;
						if (flag3)
						{
							voiceDefinition2.VoiceTypeToSoundPath[xmlAttribute2.Value] = xmlAttribute3.Value;
						}
					}
				}
				voiceDefinition = voiceDefinition2;
			}
			return voiceDefinition;
		}

		// Token: 0x04000B95 RID: 2965
		private static TORVoiceManager _instance;

		// Token: 0x04000B96 RID: 2966
		private readonly Dictionary<string, VoiceDefinition> _voiceDefinitions = new Dictionary<string, VoiceDefinition>();

		// Token: 0x04000B97 RID: 2967
		private readonly string _voiceDefPath = TORPaths.TORArmoryModuleDataPath + "tor_voice_definitions.xml";
	}
}
