using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class AssemblyLinkedResource : Resource
{
	private AssemblyNameReference reference;

	public AssemblyNameReference Assembly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public override ResourceType ResourceType => ResourceType.AssemblyLinked;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyLinkedResource(string name, ManifestResourceAttributes flags)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyLinkedResource(string name, ManifestResourceAttributes flags, AssemblyNameReference reference)
	{
		throw new Exception("禁");
	}

	static AssemblyLinkedResource()
	{
		NETShieldRT.Execute();
	}
}
