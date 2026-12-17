using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public class TypeReference : MemberReference, IGenericParameterProvider, Mono.Cecil.IGenericContext, IMetadataTokenProvider
{
	private string @namespace;

	private bool value_type;

	internal IMetadataScope scope;

	internal ModuleDefinition module;

	internal Mono.Cecil.Metadata.ElementType etype;

	private string fullname;

	protected Collection<GenericParameter> generic_parameters;

	public override string Name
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

	public virtual string Namespace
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

	public virtual bool IsValueType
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

	public override ModuleDefinition Module
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal Mono.Cecil.TypeReferenceProjection WindowsRuntimeProjection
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

	IGenericParameterProvider Mono.Cecil.IGenericContext.Type => this;

	IGenericParameterProvider Mono.Cecil.IGenericContext.Method => null;

	GenericParameterType IGenericParameterProvider.GenericParameterType => GenericParameterType.Type;

	public virtual bool HasGenericParameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual Collection<GenericParameter> GenericParameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual IMetadataScope Scope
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

	public bool IsNested
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override TypeReference DeclaringType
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

	public override string FullName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual bool IsByReference => false;

	public virtual bool IsPointer => false;

	public virtual bool IsSentinel => false;

	public virtual bool IsArray => false;

	public virtual bool IsGenericParameter => false;

	public virtual bool IsGenericInstance => false;

	public virtual bool IsRequiredModifier => false;

	public virtual bool IsOptionalModifier => false;

	public virtual bool IsPinned => false;

	public virtual bool IsFunctionPointer => false;

	public virtual bool IsPrimitive
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual MetadataType MetadataType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected TypeReference(string @namespace, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference(string @namespace, string name, ModuleDefinition module, IMetadataScope scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference(string @namespace, string name, ModuleDefinition module, IMetadataScope scope, bool valueType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void ClearFullName()
	{
		throw new Exception("禁");
	}

	public virtual TypeReference GetElementType()
	{
		return this;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IMemberDefinition ResolveDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new virtual TypeDefinition Resolve()
	{
		throw new Exception("禁");
	}

	static TypeReference()
	{
		NETShieldRT.Execute();
	}
}
