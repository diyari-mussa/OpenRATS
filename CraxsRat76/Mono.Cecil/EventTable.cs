using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class EventTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<EventAttributes, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EventTable()
	{
		throw new Exception("禁");
	}

	static EventTable()
	{
		NETShieldRT.Execute();
	}
}
