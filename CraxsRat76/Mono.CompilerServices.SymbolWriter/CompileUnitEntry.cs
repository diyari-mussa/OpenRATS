using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class CompileUnitEntry : Mono.CompilerServices.SymbolWriter.ICompileUnit
{
	public readonly int Index;

	private int DataOffset;

	private MonoSymbolFile file;

	private SourceFileEntry source;

	private List<SourceFileEntry> include_files;

	private List<NamespaceEntry> namespaces;

	private bool creating;

	public static int Size => 8;

	CompileUnitEntry Mono.CompilerServices.SymbolWriter.ICompileUnit.Entry => this;

	public SourceFileEntry SourceFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public NamespaceEntry[] Namespaces
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public SourceFileEntry[] IncludeFiles
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CompileUnitEntry(MonoSymbolFile file, SourceFileEntry source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddFile(SourceFileEntry file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int DefineNamespace(string name, string[] using_clauses, int parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void WriteData(Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(BinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CompileUnitEntry(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadAll()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadData()
	{
		throw new Exception("禁");
	}

	static CompileUnitEntry()
	{
		NETShieldRT.Execute();
	}
}
