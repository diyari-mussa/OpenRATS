using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class EmbeddedPortablePdbReaderProvider : ISymbolReaderProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReader GetSymbolReader(ModuleDefinition module, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Stream GetPortablePdbStream(ImageDebugHeaderEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReader GetSymbolReader(ModuleDefinition module, Stream symbolStream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EmbeddedPortablePdbReaderProvider()
	{
		throw new Exception("禁");
	}

	static EmbeddedPortablePdbReaderProvider()
	{
		NETShieldRT.Execute();
	}
}
