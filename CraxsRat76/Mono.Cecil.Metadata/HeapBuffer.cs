using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata;

internal abstract class HeapBuffer : Mono.Cecil.PE.ByteBuffer
{
	public bool IsLarge
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public abstract bool IsEmpty { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected HeapBuffer(int length)
	{
		throw new Exception("禁");
	}

	static HeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
