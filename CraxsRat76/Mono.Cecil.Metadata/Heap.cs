using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal abstract class Heap
{
	public int IndexSize;

	internal readonly byte[] data;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Heap(byte[] data)
	{
		throw new Exception("禁");
	}

	static Heap()
	{
		NETShieldRT.Execute();
	}
}
