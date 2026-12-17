using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class LineNumberEntry
{
	public sealed class LocationComparer : IComparer<LineNumberEntry>
	{
		public static readonly LocationComparer Default = new LocationComparer();

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Compare(LineNumberEntry l1, LineNumberEntry l2)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LocationComparer()
		{
			throw new Exception("禁");
		}
	}

	public readonly int Row;

	public int Column;

	public int EndRow;

	public int EndColumn;

	public readonly int File;

	public readonly int Offset;

	public readonly bool IsHidden;

	public static readonly LineNumberEntry Null = new LineNumberEntry(0, 0, 0, 0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineNumberEntry(int file, int row, int column, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineNumberEntry(int file, int row, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineNumberEntry(int file, int row, int column, int offset, bool is_hidden)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineNumberEntry(int file, int row, int column, int end_row, int end_column, int offset, bool is_hidden)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}
}
