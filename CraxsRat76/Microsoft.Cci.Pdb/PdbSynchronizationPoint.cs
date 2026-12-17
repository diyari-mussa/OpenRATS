using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbSynchronizationPoint
{
	internal uint synchronizeOffset;

	internal uint continuationMethodToken;

	internal uint continuationOffset;

	public uint SynchronizeOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public uint ContinuationOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbSynchronizationPoint(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static PdbSynchronizationPoint()
	{
		NETShieldRT.Execute();
	}
}
