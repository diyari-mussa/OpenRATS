using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class)]
public class HarmonyPatchAll : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyPatchAll()
	{
		throw new Exception("禁");
	}

	static HarmonyPatchAll()
	{
		NETShieldRT.Execute();
	}
}
