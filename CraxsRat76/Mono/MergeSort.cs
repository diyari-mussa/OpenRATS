using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono;

internal class MergeSort<T>
{
	private readonly T[] elements;

	private readonly T[] buffer;

	private readonly IComparer<T> comparer;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MergeSort(T[] elements, IComparer<T> comparer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Sort(T[] source, IComparer<T> comparer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Sort(T[] source, int start, int length, IComparer<T> comparer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Sort(int start, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TopDownSplitMerge(T[] a, T[] b, int start, int end)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TopDownMerge(T[] a, T[] b, int start, int middle, int end)
	{
		throw new Exception("禁");
	}

	static MergeSort()
	{
		NETShieldRT.Execute();
	}
}
