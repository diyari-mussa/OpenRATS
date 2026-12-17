using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbException : IOException
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbException(string format, params object[] args)
	{
		throw new Exception("禁");
	}

	static PdbException()
	{
		NETShieldRT.Execute();
	}
}
