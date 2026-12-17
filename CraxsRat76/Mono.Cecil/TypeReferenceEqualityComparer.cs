using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class TypeReferenceEqualityComparer : EqualityComparer<TypeReference>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(TypeReference x, TypeReference y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode(TypeReference obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool AreEqual(TypeReference a, TypeReference b, Mono.Cecil.TypeComparisonMode comparisonMode = Mono.Cecil.TypeComparisonMode.Exact)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreEqual(GenericParameter a, GenericParameter b, Mono.Cecil.TypeComparisonMode comparisonMode = Mono.Cecil.TypeComparisonMode.Exact)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreEqual(Mono.Cecil.GenericInstanceType a, Mono.Cecil.GenericInstanceType b, Mono.Cecil.TypeComparisonMode comparisonMode = Mono.Cecil.TypeComparisonMode.Exact)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetHashCodeFor(TypeReference obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReferenceEqualityComparer()
	{
		throw new Exception("禁");
	}

	static TypeReferenceEqualityComparer()
	{
		NETShieldRT.Execute();
	}
}
