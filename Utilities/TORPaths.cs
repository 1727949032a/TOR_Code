using System;
using TaleWorlds.ModuleManager;

namespace TOR_Core.Utilities
{
	// Token: 0x02000050 RID: 80
	public static class TORPaths
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008A58 File Offset: 0x00006C58
		public static string TORCoreModuleRootPath
		{
			get
			{
				return ModuleHelper.GetModuleFullPath("TOR_Core");
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00008A74 File Offset: 0x00006C74
		public static string TORCoreModuleDataPath
		{
			get
			{
				return TORPaths.TORCoreModuleRootPath + "ModuleData/";
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00008A98 File Offset: 0x00006C98
		public static string TORCoreModuleExtendedDataPath
		{
			get
			{
				return TORPaths.TORCoreModuleDataPath + "tor_custom_xmls/";
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00008ABC File Offset: 0x00006CBC
		public static string TORLogPath
		{
			get
			{
				return TORPaths.TORCoreModuleRootPath + "Logs/${LogHome}${date:format=yyyy}/${date:format=MMMM}/${date:format=dd}/TOR_log${shortdate}.txt";
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00008AE0 File Offset: 0x00006CE0
		public static bool IsPlatformSteamWorkshop()
		{
			return TORPaths.TORCoreModuleRootPath.Contains("workshop");
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00008B04 File Offset: 0x00006D04
		public static string TOREnvironmentModuleRootPath
		{
			get
			{
				return ModuleHelper.GetModuleFullPath("TOR_Environment");
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00008B20 File Offset: 0x00006D20
		public static string TOREnvironmentModuleDataPath
		{
			get
			{
				return TORPaths.TOREnvironmentModuleRootPath + "ModuleData/";
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00008B44 File Offset: 0x00006D44
		public static string TORArmoryModuleRootPath
		{
			get
			{
				return ModuleHelper.GetModuleFullPath("TOR_Armory");
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00008B60 File Offset: 0x00006D60
		public static string TORArmoryModuleDataPath
		{
			get
			{
				return TORPaths.TORArmoryModuleRootPath + "ModuleData/";
			}
		}
	}
}
