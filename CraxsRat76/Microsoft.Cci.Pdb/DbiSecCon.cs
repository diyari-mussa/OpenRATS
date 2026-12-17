using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal struct DbiSecCon
{
	internal short section;

	internal short pad1;

	internal int offset;

	internal int size;

	internal uint flags;

	internal short module;

	internal short pad2;

	internal uint dataCrc;

	internal uint relocCrc;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DbiSecCon(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static DbiSecCon()
	{
		NETShieldRT.Execute();
	}
}
