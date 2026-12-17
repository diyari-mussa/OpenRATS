using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class Memory
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MarkForNoInlining(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string DetourMethod(MethodBase original, MethodBase replacement)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void DetourCompiledMethod(IntPtr originalCodeStart, MethodBase replacement)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void DetourMethodAndPersist(MethodBase original, MethodBase replacement)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void PadShortMethods(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string WriteJump(long memory, long destination)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static long GetMethodStart(MethodBase method, out Exception exception)
	{
		throw new Exception("禁");
	}

	static Memory()
	{
		NETShieldRT.Execute();
	}
}
