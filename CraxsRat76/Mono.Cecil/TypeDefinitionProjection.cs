using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class TypeDefinitionProjection
{
	public readonly TypeAttributes Attributes;

	public readonly string Name;

	public readonly Mono.Cecil.TypeDefinitionTreatment Treatment;

	public readonly Collection<MethodDefinition> RedirectedMethods;

	public readonly Collection<KeyValuePair<InterfaceImplementation, InterfaceImplementation>> RedirectedInterfaces;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinitionProjection(TypeDefinition type, Mono.Cecil.TypeDefinitionTreatment treatment, Collection<MethodDefinition> redirectedMethods, Collection<KeyValuePair<InterfaceImplementation, InterfaceImplementation>> redirectedInterfaces)
	{
		throw new Exception("禁");
	}

	static TypeDefinitionProjection()
	{
		NETShieldRT.Execute();
	}
}
