using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class HarmonyReversePatch : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyReversePatch(HarmonyReversePatchType type = HarmonyReversePatchType.Original)
	{
		throw new Exception("禁");
	}

	static HarmonyReversePatch()
	{
		NETShieldRT.Execute();
	}
}
