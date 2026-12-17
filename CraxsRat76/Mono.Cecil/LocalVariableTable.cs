using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class LocalVariableTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<VariableAttributes, ushort, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LocalVariableTable()
	{
		throw new Exception("禁");
	}

	static LocalVariableTable()
	{
		NETShieldRT.Execute();
	}
}
