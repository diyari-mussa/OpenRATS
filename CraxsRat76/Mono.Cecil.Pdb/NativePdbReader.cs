using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Cci.Pdb;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace Mono.Cecil.Pdb;

public class NativePdbReader : IDisposable, ISymbolReader
{
	private readonly Mono.Disposable<Stream> pdb_file;

	private readonly Dictionary<string, Document> documents;

	private readonly Dictionary<uint, Microsoft.Cci.Pdb.PdbFunction> functions;

	private readonly Dictionary<Microsoft.Cci.Pdb.PdbScope, ImportDebugInformation> imports;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal NativePdbReader(Mono.Disposable<Stream> file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriterProvider GetWriterProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ProcessDebugHeader(ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsMatchingEntry(Microsoft.Cci.Pdb.PdbInfo info, ImageDebugHeaderEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int ReadInt32(byte[] bytes, int start)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDebugInformation Read(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Collection<ScopeDebugInformation> ReadScopeAndLocals(Microsoft.Cci.Pdb.PdbScope[] scopes, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ScopeDebugInformation ReadScopeAndLocals(Microsoft.Cci.Pdb.PdbScope scope, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AddScope(Collection<ScopeDebugInformation> scopes, ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ImportDebugInformation GetImport(uint token, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ImportDebugInformation GetImport(Microsoft.Cci.Pdb.PdbScope scope, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSequencePoints(Microsoft.Cci.Pdb.PdbFunction function, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadLines(Microsoft.Cci.Pdb.PdbLines lines, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ReadLine(Microsoft.Cci.Pdb.PdbLine line, Document document, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Document GetDocument(Microsoft.Cci.Pdb.PdbSource source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static NativePdbReader()
	{
		NETShieldRT.Execute();
	}
}
