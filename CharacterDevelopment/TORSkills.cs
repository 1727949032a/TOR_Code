using System;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x02000132 RID: 306
	public class TORSkills
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x000423DD File Offset: 0x000405DD
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x000423E4 File Offset: 0x000405E4
		public static TORSkills Instance { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x000423EC File Offset: 0x000405EC
		public static SkillObject Faith
		{
			get
			{
				return TORSkills.Instance._faith;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000423F8 File Offset: 0x000405F8
		public static SkillObject GunPowder
		{
			get
			{
				return TORSkills.Instance._gunPowder;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00042404 File Offset: 0x00040604
		public static SkillObject Spellcraft
		{
			get
			{
				return TORSkills.Instance._spellCraft;
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00042410 File Offset: 0x00040610
		public TORSkills()
		{
			TORSkills.Instance = this;
			this._faith = Game.Current.ObjectManager.RegisterPresumedObject<SkillObject>(new SkillObject("Faith"));
			this._gunPowder = Game.Current.ObjectManager.RegisterPresumedObject<SkillObject>(new SkillObject("Gunpowder"));
			this._spellCraft = Game.Current.ObjectManager.RegisterPresumedObject<SkillObject>(new SkillObject("Spellcraft"));
			this._faith.Initialize(TORTextHelper.GetTextObject("tor_skill_faith", "Faith", false), TORTextHelper.GetTextObject("tor_skill_faith_description", "Faith signifies your beliefs and your conviction in your chosen religion.", false), new CharacterAttribute[] { TORAttributes.Discipline });
			this._gunPowder.Initialize(TORTextHelper.GetTextObject("tor_skill_gunpowder", "Gunpowder", false), TORTextHelper.GetTextObject("tor_skill_gunpowder_description", "Gunpowder skill governs your ability to handle firearms and artillery.", false), new CharacterAttribute[] { TORAttributes.Discipline });
			this._spellCraft.Initialize(TORTextHelper.GetTextObject("tor_skill_spellcraft", "Spellcraft", false), TORTextHelper.GetTextObject("tor_skill_spellcraft_description", "Spellcraft is your ability to use magic.", false), new CharacterAttribute[] { TORAttributes.Discipline });
		}

		// Token: 0x04000402 RID: 1026
		private SkillObject _faith;

		// Token: 0x04000403 RID: 1027
		private SkillObject _gunPowder;

		// Token: 0x04000404 RID: 1028
		private SkillObject _spellCraft;
	}
}
