using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class GuidHeap : Mono.Cecil.Metadata.Heap
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public GuidHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Guid Read(uint index)
	{
		throw new Exception("禁");
	}

	static GuidHeap()
	{
		NETShieldRT.Execute();
	}
}
