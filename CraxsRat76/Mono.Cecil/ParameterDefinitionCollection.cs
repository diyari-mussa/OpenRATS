using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class ParameterDefinitionCollection : Collection<ParameterDefinition>
{
	private readonly IMethodSignature method;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ParameterDefinitionCollection(IMethodSignature method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ParameterDefinitionCollection(IMethodSignature method, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(ParameterDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(ParameterDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(ParameterDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(ParameterDefinition item, int index)
	{
		throw new Exception("禁");
	}

	static ParameterDefinitionCollection()
	{
		NETShieldRT.Execute();
	}
}
