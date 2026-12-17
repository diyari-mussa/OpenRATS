using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal struct PdbLine
{
	internal uint offset;

	internal uint lineBegin;

	internal uint lineEnd;

	internal ushort colBegin;

	internal ushort colEnd;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbLine(uint offset, uint lineBegin, ushort colBegin, uint lineEnd, ushort colEnd)
	{
		throw new Exception("禁");
	}

	static PdbLine()
	{
		NETShieldRT.Execute();
	}
}
