using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyFinalizer : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyFinalizer()
	{
		throw new Exception("禁");
	}

	static HarmonyFinalizer()
	{
		NETShieldRT.Execute();
	}
}
