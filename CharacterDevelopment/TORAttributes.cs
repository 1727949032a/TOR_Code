using System;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x02000129 RID: 297
	public class TORAttributes
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0003C75B File Offset: 0x0003A95B
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x0003C762 File Offset: 0x0003A962
		public static TORAttributes Instance { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0003C76A File Offset: 0x0003A96A
		public static CharacterAttribute Discipline
		{
			get
			{
				return TORAttributes.Instance._discipline;
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0003C778 File Offset: 0x0003A978
		public TORAttributes()
		{
			TORAttributes.Instance = this;
			this._discipline = Game.Current.ObjectManager.RegisterPresumedObject<CharacterAttribute>(new CharacterAttribute("discipline"));
			this._discipline.Initialize(TORTextHelper.GetTextObject("tor_attribute_discipline", "Discipline", false), TORTextHelper.GetTextObject("tor_attribute_discipline_description", "Discipline represents mental fortitude and self-control.", false), TORTextHelper.GetTextObject("tor_attribute_discipline_abbreviation", "DIS", false));
		}

		// Token: 0x04000311 RID: 785
		private CharacterAttribute _discipline;
	}
}
