using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public abstract class PropertyReference : MemberReference
{
	private TypeReference property_type;

	public TypeReference PropertyType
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

	public abstract Collection<ParameterDefinition> Parameters { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PropertyReference(string name, TypeReference propertyType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IMemberDefinition ResolveDefinition()
	{
		throw new Exception("禁");
	}

	public new abstract PropertyDefinition Resolve();

	static PropertyReference()
	{
		NETShieldRT.Execute();
	}
}
