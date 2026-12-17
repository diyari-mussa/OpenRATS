using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class PortablePdbWriterProvider : ISymbolWriterProvider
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
	private ISymbolWriter GetSymbolWriter(ModuleDefinition module, Mono.Disposable<Stream> stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PortablePdbWriterProvider()
	{
		throw new Exception("禁");
	}

	static PortablePdbWriterProvider()
	{
		NETShieldRT.Execute();
	}
}
