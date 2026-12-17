using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbSlot
{
	internal uint slot;

	internal uint typeToken;

	internal string name;

	internal ushort flags;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbSlot(uint slot, uint typeToken, string name, ushort flags)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbSlot(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	static PdbSlot()
	{
		NETShieldRT.Execute();
	}
}
