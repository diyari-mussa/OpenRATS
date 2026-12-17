using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class SourceMethodImpl : Mono.CompilerServices.SymbolWriter.IMethodDef
{
	private string name;

	private int token;

	private int namespaceID;

	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int NamespaceID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int Token
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceMethodImpl(string name, int token, int namespaceID)
	{
		throw new Exception("禁");
	}

	static SourceMethodImpl()
	{
		NETShieldRT.Execute();
	}
}
