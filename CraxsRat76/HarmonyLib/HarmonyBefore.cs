using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HarmonyBefore : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyBefore(params string[] before)
	{
		throw new Exception("禁");
	}

	static HarmonyBefore()
	{
		NETShieldRT.Execute();
	}
}
