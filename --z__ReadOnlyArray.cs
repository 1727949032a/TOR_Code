using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000003 RID: 3
[CompilerGenerated]
internal sealed class <>z__ReadOnlyArray<T> : IEnumerable, ICollection, IList, IEnumerable<T>, IReadOnlyCollection<T>, IReadOnlyList<T>, ICollection<T>, IList<T>
{
	// Token: 0x06000007 RID: 7 RVA: 0x0000216A File Offset: 0x0000036A
	public <>z__ReadOnlyArray(T[] items)
	{
		this._items = items;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000217A File Offset: 0x0000037A
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this._items.GetEnumerator();
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000009 RID: 9 RVA: 0x00002187 File Offset: 0x00000387
	int ICollection.Count
	{
		get
		{
			return this._items.Length;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600000A RID: 10 RVA: 0x00002191 File Offset: 0x00000391
	bool ICollection.IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600000B RID: 11 RVA: 0x00002194 File Offset: 0x00000394
	object ICollection.SyncRoot
	{
		get
		{
			return this;
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002197 File Offset: 0x00000397
	void ICollection.CopyTo(Array array, int index)
	{
		this._items.CopyTo(array, index);
	}

	// Token: 0x17000006 RID: 6
	object IList.this[int index]
	{
		get
		{
			return this._items[index];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600000F RID: 15 RVA: 0x000021C1 File Offset: 0x000003C1
	bool IList.IsFixedSize
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000010 RID: 16 RVA: 0x000021C4 File Offset: 0x000003C4
	bool IList.IsReadOnly
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000021C7 File Offset: 0x000003C7
	int IList.Add(object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000021CE File Offset: 0x000003CE
	void IList.Clear()
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000021D5 File Offset: 0x000003D5
	bool IList.Contains(object value)
	{
		return this._items.Contains(value);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000021E3 File Offset: 0x000003E3
	int IList.IndexOf(object value)
	{
		return this._items.IndexOf(value);
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000021F1 File Offset: 0x000003F1
	void IList.Insert(int index, object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000021F8 File Offset: 0x000003F8
	void IList.Remove(object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000017 RID: 23 RVA: 0x000021FF File Offset: 0x000003FF
	void IList.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002206 File Offset: 0x00000406
	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return this._items.GetEnumerator();
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000019 RID: 25 RVA: 0x00002213 File Offset: 0x00000413
	int IReadOnlyCollection<T>.Count
	{
		get
		{
			return this._items.Length;
		}
	}

	// Token: 0x1700000A RID: 10
	T IReadOnlyList<T>.this[int index]
	{
		get
		{
			return this._items[index];
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x0600001B RID: 27 RVA: 0x0000222B File Offset: 0x0000042B
	int ICollection<T>.Count
	{
		get
		{
			return this._items.Length;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600001C RID: 28 RVA: 0x00002235 File Offset: 0x00000435
	bool ICollection<T>.IsReadOnly
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002238 File Offset: 0x00000438
	void ICollection<T>.Add(T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x0600001E RID: 30 RVA: 0x0000223F File Offset: 0x0000043F
	void ICollection<T>.Clear()
	{
		throw new NotSupportedException();
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002246 File Offset: 0x00000446
	bool ICollection<T>.Contains(T item)
	{
		return this._items.Contains(item);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002254 File Offset: 0x00000454
	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		this._items.CopyTo(array, arrayIndex);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002264 File Offset: 0x00000464
	bool ICollection<T>.Remove(T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x1700000D RID: 13
	T IList<T>.this[int index]
	{
		get
		{
			return this._items[index];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00002280 File Offset: 0x00000480
	int IList<T>.IndexOf(T item)
	{
		return this._items.IndexOf(item);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000228E File Offset: 0x0000048E
	void IList<T>.Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002295 File Offset: 0x00000495
	void IList<T>.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	// Token: 0x04000003 RID: 3
	[CompilerGenerated]
	private readonly T[] _items;
}
