using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public class MethodReference : MemberReference, IGenericParameterProvider, Mono.Cecil.IGenericContext, IMetadataTokenProvider, IMethodSignature
{
	internal Mono.Cecil.ParameterDefinitionCollection parameters;

	private MethodReturnType return_type;

	private bool has_this;

	private bool explicit_this;

	private MethodCallingConvention calling_convention;

	internal Collection<GenericParameter> generic_parameters;

	public virtual bool HasThis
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

	public virtual bool ExplicitThis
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

	public virtual MethodCallingConvention CallingConvention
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

	public virtual bool HasParameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual Collection<ParameterDefinition> Parameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	IGenericParameterProvider Mono.Cecil.IGenericContext.Type
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	IGenericParameterProvider Mono.Cecil.IGenericContext.Method => this;

	GenericParameterType IGenericParameterProvider.GenericParameterType => GenericParameterType.Method;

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

	public TypeReference ReturnType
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

	public virtual MethodReturnType MethodReturnType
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

	public virtual bool IsGenericInstance => false;

	public override bool ContainsGenericParameter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodReference()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference(string name, TypeReference returnType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference(string name, TypeReference returnType, TypeReference declaringType)
	{
		throw new Exception("禁");
	}

	public virtual MethodReference GetElementMethod()
	{
		return this;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IMemberDefinition ResolveDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new virtual MethodDefinition Resolve()
	{
		throw new Exception("禁");
	}

	static MethodReference()
	{
		NETShieldRT.Execute();
	}
}
