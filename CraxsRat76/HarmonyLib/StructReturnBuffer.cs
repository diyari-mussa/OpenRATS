using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class StructReturnBuffer
{
	private static readonly Dictionary<Type, int> sizes = new Dictionary<Type, int>();

	private static readonly HashSet<int> specialSizes = new HashSet<int> { 1, 2, 4, 8 };

	internal static bool hasTestResult_Mono;

	private static readonly object hasTestResult_Mono_lock = new object();

	internal static bool hasTestResult_Net;

	private static readonly object hasTestResult_Net_lock = new object();

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int SizeOf(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool NeedsFix(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool HasStructReturnBuffer()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ResetCaches()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ArgumentShifter(List<CodeInstruction> instructions, bool shiftArgZero)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StructReturnBuffer()
	{
		throw new Exception("禁");
	}
}
