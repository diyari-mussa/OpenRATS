using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public struct CustomAttributeNamedArgument
{
	private readonly string name;

	private readonly CustomAttributeArgument argument;

	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public CustomAttributeArgument Argument
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CustomAttributeNamedArgument(string name, CustomAttributeArgument argument)
	{
		throw new Exception("禁");
	}

	static CustomAttributeNamedArgument()
	{
		NETShieldRT.Execute();
	}
}
