using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class UserStringHeapBuffer : Mono.Cecil.Metadata.StringHeapBuffer
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override uint GetStringIndex(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void WriteString(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public UserStringHeapBuffer()
	{
		throw new Exception("禁");
	}

	static UserStringHeapBuffer()
	{
		NETShieldRT.Execute();
	}
}
