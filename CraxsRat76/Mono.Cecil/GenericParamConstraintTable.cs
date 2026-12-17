using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class GenericParamConstraintTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GenericParamConstraintTable()
	{
		throw new Exception("禁");
	}

	static GenericParamConstraintTable()
	{
		NETShieldRT.Execute();
	}
}
