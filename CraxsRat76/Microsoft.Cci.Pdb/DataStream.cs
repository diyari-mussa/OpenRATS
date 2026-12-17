using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class DataStream
{
	internal int contentSize;

	internal int[] pages;

	internal int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DataStream()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DataStream(int contentSize, Microsoft.Cci.Pdb.BitAccess bits, int count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Read(Microsoft.Cci.Pdb.PdbReader reader, Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Read(Microsoft.Cci.Pdb.PdbReader reader, int position, byte[] bytes, int offset, int data)
	{
		throw new Exception("禁");
	}

	static DataStream()
	{
		NETShieldRT.Execute();
	}
}
