using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Pdb;

internal sealed class PdbWriterProvider : ISymbolWriterProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool HasPortablePdbSymbols(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PdbWriterProvider()
	{
		throw new Exception("禁");
	}

	static PdbWriterProvider()
	{
		NETShieldRT.Execute();
	}
}
