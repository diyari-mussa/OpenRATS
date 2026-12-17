using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class TypeReferenceProjection
{
	public readonly string Name;

	public readonly string Namespace;

	public readonly IMetadataScope Scope;

	public readonly Mono.Cecil.TypeReferenceTreatment Treatment;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReferenceProjection(TypeReference type, Mono.Cecil.TypeReferenceTreatment treatment)
	{
		throw new Exception("禁");
	}

	static TypeReferenceProjection()
	{
		NETShieldRT.Execute();
	}
}
