using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Utilities
{
	// Token: 0x02000046 RID: 70
	public static class TORDamageDisplay
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00006A84 File Offset: 0x00004C84
		public static void DisplayAggregateSpellDamage(DamageType damageType, int totalDamage, int agentsAffected, int agentsKilled, string spellName = null)
		{
			Color damageTypeColor = TORDamageDisplay.GetDamageTypeColor(damageType);
			string damageTypeIcon = TORDamageDisplay.GetDamageTypeIcon(damageType);
			TextObject textObject = (string.IsNullOrEmpty(spellName) ? TORTextHelper.GetTextObject("tor_damage_display_spell", "Spell", false) : new TextObject(spellName, null));
			TextObject damageTypeTextObject = TORDamageDisplay.GetDamageTypeTextObject(damageType);
			TextObject targetTextObject = TORDamageDisplay.GetTargetTextObject(agentsAffected);
			bool flag = agentsKilled > 0;
			TextObject textObject2;
			if (flag)
			{
				textObject2 = TORTextHelper.GetTextObject("tor_damage_display_spell_damage_with_kills", "{ICON} {SPELL_NAME} dealt {DAMAGE} {DAMAGE_TYPE} damage to {COUNT} {TARGET_TEXT}, {KILL_COUNT} eliminated", false);
				textObject2.SetTextVariable("KILL_COUNT", agentsKilled);
			}
			else
			{
				textObject2 = TORTextHelper.GetTextObject("tor_damage_display_spell_damage", "{ICON} {SPELL_NAME} dealt {DAMAGE} {DAMAGE_TYPE} damage to {COUNT} {TARGET_TEXT}", false);
			}
			textObject2.SetTextVariable("ICON", damageTypeIcon);
			textObject2.SetTextVariable("SPELL_NAME", textObject);
			textObject2.SetTextVariable("DAMAGE", totalDamage);
			textObject2.SetTextVariable("DAMAGE_TYPE", damageTypeTextObject);
			textObject2.SetTextVariable("COUNT", agentsAffected);
			textObject2.SetTextVariable("TARGET_TEXT", targetTextObject);
			InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString(), damageTypeColor));
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006B80 File Offset: 0x00004D80
		private static Color GetDamageTypeColor(DamageType damageType)
		{
			if (!true)
			{
			}
			Color color;
			switch (damageType)
			{
			case DamageType.Magical:
				color = Colors.Cyan;
				break;
			case DamageType.Fire:
				color = Colors.Red;
				break;
			case DamageType.Holy:
				color = Colors.Yellow;
				break;
			case DamageType.Lightning:
				color = Color.FromUint(5745663U);
				break;
			case DamageType.Frost:
				color = Color.FromUint(8909823U);
				break;
			default:
				color = Color.White;
				break;
			}
			if (!true)
			{
			}
			return color;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006BF4 File Offset: 0x00004DF4
		private static string GetDamageTypeIcon(DamageType damageType)
		{
			if (!true)
			{
			}
			string text;
			switch (damageType)
			{
			case DamageType.Magical:
				text = "traits_magic_icon";
				break;
			case DamageType.Fire:
				text = "traits_fire_icon";
				break;
			case DamageType.Holy:
				text = "traits_holy_icon";
				break;
			case DamageType.Lightning:
				text = "traits_lightning_icon";
				break;
			case DamageType.Frost:
				text = "traits_frost_icon";
				break;
			default:
				text = null;
				break;
			}
			if (!true)
			{
			}
			string text2 = text;
			return string.IsNullOrEmpty(text2) ? "" : ("<img src=\"" + text2 + "\"/>");
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006C7C File Offset: 0x00004E7C
		public static void DisplayAggregateSpellFriendlyFire(int totalDamage, int agentsAffected, int agentsKilled, string spellName = null)
		{
			Color magenta = Colors.Magenta;
			TextObject textObject = (string.IsNullOrEmpty(spellName) ? TORTextHelper.GetTextObject("tor_damage_display_spell", "Spell", false) : new TextObject(spellName, null));
			TextObject textObject2 = ((agentsAffected == 1) ? TORTextHelper.GetTextObject("tor_damage_display_ally_singular", "ally", false) : TORTextHelper.GetTextObject("tor_damage_display_ally_plural", "allies", false));
			bool flag = agentsKilled > 0;
			TextObject textObject3;
			if (flag)
			{
				textObject3 = TORTextHelper.GetTextObject("tor_damage_display_friendly_fire_with_kills", "{ICON} {SPELL_NAME} hit {COUNT} {TARGET_TEXT} for {DAMAGE} friendly fire damage, {KILL_COUNT} killed", false);
				textObject3.SetTextVariable("KILL_COUNT", agentsKilled);
			}
			else
			{
				textObject3 = TORTextHelper.GetTextObject("tor_damage_display_friendly_fire", "{ICON} {SPELL_NAME} hit {COUNT} {TARGET_TEXT} for {DAMAGE} friendly fire damage", false);
			}
			textObject3.SetTextVariable("ICON", "<img src=\"skull_icon\"/>");
			textObject3.SetTextVariable("SPELL_NAME", textObject);
			textObject3.SetTextVariable("DAMAGE", totalDamage);
			textObject3.SetTextVariable("COUNT", agentsAffected);
			textObject3.SetTextVariable("TARGET_TEXT", textObject2);
			InformationManager.DisplayMessage(new InformationMessage(textObject3.ToString(), magenta));
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006D70 File Offset: 0x00004F70
		public static void DisplayAggregateSpellHealing(int totalHealing, int agentsAffected, string spellName = null)
		{
			Color green = Colors.Green;
			TextObject textObject = (string.IsNullOrEmpty(spellName) ? TORTextHelper.GetTextObject("tor_damage_display_spell", "Spell", false) : new TextObject(spellName, null));
			TextObject targetTextObject = TORDamageDisplay.GetTargetTextObject(agentsAffected);
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_damage_display_spell_healing", "{ICON} {SPELL_NAME} healed {HEALING} health to {COUNT} {TARGET_TEXT}", false);
			textObject2.SetTextVariable("ICON", "<img src=\"heart_icon\"/>");
			textObject2.SetTextVariable("SPELL_NAME", textObject);
			textObject2.SetTextVariable("HEALING", totalHealing);
			textObject2.SetTextVariable("COUNT", agentsAffected);
			textObject2.SetTextVariable("TARGET_TEXT", targetTextObject);
			InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString(), green));
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00006E18 File Offset: 0x00005018
		private static TextObject GetTargetTextObject(int count)
		{
			return (count == 1) ? TORTextHelper.GetTextObject("tor_damage_display_target_singular", "target", false) : TORTextHelper.GetTextObject("tor_damage_display_target_plural", "targets", false);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006E50 File Offset: 0x00005050
		private static TextObject GetDamageTypeTextObject(DamageType damageType)
		{
			if (!true)
			{
			}
			TextObject textObject;
			switch (damageType)
			{
			case DamageType.Magical:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_magical", "Magical", false);
				break;
			case DamageType.Fire:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_fire", "Fire", false);
				break;
			case DamageType.Holy:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_holy", "Holy", false);
				break;
			case DamageType.Lightning:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_lightning", "Lightning", false);
				break;
			case DamageType.Frost:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_frost", "Frost", false);
				break;
			default:
				textObject = TORTextHelper.GetTextObject("tor_damage_type_physical", "Physical", false);
				break;
			}
			if (!true)
			{
			}
			return textObject;
		}
	}
}
