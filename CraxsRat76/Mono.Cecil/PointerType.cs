using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class PointerType : Mono.Cecil.TypeSpecification
{
	public override string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override string FullName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override bool IsValueType
	{
		get
		{
			return false;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public override bool IsPointer => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PointerType(TypeReference type)
	{
		throw new Exception("禁");
	}

	static PointerType()
	{
		NETShieldRT.Execute();
	}
}
