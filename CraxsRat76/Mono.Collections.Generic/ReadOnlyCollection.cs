using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Collections.Generic;

internal sealed class ReadOnlyCollection<T> : Collection<T>, ICollection<T>, IEnumerable<T>, ICollection, IEnumerable, IList
{
	private static Mono.Collections.Generic.ReadOnlyCollection<T> empty;

	public static Mono.Collections.Generic.ReadOnlyCollection<T> Empty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	bool ICollection<T>.IsReadOnly => true;

	bool IList.IsFixedSize => true;

	bool IList.IsReadOnly => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ReadOnlyCollection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection(T[] array)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection(Collection<T> collection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Initialize(T[] items, int size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal override void Grow(int desired)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnClear()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(T item, int index)
	{
		throw new Exception("禁");
	}

	static ReadOnlyCollection()
	{
		NETShieldRT.Execute();
	}
}
