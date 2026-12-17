using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal sealed class MyBinaryWriter : BinaryWriter
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public MyBinaryWriter(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteLeb128(int value)
	{
		throw new Exception("禁");
	}

	static MyBinaryWriter()
	{
		NETShieldRT.Execute();
	}
}
