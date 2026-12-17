using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class CodeBlockEntry
{
	public enum Type
	{
		Lexical = 1,
		CompilerGenerated,
		IteratorBody,
		IteratorDispatcher
	}

	public int Index;

	public int Parent;

	public Type BlockType;

	public int StartOffset;

	public int EndOffset;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeBlockEntry(int index, int parent, Type type, int start_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CodeBlockEntry(int index, Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close(int end_offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static CodeBlockEntry()
	{
		NETShieldRT.Execute();
	}
}
