using System;
using System.Collections.Generic;

namespace TOR_Core.Utilities
{
	// Token: 0x0200002D RID: 45
	public static class DictionaryExtensions
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000036FC File Offset: 0x000018FC
		public static void AddOrReplace<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
		{
			bool flag = dict.ContainsKey(key);
			if (flag)
			{
				dict[key] = value;
			}
			else
			{
				dict.Add(key, value);
			}
		}
	}
}
