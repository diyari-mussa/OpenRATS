using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal abstract class OneRowTable<TRow> : Mono.Cecil.MetadataTable where TRow : struct
{
	internal TRow row;

	public sealed override int Length => 1;

	public sealed override void Sort()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected OneRowTable()
	{
		throw new Exception("禁");
	}

	static OneRowTable()
	{
		NETShieldRT.Execute();
	}
}
