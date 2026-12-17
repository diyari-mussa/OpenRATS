using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class SentinelType : Mono.Cecil.TypeSpecification
{
	public override bool IsValueType
	{
		get
		{
			return false;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public override bool IsSentinel => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SentinelType(TypeReference type)
	{
		throw new Exception("禁");
	}

	static SentinelType()
	{
		NETShieldRT.Execute();
	}
}
