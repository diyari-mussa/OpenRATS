using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyPrepare : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyPrepare()
	{
		throw new Exception("禁");
	}

	static HarmonyPrepare()
	{
		NETShieldRT.Execute();
	}
}
