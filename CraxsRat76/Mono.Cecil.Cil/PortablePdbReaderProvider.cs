using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class PortablePdbReaderProvider : ISymbolReaderProvider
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
	private ISymbolReader GetSymbolReader(ModuleDefinition module, Mono.Disposable<Stream> symbolStream, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PortablePdbReaderProvider()
	{
		throw new Exception("禁");
	}

	static PortablePdbReaderProvider()
	{
		NETShieldRT.Execute();
	}
}
