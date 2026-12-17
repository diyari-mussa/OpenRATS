using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public struct CapturedVariable
{
	public enum CapturedKind : byte
	{
		Local,
		Parameter,
		This
	}

	public readonly string Name;

	public readonly string CapturedName;

	public readonly CapturedKind Kind;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CapturedVariable(string name, string captured_name, CapturedKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CapturedVariable(Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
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

	static CapturedVariable()
	{
		NETShieldRT.Execute();
	}
}
