using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class TypeSpecTable : Mono.Cecil.MetadataTable<uint>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeSpecTable()
	{
		throw new Exception("禁");
	}

	static TypeSpecTable()
	{
		NETShieldRT.Execute();
	}
}
