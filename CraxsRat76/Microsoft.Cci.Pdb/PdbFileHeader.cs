using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbFileHeader
{
	private readonly byte[] windowsPdbMagic;

	internal readonly byte[] magic;

	internal readonly int pageSize;

	internal int freePageMap;

	internal int pagesUsed;

	internal int directorySize;

	internal readonly int zero;

	internal int[] directoryRoot;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbFileHeader(Stream reader, Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static PdbFileHeader()
	{
		NETShieldRT.Execute();
	}
}
