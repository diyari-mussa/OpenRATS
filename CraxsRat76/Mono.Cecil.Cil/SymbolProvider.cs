using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal static class SymbolProvider
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static AssemblyName GetSymbolAssemblyName(Mono.Cecil.Cil.SymbolKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Type GetSymbolType(Mono.Cecil.Cil.SymbolKind kind, string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ISymbolReaderProvider GetReaderProvider(Mono.Cecil.Cil.SymbolKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetSymbolTypeName(Mono.Cecil.Cil.SymbolKind kind, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetSymbolNamespace(Mono.Cecil.Cil.SymbolKind kind)
	{
		throw new Exception("禁");
	}

	static SymbolProvider()
	{
		NETShieldRT.Execute();
	}
}
