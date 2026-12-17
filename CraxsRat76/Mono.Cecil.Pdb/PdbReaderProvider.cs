using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Pdb;

internal sealed class PdbReaderProvider : ISymbolReaderProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReader GetSymbolReader(ModuleDefinition module, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReader GetSymbolReader(ModuleDefinition module, Stream symbolStream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PdbReaderProvider()
	{
		throw new Exception("禁");
	}

	static PdbReaderProvider()
	{
		NETShieldRT.Execute();
	}
}
