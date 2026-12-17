using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class UserStringHeap : Mono.Cecil.Metadata.StringHeap
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public UserStringHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string ReadStringAt(uint index)
	{
		throw new Exception("禁");
	}

	static UserStringHeap()
	{
		NETShieldRT.Execute();
	}
}
