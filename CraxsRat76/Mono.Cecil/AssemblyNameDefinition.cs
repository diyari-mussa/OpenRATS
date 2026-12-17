using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public sealed class AssemblyNameDefinition : AssemblyNameReference
{
	public override byte[] Hash
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal AssemblyNameDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyNameDefinition(string name, Version version)
	{
		throw new Exception("禁");
	}

	static AssemblyNameDefinition()
	{
		NETShieldRT.Execute();
	}
}
