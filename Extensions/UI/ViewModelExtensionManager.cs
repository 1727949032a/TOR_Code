using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200019E RID: 414
	public class ViewModelExtensionManager
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00071A4C File Offset: 0x0006FC4C
		public static ViewModelExtensionManager Instance
		{
			get
			{
				bool flag = ViewModelExtensionManager._instance == null;
				if (flag)
				{
					ViewModelExtensionManager._instance = new ViewModelExtensionManager();
				}
				return ViewModelExtensionManager._instance;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00071A7B File Offset: 0x0006FC7B
		// (set) Token: 0x06000C1F RID: 3103 RVA: 0x00071A83 File Offset: 0x0006FC83
		public Dictionary<Type, Type> ExtensionTypes { get; private set; } = new Dictionary<Type, Type>();

		// Token: 0x06000C20 RID: 3104 RVA: 0x00071A8C File Offset: 0x0006FC8C
		private ViewModelExtensionManager()
		{
			ViewModelExtensionManager._instance = this;
			this.CollectViewModelExtensions();
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00071ABC File Offset: 0x0006FCBC
		internal void RegisterExtension(IViewModelExtension extension, ViewModel vm)
		{
			bool flag = vm != null && extension != null && extension.GetType().GetCustomAttribute<ViewModelExtensionAttribute>() != null;
			if (flag)
			{
				this._extensionInstances.Remove(vm);
				this._extensionInstances.Add(vm, new ViewModelExtensionManager.ExtensionHolder(extension));
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00071B08 File Offset: 0x0006FD08
		internal void UnRegisterExtension(IViewModelExtension extension, ViewModel vm)
		{
			bool flag = vm != null;
			if (flag)
			{
				this._extensionInstances.Remove(vm);
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00071B2D File Offset: 0x0006FD2D
		public static void Initialize()
		{
			ViewModelExtensionManager instance = ViewModelExtensionManager.Instance;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00071B38 File Offset: 0x0006FD38
		public void CollectViewModelExtensions()
		{
			IEnumerable<Assembly> enumerable = AccessTools.AllAssemblies();
			foreach (Assembly assembly in enumerable)
			{
				bool isDynamic = assembly.IsDynamic;
				if (!isDynamic)
				{
					foreach (Type type in assembly.GetTypesSafe(null))
					{
						bool flag = typeof(IViewModelExtension).IsAssignableFrom(type);
						if (flag)
						{
							ViewModelExtensionAttribute customAttribute = type.GetCustomAttribute<ViewModelExtensionAttribute>();
							bool flag2 = ((customAttribute != null) ? customAttribute.BaseType : null) != null;
							if (flag2)
							{
								this.ExtensionTypes[customAttribute.BaseType] = type;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00071C30 File Offset: 0x0006FE30
		public bool HasViewModelExtensionType(ViewModel vm)
		{
			bool flag = vm == null;
			Type type;
			return !flag && this.ExtensionTypes.TryGetValue(vm.GetType(), out type);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00071C64 File Offset: 0x0006FE64
		public bool HasViewModelExtensionInstance(ViewModel vm)
		{
			ViewModelExtensionManager.ExtensionHolder extensionHolder;
			return vm != null && this._extensionInstances.TryGetValue(vm, out extensionHolder);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00071C8C File Offset: 0x0006FE8C
		public Type GetExtensionType(ViewModel vm)
		{
			Type type;
			bool flag = this.ExtensionTypes.TryGetValue(vm.GetType(), out type);
			Type type2;
			if (flag)
			{
				type2 = type;
			}
			else
			{
				type2 = null;
			}
			return type2;
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00071CBC File Offset: 0x0006FEBC
		public IViewModelExtension GetExtensionInstance(ViewModel vm)
		{
			ViewModelExtensionManager.ExtensionHolder extensionHolder;
			return (vm != null && this._extensionInstances.TryGetValue(vm, out extensionHolder)) ? extensionHolder.Extension : null;
		}

		// Token: 0x0400086D RID: 2157
		private readonly ConditionalWeakTable<ViewModel, ViewModelExtensionManager.ExtensionHolder> _extensionInstances = new ConditionalWeakTable<ViewModel, ViewModelExtensionManager.ExtensionHolder>();

		// Token: 0x0400086E RID: 2158
		private static ViewModelExtensionManager _instance;

		// Token: 0x02000479 RID: 1145
		private sealed class ExtensionHolder
		{
			// Token: 0x17000415 RID: 1045
			// (get) Token: 0x060020EB RID: 8427 RVA: 0x000EAE8D File Offset: 0x000E908D
			public IViewModelExtension Extension { get; }

			// Token: 0x060020EC RID: 8428 RVA: 0x000EAE95 File Offset: 0x000E9095
			public ExtensionHolder(IViewModelExtension extension)
			{
				this.Extension = extension;
			}
		}
	}
}
