using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyPostfix : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyPostfix()
	{
		throw new Exception("禁");
	}

	static HarmonyPostfix()
	{
		NETShieldRT.Execute();
	}
}
