using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

[DebuggerDisplay("{AttributeType}")]
public sealed class SecurityAttribute : Mono.Cecil.ICustomAttribute
{
	private TypeReference attribute_type;

	internal Collection<CustomAttributeNamedArgument> fields;

	internal Collection<CustomAttributeNamedArgument> properties;

	public TypeReference AttributeType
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

	public bool HasFields
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomAttributeNamedArgument> Fields
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasProperties
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomAttributeNamedArgument> Properties
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	bool Mono.Cecil.ICustomAttribute.HasConstructorArguments => false;

	Collection<CustomAttributeArgument> Mono.Cecil.ICustomAttribute.ConstructorArguments
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SecurityAttribute(TypeReference attributeType)
	{
		throw new Exception("禁");
	}

	static SecurityAttribute()
	{
		NETShieldRT.Execute();
	}
}
