using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Mono.Cecil.Cil;

[Serializable]
public sealed class SymbolsNotFoundException : FileNotFoundException
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public SymbolsNotFoundException(string message)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SymbolsNotFoundException(SerializationInfo info, StreamingContext context)
	{
		throw new Exception("禁");
	}

	static SymbolsNotFoundException()
	{
		NETShieldRT.Execute();
	}
}
