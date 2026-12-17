using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Pdb;

internal sealed class NativePdbWriterProvider : ISymbolWriterProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.Pdb.SymWriter CreateWriter(ModuleDefinition module, string pdb)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NativePdbWriterProvider()
	{
		throw new Exception("禁");
	}

	static NativePdbWriterProvider()
	{
		NETShieldRT.Execute();
	}
}
