using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Mono.Cecil;

[Serializable]
public sealed class ResolutionException : Exception
{
	private readonly MemberReference member;

	public MemberReference Member
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public IMetadataScope Scope
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ResolutionException(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ResolutionException(MemberReference member, Exception innerException)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ResolutionException(SerializationInfo info, StreamingContext context)
	{
		throw new Exception("禁");
	}

	static ResolutionException()
	{
		NETShieldRT.Execute();
	}
}
