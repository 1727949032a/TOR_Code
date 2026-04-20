using System;

namespace TOR_Core.Utilities
{
	// Token: 0x0200002E RID: 46
	public static class StringExtensions
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00003730 File Offset: 0x00001930
		public static string UnderscoreFirstCharToUpper(this string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (!(input == ""))
			{
				return input[1].ToString().ToUpper() + input.Substring(2);
			}
			throw new ArgumentException("input cannot be empty", "input");
		}
	}
}
