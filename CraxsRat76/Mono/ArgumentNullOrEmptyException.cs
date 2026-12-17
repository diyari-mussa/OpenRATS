using System;
using System.Runtime.CompilerServices;

namespace Mono;

internal class ArgumentNullOrEmptyException : ArgumentException
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArgumentNullOrEmptyException(string paramName)
	{
		throw new Exception("禁");
	}

	static ArgumentNullOrEmptyException()
	{
		NETShieldRT.Execute();
	}
}
