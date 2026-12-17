using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class StandAloneSigTable : Mono.Cecil.MetadataTable<uint>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StandAloneSigTable()
	{
		throw new Exception("禁");
	}

	static StandAloneSigTable()
	{
		NETShieldRT.Execute();
	}
}
