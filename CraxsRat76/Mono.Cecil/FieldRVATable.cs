using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class FieldRVATable : Mono.Cecil.SortedTable<Mono.Cecil.Metadata.Row<uint, uint>>
{
	internal int position;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Compare(Mono.Cecil.Metadata.Row<uint, uint> x, Mono.Cecil.Metadata.Row<uint, uint> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldRVATable()
	{
		throw new Exception("禁");
	}

	static FieldRVATable()
	{
		NETShieldRT.Execute();
	}
}
