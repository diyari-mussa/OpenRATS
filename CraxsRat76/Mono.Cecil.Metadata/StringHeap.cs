using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal class StringHeap : Mono.Cecil.Metadata.Heap
{
	private readonly Dictionary<uint, string> strings;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StringHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string Read(uint index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual string ReadStringAt(uint index)
	{
		throw new Exception("禁");
	}

	static StringHeap()
	{
		NETShieldRT.Execute();
	}
}
