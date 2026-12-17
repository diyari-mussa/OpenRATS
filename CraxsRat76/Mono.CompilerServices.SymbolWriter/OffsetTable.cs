using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class OffsetTable
{
	[Flags]
	public enum Flags
	{
		IsAspxSource = 1,
		WindowsFileNames = 2
	}

	public const int MajorVersion = 50;

	public const int MinorVersion = 0;

	public const long Magic = 5037318119232611860L;

	public int TotalFileSize;

	public int DataSectionOffset;

	public int DataSectionSize;

	public int CompileUnitCount;

	public int CompileUnitTableOffset;

	public int CompileUnitTableSize;

	public int SourceCount;

	public int SourceTableOffset;

	public int SourceTableSize;

	public int MethodCount;

	public int MethodTableOffset;

	public int MethodTableSize;

	public int TypeCount;

	public int AnonymousScopeCount;

	public int AnonymousScopeTableOffset;

	public int AnonymousScopeTableSize;

	public Flags FileFlags;

	public int LineNumberTable_LineBase;

	public int LineNumberTable_LineRange;

	public int LineNumberTable_OpcodeBase;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal OffsetTable()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal OffsetTable(BinaryReader reader, int major_version, int minor_version)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(BinaryWriter bw, int major_version, int minor_version)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static OffsetTable()
	{
		NETShieldRT.Execute();
	}
}
