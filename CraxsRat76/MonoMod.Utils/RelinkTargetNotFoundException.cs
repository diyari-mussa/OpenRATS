using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils;

internal class RelinkTargetNotFoundException : MonoMod.Utils.RelinkFailedException
{
	public new const string DefaultMessage = "MonoMod relinker failed finding";

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkTargetNotFoundException(IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkTargetNotFoundException(string message, IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RelinkTargetNotFoundException(string message, Exception innerException, IMetadataTokenProvider mtp, IMetadataTokenProvider context = null)
	{
		throw new Exception("禁");
	}

	static RelinkTargetNotFoundException()
	{
		NETShieldRT.Execute();
	}
}
