using System;
using System.Runtime.CompilerServices;
using Mono.CompilerServices.SymbolWriter;

namespace Mono.Cecil.Mdb;

internal static class MethodEntryExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HasColumnInfo(this MethodEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HasEndInfo(this MethodEntry entry)
	{
		throw new Exception("禁");
	}

	static MethodEntryExtensions()
	{
		NETShieldRT.Execute();
	}
}
