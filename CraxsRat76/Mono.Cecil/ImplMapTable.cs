using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class ImplMapTable : Mono.Cecil.SortedTable<Mono.Cecil.Metadata.Row<PInvokeAttributes, uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Compare(Mono.Cecil.Metadata.Row<PInvokeAttributes, uint, uint, uint> x, Mono.Cecil.Metadata.Row<PInvokeAttributes, uint, uint, uint> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImplMapTable()
	{
		throw new Exception("禁");
	}

	static ImplMapTable()
	{
		NETShieldRT.Execute();
	}
}
