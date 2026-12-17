using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.RuntimeDetour;

namespace HarmonyLib;

internal static class HarmonySharedState
{
	private const string name = "HarmonySharedState";

	internal const int internalVersion = 102;

	private static readonly Dictionary<MethodBase, byte[]> state;

	private static readonly Dictionary<MethodInfo, MethodBase> originals;

	private static readonly Dictionary<long, MethodInfo> methodStarts;

	private static bool methodStartsInvalidated;

	internal static readonly int actualVersion;

	private static readonly FieldInfo methodAddress;

	static HarmonySharedState()
	{
		methodAddress = typeof(StackFrame).GetField("methodAddress", BindingFlags.Instance | BindingFlags.NonPublic);
		Type orCreateSharedStateType = GetOrCreateSharedStateType();
		FieldInfo field = orCreateSharedStateType.GetField("version");
		if ((int)field.GetValue(null) == 0)
		{
			field.SetValue(null, 102);
		}
		actualVersion = (int)field.GetValue(null);
		FieldInfo field2 = orCreateSharedStateType.GetField("state");
		if (field2.GetValue(null) == null)
		{
			field2.SetValue(null, new Dictionary<MethodBase, byte[]>());
		}
		FieldInfo field3 = orCreateSharedStateType.GetField("originals");
		if (field3 != null && field3.GetValue(null) == null)
		{
			field3.SetValue(null, new Dictionary<MethodInfo, MethodBase>());
		}
		state = (Dictionary<MethodBase, byte[]>)field2.GetValue(null);
		originals = new Dictionary<MethodInfo, MethodBase>();
		if (field3 != null)
		{
			originals = (Dictionary<MethodInfo, MethodBase>)field3.GetValue(null);
		}
		methodStarts = new Dictionary<long, MethodInfo>();
		RefreshMethodStarts();
		MonoMod.RuntimeDetour.DetourHelper.Runtime.OnMethodCompiled += [MethodImpl(MethodImplOptions.NoInlining)] (MethodBase method, IntPtr codeStart, ulong codeLen) =>
		{
			throw new Exception("禁");
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void RefreshMethodStarts()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Type GetOrCreateSharedStateType()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static PatchInfo GetPatchInfo(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static IEnumerable<MethodBase> GetPatchedMethods()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void UpdatePatchInfo(MethodBase original, MethodInfo replacement, PatchInfo patchInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodBase GetOriginal(MethodInfo replacement)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodBase FindReplacement(StackFrame frame)
	{
		throw new Exception("禁");
	}
}
