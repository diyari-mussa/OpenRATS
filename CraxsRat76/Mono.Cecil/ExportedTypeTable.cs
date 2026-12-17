using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class ExportedTypeTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<TypeAttributes, uint, uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ExportedTypeTable()
	{
		throw new Exception("禁");
	}

	static ExportedTypeTable()
	{
		NETShieldRT.Execute();
	}
}
