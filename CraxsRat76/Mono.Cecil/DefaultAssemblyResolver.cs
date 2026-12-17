using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal class DefaultAssemblyResolver : Mono.Cecil.BaseAssemblyResolver
{
	private readonly IDictionary<string, AssemblyDefinition> cache;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultAssemblyResolver()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override AssemblyDefinition Resolve(AssemblyNameReference name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void RegisterAssembly(AssemblyDefinition assembly)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void Dispose(bool disposing)
	{
		throw new Exception("禁");
	}

	static DefaultAssemblyResolver()
	{
		NETShieldRT.Execute();
	}
}
