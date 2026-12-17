using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class MonoSymbolWriter
{
	private List<Mono.CompilerServices.SymbolWriter.SourceMethodBuilder> methods;

	private List<SourceFileEntry> sources;

	private List<CompileUnitEntry> comp_units;

	protected readonly MonoSymbolFile file;

	private string filename;

	private Mono.CompilerServices.SymbolWriter.SourceMethodBuilder current_method;

	private Stack<Mono.CompilerServices.SymbolWriter.SourceMethodBuilder> current_method_stack;

	public MonoSymbolFile SymbolFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoSymbolWriter(string filename)
	{
		throw new Exception("禁");
	}

	public void CloseNamespace()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineLocalVariable(int index, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineCapturedLocal(int scope_id, string name, string captured_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineCapturedParameter(int scope_id, string name, string captured_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineCapturedThis(int scope_id, string captured_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineCapturedScope(int scope_id, int id, string captured_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineScopeVariable(int scope, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, bool is_hidden)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.CompilerServices.SymbolWriter.SourceMethodBuilder OpenMethod(Mono.CompilerServices.SymbolWriter.ICompileUnit file, int ns_id, Mono.CompilerServices.SymbolWriter.IMethodDef method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseMethod()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceFileEntry DefineDocument(string url)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceFileEntry DefineDocument(string url, byte[] guid, byte[] checksum)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CompileUnitEntry DefineCompilationUnit(SourceFileEntry source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int DefineNamespace(string name, CompileUnitEntry unit, string[] using_clauses, int parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int OpenScope(int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseScope(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OpenCompilerGeneratedBlock(int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseCompilerGeneratedBlock(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartIteratorBody(int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void EndIteratorBody(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartIteratorDispatcher(int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void EndIteratorDispatcher(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineAnonymousScope(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteSymbolFile(Guid guid)
	{
		throw new Exception("禁");
	}

	static MonoSymbolWriter()
	{
		NETShieldRT.Execute();
	}
}
