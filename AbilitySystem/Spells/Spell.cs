using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.AbilitySystem.Spells
{
	// Token: 0x020002F7 RID: 759
	public class Spell : Ability
	{
		// Token: 0x060019B7 RID: 6583 RVA: 0x000D7A2F File Offset: 0x000D5C2F
		public Spell(AbilityTemplate template)
			: base(template)
		{
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000D7A3C File Offset: 0x000D5C3C
		public override bool IsDisabled(Agent casterAgent, out TextObject disabledReason)
		{
			Hero hero = ((casterAgent != null) ? casterAgent.GetHero() : null);
			bool flag = hero != null && hero.GetExtendedInfo() != null;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo.GetCustomResourceValue("WindsOfMagic") < (float)hero.GetEffectiveWindsCostForSpell(this);
				if (flag2)
				{
					disabledReason = TORTextHelper.GetTextObject("tor_spell_not_enough_wom", "Not enough winds of magic", false);
					return true;
				}
			}
			return base.IsDisabled(casterAgent, out disabledReason);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000D7AB4 File Offset: 0x000D5CB4
		protected override void DoCast(Agent casterAgent)
		{
			base.DoCast(casterAgent);
			Hero hero = casterAgent.GetHero();
			bool flag = hero != null && hero.GetExtendedInfo() != null;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				int effectiveWindsCostForSpell = hero.GetEffectiveWindsCostForSpell(this);
				extendedInfo.AddCustomResource("WindsOfMagic", (float)(-(float)effectiveWindsCostForSpell));
				bool flag2 = base.Template.StringID == "GazeUvMork" && hero.HasAttribute("FreeGazeUvMorkNextCast");
				if (flag2)
				{
					hero.RemoveAttribute("FreeGazeUvMorkNextCast");
				}
			}
		}
	}
}
