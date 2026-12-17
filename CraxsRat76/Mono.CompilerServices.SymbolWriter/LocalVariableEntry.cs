using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public struct LocalVariableEntry
{
	public readonly int Index;

	public readonly string Name;

	public readonly int BlockIndex;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LocalVariableEntry(int index, string name, int block)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal LocalVariableEntry(MonoSymbolFile file, Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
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

	static LocalVariableEntry()
	{
		NETShieldRT.Execute();
	}
}
