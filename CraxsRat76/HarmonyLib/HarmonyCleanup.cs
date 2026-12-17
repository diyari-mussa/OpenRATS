using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyCleanup : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyCleanup()
	{
		throw new Exception("禁");
	}

	static HarmonyCleanup()
	{
		NETShieldRT.Execute();
	}
}
