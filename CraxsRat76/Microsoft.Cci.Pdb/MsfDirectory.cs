using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class MsfDirectory
{
	internal Microsoft.Cci.Pdb.DataStream[] streams;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MsfDirectory(Microsoft.Cci.Pdb.PdbReader reader, Microsoft.Cci.Pdb.PdbFileHeader head, Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static MsfDirectory()
	{
		NETShieldRT.Execute();
	}
}
