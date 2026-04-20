using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011E RID: 286
	[HarmonyPatch]
	public static class ViewModelPatches
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x00039A3C File Offset: 0x00037C3C
		private static bool ExtensionDefinesProperty(IViewModelExtension extension, string propertyName)
		{
			Type type = extension.GetType();
			HashSet<string> hashSet;
			bool flag = !ViewModelPatches._extensionPropertyNamesByType.TryGetValue(type, out hashSet);
			if (flag)
			{
				hashSet = new HashSet<string>(StringComparer.Ordinal);
				PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				for (int i = 0; i < properties.Length; i++)
				{
					hashSet.Add(properties[i].Name);
				}
				ViewModelPatches._extensionPropertyNamesByType[type] = hashSet;
			}
			return hashSet.Contains(propertyName);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00039AC0 File Offset: 0x00037CC0
		private static bool ExtensionDefinesMethod(IViewModelExtension extension, string methodName)
		{
			Type type = extension.GetType();
			HashSet<string> hashSet;
			bool flag = !ViewModelPatches._extensionMethodNamesByType.TryGetValue(type, out hashSet);
			if (flag)
			{
				hashSet = new HashSet<string>(StringComparer.Ordinal);
				MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				for (int i = 0; i < methods.Length; i++)
				{
					hashSet.Add(methods[i].Name);
				}
				ViewModelPatches._extensionMethodNamesByType[type] = hashSet;
			}
			return hashSet.Contains(methodName);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00039B44 File Offset: 0x00037D44
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ViewModel), MethodType.Constructor)]
		public static void PatchVMConstructor(ViewModel __instance)
		{
			bool flag = !__instance.HasExtensionType();
			if (!flag)
			{
				Type extensionType = __instance.GetExtensionType();
				bool flag2 = extensionType == null;
				if (!flag2)
				{
					bool flag3 = __instance.HasExtensionInstance();
					if (!flag3)
					{
						bool flag4 = Traverse.Create(__instance).Field("_propertiesAndMethods").FieldExists();
						bool flag5 = !flag4;
						if (!flag5)
						{
							Activator.CreateInstance(extensionType, new object[] { __instance });
						}
					}
				}
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00039BB8 File Offset: 0x00037DB8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ViewModel), "OnFinalize")]
		public static void PatchVMDestructor(ViewModel __instance)
		{
			bool flag = !__instance.HasExtensionType();
			if (!flag)
			{
				IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
				if (extensionInstance != null)
				{
					extensionInstance.OnFinalize();
				}
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00039BEC File Offset: 0x00037DEC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ViewModel), "GetViewModelAtPath", new Type[] { typeof(BindingPath) })]
		public static void PatchPathFinder(ViewModel __instance, BindingPath path, ref object __result)
		{
			bool flag = __result != null;
			if (!flag)
			{
				bool flag2 = !__instance.HasExtensionType();
				if (!flag2)
				{
					IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
					bool flag3 = extensionInstance == null;
					if (!flag3)
					{
						object viewModelAtPath = extensionInstance.GetViewModelAtPath(path);
						bool flag4 = viewModelAtPath != null;
						if (flag4)
						{
							__result = viewModelAtPath;
						}
					}
				}
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00039C3C File Offset: 0x00037E3C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ViewModel), "GetPropertyValue", new Type[] { typeof(string) })]
		public static void PatchPropertyGetter(ViewModel __instance, string name, ref object __result)
		{
			bool flag = __result != null;
			if (!flag)
			{
				bool flag2 = !__instance.HasExtensionType();
				if (!flag2)
				{
					IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
					bool flag3 = extensionInstance == null;
					if (!flag3)
					{
						bool flag4 = !ViewModelPatches.ExtensionDefinesProperty(extensionInstance, name);
						if (!flag4)
						{
							__result = extensionInstance.GetPropertyValue(name);
						}
					}
				}
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00039C94 File Offset: 0x00037E94
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ViewModel), "SetPropertyValue")]
		public static bool PatchPropertySetter(ViewModel __instance, string name, object value)
		{
			bool flag = name == "DistanceToCamera";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = name == "Position";
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = name == "HeadPosition";
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = !__instance.HasExtensionType();
						if (flag5)
						{
							flag2 = true;
						}
						else
						{
							IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
							bool flag6 = extensionInstance == null;
							if (flag6)
							{
								flag2 = true;
							}
							else
							{
								bool flag7 = !ViewModelPatches.ExtensionDefinesProperty(extensionInstance, name);
								if (flag7)
								{
									flag2 = true;
								}
								else
								{
									extensionInstance.SetPropertyValue(name, value);
									flag2 = false;
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00039D2C File Offset: 0x00037F2C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ViewModel), "ExecuteCommand")]
		public static bool PatchExecutor(ViewModel __instance, string commandName, object[] parameters)
		{
			bool flag = !__instance.HasExtensionType();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
				bool flag3 = extensionInstance == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = !ViewModelPatches.ExtensionDefinesMethod(extensionInstance, commandName);
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						extensionInstance.ExecuteCommand(commandName, parameters);
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x040002D9 RID: 729
		private const BindingFlags ExtensionMemberFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040002DA RID: 730
		private static readonly Dictionary<Type, HashSet<string>> _extensionPropertyNamesByType = new Dictionary<Type, HashSet<string>>();

		// Token: 0x040002DB RID: 731
		private static readonly Dictionary<Type, HashSet<string>> _extensionMethodNamesByType = new Dictionary<Type, HashSet<string>>();

		// Token: 0x040002DC RID: 732
		private const string Headposition = "HeadPosition";

		// Token: 0x040002DD RID: 733
		private const string Position = "Position";

		// Token: 0x040002DE RID: 734
		private const string DistanceToCamera = "DistanceToCamera";
	}
}
