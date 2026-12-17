using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbFunction
{
	internal class PdbFunctionsByAddress : IComparer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Compare(object x, object y)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public PdbFunctionsByAddress()
		{
			throw new Exception("禁");
		}

		static PdbFunctionsByAddress()
		{
			NETShieldRT.Execute();
		}
	}

	internal class PdbFunctionsByAddressAndToken : IComparer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Compare(object x, object y)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public PdbFunctionsByAddressAndToken()
		{
			throw new Exception("禁");
		}

		static PdbFunctionsByAddressAndToken()
		{
			NETShieldRT.Execute();
		}
	}

	internal static readonly Guid msilMetaData = new Guid(3337240521u, 22963, 18902, 188, 37, 9, 2, 187, 171, 180, 96);

	internal static readonly IComparer byAddress = new PdbFunctionsByAddress();

	internal static readonly IComparer byAddressAndToken = new PdbFunctionsByAddressAndToken();

	internal uint token;

	internal uint slotToken;

	internal uint tokenOfMethodWhoseUsingInfoAppliesToThisMethod;

	internal uint segment;

	internal uint address;

	internal uint length;

	internal Microsoft.Cci.Pdb.PdbScope[] scopes;

	internal Microsoft.Cci.Pdb.PdbSlot[] slots;

	internal Microsoft.Cci.Pdb.PdbConstant[] constants;

	internal string[] usedNamespaces;

	internal Microsoft.Cci.Pdb.PdbLines[] lines;

	internal ushort[] usingCounts;

	internal IEnumerable<Microsoft.Cci.Pdb.INamespaceScope> namespaceScopes;

	internal string iteratorClass;

	internal List<Microsoft.Cci.Pdb.ILocalScope> iteratorScopes;

	internal Microsoft.Cci.Pdb.PdbSynchronizationInformation synchronizationInformation;

	private bool visualBasicScopesAdjusted;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string StripNamespace(string module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AdjustVisualBasicScopes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AdjustVisualBasicScopes(Microsoft.Cci.Pdb.PdbScope[] scopes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Microsoft.Cci.Pdb.PdbFunction[] LoadManagedFunctions(Microsoft.Cci.Pdb.BitAccess bits, uint limit, bool readStrings)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void CountScopesAndSlots(Microsoft.Cci.Pdb.BitAccess bits, uint limit, out int constants, out int scopes, out int slots, out int usedNamespaces)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbFunction()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbFunction(Microsoft.Cci.Pdb.ManProcSym proc, Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void ReadMD2CustomMetadata(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCustomMetadata(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadForwardIterator(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadIteratorLocals(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadForwardInfo(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadUsingInfo(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}
}
