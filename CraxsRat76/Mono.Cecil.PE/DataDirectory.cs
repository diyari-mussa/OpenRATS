using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.PE;

internal struct DataDirectory
{
	public readonly uint VirtualAddress;

	public readonly uint Size;

	public bool IsZero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataDirectory(uint rva, uint size)
	{
		throw new Exception("禁");
	}

	static DataDirectory()
	{
		NETShieldRT.Execute();
	}
}
