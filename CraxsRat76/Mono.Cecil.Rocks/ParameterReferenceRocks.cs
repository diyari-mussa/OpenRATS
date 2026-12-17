using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Rocks;

internal static class ParameterReferenceRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetSequence(this ParameterReference self)
	{
		throw new Exception("禁");
	}

	static ParameterReferenceRocks()
	{
		NETShieldRT.Execute();
	}
}
