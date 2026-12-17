using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class LineNumberTable
{
	protected LineNumberEntry[] _line_numbers;

	public readonly int LineBase;

	public readonly int LineRange;

	public readonly byte OpcodeBase;

	public readonly int MaxAddressIncrement;

	public const int Default_LineBase = -1;

	public const int Default_LineRange = 8;

	public const byte Default_OpcodeBase = 9;

	public const byte DW_LNS_copy = 1;

	public const byte DW_LNS_advance_pc = 2;

	public const byte DW_LNS_advance_line = 3;

	public const byte DW_LNS_set_file = 4;

	public const byte DW_LNS_const_add_pc = 8;

	public const byte DW_LNE_end_sequence = 1;

	public const byte DW_LNE_MONO_negate_is_hidden = 64;

	internal const byte DW_LNE_MONO__extensions_start = 64;

	internal const byte DW_LNE_MONO__extensions_end = 127;

	public LineNumberEntry[] LineNumbers
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected LineNumberTable(MonoSymbolFile file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal LineNumberTable(MonoSymbolFile file, LineNumberEntry[] lines)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw, bool hasColumnsInfo, bool hasEndInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static LineNumberTable Read(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader br, bool readColumnsInfo, bool readEndInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DoRead(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader br, bool includesColumns, bool includesEnds)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GetMethodBounds(out LineNumberEntry start, out LineNumberEntry end)
	{
		throw new Exception("禁");
	}

	static LineNumberTable()
	{
		NETShieldRT.Execute();
	}
}
