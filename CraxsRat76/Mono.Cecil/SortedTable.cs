using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal abstract class SortedTable<TRow> : Mono.Cecil.MetadataTable<TRow>, IComparer<TRow> where TRow : struct
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public sealed override void Sort()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static int Compare(uint x, uint y)
	{
		throw new Exception("禁");
	}

	public abstract int Compare(TRow x, TRow y);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected SortedTable()
	{
		throw new Exception("禁");
	}

	static SortedTable()
	{
		NETShieldRT.Execute();
	}
}
