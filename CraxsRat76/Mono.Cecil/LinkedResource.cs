using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class LinkedResource : Resource
{
	internal byte[] hash;

	private string file;

	public byte[] Hash
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public string File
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

	public override ResourceType ResourceType => ResourceType.Linked;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkedResource(string name, ManifestResourceAttributes flags)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkedResource(string name, ManifestResourceAttributes flags, string file)
	{
		throw new Exception("禁");
	}

	static LinkedResource()
	{
		NETShieldRT.Execute();
	}
}
