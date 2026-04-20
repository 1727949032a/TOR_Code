using System;
using System.IO;
using Ink;
using TOR_Core.Utilities;

namespace TOR_Core.Ink
{
	// Token: 0x020000EB RID: 235
	public class InkFileHandler : IFileHandler
	{
		// Token: 0x060005F5 RID: 1525 RVA: 0x0002F71C File Offset: 0x0002D91C
		public string LoadInkFileContents(string fullFilename)
		{
			bool flag = File.Exists(fullFilename);
			string text;
			if (flag)
			{
				text = File.ReadAllText(fullFilename);
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0002F748 File Offset: 0x0002D948
		public string ResolveInkFilename(string includeName)
		{
			string text = TORPaths.TORCoreModuleRootPath + "InkStories" + Path.DirectorySeparatorChar.ToString() + includeName;
			bool flag = File.Exists(text);
			string text2;
			if (flag)
			{
				text2 = text;
			}
			else
			{
				text2 = string.Empty;
			}
			return text2;
		}
	}
}
