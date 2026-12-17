using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbInfo
{
	public Microsoft.Cci.Pdb.PdbFunction[] Functions;

	public Dictionary<uint, Microsoft.Cci.Pdb.PdbTokenLine> TokenToSourceMapping;

	public string SourceServerData;

	public int Age;

	public Guid Guid;

	public byte[] SourceLinkData;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PdbInfo()
	{
		throw new Exception("禁");
	}

	static PdbInfo()
	{
		NETShieldRT.Execute();
	}
}
