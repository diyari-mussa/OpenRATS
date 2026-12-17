using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Mono.Cecil.Cil;

[Serializable]
public sealed class SymbolsNotMatchingException : InvalidOperationException
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public SymbolsNotMatchingException(string message)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SymbolsNotMatchingException(SerializationInfo info, StreamingContext context)
	{
		throw new Exception("禁");
	}

	static SymbolsNotMatchingException()
	{
		NETShieldRT.Execute();
	}
}
