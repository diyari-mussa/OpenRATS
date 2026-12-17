using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class ClassLayoutTable : Mono.Cecil.SortedTable<Mono.Cecil.Metadata.Row<ushort, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Compare(Mono.Cecil.Metadata.Row<ushort, uint, uint> x, Mono.Cecil.Metadata.Row<ushort, uint, uint> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ClassLayoutTable()
	{
		throw new Exception("禁");
	}

	static ClassLayoutTable()
	{
		NETShieldRT.Execute();
	}
}
