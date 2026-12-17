using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
internal class DynDllImportAttribute : Attribute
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

	public string[] EntryPoints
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
	public DynDllImportAttribute(string libraryName, params string[] entryPoints)
	{
		throw new Exception("禁");
	}

	static DynDllImportAttribute()
	{
		NETShieldRT.Execute();
	}
}
