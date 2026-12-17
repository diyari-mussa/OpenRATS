using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class LocalConstantTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LocalConstantTable()
	{
		throw new Exception("禁");
	}

	static LocalConstantTable()
	{
		NETShieldRT.Execute();
	}
}
