using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class SafeArrayMarshalInfo : MarshalInfo
{
	internal Mono.Cecil.VariantType element_type;

	public Mono.Cecil.VariantType ElementType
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
	public SafeArrayMarshalInfo()
	{
		throw new Exception("禁");
	}

	static SafeArrayMarshalInfo()
	{
		NETShieldRT.Execute();
	}
}
