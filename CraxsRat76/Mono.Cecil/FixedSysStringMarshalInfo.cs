using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class FixedSysStringMarshalInfo : MarshalInfo
{
	internal int size;

	public int Size
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FixedSysStringMarshalInfo()
	{
		throw new Exception("禁");
	}

	static FixedSysStringMarshalInfo()
	{
		NETShieldRT.Execute();
	}
}
