using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Rocks;

internal static class TypeReferenceRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.ArrayType MakeArrayType(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.ArrayType MakeArrayType(this TypeReference self, int rank)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PointerType MakePointerType(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.ByReferenceType MakeByReferenceType(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.OptionalModifierType MakeOptionalModifierType(this TypeReference self, TypeReference modifierType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.RequiredModifierType MakeRequiredModifierType(this TypeReference self, TypeReference modifierType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.GenericInstanceType MakeGenericInstanceType(this TypeReference self, params TypeReference[] arguments)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PinnedType MakePinnedType(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.SentinelType MakeSentinelType(this TypeReference self)
	{
		throw new Exception("禁");
	}

	static TypeReferenceRocks()
	{
		NETShieldRT.Execute();
	}
}
