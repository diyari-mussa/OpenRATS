using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Mdb;

internal sealed class MdbWriterProvider : ISymbolWriterProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MdbWriterProvider()
	{
		throw new Exception("禁");
	}

	static MdbWriterProvider()
	{
		NETShieldRT.Execute();
	}
}
