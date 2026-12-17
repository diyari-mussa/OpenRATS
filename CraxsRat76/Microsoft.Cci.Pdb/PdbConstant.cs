using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbConstant
{
	internal string name;

	internal uint token;

	internal object value;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbConstant(string name, uint token, object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbConstant(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static PdbConstant()
	{
		NETShieldRT.Execute();
	}
}
