using System;
using System.Diagnostics.SymbolStore;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class SymbolDocumentWriterImpl : ISymbolDocumentWriter, Mono.CompilerServices.SymbolWriter.ISourceFile, Mono.CompilerServices.SymbolWriter.ICompileUnit
{
	private CompileUnitEntry comp_unit;

	SourceFileEntry Mono.CompilerServices.SymbolWriter.ISourceFile.Entry
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public CompileUnitEntry Entry
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SymbolDocumentWriterImpl(CompileUnitEntry comp_unit)
	{
		throw new Exception("禁");
	}

	public void SetCheckSum(Guid algorithmId, byte[] checkSum)
	{
	}

	public void SetSource(byte[] source)
	{
	}

	static SymbolDocumentWriterImpl()
	{
		NETShieldRT.Execute();
	}
}
