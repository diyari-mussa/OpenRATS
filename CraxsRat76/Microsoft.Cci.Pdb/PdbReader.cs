using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbReader
{
	internal readonly int pageSize;

	internal readonly Stream reader;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PdbReader(Stream reader, int pageSize)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Seek(int page, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Read(byte[] bytes, int offset, int count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int PagesFromSize(int size)
	{
		throw new Exception("禁");
	}

	static PdbReader()
	{
		NETShieldRT.Execute();
	}
}
