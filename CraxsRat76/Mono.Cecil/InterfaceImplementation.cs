using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public sealed class InterfaceImplementation : ICustomAttributeProvider, IMetadataTokenProvider
{
	internal TypeDefinition type;

	internal MetadataToken token;

	private TypeReference interface_type;

	private Collection<CustomAttribute> custom_attributes;

	public TypeReference InterfaceType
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
	internal InterfaceImplementation(TypeReference interfaceType, MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public InterfaceImplementation(TypeReference interfaceType)
	{
		throw new Exception("禁");
	}

	static InterfaceImplementation()
	{
		NETShieldRT.Execute();
	}
}
