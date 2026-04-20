using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x02000183 RID: 387
	public static class TORTextHelper
	{
		// Token: 0x06000B27 RID: 2855 RVA: 0x0006C5BC File Offset: 0x0006A7BC
		public static TextObject GetTextObjectOfSkillId(string SkillId)
		{
			List<SkillObject> defaultSkills = Game.Current.DefaultSkills.GetDefaultSkills();
			defaultSkills.AddRange(TORSkills.Instance.GetTorSkills());
			SkillObject skillObject = defaultSkills.FirstOrDefault((SkillObject skill) => SkillId == skill.StringId);
			return (skillObject != null) ? skillObject.Name : null;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0006C61C File Offset: 0x0006A81C
		public static TextObject GetTextObjectOfAttribute(string AttributeId)
		{
			AttributeId = AttributeId.ToLower();
			List<CharacterAttribute> characterAttributes = Game.Current.DefaultCharacterAttributes.GetCharacterAttributes();
			characterAttributes.Add(TORAttributes.Discipline);
			CharacterAttribute characterAttribute = characterAttributes.FirstOrDefault((CharacterAttribute attribute) => AttributeId == attribute.StringId);
			return (characterAttribute != null) ? characterAttribute.Name : null;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0006C688 File Offset: 0x0006A888
		public static string GetText(string id, string defaultText, bool skipValidation = false)
		{
			TextObject textObject = TORTextHelper.GetTextObject(id, defaultText, skipValidation);
			return textObject.ToString();
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0006C6AC File Offset: 0x0006A8AC
		public static string GetText(string id, string variation, string defaultText, bool skipValidation = false)
		{
			TextObject textObject = TORTextHelper.GetTextObject(id, variation, defaultText, skipValidation);
			return textObject.ToString();
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0006C6D0 File Offset: 0x0006A8D0
		public static TextObject GetTextObject(string id, string defaultText, bool skipValidation = false)
		{
			TextObject textObject;
			bool flag = GameTexts.TryGetText(id, out textObject, null);
			TextObject textObject2;
			if (flag)
			{
				bool flag2 = !skipValidation;
				if (flag2)
				{
					string nativeTextWithoutTag = textObject.GetNativeTextWithoutTag();
					bool flag3 = nativeTextWithoutTag != defaultText;
					if (flag3)
					{
						TORCommon.Log(string.Format("Code text mismatches TOR XML text for {0}. \n XML : {1}\n CODE: {2}", id, nativeTextWithoutTag, defaultText), LogLevel.Warn);
					}
				}
				textObject2 = textObject;
			}
			else
			{
				bool flag4 = TORTextHelper._missingTextsLogged.Add(id);
				if (flag4)
				{
					TORCommon.Log(string.Format("[TEXT]Couldn't find text with id: {0}.  switch to default: {1}", id, defaultText), LogLevel.Error);
				}
				textObject2 = new TextObject(defaultText, null);
			}
			return textObject2;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0006C760 File Offset: 0x0006A960
		public static TextObject GetTextObject(string id, string variation, string defaultText, bool skipValidation = false)
		{
			TextObject textObject;
			bool flag = GameTexts.TryGetText(id, out textObject, variation);
			TextObject textObject2;
			if (flag)
			{
				bool flag2 = !skipValidation;
				if (flag2)
				{
					string nativeTextWithoutTag = textObject.GetNativeTextWithoutTag();
					bool flag3 = nativeTextWithoutTag != defaultText;
					if (flag3)
					{
						TORCommon.Log(string.Format("[TEXT]Code text mismatches TOR XML text.{0}, \n XML : {1} \n CODE: {2}", id, nativeTextWithoutTag, defaultText), LogLevel.Warn);
					}
				}
				textObject2 = textObject;
			}
			else
			{
				string text = id + "::" + variation;
				bool flag4 = TORTextHelper._missingTextsLogged.Add(text);
				if (flag4)
				{
					TORCommon.Log(string.Format("[TEXT]Couldn't find text with id: {0} {1}.  switch to default.", id, variation), LogLevel.Error);
				}
				textObject2 = new TextObject(defaultText, null);
			}
			return textObject2;
		}

		// Token: 0x040007F9 RID: 2041
		private static readonly HashSet<string> _missingTextsLogged = new HashSet<string>();
	}
}
