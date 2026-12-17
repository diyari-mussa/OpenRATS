using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal struct DbiHeader
{
	internal int sig;

	internal int ver;

	internal int age;

	internal short gssymStream;

	internal ushort vers;

	internal short pssymStream;

	internal ushort pdbver;

	internal short symrecStream;

	internal ushort pdbver2;

	internal int gpmodiSize;

	internal int secconSize;

	internal int secmapSize;

	internal int filinfSize;

	internal int tsmapSize;

	internal int mfcIndex;

	internal int dbghdrSize;

	internal int ecinfoSize;

	internal ushort flags;

	internal ushort machine;

	internal int reserved;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DbiHeader(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static DbiHeader()
	{
		NETShieldRT.Execute();
	}
}
