using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000004 RID: 4
[CompilerGenerated]
internal sealed class <>z__ReadOnlySingleElementList<T> : IEnumerable, ICollection, IList, IEnumerable<T>, IReadOnlyCollection<T>, IReadOnlyList<T>, ICollection<T>, IList<T>
{
	// Token: 0x06000027 RID: 39 RVA: 0x0000229C File Offset: 0x0000049C
	public <>z__ReadOnlySingleElementList(T item)
	{
		this._item = item;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000022AC File Offset: 0x000004AC
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new <>z__ReadOnlySingleElementList<T>.Enumerator(this._item);
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000029 RID: 41 RVA: 0x000022B9 File Offset: 0x000004B9
	int ICollection.Count
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600002A RID: 42 RVA: 0x000022BC File Offset: 0x000004BC
	bool ICollection.IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600002B RID: 43 RVA: 0x000022BF File Offset: 0x000004BF
	object ICollection.SyncRoot
	{
		get
		{
			return this;
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000022C2 File Offset: 0x000004C2
	void ICollection.CopyTo(Array array, int index)
	{
		array.SetValue(this._item, index);
	}

	// Token: 0x17000011 RID: 17
	object IList.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this._item;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x0600002F RID: 47 RVA: 0x000022F4 File Offset: 0x000004F4
	bool IList.IsFixedSize
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000030 RID: 48 RVA: 0x000022F7 File Offset: 0x000004F7
	bool IList.IsReadOnly
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000022FA File Offset: 0x000004FA
	int IList.Add(object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002301 File Offset: 0x00000501
	void IList.Clear()
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002308 File Offset: 0x00000508
	bool IList.Contains(object value)
	{
		return EqualityComparer<T>.Default.Equals(this._item, (T)((object)value));
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002320 File Offset: 0x00000520
	int IList.IndexOf(object value)
	{
		return EqualityComparer<T>.Default.Equals(this._item, (T)((object)value)) ? 0 : (-1);
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0000233E File Offset: 0x0000053E
	void IList.Insert(int index, object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002345 File Offset: 0x00000545
	void IList.Remove(object value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0000234C File Offset: 0x0000054C
	void IList.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00002353 File Offset: 0x00000553
	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new <>z__ReadOnlySingleElementList<T>.Enumerator(this._item);
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000039 RID: 57 RVA: 0x00002360 File Offset: 0x00000560
	int IReadOnlyCollection<T>.Count
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000015 RID: 21
	T IReadOnlyList<T>.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this._item;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x0600003B RID: 59 RVA: 0x00002374 File Offset: 0x00000574
	int ICollection<T>.Count
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600003C RID: 60 RVA: 0x00002377 File Offset: 0x00000577
	bool ICollection<T>.IsReadOnly
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0000237A File Offset: 0x0000057A
	void ICollection<T>.Add(T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00002381 File Offset: 0x00000581
	void ICollection<T>.Clear()
	{
		throw new NotSupportedException();
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00002388 File Offset: 0x00000588
	bool ICollection<T>.Contains(T item)
	{
		return EqualityComparer<T>.Default.Equals(this._item, item);
	}

	// Token: 0x06000040 RID: 64 RVA: 0x0000239B File Offset: 0x0000059B
	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		array[arrayIndex] = this._item;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x000023AA File Offset: 0x000005AA
	bool ICollection<T>.Remove(T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x17000018 RID: 24
	T IList<T>.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this._item;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x06000044 RID: 68 RVA: 0x000023C9 File Offset: 0x000005C9
	int IList<T>.IndexOf(T item)
	{
		return EqualityComparer<T>.Default.Equals(this._item, item) ? 0 : (-1);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x000023E2 File Offset: 0x000005E2
	void IList<T>.Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06000046 RID: 70 RVA: 0x000023E9 File Offset: 0x000005E9
	void IList<T>.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	// Token: 0x04000004 RID: 4
	[CompilerGenerated]
	private readonly T _item;

	// Token: 0x02000330 RID: 816
	private sealed class Enumerator : IDisposable, IEnumerator, IEnumerator<T>
	{
		// Token: 0x06001ABF RID: 6847 RVA: 0x000DE6D2 File Offset: 0x000DC8D2
		public Enumerator(T item)
		{
			this.System.Collections.Generic.IEnumerator<T>.Current = item;
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x000DE6E2 File Offset: 0x000DC8E2
		object IEnumerator.Current
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x000DE6EF File Offset: 0x000DC8EF
		T IEnumerator<T>.Current
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000DE6F8 File Offset: 0x000DC8F8
		bool IEnumerator.MoveNext()
		{
			return !this._moveNextCalled && (this._moveNextCalled = true);
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000DE71A File Offset: 0x000DC91A
		void IEnumerator.Reset()
		{
			this._moveNextCalled = false;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000DE723 File Offset: 0x000DC923
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04000E76 RID: 3702
		[CompilerGenerated]
		private readonly T _item;

		// Token: 0x04000E77 RID: 3703
		[CompilerGenerated]
		private bool _moveNextCalled;
	}
}
