using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal class DefaultMetadataImporter : IMetadataImporter
{
	protected readonly ModuleDefinition module;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultMetadataImporter(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportType(TypeReference type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual IMetadataScope ImportScope(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected IMetadataScope ImportScope(IMetadataScope scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual AssemblyNameReference ImportReference(AssemblyNameReference name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ImportGenericParameters(IGenericParameterProvider imported, IGenericParameterProvider original)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportTypeSpecification(TypeReference type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FieldReference ImportField(FieldReference field, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodReference ImportMethod(MethodReference method, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.MethodSpecification ImportMethodSpecification(MethodReference method, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual TypeReference ImportReference(TypeReference type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual FieldReference ImportReference(FieldReference field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodReference ImportReference(MethodReference method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	static DefaultMetadataImporter()
	{
		NETShieldRT.Execute();
	}
}
