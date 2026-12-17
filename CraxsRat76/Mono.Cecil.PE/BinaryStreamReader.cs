using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.PE;

internal class BinaryStreamReader : BinaryReader
{
	public int Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BinaryStreamReader(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Advance(int bytes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MoveTo(uint position)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Align(int align)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.DataDirectory ReadDataDirectory()
	{
		throw new Exception("禁");
	}

	static BinaryStreamReader()
	{
		NETShieldRT.Execute();
	}
}
