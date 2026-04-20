using System;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using NLog;

namespace TOR_Core.Utilities
{
	// Token: 0x02000053 RID: 83
	public class TORTests
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00008FD4 File Offset: 0x000071D4
		public static TORTests Instance
		{
			get
			{
				bool flag = TORTests._instance == null;
				if (flag)
				{
					TORTests._instance = new TORTests();
				}
				return TORTests._instance;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00009004 File Offset: 0x00007204
		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		public void TriggerCorruptedMemoryStateException()
		{
			try
			{
				IntPtr intPtr = new IntPtr(42);
				Marshal.StructureToPtr<int>(42, intPtr, true);
			}
			catch (Exception ex)
			{
				TORCommon.Log(ex.ToString(), LogLevel.Error);
				Process.GetCurrentProcess().Kill();
			}
		}

		// Token: 0x0400009F RID: 159
		private static TORTests _instance;
	}
}
