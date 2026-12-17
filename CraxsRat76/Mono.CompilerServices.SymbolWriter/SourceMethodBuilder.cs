using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class SourceMethodBuilder
{
	private List<LocalVariableEntry> _locals;

	private List<CodeBlockEntry> _blocks;

	private List<ScopeVariable> _scope_vars;

	private Stack<CodeBlockEntry> _block_stack;

	private readonly List<LineNumberEntry> method_lines;

	private readonly Mono.CompilerServices.SymbolWriter.ICompileUnit _comp_unit;

	private readonly int ns_id;

	private readonly Mono.CompilerServices.SymbolWriter.IMethodDef method;

	public CodeBlockEntry[] Blocks
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public CodeBlockEntry CurrentBlock
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public LocalVariableEntry[] Locals
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Mono.CompilerServices.SymbolWriter.ICompileUnit SourceFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ScopeVariable[] ScopeVariables
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceMethodBuilder(Mono.CompilerServices.SymbolWriter.ICompileUnit comp_unit)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceMethodBuilder(Mono.CompilerServices.SymbolWriter.ICompileUnit comp_unit, int ns_id, Mono.CompilerServices.SymbolWriter.IMethodDef method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, bool is_hidden)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, int end_line, int end_column, bool is_hidden)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartBlock(CodeBlockEntry.Type type, int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartBlock(CodeBlockEntry.Type type, int start_offset, int scopeIndex)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void EndBlock(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddLocal(int index, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddScopeVariable(int scope, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineMethod(MonoSymbolFile file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineMethod(MonoSymbolFile file, int token)
	{
		throw new Exception("禁");
	}

	static SourceMethodBuilder()
	{
		NETShieldRT.Execute();
	}
}
