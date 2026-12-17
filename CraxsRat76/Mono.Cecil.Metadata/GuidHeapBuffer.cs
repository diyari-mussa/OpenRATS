using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class GuidHeapBuffer : Mono.Cecil.Metadata.HeapBuffer
{
	private readonly Dictionary<Guid, uint> guids;

	public override bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GuidHeapBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetGuidIndex(Guid guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteGuid(Guid guid)
	{
		throw new Exception("禁");
	}

	static GuidHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
