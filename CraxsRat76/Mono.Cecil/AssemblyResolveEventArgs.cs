using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class AssemblyResolveEventArgs : EventArgs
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
	public AssemblyResolveEventArgs(AssemblyNameReference reference)
	{
		throw new Exception("禁");
	}

	static AssemblyResolveEventArgs()
	{
		NETShieldRT.Execute();
	}
}
