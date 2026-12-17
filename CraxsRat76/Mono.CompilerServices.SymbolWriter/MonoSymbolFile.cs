using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class MonoSymbolFile : IDisposable
{
	private List<MethodEntry> methods;

	private List<SourceFileEntry> sources;

	private List<CompileUnitEntry> comp_units;

	private Dictionary<int, AnonymousScopeEntry> anonymous_scopes;

	private OffsetTable ot;

	private int last_type_index;

	private int last_method_index;

	private int last_namespace_index;

	public readonly int MajorVersion;

	public readonly int MinorVersion;

	public int NumLineNumbers;

	private Mono.CompilerServices.SymbolWriter.MyBinaryReader reader;

	private Dictionary<int, SourceFileEntry> source_file_hash;

	private Dictionary<int, CompileUnitEntry> compile_unit_hash;

	private List<MethodEntry> method_list;

	private Dictionary<int, MethodEntry> method_token_hash;

	private Dictionary<string, int> source_name_hash;

	private Guid guid;

	internal int LineNumberCount;

	internal int LocalCount;

	internal int StringSize;

	internal int LineNumberSize;

	internal int ExtendedLineNumberSize;

	public int CompileUnitCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int SourceCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int MethodCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int TypeCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int AnonymousScopeCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int NamespaceCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Guid Guid
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public OffsetTable OffsetTable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public SourceFileEntry[] Sources
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public CompileUnitEntry[] CompileUnits
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public MethodEntry[] Methods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal Mono.CompilerServices.SymbolWriter.MyBinaryReader BinaryReader
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoSymbolFile()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int AddSource(SourceFileEntry source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int AddCompileUnit(CompileUnitEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMethod(MethodEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodEntry DefineMethod(CompileUnitEntry comp_unit, int token, ScopeVariable[] scope_vars, LocalVariableEntry[] locals, LineNumberEntry[] lines, CodeBlockEntry[] code_blocks, string real_name, MethodEntry.Flags flags, int namespace_id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void DefineAnonymousScope(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void DefineCapturedVariable(int scope_id, string name, string captured_name, CapturedVariable.CapturedKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void DefineCapturedScope(int scope_id, int id, string captured_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int GetNextTypeIndex()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int GetNextMethodIndex()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int GetNextNamespaceIndex()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Write(Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw, Guid guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateSymbolFile(Guid guid, FileStream fs)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MonoSymbolFile(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MonoSymbolFile ReadSymbolFile(Assembly assembly)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MonoSymbolFile ReadSymbolFile(string mdbFilename)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MonoSymbolFile ReadSymbolFile(string mdbFilename, Guid assemblyGuid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MonoSymbolFile ReadSymbolFile(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceFileEntry GetSourceFile(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CompileUnitEntry GetCompileUnit(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void read_methods()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodEntry GetMethodByToken(int token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodEntry GetMethod(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int FindSource(string file_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AnonymousScopeEntry GetAnonymousScope(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void Dispose(bool disposing)
	{
		throw new Exception("禁");
	}

	static MonoSymbolFile()
	{
		NETShieldRT.Execute();
	}
}
