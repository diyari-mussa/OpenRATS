using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public struct NamespaceEntry
{
	public readonly string Name;

	public readonly int Index;

	public readonly int Parent;

	public readonly string[] UsingClauses;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NamespaceEntry(string name, int index, string[] using_clauses, int parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal NamespaceEntry(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static NamespaceEntry()
	{
		NETShieldRT.Execute();
	}
}
