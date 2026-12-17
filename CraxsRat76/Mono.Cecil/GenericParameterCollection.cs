using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class GenericParameterCollection : Collection<GenericParameter>
{
	private readonly IGenericParameterProvider owner;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal GenericParameterCollection(IGenericParameterProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal GenericParameterCollection(IGenericParameterProvider owner, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(GenericParameter item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(GenericParameter item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(GenericParameter item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UpdateGenericParameter(GenericParameter item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(GenericParameter item, int index)
	{
		throw new Exception("禁");
	}

	static GenericParameterCollection()
	{
		NETShieldRT.Execute();
	}
}
