using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010F RID: 271
	[HarmonyPatch]
	internal static class ToMainMenuClearAllFix
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x000370DB File Offset: 0x000352DB
		private static bool IsInDangerWindow
		{
			get
			{
				return Volatile.Read(ref ToMainMenuClearAllFix._isFlushing) == 0 && Volatile.Read(ref ToMainMenuClearAllFix._cleanScreensDepth) > 0 && Volatile.Read(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth) > 0;
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00037108 File Offset: 0x00035308
		internal static void TryFlushDeferredFromMainMenu()
		{
			bool flag = Volatile.Read(ref ToMainMenuClearAllFix._endGameInProgress) != 0;
			if (!flag)
			{
				bool flag2 = Volatile.Read(ref ToMainMenuClearAllFix._cleanScreensDepth) > 0;
				if (!flag2)
				{
					bool flag3 = Volatile.Read(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth) > 0;
					if (!flag3)
					{
						ToMainMenuClearAllFix.DropPendingCalls();
					}
				}
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00037158 File Offset: 0x00035358
		[HarmonyPatch(typeof(MBGameManager), "EndGame")]
		[HarmonyPrefix]
		private static void MBGameManager_EndGame_Prefix()
		{
			Interlocked.Exchange(ref ToMainMenuClearAllFix._endGameInProgress, 1);
			Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 0);
			Interlocked.Exchange(ref ToMainMenuClearAllFix._isFlushing, 0);
			Interlocked.Exchange(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth, 0);
			object pendingLock = ToMainMenuClearAllFix._pendingLock;
			lock (pendingLock)
			{
				ToMainMenuClearAllFix._pendingCallsOrdered.Clear();
				ToMainMenuClearAllFix._scenePointers.Clear();
				ToMainMenuClearAllFix._sceneViewIndexByPointer.Clear();
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000371E8 File Offset: 0x000353E8
		[HarmonyPatch(typeof(ScreenManager), "CleanScreens")]
		[HarmonyPrefix]
		private static void ScreenManager_CleanScreens_Prefix()
		{
			Interlocked.Increment(ref ToMainMenuClearAllFix._cleanScreensDepth);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000371F8 File Offset: 0x000353F8
		[HarmonyPatch(typeof(ScreenManager), "CleanScreens")]
		[HarmonyPostfix]
		[HarmonyPriority(0)]
		private static void ScreenManager_CleanScreens_Postfix()
		{
			bool flag = Volatile.Read(ref ToMainMenuClearAllFix._flushRequested) == 0;
			if (!flag)
			{
				bool flag2 = Volatile.Read(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth) > 0;
				if (!flag2)
				{
					ToMainMenuClearAllFix.FlushDeferredIfSafe();
				}
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00037234 File Offset: 0x00035434
		[HarmonyPatch(typeof(ScreenManager), "CleanScreens")]
		[HarmonyFinalizer]
		private static Exception ScreenManager_CleanScreens_Finalizer(Exception __exception)
		{
			int num = Interlocked.Decrement(ref ToMainMenuClearAllFix._cleanScreensDepth);
			bool flag = num <= 0;
			if (flag)
			{
				Interlocked.Exchange(ref ToMainMenuClearAllFix._endGameInProgress, 0);
				Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 0);
				ToMainMenuClearAllFix.DropPendingCalls();
			}
			return __exception;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00037280 File Offset: 0x00035480
		private static bool SceneClearAllOrDefer(UIntPtr scenePointer)
		{
			bool flag = !ToMainMenuClearAllFix.IsInDangerWindow;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				ulong num = scenePointer.ToUInt64();
				bool flag3 = num == 0UL;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					object pendingLock = ToMainMenuClearAllFix._pendingLock;
					lock (pendingLock)
					{
						bool flag5 = ToMainMenuClearAllFix._scenePointers.Add(num);
						if (flag5)
						{
							ToMainMenuClearAllFix._pendingCallsOrdered.Add(new ToMainMenuClearAllFix.DeferredClearAllCall
							{
								Kind = ToMainMenuClearAllFix.DeferredCallKind.SceneClearAll,
								Pointer = num
							});
						}
					}
					Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 1);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00037338 File Offset: 0x00035538
		private static bool SceneViewClearAllOrDefer(UIntPtr sceneViewPointer, bool clearScene, bool removeTerrain)
		{
			bool flag = !ToMainMenuClearAllFix.IsInDangerWindow;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				ulong num = sceneViewPointer.ToUInt64();
				bool flag3 = num == 0UL;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					object pendingLock = ToMainMenuClearAllFix._pendingLock;
					lock (pendingLock)
					{
						int num2;
						bool flag5 = ToMainMenuClearAllFix._sceneViewIndexByPointer.TryGetValue(num, out num2);
						if (flag5)
						{
							ToMainMenuClearAllFix.DeferredClearAllCall deferredClearAllCall = ToMainMenuClearAllFix._pendingCallsOrdered[num2];
							deferredClearAllCall.ClearScene = deferredClearAllCall.ClearScene || clearScene;
							deferredClearAllCall.RemoveTerrain = deferredClearAllCall.RemoveTerrain || removeTerrain;
							ToMainMenuClearAllFix._pendingCallsOrdered[num2] = deferredClearAllCall;
						}
						else
						{
							ToMainMenuClearAllFix._sceneViewIndexByPointer[num] = ToMainMenuClearAllFix._pendingCallsOrdered.Count;
							ToMainMenuClearAllFix._pendingCallsOrdered.Add(new ToMainMenuClearAllFix.DeferredClearAllCall
							{
								Kind = ToMainMenuClearAllFix.DeferredCallKind.SceneViewClearAll,
								Pointer = num,
								ClearScene = clearScene,
								RemoveTerrain = removeTerrain
							});
						}
					}
					Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 1);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00037454 File Offset: 0x00035654
		private static void FlushDeferredIfSafe()
		{
			bool flag = Volatile.Read(ref ToMainMenuClearAllFix._cleanScreensDepth) <= 0;
			if (!flag)
			{
				bool flag2 = Volatile.Read(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth) > 0;
				if (!flag2)
				{
					bool flag3 = Interlocked.CompareExchange(ref ToMainMenuClearAllFix._isFlushing, 1, 0) != 0;
					if (!flag3)
					{
						try
						{
							ToMainMenuClearAllFix.EnsureClearAllMethodsResolved();
							bool flag4 = ToMainMenuClearAllFix._sceneClearAllMethod == null && ToMainMenuClearAllFix._sceneViewClearAllMethod == null;
							if (!flag4)
							{
								object pendingLock = ToMainMenuClearAllFix._pendingLock;
								ToMainMenuClearAllFix.DeferredClearAllCall[] array;
								lock (pendingLock)
								{
									bool flag6 = ToMainMenuClearAllFix._pendingCallsOrdered.Count == 0;
									if (flag6)
									{
										Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 0);
										return;
									}
									array = ToMainMenuClearAllFix._pendingCallsOrdered.ToArray();
									ToMainMenuClearAllFix._pendingCallsOrdered.Clear();
									ToMainMenuClearAllFix._scenePointers.Clear();
									ToMainMenuClearAllFix._sceneViewIndexByPointer.Clear();
								}
								Interlocked.Exchange(ref ToMainMenuClearAllFix._flushRequested, 0);
								foreach (ToMainMenuClearAllFix.DeferredClearAllCall deferredClearAllCall in array)
								{
									ToMainMenuClearAllFix.DeferredCallKind kind = deferredClearAllCall.Kind;
									ToMainMenuClearAllFix.DeferredCallKind deferredCallKind = kind;
									if (deferredCallKind != ToMainMenuClearAllFix.DeferredCallKind.SceneClearAll)
									{
										if (deferredCallKind == ToMainMenuClearAllFix.DeferredCallKind.SceneViewClearAll)
										{
											MethodInfo sceneViewClearAllMethod = ToMainMenuClearAllFix._sceneViewClearAllMethod;
											if (sceneViewClearAllMethod != null)
											{
												sceneViewClearAllMethod.Invoke(null, new object[]
												{
													new UIntPtr(deferredClearAllCall.Pointer),
													deferredClearAllCall.ClearScene,
													deferredClearAllCall.RemoveTerrain
												});
											}
										}
									}
									else
									{
										MethodInfo sceneClearAllMethod = ToMainMenuClearAllFix._sceneClearAllMethod;
										if (sceneClearAllMethod != null)
										{
											sceneClearAllMethod.Invoke(null, new object[]
											{
												new UIntPtr(deferredClearAllCall.Pointer)
											});
										}
									}
								}
							}
						}
						finally
						{
							Interlocked.Exchange(ref ToMainMenuClearAllFix._isFlushing, 0);
						}
					}
				}
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00037664 File Offset: 0x00035864
		private static void EnsureClearAllMethodsResolved()
		{
			bool flag = ToMainMenuClearAllFix._sceneClearAllMethod != null && ToMainMenuClearAllFix._sceneViewClearAllMethod != null;
			if (!flag)
			{
				bool flag2 = ToMainMenuClearAllFix._sceneClearAllMethod == null;
				if (flag2)
				{
					Type type = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfIScene");
					ToMainMenuClearAllFix._sceneClearAllMethod = ((type != null) ? type.GetMethod("ClearAll", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(UIntPtr) }, null) : null);
				}
				bool flag3 = ToMainMenuClearAllFix._sceneViewClearAllMethod == null;
				if (flag3)
				{
					Type type2 = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfISceneView");
					ToMainMenuClearAllFix._sceneViewClearAllMethod = ((type2 != null) ? type2.GetMethod("ClearAll", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
					{
						typeof(UIntPtr),
						typeof(bool),
						typeof(bool)
					}, null) : null);
				}
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00037748 File Offset: 0x00035948
		private static void DropPendingCalls()
		{
			object pendingLock = ToMainMenuClearAllFix._pendingLock;
			lock (pendingLock)
			{
				ToMainMenuClearAllFix._pendingCallsOrdered.Clear();
				ToMainMenuClearAllFix._scenePointers.Clear();
				ToMainMenuClearAllFix._sceneViewIndexByPointer.Clear();
			}
		}

		// Token: 0x040002C4 RID: 708
		private const string MAP_SCREEN_TYPE_NAME = "SandBox.View.Map.MapScreen";

		// Token: 0x040002C5 RID: 709
		private const string SCENE_CALLBACKS_TYPE_NAME = "ManagedCallbacks.ScriptingInterfaceOfIScene";

		// Token: 0x040002C6 RID: 710
		private const string SCENEVIEW_CALLBACKS_TYPE_NAME = "ManagedCallbacks.ScriptingInterfaceOfISceneView";

		// Token: 0x040002C7 RID: 711
		private static int _endGameInProgress;

		// Token: 0x040002C8 RID: 712
		private static int _cleanScreensDepth;

		// Token: 0x040002C9 RID: 713
		private static int _mapScreenFinalizeDepth;

		// Token: 0x040002CA RID: 714
		private static int _flushRequested;

		// Token: 0x040002CB RID: 715
		private static int _isFlushing;

		// Token: 0x040002CC RID: 716
		private static readonly object _pendingLock = new object();

		// Token: 0x040002CD RID: 717
		private static readonly List<ToMainMenuClearAllFix.DeferredClearAllCall> _pendingCallsOrdered = new List<ToMainMenuClearAllFix.DeferredClearAllCall>(16);

		// Token: 0x040002CE RID: 718
		private static readonly HashSet<ulong> _scenePointers = new HashSet<ulong>(32);

		// Token: 0x040002CF RID: 719
		private static readonly Dictionary<ulong, int> _sceneViewIndexByPointer = new Dictionary<ulong, int>(16);

		// Token: 0x040002D0 RID: 720
		private static MethodInfo _sceneClearAllMethod;

		// Token: 0x040002D1 RID: 721
		private static MethodInfo _sceneViewClearAllMethod;

		// Token: 0x020003D1 RID: 977
		private enum DeferredCallKind
		{
			// Token: 0x0400106B RID: 4203
			SceneClearAll,
			// Token: 0x0400106C RID: 4204
			SceneViewClearAll
		}

		// Token: 0x020003D2 RID: 978
		private struct DeferredClearAllCall
		{
			// Token: 0x0400106D RID: 4205
			public ToMainMenuClearAllFix.DeferredCallKind Kind;

			// Token: 0x0400106E RID: 4206
			public ulong Pointer;

			// Token: 0x0400106F RID: 4207
			public bool ClearScene;

			// Token: 0x04001070 RID: 4208
			public bool RemoveTerrain;
		}

		// Token: 0x020003D3 RID: 979
		[HarmonyPatch(typeof(ScreenBase), "HandleFinalize")]
		private static class ScreenBase_HandleFinalize_MapScreenDepthPatch
		{
			// Token: 0x06001CFE RID: 7422 RVA: 0x000E2F30 File Offset: 0x000E1130
			[HarmonyPrefix]
			private static void Prefix(ScreenBase __instance, ref bool __state)
			{
				__state = Volatile.Read(ref ToMainMenuClearAllFix._cleanScreensDepth) > 0 && __instance.GetType().FullName == "SandBox.View.Map.MapScreen";
				bool flag = __state;
				if (flag)
				{
					Interlocked.Increment(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth);
				}
			}

			// Token: 0x06001CFF RID: 7423 RVA: 0x000E2F78 File Offset: 0x000E1178
			[HarmonyFinalizer]
			private static Exception Finalizer(ScreenBase __instance, bool __state, Exception __exception)
			{
				if (__state)
				{
					int num = Interlocked.Decrement(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth);
					bool flag = num <= 0 && Volatile.Read(ref ToMainMenuClearAllFix._flushRequested) != 0;
					if (flag)
					{
						ToMainMenuClearAllFix.FlushDeferredIfSafe();
					}
				}
				return __exception;
			}
		}

		// Token: 0x020003D4 RID: 980
		[HarmonyPatch(typeof(ScreenBase), "HandleDeactivate")]
		private static class ScreenBase_HandleDeactivate_MapScreenDepthPatch
		{
			// Token: 0x06001D00 RID: 7424 RVA: 0x000E2FC0 File Offset: 0x000E11C0
			[HarmonyPrefix]
			private static void Prefix(ScreenBase __instance, ref bool __state)
			{
				__state = Volatile.Read(ref ToMainMenuClearAllFix._cleanScreensDepth) > 0 && __instance.GetType().FullName == "SandBox.View.Map.MapScreen";
				bool flag = __state;
				if (flag)
				{
					Interlocked.Increment(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth);
				}
			}

			// Token: 0x06001D01 RID: 7425 RVA: 0x000E3008 File Offset: 0x000E1208
			[HarmonyFinalizer]
			private static Exception Finalizer(ScreenBase __instance, bool __state, Exception __exception)
			{
				if (__state)
				{
					int num = Interlocked.Decrement(ref ToMainMenuClearAllFix._mapScreenFinalizeDepth);
					bool flag = num <= 0 && Volatile.Read(ref ToMainMenuClearAllFix._flushRequested) != 0;
					if (flag)
					{
						ToMainMenuClearAllFix.FlushDeferredIfSafe();
					}
				}
				return __exception;
			}
		}

		// Token: 0x020003D5 RID: 981
		[HarmonyPatch]
		private static class ScriptingInterfaceOfIScene_ClearAll_DeferPatch
		{
			// Token: 0x06001D02 RID: 7426 RVA: 0x000E3050 File Offset: 0x000E1250
			private static bool Prepare()
			{
				Type type = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfIScene");
				return type != null && AccessTools.Method(type, "ClearAll", new Type[] { typeof(UIntPtr) }, null) != null;
			}

			// Token: 0x06001D03 RID: 7427 RVA: 0x000E30A0 File Offset: 0x000E12A0
			private static MethodBase TargetMethod()
			{
				Type type = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfIScene");
				return (type == null) ? null : AccessTools.Method(type, "ClearAll", new Type[] { typeof(UIntPtr) }, null);
			}

			// Token: 0x06001D04 RID: 7428 RVA: 0x000E30E8 File Offset: 0x000E12E8
			[HarmonyPrefix]
			private static bool Prefix(UIntPtr __0)
			{
				return ToMainMenuClearAllFix.SceneClearAllOrDefer(__0);
			}
		}

		// Token: 0x020003D6 RID: 982
		[HarmonyPatch]
		private static class ScriptingInterfaceOfISceneView_ClearAll_DeferPatch
		{
			// Token: 0x06001D05 RID: 7429 RVA: 0x000E3100 File Offset: 0x000E1300
			private static bool Prepare()
			{
				Type type = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfISceneView");
				return type != null && AccessTools.Method(type, "ClearAll", new Type[]
				{
					typeof(UIntPtr),
					typeof(bool),
					typeof(bool)
				}, null) != null;
			}

			// Token: 0x06001D06 RID: 7430 RVA: 0x000E3168 File Offset: 0x000E1368
			private static MethodBase TargetMethod()
			{
				Type type = AccessTools.TypeByName("ManagedCallbacks.ScriptingInterfaceOfISceneView");
				return (type == null) ? null : AccessTools.Method(type, "ClearAll", new Type[]
				{
					typeof(UIntPtr),
					typeof(bool),
					typeof(bool)
				}, null);
			}

			// Token: 0x06001D07 RID: 7431 RVA: 0x000E31CC File Offset: 0x000E13CC
			[HarmonyPrefix]
			private static bool Prefix(UIntPtr __0, bool __1, bool __2)
			{
				return ToMainMenuClearAllFix.SceneViewClearAllOrDefer(__0, __1, __2);
			}
		}
	}
}
