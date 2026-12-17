using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class AssemblyRefTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<ushort, ushort, ushort, ushort, AssemblyAttributes, uint, uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyRefTable()
	{
		throw new Exception("禁");
	}

	static AssemblyRefTable()
	{
		NETShieldRT.Execute();
	}
}
