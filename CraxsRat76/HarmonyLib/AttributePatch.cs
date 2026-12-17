using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class AttributePatch
{
	private static readonly HarmonyPatchType[] allPatchTypes = new HarmonyPatchType[5]
	{
		HarmonyPatchType.Prefix,
		HarmonyPatchType.Postfix,
		HarmonyPatchType.Transpiler,
		HarmonyPatchType.Finalizer,
		HarmonyPatchType.ReversePatch
	};

	internal HarmonyMethod info;

	internal HarmonyPatchType? type;

	private static readonly string harmonyAttributeName = typeof(HarmonyAttribute).FullName;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static HarmonyLib.AttributePatch Create(MethodInfo patch)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyPatchType? GetPatchType(string methodName, object[] allAttributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AttributePatch()
	{
		throw new Exception("禁");
	}
}
