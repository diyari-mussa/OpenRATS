using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

internal sealed class VariableDefinitionCollection : Collection<VariableDefinition>
{
	private readonly MethodDefinition method;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal VariableDefinitionCollection(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal VariableDefinitionCollection(MethodDefinition method, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(VariableDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(VariableDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(VariableDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(VariableDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UpdateVariableIndices(int startIndex, int offset, VariableDefinition variableToRemove = null)
	{
		throw new Exception("禁");
	}

	static VariableDefinitionCollection()
	{
		NETShieldRT.Execute();
	}
}
