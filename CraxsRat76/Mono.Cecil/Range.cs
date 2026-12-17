using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal struct Range
{
	public uint Start;

	public uint Length;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Range(uint index, uint length)
	{
		throw new Exception("禁");
	}

	static Range()
	{
		NETShieldRT.Execute();
	}
}
