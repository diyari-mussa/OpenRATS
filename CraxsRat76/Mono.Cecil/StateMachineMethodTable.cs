using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class StateMachineMethodTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StateMachineMethodTable()
	{
		throw new Exception("禁");
	}

	static StateMachineMethodTable()
	{
		NETShieldRT.Execute();
	}
}
