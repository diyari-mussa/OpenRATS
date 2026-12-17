using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata;

internal sealed class ResourceBuffer : Mono.Cecil.PE.ByteBuffer
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ResourceBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint AddResource(byte[] resource)
	{
		throw new Exception("禁");
	}

	static ResourceBuffer()
	{
		NETShieldRT.Execute();
	}
}
