using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Mono.Cecil;

[Serializable]
public sealed class AssemblyResolutionException : FileNotFoundException
{
	private readonly AssemblyNameReference reference;

	public AssemblyNameReference AssemblyReference
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyResolutionException(AssemblyNameReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyResolutionException(AssemblyNameReference reference, Exception innerException)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private AssemblyResolutionException(SerializationInfo info, StreamingContext context)
	{
		throw new Exception("禁");
	}

	static AssemblyResolutionException()
	{
		NETShieldRT.Execute();
	}
}
