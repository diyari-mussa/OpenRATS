using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbSynchronizationInformation
{
	internal uint kickoffMethodToken;

	internal uint generatedCatchHandlerIlOffset;

	internal Microsoft.Cci.Pdb.PdbSynchronizationPoint[] synchronizationPoints;

	public uint GeneratedCatchHandlerOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbSynchronizationInformation(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static PdbSynchronizationInformation()
	{
		NETShieldRT.Execute();
	}
}
