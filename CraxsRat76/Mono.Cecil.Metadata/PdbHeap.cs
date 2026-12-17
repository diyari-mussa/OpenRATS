using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class PdbHeap : Mono.Cecil.Metadata.Heap
{
	public byte[] Id;

	public uint EntryPoint;

	public long TypeSystemTables;

	public uint[] TypeSystemTableRows;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PdbHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasTable(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	static PdbHeap()
	{
		NETShieldRT.Execute();
	}
}
