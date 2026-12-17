using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class MemberDefinitionCollection<T> : Collection<T> where T : IMemberDefinition
{
	private TypeDefinition container;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MemberDefinitionCollection(TypeDefinition container)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MemberDefinitionCollection(TypeDefinition container, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected sealed override void OnSet(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected sealed override void OnInsert(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected sealed override void OnRemove(T item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected sealed override void OnClear()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Attach(T element)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Detach(T element)
	{
		throw new Exception("禁");
	}

	static MemberDefinitionCollection()
	{
		NETShieldRT.Execute();
	}
}
