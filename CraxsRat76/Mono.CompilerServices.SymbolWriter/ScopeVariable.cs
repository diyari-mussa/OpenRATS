using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public struct ScopeVariable
{
	public readonly int Scope;

	public readonly int Index;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ScopeVariable(int scope, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ScopeVariable(Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Write(Mono.CompilerServices.SymbolWriter.MyBinaryWriter bw)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static ScopeVariable()
	{
		NETShieldRT.Execute();
	}
}
