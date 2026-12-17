using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace Mono.Cecil.Pdb;

public class NativePdbWriter : IDisposable, ISymbolWriter
{
	private readonly ModuleDefinition module;

	private readonly Mono.Cecil.MetadataBuilder metadata;

	private readonly Mono.Cecil.Pdb.SymWriter writer;

	private readonly Dictionary<string, Mono.Cecil.Pdb.SymDocumentWriter> documents;

	private readonly Dictionary<ImportDebugInformation, MetadataToken> import_info_to_parent;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal NativePdbWriter(ModuleDefinition module, Mono.Cecil.Pdb.SymWriter writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReaderProvider GetReaderProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader GetDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineCustomMetadata(MethodDebugInformation info, MetadataToken import_parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineAsyncCustomMetadata(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineScope(ScopeDebugInformation scope, MethodDebugInformation info, out MetadataToken import_parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineSequencePoints(Collection<SequencePoint> sequence_points)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineLocalVariable(VariableDebugInformation variable, int local_var_token, int start_offset, int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DefineConstant(ConstantDebugInformation constant)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Pdb.SymDocumentWriter GetDocument(Document document)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static NativePdbWriter()
	{
		NETShieldRT.Execute();
	}
}
