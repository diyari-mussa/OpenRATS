using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal struct BitSet
{
	private int size;

	private uint[] words;

	internal bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal BitSet(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal bool IsSet(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint GetBit(int index)
	{
		throw new Exception("禁");
	}

	static BitSet()
	{
		NETShieldRT.Execute();
	}
}
