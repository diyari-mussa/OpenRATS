using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class ParamTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<ParameterAttributes, ushort, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ParamTable()
	{
		throw new Exception("禁");
	}

	static ParamTable()
	{
		NETShieldRT.Execute();
	}
}
