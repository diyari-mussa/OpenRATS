using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class PdbHeapBuffer : Mono.Cecil.Metadata.HeapBuffer
{
	public override bool IsEmpty => false;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PdbHeapBuffer()
	{
		throw new Exception("禁");
	}

	static PdbHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
