using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class MyBinaryReader : BinaryReader
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public MyBinaryReader(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int ReadLeb128()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ReadString(int offset)
	{
		throw new Exception("禁");
	}

	static MyBinaryReader()
	{
		NETShieldRT.Execute();
	}
}
