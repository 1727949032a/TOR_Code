using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x0200012E RID: 302
	public class TORCharacterTraits
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00040CA6 File Offset: 0x0003EEA6
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x00040CAD File Offset: 0x0003EEAD
		public static TORCharacterTraits Instance { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00040CB5 File Offset: 0x0003EEB5
		public static TraitObject SpellCasterSkills
		{
			get
			{
				return TORCharacterTraits.Instance._spellCasterSkills;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00040CC1 File Offset: 0x0003EEC1
		public static TraitObject ShallyaDevoted
		{
			get
			{
				return TORCharacterTraits.Instance._shallyaDevoted;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00040CCD File Offset: 0x0003EECD
		public static TraitObject SigmarDevoted
		{
			get
			{
				return TORCharacterTraits.Instance._sigmarDevoted;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00040CD9 File Offset: 0x0003EED9
		public static TraitObject LadyDevoted
		{
			get
			{
				return TORCharacterTraits.Instance._ladyDevoted;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00040CE5 File Offset: 0x0003EEE5
		public static TraitObject UlricDevoted
		{
			get
			{
				return TORCharacterTraits.Instance._ulricDevoted;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00040CF1 File Offset: 0x0003EEF1
		public static TraitObject NagashCorrupted
		{
			get
			{
				return TORCharacterTraits.Instance._ulricDevoted;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00040CFD File Offset: 0x0003EEFD
		public static TraitObject Gunner
		{
			get
			{
				return TORCharacterTraits.Instance._gunner;
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00040D0C File Offset: 0x0003EF0C
		public TORCharacterTraits()
		{
			TORCharacterTraits.Instance = this;
			this._spellCasterSkills = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("SpellCasterSkills"));
			this._shallyaDevoted = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("ShallyaDevoted"));
			this._ulricDevoted = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("UlricDevoted"));
			this._sigmarDevoted = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("SigmarDevoted"));
			this._ladyDevoted = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("LadyDevoted"));
			this._gunner = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("Gunner"));
			this._nagashCorrupted = Game.Current.ObjectManager.RegisterPresumedObject<TraitObject>(new TraitObject("NagashCorrupted"));
			this._spellCasterSkills.Initialize(TORTextHelper.GetTextObject("tor_spellcaster_trait_name", "Spellcaster", false), TORTextHelper.GetTextObject("tor_spellcaster_trait_description", "Spellcaster Description", false), true, 0, 10);
			this._shallyaDevoted.Initialize(TORTextHelper.GetTextObject("tor_shallyadevoted_trait_name", "Shallya Devoted", false), TORTextHelper.GetTextObject("tor_shallyadevoted_trait_description", "Devoted priest to Shallya", false), true, 0, 10);
			this._sigmarDevoted.Initialize(TORTextHelper.GetTextObject("tor_sigmardevoted_trait_name", "Sigmar Devoted", false), TORTextHelper.GetTextObject("tor_sigmardevoted_trait_description", "Devoted priest to Sigmar", false), true, 0, 10);
			this._ladyDevoted.Initialize(TORTextHelper.GetTextObject("tor_ladydevoted_trait_name", "Lady Devoted", false), TORTextHelper.GetTextObject("tor_ladydevoted_trait_description", "Devoted priestess to the Lady", false), true, 0, 10);
			this._ulricDevoted.Initialize(TORTextHelper.GetTextObject("tor_ulricdevoted_trait_name", "Ulric Devoted", false), TORTextHelper.GetTextObject("tor_ulricdevoted_trait_description", "Devoted priest to Ulric", false), true, 0, 10);
			this._nagashCorrupted.Initialize(TORTextHelper.GetTextObject("tor_nagashcorrupted_trait_name", "Nagash Corrupted", false), TORTextHelper.GetTextObject("tor_nagashcorrupted_trait_description", "This mind has been corrupted by the curse of nagash", false), true, 0, 10);
			this._gunner.Initialize(TORTextHelper.GetTextObject("tor_gunner_trait_name", "Gunner", false), TORTextHelper.GetTextObject("tor_gunner_trait_description", "Expert of Blackpowder weapons", false), true, 0, 10);
		}

		// Token: 0x040003C8 RID: 968
		private TraitObject _spellCasterSkills;

		// Token: 0x040003C9 RID: 969
		private TraitObject _shallyaDevoted;

		// Token: 0x040003CA RID: 970
		private TraitObject _ulricDevoted;

		// Token: 0x040003CB RID: 971
		private TraitObject _nagashCorrupted;

		// Token: 0x040003CC RID: 972
		private TraitObject _sigmarDevoted;

		// Token: 0x040003CD RID: 973
		private TraitObject _ladyDevoted;

		// Token: 0x040003CE RID: 974
		private TraitObject _gunner;
	}
}
