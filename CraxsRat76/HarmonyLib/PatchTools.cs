using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal static class PatchTools
{
	[ThreadStatic]
	private static Dictionary<object, object> objectReferences;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void RememberObject(object key, object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodInfo GetPatchMethod(Type patchType, string attributeName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AssemblyBuilder DefineDynamicAssembly(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static List<HarmonyLib.AttributePatch> GetPatchMethods(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodBase GetOriginalMethod(this HarmonyMethod attr)
	{
		throw new Exception("禁");
	}

	static PatchTools()
	{
		NETShieldRT.Execute();
	}
}
