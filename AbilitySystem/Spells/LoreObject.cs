using System;
using System.Collections.Generic;
using System.Linq;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem.Spells
{
	// Token: 0x020002F6 RID: 758
	public class LoreObject
	{
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x000D73A8 File Offset: 0x000D55A8
		// (set) Token: 0x060019AA RID: 6570 RVA: 0x000D73B0 File Offset: 0x000D55B0
		public string ID { get; private set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x000D73B9 File Offset: 0x000D55B9
		// (set) Token: 0x060019AC RID: 6572 RVA: 0x000D73C1 File Offset: 0x000D55C1
		public string Name { get; private set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x000D73CA File Offset: 0x000D55CA
		// (set) Token: 0x060019AE RID: 6574 RVA: 0x000D73D2 File Offset: 0x000D55D2
		public string SpriteName { get; private set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x000D73DB File Offset: 0x000D55DB
		// (set) Token: 0x060019B0 RID: 6576 RVA: 0x000D73E3 File Offset: 0x000D55E3
		public bool IsRestrictedToVampires { get; private set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x000D73EC File Offset: 0x000D55EC
		// (set) Token: 0x060019B2 RID: 6578 RVA: 0x000D73F4 File Offset: 0x000D55F4
		public List<string> DisabledForCultures { get; private set; } = new List<string>();

		// Token: 0x060019B3 RID: 6579 RVA: 0x000D7400 File Offset: 0x000D5600
		private LoreObject(string id, string name, string spritename, List<string> cultureIds, bool restricted = false)
		{
			this.ID = id;
			this.Name = name;
			this.SpriteName = spritename;
			this.IsRestrictedToVampires = restricted;
			foreach (string text in cultureIds)
			{
				bool flag = text != "none" || text != string.Empty;
				if (flag)
				{
					this.DisabledForCultures.Add(text);
				}
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x000D74B0 File Offset: 0x000D56B0
		public static List<LoreObject> GetAll()
		{
			bool flag = LoreObject._lores.Count == 0;
			if (flag)
			{
				LoreObject._lores.Add("MinorMagic", new LoreObject("MinorMagic", "Minor Magic", "minormagic_symbol", new List<string> { "battania", "eonir", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfFire", new LoreObject("LoreOfFire", "Lore of Fire", "firemagic_symbol", new List<string> { "khuzait", "vlandia", "mousillon", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfLight", new LoreObject("LoreOfLight", "Lore of Light", "lightmagic_symbol", new List<string> { "khuzait", "vlandia", "mousillon", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfHeavens", new LoreObject("LoreOfHeavens", "Lore of Heavens", "celestial_symbol", new List<string> { "khuzait", "vlandia", "mousillon", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfLife", new LoreObject("LoreOfLife", "Lore of Life", "lifemagic_symbol", new List<string> { "khuzait", "mousillon", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfMetal", new LoreObject("LoreOfMetal", "Lore of Metal", "metalmagic_symbol", new List<string> { "khuzait", "mousillon", "vlandia", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfBeasts", new LoreObject("LoreOfBeasts", "Lore of Beasts", "beastmagic_symbol", new List<string> { "khuzait", "mousillon", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("LoreOfDeath", new LoreObject("LoreOfDeath", "Lore of Death", "deathmagic_symbol", new List<string>(TORConstants.Cultures.All.Where((string x) => x != "empire" && x != "battania" && x != "eonir" && x != "khuzait" && x != "mousillon").ToList<string>()), false));
				LoreObject._lores.Add("HighMagic", new LoreObject("HighMagic", "High Magic", "highmagic_symbol", new List<string> { "empire", "vlandia", "mousillon", "khuzait", "battania", "sturgia", "aserai" }, true));
				LoreObject._lores.Add("DarkMagic", new LoreObject("DarkMagic", "Dark Magic", "darkmagic_symbol", new List<string> { "empire", "vlandia", "battania", "sturgia", "aserai" }, true));
				LoreObject._lores.Add("Necromancy", new LoreObject("Necromancy", "Necromancy", "necromancy_symbol", new List<string> { "empire", "vlandia", "battania", "eonir", "sturgia", "aserai" }, false));
				LoreObject._lores.Add("RuneMagic", new LoreObject("RuneMagic", "Rune Magic", "runemagic_symbol", new List<string>(TORConstants.Cultures.All.Where((string x) => x != "sturgia").ToList<string>()), false));
				LoreObject._lores.Add("BigWaaagh", new LoreObject("BigWaaagh", "Big Waaagh!", "bigwaagh_symbol", new List<string>(TORConstants.Cultures.All.Where((string x) => x != "aserai").ToList<string>()), false));
			}
			return LoreObject._lores.Values.ToList<LoreObject>();
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x000D79EC File Offset: 0x000D5BEC
		public static LoreObject GetLore(string id)
		{
			List<LoreObject> all = LoreObject.GetAll();
			return all.FirstOrDefault((LoreObject lo) => lo.ID == id);
		}

		// Token: 0x04000DDA RID: 3546
		private static Dictionary<string, LoreObject> _lores = new Dictionary<string, LoreObject>();
	}
}
