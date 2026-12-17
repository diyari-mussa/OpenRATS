using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class NamespaceInfo
{
	public string Name;

	public int NamespaceID;

	public ArrayList UsingClauses;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NamespaceInfo()
	{
		throw new Exception("禁");
	}

	static NamespaceInfo()
	{
		NETShieldRT.Execute();
	}
}
