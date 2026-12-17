using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public class MarshalInfo
{
	internal NativeType native;

	public NativeType NativeType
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
	public MarshalInfo(NativeType native)
	{
		throw new Exception("禁");
	}

	static MarshalInfo()
	{
		NETShieldRT.Execute();
	}
}
