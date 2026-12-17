using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal class MetadataResolver : IMetadataResolver
{
	private readonly IAssemblyResolver assembly_resolver;

	public IAssemblyResolver AssemblyResolver
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataResolver(IAssemblyResolver assemblyResolver)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual TypeDefinition Resolve(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeDefinition GetType(ModuleDefinition module, TypeReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeDefinition GetTypeDefinition(ModuleDefinition module, TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual FieldDefinition Resolve(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FieldDefinition GetField(TypeDefinition type, FieldReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static FieldDefinition GetField(Collection<FieldDefinition> fields, FieldReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodDefinition Resolve(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodDefinition GetMethod(TypeDefinition type, MethodReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodDefinition GetMethod(Collection<MethodDefinition> methods, MethodReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(Collection<ParameterDefinition> a, Collection<ParameterDefinition> b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsVarArgCallTo(MethodDefinition method, MethodReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(Mono.Cecil.TypeSpecification a, Mono.Cecil.TypeSpecification b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(Mono.Cecil.ArrayType a, Mono.Cecil.ArrayType b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(Mono.Cecil.IModifierType a, Mono.Cecil.IModifierType b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(Mono.Cecil.GenericInstanceType a, Mono.Cecil.GenericInstanceType b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(GenericParameter a, GenericParameter b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AreSame(TypeReference a, TypeReference b)
	{
		throw new Exception("禁");
	}

	static MetadataResolver()
	{
		NETShieldRT.Execute();
	}
}
