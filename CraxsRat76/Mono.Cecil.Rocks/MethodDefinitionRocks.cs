using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Rocks;

internal static class MethodDefinitionRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodDefinition GetBaseMethod(this MethodDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodDefinition GetOriginalBaseMethod(this MethodDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeDefinition ResolveBaseType(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static MethodDefinition GetMatchingMethod(TypeDefinition type, MethodDefinition method)
	{
		throw new Exception("禁");
	}

	static MethodDefinitionRocks()
	{
		NETShieldRT.Execute();
	}
}
