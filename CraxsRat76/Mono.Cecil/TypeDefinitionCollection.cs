using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class TypeDefinitionCollection : Collection<TypeDefinition>
{
	private readonly ModuleDefinition container;

	private readonly Dictionary<Mono.Cecil.Metadata.Row<string, string>, TypeDefinition> name_cache;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal TypeDefinitionCollection(ModuleDefinition container)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal TypeDefinitionCollection(ModuleDefinition container, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(TypeDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(TypeDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(TypeDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(TypeDefinition item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnClear()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Attach(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Detach(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetType(string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetType(string @namespace, string name)
	{
		throw new Exception("禁");
	}

	static TypeDefinitionCollection()
	{
		NETShieldRT.Execute();
	}
}
