using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class HarmonyMethodExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SetValue(Traverse trv, string name, object val)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CopyTo(this HarmonyMethod from, HarmonyMethod to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HarmonyMethod Clone(this HarmonyMethod original)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HarmonyMethod Merge(this HarmonyMethod master, HarmonyMethod detail)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyMethod GetHarmonyMethodInfo(object attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<HarmonyMethod> GetFromType(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HarmonyMethod GetMergedFromType(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<HarmonyMethod> GetFromMethod(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HarmonyMethod GetMergedFromMethod(MethodBase method)
	{
		throw new Exception("禁");
	}

	static HarmonyMethodExtensions()
	{
		NETShieldRT.Execute();
	}
}
