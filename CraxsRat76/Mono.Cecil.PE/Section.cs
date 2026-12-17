using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.PE;

internal sealed class Section
{
	public string Name;

	public uint VirtualAddress;

	public uint VirtualSize;

	public uint SizeOfRawData;

	public uint PointerToRawData;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Section()
	{
		throw new Exception("禁");
	}

	static Section()
	{
		NETShieldRT.Execute();
	}
}
