using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal sealed class RowEqualityComparer : IEqualityComparer<Mono.Cecil.Metadata.Row<string, string>>, IEqualityComparer<Mono.Cecil.Metadata.Row<uint, uint>>, IEqualityComparer<Mono.Cecil.Metadata.Row<uint, uint, uint>>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Mono.Cecil.Metadata.Row<string, string> x, Mono.Cecil.Metadata.Row<string, string> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetHashCode(Mono.Cecil.Metadata.Row<string, string> obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Mono.Cecil.Metadata.Row<uint, uint> x, Mono.Cecil.Metadata.Row<uint, uint> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetHashCode(Mono.Cecil.Metadata.Row<uint, uint> obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Mono.Cecil.Metadata.Row<uint, uint, uint> x, Mono.Cecil.Metadata.Row<uint, uint, uint> y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetHashCode(Mono.Cecil.Metadata.Row<uint, uint, uint> obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RowEqualityComparer()
	{
		throw new Exception("禁");
	}

	static RowEqualityComparer()
	{
		NETShieldRT.Execute();
	}
}
