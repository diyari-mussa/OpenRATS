using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public abstract class Resource
{
	private string name;

	private uint attributes;

	public string Name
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

	public ManifestResourceAttributes Attributes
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

	public abstract ResourceType ResourceType { get; }

	public bool IsPublic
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

	public bool IsPrivate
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal Resource(string name, ManifestResourceAttributes attributes)
	{
		throw new Exception("禁");
	}

	static Resource()
	{
		NETShieldRT.Execute();
	}
}
