using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbScope
{
	internal Microsoft.Cci.Pdb.PdbConstant[] constants;

	internal Microsoft.Cci.Pdb.PdbSlot[] slots;

	internal Microsoft.Cci.Pdb.PdbScope[] scopes;

	internal string[] usedNamespaces;

	internal uint address;

	internal uint offset;

	internal uint length;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbScope(uint address, uint offset, uint length, Microsoft.Cci.Pdb.PdbSlot[] slots, Microsoft.Cci.Pdb.PdbConstant[] constants, string[] usedNamespaces)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbScope(uint address, uint length, Microsoft.Cci.Pdb.PdbSlot[] slots, Microsoft.Cci.Pdb.PdbConstant[] constants, string[] usedNamespaces)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbScope(uint funcOffset, Microsoft.Cci.Pdb.BlockSym32 block, Microsoft.Cci.Pdb.BitAccess bits, out uint typind)
	{
		throw new Exception("禁");
	}

	static PdbScope()
	{
		NETShieldRT.Execute();
	}
}
