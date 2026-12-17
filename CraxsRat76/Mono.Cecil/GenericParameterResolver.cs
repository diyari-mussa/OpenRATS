using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil;

internal sealed class GenericParameterResolver
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeReference ResolveReturnTypeIfNeeded(MethodReference methodReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeReference ResolveFieldTypeIfNeeded(FieldReference fieldReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeReference ResolveParameterTypeIfNeeded(MethodReference method, ParameterReference parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeReference ResolveVariableTypeIfNeeded(MethodReference method, VariableReference variable)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference ResolveIfNeeded(Mono.Cecil.IGenericInstance genericInstanceMethod, Mono.Cecil.IGenericInstance declaringGenericInstanceType, TypeReference parameterType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference ResolveIfNeeded(Mono.Cecil.IGenericInstance genericInstanceMethod, Mono.Cecil.IGenericInstance genericInstanceType, GenericParameter genericParameterElement)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.ArrayType ResolveIfNeeded(Mono.Cecil.IGenericInstance genericInstanceMethod, Mono.Cecil.IGenericInstance genericInstanceType, Mono.Cecil.ArrayType arrayType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.ByReferenceType ResolveIfNeeded(Mono.Cecil.IGenericInstance genericInstanceMethod, Mono.Cecil.IGenericInstance genericInstanceType, Mono.Cecil.ByReferenceType byReferenceType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.GenericInstanceType ResolveIfNeeded(Mono.Cecil.IGenericInstance genericInstanceMethod, Mono.Cecil.IGenericInstance genericInstanceType, Mono.Cecil.GenericInstanceType genericInstanceType1)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool ContainsGenericParameters(TypeReference typeReference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GenericParameterResolver()
	{
		throw new Exception("禁");
	}

	static GenericParameterResolver()
	{
		NETShieldRT.Execute();
	}
}
