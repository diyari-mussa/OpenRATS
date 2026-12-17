using System;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class MonoSymbolFileException : Exception
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoSymbolFileException()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoSymbolFileException(string message, params object[] args)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoSymbolFileException(string message, Exception innerException)
	{
		throw new Exception("禁");
	}

	static MonoSymbolFileException()
	{
		NETShieldRT.Execute();
	}
}
