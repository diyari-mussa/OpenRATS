using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal class DefaultSymbolReaderProvider : ISymbolReaderProvider
{
	private readonly bool throw_if_no_symbol;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultSymbolReaderProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultSymbolReaderProvider(bool throwIfNoSymbol)
	{
		throw new Exception("禁");
	}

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

	static DefaultSymbolReaderProvider()
	{
		NETShieldRT.Execute();
	}
}
