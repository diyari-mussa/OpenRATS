using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class GenericParamTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<ushort, GenericParameterAttributes, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GenericParamTable()
	{
		throw new Exception("禁");
	}

	static GenericParamTable()
	{
		NETShieldRT.Execute();
	}
}
