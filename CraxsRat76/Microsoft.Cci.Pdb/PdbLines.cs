using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbLines
{
	internal Microsoft.Cci.Pdb.PdbSource file;

	internal Microsoft.Cci.Pdb.PdbLine[] lines;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbLines(Microsoft.Cci.Pdb.PdbSource file, uint count)
	{
		throw new Exception("禁");
	}

	static PdbLines()
	{
		NETShieldRT.Execute();
	}
}
