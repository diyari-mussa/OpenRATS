using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal sealed class FileTable : Mono.Cecil.MetadataTable<Mono.Cecil.Metadata.Row<Mono.Cecil.FileAttributes, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FileTable()
	{
		throw new Exception("禁");
	}

	static FileTable()
	{
		NETShieldRT.Execute();
	}
}
