using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class BlobHeap : Mono.Cecil.Metadata.Heap
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public BlobHeap(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] Read(uint index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void GetView(uint signature, out byte[] buffer, out int index, out int length)
	{
		throw new Exception("禁");
	}

	static BlobHeap()
	{
		NETShieldRT.Execute();
	}
}
