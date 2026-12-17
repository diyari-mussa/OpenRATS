using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal class StringHeapBuffer : Mono.Cecil.Metadata.HeapBuffer
{
	private class SuffixSort : IComparer<KeyValuePair<string, uint>>
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Compare(KeyValuePair<string, uint> xPair, KeyValuePair<string, uint> yPair)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SuffixSort()
		{
			throw new Exception("禁");
		}

		static SuffixSort()
		{
			NETShieldRT.Execute();
		}
	}

	protected Dictionary<string, uint> strings;

	public sealed override bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StringHeapBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual uint GetStringIndex(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint[] WriteStrings()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static List<KeyValuePair<string, uint>> SortStrings(Dictionary<string, uint> strings)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsLowSurrogateChar(int c)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void WriteString(string @string)
	{
		throw new Exception("禁");
	}

	static StringHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
