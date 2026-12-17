using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class AssemblyTable : Mono.Cecil.OneRowTable<Mono.Cecil.Metadata.Row<AssemblyHashAlgorithm, ushort, ushort, ushort, ushort, AssemblyAttributes, uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyTable()
	{
		throw new Exception("禁");
	}

	static AssemblyTable()
	{
		NETShieldRT.Execute();
	}
}
