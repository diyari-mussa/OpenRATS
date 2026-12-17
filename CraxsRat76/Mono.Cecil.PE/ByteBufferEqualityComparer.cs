using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.PE;

internal sealed class ByteBufferEqualityComparer : IEqualityComparer<Mono.Cecil.PE.ByteBuffer>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Mono.Cecil.PE.ByteBuffer x, Mono.Cecil.PE.ByteBuffer y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetHashCode(Mono.Cecil.PE.ByteBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ByteBufferEqualityComparer()
	{
		throw new Exception("禁");
	}

	static ByteBufferEqualityComparer()
	{
		NETShieldRT.Execute();
	}
}
