using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal struct TableInformation
{
	public uint Offset;

	public uint Length;

	public uint RowSize;

	public bool IsLarge
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	static TableInformation()
	{
		NETShieldRT.Execute();
	}
}
