using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HarmonyAfter : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyAfter(params string[] after)
	{
		throw new Exception("禁");
	}

	static HarmonyAfter()
	{
		NETShieldRT.Execute();
	}
}
