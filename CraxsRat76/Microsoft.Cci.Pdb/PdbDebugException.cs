using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbDebugException : IOException
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbDebugException(string format, params object[] args)
	{
		throw new Exception("禁");
	}

	static PdbDebugException()
	{
		NETShieldRT.Execute();
	}
}
