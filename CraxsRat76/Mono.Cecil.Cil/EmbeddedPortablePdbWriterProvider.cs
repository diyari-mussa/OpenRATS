using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class EmbeddedPortablePdbWriterProvider : ISymbolWriterProvider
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
	public EmbeddedPortablePdbWriterProvider()
	{
		throw new Exception("禁");
	}

	static EmbeddedPortablePdbWriterProvider()
	{
		NETShieldRT.Execute();
	}
}
