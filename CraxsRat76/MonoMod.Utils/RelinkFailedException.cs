using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils;

internal class RelinkFailedException : Exception
{
	public const string DefaultMessage = "MonoMod failed relinking";

	public IMetadataTokenProvider MTP;

	public IMetadataTokenProvider Context;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkFailedException(IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkFailedException(string message, IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkFailedException(string message, Exception innerException, IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static string _Format(string message, IMetadataTokenProvider mtp, IMetadataTokenProvider context)
	{
		throw new Exception("禁");
	}

	static RelinkFailedException()
	{
		NETShieldRT.Execute();
	}
}
