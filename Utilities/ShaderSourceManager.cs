using System;
using System.IO;
using NLog;
using TaleWorlds.Engine;

namespace TOR_Core.Utilities
{
	// Token: 0x02000054 RID: 84
	public static class ShaderSourceManager
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x00009068 File Offset: 0x00007268
		public static void CopyShaderSourcesToGame()
		{
			try
			{
				string text = TORPaths.TORArmoryModuleRootPath + "Shaders/Sources/";
				string text2 = Utilities.GetBasePath() + "Shaders/Sources/";
				bool flag = !Directory.Exists(text);
				if (flag)
				{
					ShaderSourceManager.Log.Warn("TOR_Armory shader source folder not found: " + text);
				}
				else
				{
					bool flag2 = !Directory.Exists(text2);
					if (flag2)
					{
						ShaderSourceManager.Log.Error("Game shader source folder not found: " + text2);
					}
					else
					{
						int num = 0;
						foreach (string text3 in Directory.GetFiles(text, "*.rs"))
						{
							bool flag3 = ShaderSourceManager.CopyShaderFile(text3, text2);
							if (flag3)
							{
								num++;
							}
						}
						foreach (string text4 in Directory.GetFiles(text, "*.rsh"))
						{
							bool flag4 = ShaderSourceManager.CopyShaderFile(text4, text2);
							if (flag4)
							{
								num++;
							}
						}
						bool flag5 = num > 0;
						if (flag5)
						{
							ShaderSourceManager.Log.Info(string.Format("Copied {0} TOR shader source files to game folder.", num));
						}
						else
						{
							ShaderSourceManager.Log.Debug("No TOR shader source files needed to be copied.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ShaderSourceManager.Log.Error(ex, "Failed to copy TOR shader sources to game folder.");
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000091D8 File Offset: 0x000073D8
		private static bool CopyShaderFile(string sourceFile, string targetDirectory)
		{
			bool flag4;
			try
			{
				string fileName = global::System.IO.Path.GetFileName(sourceFile);
				string text = global::System.IO.Path.Combine(targetDirectory, fileName);
				bool flag = !File.Exists(text);
				bool flag2 = !flag;
				if (flag2)
				{
					FileInfo fileInfo = new FileInfo(sourceFile);
					FileInfo fileInfo2 = new FileInfo(text);
					flag = fileInfo.Length != fileInfo2.Length || fileInfo.LastWriteTimeUtc > fileInfo2.LastWriteTimeUtc;
				}
				bool flag3 = flag;
				if (flag3)
				{
					File.Copy(sourceFile, text, true);
					ShaderSourceManager.Log.Debug("Copied shader source: " + fileName);
					flag4 = true;
				}
				else
				{
					flag4 = false;
				}
			}
			catch (Exception ex)
			{
				ShaderSourceManager.Log.Warn(ex, "Failed to copy shader file: " + sourceFile);
				flag4 = false;
			}
			return flag4;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000092A4 File Offset: 0x000074A4
		public static void RemoveShaderSourcesFromGame()
		{
			try
			{
				string text = TORPaths.TORArmoryModuleRootPath + "Shaders/Sources/";
				string text2 = Utilities.GetBasePath() + "Shaders/Sources/";
				bool flag = !Directory.Exists(text) || !Directory.Exists(text2);
				if (!flag)
				{
					int num = 0;
					string[] files = Directory.GetFiles(text, "*.rs");
					foreach (string text3 in files)
					{
						string fileName = global::System.IO.Path.GetFileName(text3);
						string text4 = global::System.IO.Path.Combine(text2, fileName);
						bool flag2 = File.Exists(text4);
						if (flag2)
						{
							File.Delete(text4);
							num++;
						}
					}
					string[] files2 = Directory.GetFiles(text, "*.rsh");
					foreach (string text5 in files2)
					{
						string fileName2 = global::System.IO.Path.GetFileName(text5);
						string text6 = global::System.IO.Path.Combine(text2, fileName2);
						bool flag3 = File.Exists(text6);
						if (flag3)
						{
							File.Delete(text6);
							num++;
						}
					}
					bool flag4 = num > 0;
					if (flag4)
					{
						ShaderSourceManager.Log.Info(string.Format("Removed {0} TOR shader source files from game folder.", num));
					}
				}
			}
			catch (Exception ex)
			{
				ShaderSourceManager.Log.Error(ex, "Failed to remove TOR shader sources from game folder.");
			}
		}

		// Token: 0x040000A0 RID: 160
		private static readonly Logger Log = LogManager.GetCurrentClassLogger();
	}
}
