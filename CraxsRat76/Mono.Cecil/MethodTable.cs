using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class MethodTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<uint, MethodImplAttributes, MethodAttributes, uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodTable()
	{
		throw new Exception("禁");
	}

	static MethodTable()
	{
		NETShieldRT.Execute();
	}
}
