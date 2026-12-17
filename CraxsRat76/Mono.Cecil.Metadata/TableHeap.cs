using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class TableHeap : Mono.Cecil.Metadata.Heap
{
	public long Valid;

	public long Sorted;

	public readonly Mono.Cecil.Metadata.TableInformation[] Tables;

	public Mono.Cecil.Metadata.TableInformation this[Mono.Cecil.Metadata.Table table]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TableHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasTable(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	static TableHeap()
	{
		NETShieldRT.Execute();
	}
}
