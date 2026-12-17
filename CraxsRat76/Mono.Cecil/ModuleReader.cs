using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil;

internal abstract class ModuleReader
{
	protected readonly ModuleDefinition module;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ModuleReader(Mono.Cecil.PE.Image image, ReadingMode mode)
	{
		throw new Exception("禁");
	}

	protected abstract void ReadModule();

	public abstract void ReadSymbols(ModuleDefinition module);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void ReadModuleManifest(Mono.Cecil.MetadataReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadAssembly(Mono.Cecil.MetadataReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition CreateModule(Mono.Cecil.PE.Image image, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ReadSymbols(ModuleDefinition module, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void GetMetadataKind(ModuleDefinition module, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.ModuleReader CreateModuleReader(Mono.Cecil.PE.Image image, ReadingMode mode)
	{
		throw new Exception("禁");
	}

	static ModuleReader()
	{
		NETShieldRT.Execute();
	}
}
