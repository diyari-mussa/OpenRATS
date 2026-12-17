using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal class InterfaceImplementationCollection : Collection<InterfaceImplementation>
{
	private readonly TypeDefinition type;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal InterfaceImplementationCollection(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal InterfaceImplementationCollection(TypeDefinition type, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(InterfaceImplementation item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(InterfaceImplementation item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(InterfaceImplementation item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(InterfaceImplementation item, int index)
	{
		throw new Exception("禁");
	}

	static InterfaceImplementationCollection()
	{
		NETShieldRT.Execute();
	}
}
