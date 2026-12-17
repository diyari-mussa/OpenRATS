using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public sealed class VariableDefinition : VariableReference
{
	public bool IsPinned
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VariableDefinition(TypeReference variableType)
	{
		throw new Exception("禁");
	}

	public override VariableDefinition Resolve()
	{
		return this;
	}

	static VariableDefinition()
	{
		NETShieldRT.Execute();
	}
}
