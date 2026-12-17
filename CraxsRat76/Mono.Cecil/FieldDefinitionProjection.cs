using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class FieldDefinitionProjection
{
	public readonly FieldAttributes Attributes;

	public readonly Mono.Cecil.FieldDefinitionTreatment Treatment;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldDefinitionProjection(FieldDefinition field, Mono.Cecil.FieldDefinitionTreatment treatment)
	{
		throw new Exception("禁");
	}

	static FieldDefinitionProjection()
	{
		NETShieldRT.Execute();
	}
}
