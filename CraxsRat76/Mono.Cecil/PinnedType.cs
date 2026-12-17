using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class PinnedType : Mono.Cecil.TypeSpecification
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

	public override bool IsPinned => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PinnedType(TypeReference type)
	{
		throw new Exception("禁");
	}

	static PinnedType()
	{
		NETShieldRT.Execute();
	}
}
