using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TOR_Core.Extensions
{
	// Token: 0x02000174 RID: 372
	public static class CollectionExtensions
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x00067A70 File Offset: 0x00065C70
		public static void AddIfNotNull<T>(this List<T> list, T item)
		{
			bool flag = item != null;
			if (flag)
			{
				list.Add(item);
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00067A98 File Offset: 0x00065C98
		public static void RemoveIfExists<T>(this IEnumerable<T> list, T item) where T : class
		{
			list = list.Where((T x) => x != item);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00067AC8 File Offset: 0x00065CC8
		public static void RemoveAllOfType<T>(this IEnumerable<T> list, Type type) where T : class
		{
			list = list.Where((T x) => x.GetType() != type);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00067AF7 File Offset: 0x00065CF7
		public static IEnumerable<T> TakeRandom<T>(this IEnumerable<T> collection, int take)
		{
			CollectionExtensions.<TakeRandom>d__3<T> <TakeRandom>d__ = new CollectionExtensions.<TakeRandom>d__3<T>(-2);
			<TakeRandom>d__.<>3__collection = collection;
			<TakeRandom>d__.<>3__take = take;
			return <TakeRandom>d__;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00067B10 File Offset: 0x00065D10
		public static TValue GetValueOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue = default(TValue))
		{
			TValue tvalue;
			return dictionary.TryGetValue(key, out tvalue) ? tvalue : defaultValue;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00067B34 File Offset: 0x00065D34
		public static void AddEquipment(this MBEquipmentRoster roster, Equipment equipment)
		{
			MBList<Equipment> mblist = (MBList<Equipment>)AccessTools.Field(typeof(MBEquipmentRoster), "_equipments").GetValue(roster);
			mblist.Add(equipment);
		}
	}
}
