using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class MethodEntry : IComparable
{
	[Flags]
	public enum Flags
	{
		LocalNamesAmbiguous = 1,
		ColumnsInfoIncluded = 2,
		EndInfoIncluded = 4
	}

	public readonly int CompileUnitIndex;

	public readonly int Token;

	public readonly int NamespaceID;

	private int DataOffset;

	private int LocalVariableTableOffset;

	private int LineNumberTableOffset;

	private int CodeBlockTableOffset;

	private int ScopeVariableTableOffset;

	private int RealNameOffset;

	private Flags flags;

	private int index;

	public readonly CompileUnitEntry CompileUnit;

	private LocalVariableEntry[] locals;

	private CodeBlockEntry[] code_blocks;

	private ScopeVariable[] scope_vars;

	private LineNumberTable lnt;

	private string real_name;

	public readonly MonoSymbolFile SymbolFile;

	public const int Size = 12;

	public Flags MethodFlags
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodEntry(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader reader, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodEntry(MonoSymbolFile file, CompileUnitEntry comp_unit, int token, ScopeVariable[] scope_vars, LocalVariableEntry[] locals, LineNumberEntry[] lines, CodeBlockEntry[] code_blocks, string real_name, Flags flags, int namespace_id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CheckLineNumberTable(LineNumberEntry[] line_numbers)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void WriteData(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadAll()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineNumberTable GetLineNumberTable()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LocalVariableEntry[] GetLocals()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeBlockEntry[] GetCodeBlocks()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ScopeVariable[] GetScopeVariables()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetRealName()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int CompareTo(object obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static MethodEntry()
	{
		NETShieldRT.Execute();
	}
}
