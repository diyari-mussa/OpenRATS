using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class RequiredModifierType : Mono.Cecil.TypeSpecification, Mono.Cecil.IModifierType
{
	private TypeReference modifier_type;

	public TypeReference ModifierType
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

	private string Suffix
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

	public override bool IsRequiredModifier => true;

	public override bool ContainsGenericParameter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RequiredModifierType(TypeReference modifierType, TypeReference type)
	{
		throw new Exception("禁");
	}

	static RequiredModifierType()
	{
		NETShieldRT.Execute();
	}
}
