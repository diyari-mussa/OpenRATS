using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HarmonyPriority : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyPriority(int priority)
	{
		throw new Exception("禁");
	}

	static HarmonyPriority()
	{
		NETShieldRT.Execute();
	}
}
