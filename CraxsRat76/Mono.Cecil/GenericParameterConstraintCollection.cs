using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal class GenericParameterConstraintCollection : Collection<GenericParameterConstraint>
{
	private readonly GenericParameter generic_parameter;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal GenericParameterConstraintCollection(GenericParameter genericParameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal GenericParameterConstraintCollection(GenericParameter genericParameter, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(GenericParameterConstraint item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(GenericParameterConstraint item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(GenericParameterConstraint item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(GenericParameterConstraint item, int index)
	{
		throw new Exception("禁");
	}

	static GenericParameterConstraintCollection()
	{
		NETShieldRT.Execute();
	}
}
