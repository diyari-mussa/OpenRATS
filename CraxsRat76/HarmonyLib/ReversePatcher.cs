using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class ReversePatcher
{
	private readonly Harmony instance;

	private readonly MethodBase original;

	private readonly HarmonyMethod standin;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReversePatcher(Harmony instance, MethodBase original, HarmonyMethod standin)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodInfo Patch(HarmonyReversePatchType type = HarmonyReversePatchType.Original)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodInfo GetTranspiler(MethodInfo method)
	{
		throw new Exception("禁");
	}

	static ReversePatcher()
	{
		NETShieldRT.Execute();
	}
}
