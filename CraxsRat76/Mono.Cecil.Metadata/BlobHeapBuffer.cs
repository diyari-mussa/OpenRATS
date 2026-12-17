using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata;

internal sealed class BlobHeapBuffer : Mono.Cecil.Metadata.HeapBuffer
{
	private readonly Dictionary<Mono.Cecil.PE.ByteBuffer, uint> blobs;

	public override bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BlobHeapBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetBlobIndex(Mono.Cecil.PE.ByteBuffer blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteBlob(Mono.Cecil.PE.ByteBuffer blob)
	{
		throw new Exception("禁");
	}

	static BlobHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
