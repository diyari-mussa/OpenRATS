using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Rocks;

public static class ModuleDefinitionRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<TypeDefinition> GetAllTypes(this ModuleDefinition self)
	{
		throw new Exception("禁");
	}

	static ModuleDefinitionRocks()
	{
		NETShieldRT.Execute();
	}
}
