using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class MethodDefinitionProjection
{
	public readonly MethodAttributes Attributes;

	public readonly MethodImplAttributes ImplAttributes;

	public readonly string Name;

	public readonly Mono.Cecil.MethodDefinitionTreatment Treatment;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDefinitionProjection(MethodDefinition method, Mono.Cecil.MethodDefinitionTreatment treatment)
	{
		throw new Exception("禁");
	}

	static MethodDefinitionProjection()
	{
		NETShieldRT.Execute();
	}
}
