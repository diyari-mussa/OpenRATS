using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal struct DbiDbgHdr
{
	internal ushort snFPO;

	internal ushort snException;

	internal ushort snFixup;

	internal ushort snOmapToSrc;

	internal ushort snOmapFromSrc;

	internal ushort snSectionHdr;

	internal ushort snTokenRidMap;

	internal ushort snXdata;

	internal ushort snPdata;

	internal ushort snNewFPO;

	internal ushort snSectionHdrOrig;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DbiDbgHdr(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static DbiDbgHdr()
	{
		NETShieldRT.Execute();
	}
}
