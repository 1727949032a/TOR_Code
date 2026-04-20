using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000196 RID: 406
	public abstract class BaseViewModelExtension : IViewModelExtension, IDisposable
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x000706D5 File Offset: 0x0006E8D5
		public BaseViewModelExtension(ViewModel vm)
		{
			this._vm = vm;
			ViewModelExtensionManager.Instance.RegisterExtension(this, vm);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000706F3 File Offset: 0x0006E8F3
		public virtual void RefreshValues()
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000706F6 File Offset: 0x0006E8F6
		public virtual void OnFinalize()
		{
			ViewModelExtensionManager.Instance.UnRegisterExtension(this, this._vm);
			this._vm = null;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00070714 File Offset: 0x0006E914
		public object GetViewModelAtPath(BindingPath path)
		{
			BindingPath subPath = path.SubPath;
			bool flag = subPath != null;
			object obj2;
			if (flag)
			{
				PropertyInfo propertyInfo = this._vm.GetType().GetProperty(subPath.FirstNode) ?? base.GetType().GetProperty(subPath.FirstNode);
				bool flag2 = propertyInfo != null;
				if (flag2)
				{
					bool flag3 = this.IsExtendedProperty(propertyInfo);
					object obj;
					if (flag3)
					{
						obj = propertyInfo.GetGetMethod().InvokeWithLog(this, null);
					}
					else
					{
						obj = propertyInfo.GetGetMethod().InvokeWithLog(this._vm, null);
					}
					ViewModel viewModel;
					bool flag4 = (viewModel = obj as ViewModel) != null;
					if (flag4)
					{
						return viewModel.GetViewModelAtPath(subPath);
					}
					bool flag5 = obj is IMBBindingList;
					if (flag5)
					{
						return this.GetChildAtPath(obj as IMBBindingList, subPath);
					}
				}
				obj2 = null;
			}
			else
			{
				obj2 = this._vm;
			}
			return obj2;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000707FC File Offset: 0x0006E9FC
		private object GetChildAtPath(IMBBindingList bindingList, BindingPath path)
		{
			BindingPath subPath = path.SubPath;
			bool flag = subPath == null;
			object obj;
			if (flag)
			{
				obj = bindingList;
			}
			else
			{
				bool flag2 = bindingList.Count > 0;
				if (flag2)
				{
					int num = Convert.ToInt32(subPath.FirstNode);
					bool flag3 = num >= 0 && num < bindingList.Count;
					if (flag3)
					{
						object obj2 = bindingList[num];
						bool flag4 = obj2 is ViewModel;
						if (flag4)
						{
							return (obj2 as ViewModel).GetViewModelAtPath(subPath);
						}
						bool flag5 = obj2 is IMBBindingList;
						if (flag5)
						{
							return this.GetChildAtPath(obj2 as IMBBindingList, subPath);
						}
					}
				}
				obj = null;
			}
			return obj;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000708AC File Offset: 0x0006EAAC
		public Dictionary<string, PropertyInfo> GetProperties()
		{
			Dictionary<string, PropertyInfo> dictionary = new Dictionary<string, PropertyInfo>();
			foreach (PropertyInfo propertyInfo in base.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				bool flag = !dictionary.ContainsKey(propertyInfo.Name);
				if (flag)
				{
					dictionary.Add(propertyInfo.Name, propertyInfo);
				}
			}
			return dictionary;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00070910 File Offset: 0x0006EB10
		public Dictionary<string, MethodInfo> GetMethods()
		{
			Dictionary<string, MethodInfo> dictionary = new Dictionary<string, MethodInfo>();
			foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				bool flag = !dictionary.ContainsKey(methodInfo.Name);
				if (flag)
				{
					dictionary.Add(methodInfo.Name, methodInfo);
				}
			}
			return dictionary;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00070974 File Offset: 0x0006EB74
		public object GetPropertyValue(string name)
		{
			PropertyInfo propertyInfo = this._vm.GetType().GetProperty(name) ?? base.GetType().GetProperty(name);
			object obj = null;
			bool flag = propertyInfo != null;
			if (flag)
			{
				bool flag2 = this.IsExtendedProperty(propertyInfo);
				if (flag2)
				{
					obj = propertyInfo.GetGetMethod().InvokeWithLog(this, null);
				}
				else
				{
					obj = propertyInfo.GetGetMethod().InvokeWithLog(this._vm, null);
				}
			}
			return obj;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000709E8 File Offset: 0x0006EBE8
		public void SetPropertyValue(string name, object value)
		{
			PropertyInfo propertyInfo = this._vm.GetType().GetProperty(name) ?? base.GetType().GetProperty(name);
			bool flag = propertyInfo != null;
			if (flag)
			{
				MethodInfo setMethod = propertyInfo.GetSetMethod();
				bool flag2 = setMethod == null;
				if (!flag2)
				{
					bool flag3 = this.IsExtendedProperty(propertyInfo);
					if (flag3)
					{
						setMethod.InvokeWithLog(this, new object[] { value });
					}
					else
					{
						setMethod.InvokeWithLog(this._vm, new object[] { value });
					}
				}
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00070A74 File Offset: 0x0006EC74
		public void ExecuteCommand(string commandName, object[] parameters)
		{
			MethodInfo methodInfo = this._vm.GetType().GetMethod(commandName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag = methodInfo == null;
			if (flag)
			{
				methodInfo = base.GetType().GetMethod(commandName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			bool flag2 = methodInfo != null;
			if (flag2)
			{
				bool flag3 = methodInfo.GetParameters().Length == parameters.Length;
				if (flag3)
				{
					object[] array = new object[parameters.Length];
					ParameterInfo[] parameters2 = methodInfo.GetParameters();
					for (int i = 0; i < parameters.Length; i++)
					{
						object obj = parameters[i];
						Type parameterType = parameters2[i].ParameterType;
						array[i] = obj;
						bool flag4 = obj is string && parameterType != typeof(string);
						if (flag4)
						{
							object obj2 = this.ConvertValueTo((string)obj, parameterType);
							array[i] = obj2;
						}
					}
					bool flag5 = this.IsExtendedMethod(methodInfo);
					if (flag5)
					{
						methodInfo.InvokeWithLog(this, array);
					}
					else
					{
						methodInfo.InvokeWithLog(this._vm, array);
					}
				}
				else
				{
					bool flag6 = methodInfo.GetParameters().Length == 0;
					if (flag6)
					{
						bool flag7 = this.IsExtendedMethod(methodInfo);
						if (flag7)
						{
							methodInfo.InvokeWithLog(this, null);
						}
						else
						{
							methodInfo.InvokeWithLog(this._vm, null);
						}
					}
				}
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00070BBC File Offset: 0x0006EDBC
		private object ConvertValueTo(string value, Type parameterType)
		{
			object obj = null;
			bool flag = parameterType == typeof(string);
			if (flag)
			{
				obj = value;
			}
			else
			{
				bool flag2 = parameterType == typeof(int);
				if (flag2)
				{
					obj = Convert.ToInt32(value);
				}
				else
				{
					bool flag3 = parameterType == typeof(float);
					if (flag3)
					{
						obj = Convert.ToSingle(value);
					}
				}
			}
			return obj;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00070C34 File Offset: 0x0006EE34
		private bool IsExtendedProperty(PropertyInfo prop)
		{
			return typeof(IViewModelExtension).IsAssignableFrom(prop.DeclaringType);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00070C5C File Offset: 0x0006EE5C
		private bool IsExtendedMethod(MethodInfo method)
		{
			return typeof(IViewModelExtension).IsAssignableFrom(method.DeclaringType);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00070C83 File Offset: 0x0006EE83
		public void Dispose()
		{
			this._vm = null;
		}

		// Token: 0x04000855 RID: 2133
		protected ViewModel _vm;
	}
}
