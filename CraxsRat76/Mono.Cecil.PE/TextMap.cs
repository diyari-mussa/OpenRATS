using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.PE;

internal sealed class TextMap
{
	private readonly Mono.Cecil.Range[] map;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMap(Mono.Cecil.PE.TextSegment segment, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMap(Mono.Cecil.PE.TextSegment segment, int length, int align)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMap(Mono.Cecil.PE.TextSegment segment, Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.Range GetRange(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.DataDirectory GetDataDirectory(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetRVA(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetNextRVA(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetLength(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetStart(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint ComputeStart(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetLength()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TextMap()
	{
		throw new Exception("禁");
	}

	static TextMap()
	{
		NETShieldRT.Execute();
	}
}
