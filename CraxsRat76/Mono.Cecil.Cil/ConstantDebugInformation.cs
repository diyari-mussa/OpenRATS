using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public sealed class ConstantDebugInformation : DebugInformation
{
	private string name;

	private TypeReference constant_type;

	private object value;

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

	public TypeReference ConstantType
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

	public object Value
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
	public ConstantDebugInformation(string name, TypeReference constant_type, object value)
	{
		throw new Exception("禁");
	}

	static ConstantDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
