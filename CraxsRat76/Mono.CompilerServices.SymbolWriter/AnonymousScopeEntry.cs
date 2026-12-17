using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

public class AnonymousScopeEntry
{
	public readonly int ID;

	private List<CapturedVariable> captured_vars;

	private List<CapturedScope> captured_scopes;

	public CapturedVariable[] CapturedVariables
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public CapturedScope[] CapturedScopes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AnonymousScopeEntry(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal AnonymousScopeEntry(Mono.CompilerServices.SymbolWriter.MyBinaryReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddCapturedVariable(string name, string captured_name, CapturedVariable.CapturedKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddCapturedScope(int scope, string captured_name)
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

	static AnonymousScopeEntry()
	{
		NETShieldRT.Execute();
	}
}
