using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbTokenLine
{
	internal uint token;

	internal uint file_id;

	internal uint line;

	internal uint column;

	internal uint endLine;

	internal uint endColumn;

	internal Microsoft.Cci.Pdb.PdbSource sourceFile;

	internal Microsoft.Cci.Pdb.PdbTokenLine nextLine;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbTokenLine(uint token, uint file_id, uint line, uint column, uint endLine, uint endColumn)
	{
		throw new Exception("禁");
	}

	static PdbTokenLine()
	{
		NETShieldRT.Execute();
	}
}
