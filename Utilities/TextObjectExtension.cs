using System;
using TaleWorlds.Localization;

namespace TOR_Core.Utilities
{
	// Token: 0x0200002F RID: 47
	public static class TextObjectExtension
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00003794 File Offset: 0x00001994
		public static string GetNativeTextWithoutTag(this TextObject textObject)
		{
			bool flag = textObject == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				string value = textObject.Value;
				bool flag2 = value.StartsWith("{=");
				if (flag2)
				{
					int num = value.IndexOf('}');
					bool flag3 = num > 0;
					if (flag3)
					{
						return value.Substring(num + 1);
					}
				}
				text = value;
			}
			return text;
		}
	}
}
