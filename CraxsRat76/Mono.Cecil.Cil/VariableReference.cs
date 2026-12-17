using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public abstract class VariableReference
{
	internal int index;

	protected TypeReference variable_type;

	public TypeReference VariableType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public int Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal VariableReference(TypeReference variable_type)
	{
		throw new Exception("禁");
	}

	public abstract VariableDefinition Resolve();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static VariableReference()
	{
		NETShieldRT.Execute();
	}
}
