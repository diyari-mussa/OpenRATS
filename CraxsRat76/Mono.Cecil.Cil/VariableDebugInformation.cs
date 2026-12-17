using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public sealed class VariableDebugInformation : DebugInformation
{
	private string name;

	private ushort attributes;

	internal Mono.Cecil.Cil.VariableIndex index;

	public int Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public string Name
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

	public VariableAttributes Attributes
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

	public bool IsDebuggerHidden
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal VariableDebugInformation(int index, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VariableDebugInformation(VariableDefinition variable, string name)
	{
		throw new Exception("禁");
	}

	static VariableDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
