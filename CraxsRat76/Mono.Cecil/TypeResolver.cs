using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil;

internal sealed class TypeResolver
{
	private readonly Mono.Cecil.IGenericInstance _typeDefinitionContext;

	private readonly Mono.Cecil.IGenericInstance _methodDefinitionContext;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.TypeResolver For(TypeReference typeReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.TypeResolver For(TypeReference typeReference, MethodReference methodReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeResolver()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeResolver(Mono.Cecil.GenericInstanceType typeDefinitionContext)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeResolver(Mono.Cecil.GenericInstanceMethod methodDefinitionContext)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeResolver(Mono.Cecil.GenericInstanceType typeDefinitionContext, Mono.Cecil.GenericInstanceMethod methodDefinitionContext)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference Resolve(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference Resolve(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ResolveReturnType(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ResolveParameterType(MethodReference method, ParameterReference parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ResolveVariableType(MethodReference method, VariableReference variable)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ResolveFieldType(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference Resolve(TypeReference typeReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference Resolve(TypeReference typeReference, bool includeTypeDefinitions)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal Mono.Cecil.TypeResolver Nested(Mono.Cecil.GenericInstanceMethod genericInstanceMethod)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ResolveGenericParameter(GenericParameter genericParameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference HandleOwnerlessInvalidILCode(GenericParameter genericParameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool IsDummy()
	{
		throw new Exception("禁");
	}

	static TypeResolver()
	{
		NETShieldRT.Execute();
	}
}
