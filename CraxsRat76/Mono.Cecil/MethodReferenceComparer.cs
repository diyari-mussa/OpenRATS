using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class MethodReferenceComparer : EqualityComparer<MethodReference>
{
	[ThreadStatic]
	private static List<MethodReference> xComparisonStack;

	[ThreadStatic]
	private static List<MethodReference> yComparisonStack;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(MethodReference x, MethodReference y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode(MethodReference obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool AreEqual(MethodReference x, MethodReference y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool AreSignaturesEqual(MethodReference x, MethodReference y, Mono.Cecil.TypeComparisonMode comparisonMode = Mono.Cecil.TypeComparisonMode.Exact)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetHashCodeFor(MethodReference obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReferenceComparer()
	{
		throw new Exception("禁");
	}

	static MethodReferenceComparer()
	{
		NETShieldRT.Execute();
	}
}
