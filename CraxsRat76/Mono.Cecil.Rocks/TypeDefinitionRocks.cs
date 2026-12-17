using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Rocks;

public static class TypeDefinitionRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<MethodDefinition> GetConstructors(this TypeDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodDefinition GetStaticConstructor(this TypeDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<MethodDefinition> GetMethods(this TypeDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeReference GetEnumUnderlyingType(this TypeDefinition self)
	{
		throw new Exception("禁");
	}

	static TypeDefinitionRocks()
	{
		NETShieldRT.Execute();
	}
}
