using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[Serializable]
public class PatchInfo
{
	public Patch[] prefixes;

	public Patch[] postfixes;

	public Patch[] transpilers;

	public Patch[] finalizers;

	public bool Debugging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddPrefixes(string owner, params HarmonyMethod[] methods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method only exists for backwards compatibility since the class is public.")]
	public void AddPrefix(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemovePrefix(string owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddPostfixes(string owner, params HarmonyMethod[] methods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method only exists for backwards compatibility since the class is public.")]
	public void AddPostfix(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemovePostfix(string owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddTranspilers(string owner, params HarmonyMethod[] methods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method only exists for backwards compatibility since the class is public.")]
	public void AddTranspiler(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveTranspiler(string owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddFinalizers(string owner, params HarmonyMethod[] methods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method only exists for backwards compatibility since the class is public.")]
	public void AddFinalizer(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveFinalizer(string owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemovePatch(MethodInfo patch)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Patch[] Add(string owner, HarmonyMethod[] add, Patch[] current)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Patch[] Remove(string owner, Patch[] current)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PatchInfo()
	{
		throw new Exception("禁");
	}

	static PatchInfo()
	{
		NETShieldRT.Execute();
	}
}
