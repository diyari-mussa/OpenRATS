using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class TableHeapBuffer : Mono.Cecil.Metadata.HeapBuffer
{
	private readonly ModuleDefinition module;

	private readonly Mono.Cecil.MetadataBuilder metadata;

	internal readonly Mono.Cecil.Metadata.TableInformation[] table_infos;

	internal readonly Mono.Cecil.MetadataTable[] tables;

	private bool large_string;

	private bool large_blob;

	private bool large_guid;

	private readonly int[] coded_index_sizes;

	private readonly Func<Mono.Cecil.Metadata.Table, int> counter;

	internal uint[] string_offsets;

	public override bool IsEmpty => false;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TableHeapBuffer(ModuleDefinition module, Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetTableLength(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TTable GetTable<TTable>(Mono.Cecil.Metadata.Table table) where TTable : Mono.Cecil.MetadataTable, new()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteBySize(uint value, int size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteBySize(uint value, bool large)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteString(uint @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteBlob(uint blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteGuid(uint guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteRID(uint rid, Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetCodedIndexSize(Mono.Cecil.Metadata.CodedIndex coded_index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteCodedRID(uint rid, Mono.Cecil.Metadata.CodedIndex coded_index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteTableHeap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteRowCount()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteTables()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ulong GetValid()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ComputeTableInformations()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ComputeTableInformations(Mono.Cecil.Metadata.TableHeapBuffer table_heap)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte GetHeapSizes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte GetTableHeapVersion()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void FixupData(uint data_rva)
	{
		throw new Exception("禁");
	}

	static TableHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
