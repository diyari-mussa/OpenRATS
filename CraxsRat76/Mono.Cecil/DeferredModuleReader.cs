using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil;

internal sealed class DeferredModuleReader : Mono.Cecil.ModuleReader
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeferredModuleReader(Mono.Cecil.PE.Image image)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ReadModule()
	{
		throw new Exception("禁");
	}

	public override void ReadSymbols(ModuleDefinition module)
	{
	}

	static DeferredModuleReader()
	{
		NETShieldRT.Execute();
	}
}
