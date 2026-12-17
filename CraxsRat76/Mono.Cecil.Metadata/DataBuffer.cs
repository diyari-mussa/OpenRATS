using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata;

internal sealed class DataBuffer : Mono.Cecil.PE.ByteBuffer
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint AddData(byte[] data)
	{
		throw new Exception("禁");
	}

	static DataBuffer()
	{
		NETShieldRT.Execute();
	}
}
