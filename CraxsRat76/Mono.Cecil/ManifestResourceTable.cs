using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class ManifestResourceTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<uint, ManifestResourceAttributes, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManifestResourceTable()
	{
		throw new Exception("禁");
	}

	static ManifestResourceTable()
	{
		NETShieldRT.Execute();
	}
}
