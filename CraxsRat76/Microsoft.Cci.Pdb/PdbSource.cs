using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbSource
{
	internal string name;

	internal Guid doctype;

	internal Guid language;

	internal Guid vendor;

	internal Guid checksumAlgorithm;

	internal byte[] checksum;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbSource(string name, Guid doctype, Guid language, Guid vendor, Guid checksumAlgorithm, byte[] checksum)
	{
		throw new Exception("禁");
	}

	static PdbSource()
	{
		NETShieldRT.Execute();
	}
}
