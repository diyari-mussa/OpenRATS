using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class FixedArrayMarshalInfo : MarshalInfo
{
	internal NativeType element_type;

	internal int size;

	public NativeType ElementType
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
	public FixedArrayMarshalInfo()
	{
		throw new Exception("禁");
	}

	static FixedArrayMarshalInfo()
	{
		NETShieldRT.Execute();
	}
}
