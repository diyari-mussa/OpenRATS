using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

internal sealed class DynDllMapping
{
	public string LibraryName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			throw new Exception("禁");
		}
	}

	public int? Flags
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DynDllMapping(string libraryName, int? flags = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static implicit operator MonoMod.Utils.DynDllMapping(string libraryName)
	{
		throw new Exception("禁");
	}

	static DynDllMapping()
	{
		NETShieldRT.Execute();
	}
}
