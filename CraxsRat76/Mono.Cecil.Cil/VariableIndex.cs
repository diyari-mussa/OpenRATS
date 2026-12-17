using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal struct VariableIndex
{
	private readonly VariableDefinition variable;

	private readonly int? index;

	public int Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal bool IsResolved
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal VariableDefinition ResolvedVariable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VariableIndex(VariableDefinition variable)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VariableIndex(int index)
	{
		throw new Exception("禁");
	}

	static VariableIndex()
	{
		NETShieldRT.Execute();
	}
}
