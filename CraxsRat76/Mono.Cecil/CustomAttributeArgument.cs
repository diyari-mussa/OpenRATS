using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public struct CustomAttributeArgument
{
	private readonly TypeReference type;

	private readonly object value;

	public TypeReference Type
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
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
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CustomAttributeArgument(TypeReference type, object value)
	{
		throw new Exception("禁");
	}

	static CustomAttributeArgument()
	{
		NETShieldRT.Execute();
	}
}
