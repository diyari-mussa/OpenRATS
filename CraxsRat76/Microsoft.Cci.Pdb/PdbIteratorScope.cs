using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal sealed class PdbIteratorScope : Microsoft.Cci.Pdb.ILocalScope
{
	private uint offset;

	private uint length;

	public uint Offset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public uint Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbIteratorScope(uint offset, uint length)
	{
		throw new Exception("禁");
	}

	static PdbIteratorScope()
	{
		NETShieldRT.Execute();
	}
}
