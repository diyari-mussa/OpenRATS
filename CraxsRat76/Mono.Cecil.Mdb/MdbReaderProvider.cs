using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Mdb;

internal sealed class MdbReaderProvider : ISymbolReaderProvider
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
	public MdbReaderProvider()
	{
		throw new Exception("禁");
	}

	static MdbReaderProvider()
	{
		NETShieldRT.Execute();
	}
}
