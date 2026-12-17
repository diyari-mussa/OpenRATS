using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using Mono.CompilerServices.SymbolWriter;

namespace Mono.Cecil.Mdb;

public sealed class MdbReader : IDisposable, ISymbolReader
{
	private readonly ModuleDefinition module;

	private readonly MonoSymbolFile symbol_file;

	private readonly Dictionary<string, Document> documents;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MdbReader(ModuleDefinition module, MonoSymbolFile symFile)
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
	public MethodDebugInformation Read(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int ReadCodeSize(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ReadLocalVariables(MethodEntry entry, ScopeDebugInformation[] scopes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadLineNumbers(MethodEntry entry, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Document GetDocument(SourceFileEntry file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ScopeDebugInformation[] ReadScopes(MethodEntry entry, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AddScope(Collection<ScopeDebugInformation> scopes, ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SequencePoint LineToSequencePoint(LineNumberEntry line)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static MdbReader()
	{
		NETShieldRT.Execute();
	}
}
