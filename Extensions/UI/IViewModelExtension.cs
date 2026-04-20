using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000195 RID: 405
	public interface IViewModelExtension
	{
		// Token: 0x06000BCB RID: 3019
		void RefreshValues();

		// Token: 0x06000BCC RID: 3020
		void OnFinalize();

		// Token: 0x06000BCD RID: 3021
		object GetViewModelAtPath(BindingPath path);

		// Token: 0x06000BCE RID: 3022
		object GetPropertyValue(string name);

		// Token: 0x06000BCF RID: 3023
		void SetPropertyValue(string name, object value);

		// Token: 0x06000BD0 RID: 3024
		void ExecuteCommand(string commandName, object[] parameters);

		// Token: 0x06000BD1 RID: 3025
		Dictionary<string, PropertyInfo> GetProperties();

		// Token: 0x06000BD2 RID: 3026
		Dictionary<string, MethodInfo> GetMethods();
	}
}
