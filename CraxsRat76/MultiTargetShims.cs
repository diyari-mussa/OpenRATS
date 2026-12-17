using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

internal static class MultiTargetShims
{
	private static readonly object[] _NoArgs = new object[0];

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Replace(this string self, string oldValue, string newValue, StringComparison comparison)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Contains(this string self, string value, StringComparison comparison)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetHashCode(this string self, StringComparison comparison)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int IndexOf(this string self, char value, StringComparison comparison)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int IndexOf(this string self, string value, StringComparison comparison)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeReference GetConstraintType(this GenericParameterConstraint constraint)
	{
		throw new Exception("禁");
	}
}
