using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D4 RID: 724
	public class AbilityFactory
	{
		// Token: 0x06001803 RID: 6147 RVA: 0x000D0AC8 File Offset: 0x000CECC8
		public static List<string> GetAllSpellNamesAsList()
		{
			List<string> list = new List<string>();
			IEnumerable<KeyValuePair<string, AbilityTemplate>> enumerable = from x in AbilityFactory._templates.Distinct<KeyValuePair<string, AbilityTemplate>>()
				where x.Value.AbilityType == AbilityType.Spell
				select x;
			foreach (KeyValuePair<string, AbilityTemplate> keyValuePair in enumerable)
			{
				list.Add(keyValuePair.Value.StringID);
			}
			return list;
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000D0B60 File Offset: 0x000CED60
		public static List<AbilityTemplate> GetAllTemplates()
		{
			List<AbilityTemplate> list = new List<AbilityTemplate>();
			foreach (AbilityTemplate abilityTemplate in AbilityFactory._templates.Values)
			{
				list.Add(abilityTemplate);
			}
			return list;
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000D0BC8 File Offset: 0x000CEDC8
		public static AbilityTemplate GetTemplate(string id)
		{
			AbilityTemplate abilityTemplate;
			return AbilityFactory._templates.TryGetValue(id, out abilityTemplate) ? abilityTemplate : null;
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x000D0BF0 File Offset: 0x000CEDF0
		public static void LoadTemplates()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<AbilityTemplate>), new XmlRootAttribute("AbilityTemplates"));
			string text = TORPaths.TORCoreModuleExtendedDataPath + AbilityFactory._filename;
			bool flag = File.Exists(text);
			if (flag)
			{
				List<AbilityTemplate> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<AbilityTemplate>;
				foreach (AbilityTemplate abilityTemplate in list)
				{
					AbilityFactory._templates.Add(abilityTemplate.StringID, abilityTemplate);
				}
			}
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000D0C9C File Offset: 0x000CEE9C
		public static Ability CreateNew(string id, Agent caster)
		{
			Ability ability = null;
			bool flag = AbilityFactory._templates.ContainsKey(id);
			if (flag)
			{
				ability = AbilityFactory.InitializeAbility(AbilityFactory._templates[id], caster);
			}
			return ability;
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000D0CD4 File Offset: 0x000CEED4
		private static Ability InitializeAbility(AbilityTemplate template, Agent caster)
		{
			Ability ability = null;
			bool flag = template.AbilityType == AbilityType.Spell;
			if (flag)
			{
				ability = new Spell(template);
			}
			else
			{
				bool flag2 = template.AbilityType == AbilityType.Prayer;
				if (flag2)
				{
					ability = new Prayer(template);
				}
				else
				{
					bool flag3 = template.AbilityType == AbilityType.CareerAbility;
					if (flag3)
					{
						ability = new CareerAbility(template, caster);
					}
					else
					{
						bool flag4 = template.AbilityType == AbilityType.ItemBound;
						if (flag4)
						{
							ability = new ItemBoundAbility(template);
						}
					}
				}
			}
			return ability;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000D0D4C File Offset: 0x000CEF4C
		public static AbilityCrosshair InitializeCrosshair(AbilityTemplate template)
		{
			AbilityCrosshair abilityCrosshair = null;
			switch (template.CrosshairType)
			{
			case CrosshairType.Self:
				abilityCrosshair = new SelfCrosshair(template);
				break;
			case CrosshairType.Missile:
				abilityCrosshair = new MissileCrosshair(template);
				break;
			case CrosshairType.SingleTarget:
				abilityCrosshair = new SingleTargetCrosshair(template);
				break;
			case CrosshairType.TargetedAOE:
				abilityCrosshair = new TargetedAOECrosshair(template);
				break;
			case CrosshairType.Wind:
				abilityCrosshair = new WindCrosshair(template);
				break;
			case CrosshairType.Pointer:
				abilityCrosshair = new Pointer(template);
				break;
			}
			return abilityCrosshair;
		}

		// Token: 0x04000CCF RID: 3279
		private static Dictionary<string, AbilityTemplate> _templates = new Dictionary<string, AbilityTemplate>();

		// Token: 0x04000CD0 RID: 3280
		private static string _filename = "tor_abilitytemplates.xml";
	}
}
