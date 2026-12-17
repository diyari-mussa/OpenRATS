using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public sealed class GenericParameterConstraint : ICustomAttributeProvider, IMetadataTokenProvider
{
	internal GenericParameter generic_parameter;

	internal MetadataToken token;

	private TypeReference constraint_type;

	private Collection<CustomAttribute> custom_attributes;

	public TypeReference ConstraintType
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

	public bool HasCustomAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomAttribute> CustomAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public MetadataToken MetadataToken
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
	internal GenericParameterConstraint(TypeReference constraintType, MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GenericParameterConstraint(TypeReference constraintType)
	{
		throw new Exception("禁");
	}

	static GenericParameterConstraint()
	{
		NETShieldRT.Execute();
	}
}
